#import "TCPServer.h"
#import <arpa/inet.h>
#import <dispatch/dispatch.h>
#import <fcntl.h>
#import <netinet/in.h>
#import <sys/socket.h>
#import <unistd.h>

@interface TCPServer ()
@property(nonatomic) int listenFD;
@property(nonatomic) dispatch_source_t acceptSource;
@property(nonatomic) NSMutableSet<connection *> *connections;
@property(nonatomic, readwrite, getter=isRunning) BOOL running;
@property(nonatomic, readwrite) uint16_t port;
@end


@implementation TCPServer

- (instancetype)init {
    self = [super init];
    if (self) {
        _listenFD = -1;
        _connections = [NSMutableSet set];
    }
    return self;
}

- (BOOL)startWithPort_8b8f:(uint16_t)port error:(NSError **)error {
    if (self.running) return YES;
    int fd = socket(AF_INET, SOCK_STREAM, 0);
    if (fd < 0) return [self fail:error operation:@"socket"];

    int reuse = 1;
    setsockopt(fd, SOL_SOCKET, SO_REUSEADDR, &reuse, sizeof(reuse));
    struct sockaddr_in address = {0};
    address.sin_len = sizeof(address);
    address.sin_family = AF_INET;
    address.sin_addr.s_addr = htonl(INADDR_ANY);
    address.sin_port = htons(port);
    if (bind(fd, (struct sockaddr *)&address, sizeof(address)) != 0 || listen(fd, 16) != 0) {
        close(fd);
        return [self fail:error operation:@"bind/listen"];
    }
    fcntl(fd, F_SETFL, fcntl(fd, F_GETFL, 0) | O_NONBLOCK);

    self.listenFD = fd;
    self.port = port;
    self.running = YES;
    dispatch_queue_t queue = dispatch_queue_create("com.recovered.kidsdaemon.accept", DISPATCH_QUEUE_SERIAL);
    self.acceptSource = dispatch_source_create(DISPATCH_SOURCE_TYPE_READ, (uintptr_t)fd, 0, queue);
    __weak typeof(self) weakSelf = self;
    dispatch_source_set_event_handler(self.acceptSource, ^{ [weakSelf acceptPendingConnections]; });
    dispatch_source_set_cancel_handler(self.acceptSource, ^{ close(fd); });
    dispatch_resume(self.acceptSource);
    return YES;
}

- (BOOL)fail:(NSError **)error operation:(NSString *)operation {
    if (error) {
        *error = [NSError errorWithDomain:@"RecoveredTCPServer" code:errno userInfo:@{NSLocalizedDescriptionKey: operation}];
    }
    return NO;
}

- (void)acceptPendingConnections {
    while (self.running) {
        int clientFD = accept(self.listenFD, NULL, NULL);
        if (clientFD < 0) return;
        connection *client = [[connection alloc] initWithSocketFD:clientFD delegate:self];
        @synchronized (self.connections) { [self.connections addObject:client]; }
        [client start];
    }
}

- (void)connection:(connection *)client didReceiveName:(NSString *)name payload:(NSString *)payload {
    [self.delegate tcpServer:self connection:client didReceiveName:name payload:payload];
}

- (void)connectionDidClose:(connection *)client {
    @synchronized (self.connections) { [self.connections removeObject:client]; }
}

- (void)stop_8b8f {
    if (!self.running) return;
    self.running = NO;
    dispatch_source_cancel(self.acceptSource);
    NSArray *clients;
    @synchronized (self.connections) { clients = self.connections.allObjects; }
    for (connection *client in clients) [client close];
}

- (void)dealloc {
    [self stop_8b8f];
}

@end
