#import "KAHTTPServer.h"
#import <arpa/inet.h>
#import <dispatch/dispatch.h>
#import <fcntl.h>
#import <netinet/in.h>
#import <sys/socket.h>
#import <unistd.h>

@implementation KAHTTPRequest
@end

@implementation KAHTTPResponse
+ (instancetype)text:(NSString *)text {
    KAHTTPResponse *response = [self new];
    response.statusCode = 200;
    response.contentType = @"text/plain; charset=utf-8";
    response.body = [text dataUsingEncoding:NSUTF8StringEncoding] ?: [NSData data];
    return response;
}
+ (instancetype)jsonObject:(id)object {
    KAHTTPResponse *response = [self new];
    response.statusCode = 200;
    response.contentType = @"application/json; charset=utf-8";
    response.body = [NSJSONSerialization dataWithJSONObject:object options:0 error:NULL] ?: [NSData data];
    return response;
}
@end

@interface KAHTTPServer ()
@property(nonatomic, readwrite) uint16_t port;
@property(nonatomic) int listenFD;
@property(nonatomic) dispatch_source_t acceptSource;
@property(nonatomic) BOOL running;
@end

@implementation KAHTTPServer

- (instancetype)initWithPort:(uint16_t)port delegate:(id<KAHTTPServerDelegate>)delegate {
    self = [super init];
    if (self) { _port = port; _delegate = delegate; _listenFD = -1; }
    return self;
}

- (BOOL)start:(NSError **)error {
    if (self.running) return YES;
    int fd = socket(AF_INET, SOCK_STREAM, 0);
    int reuse = 1;
    setsockopt(fd, SOL_SOCKET, SO_REUSEADDR, &reuse, sizeof(reuse));
    struct sockaddr_in address = {0};
    address.sin_len = sizeof(address);
    address.sin_family = AF_INET;
    address.sin_addr.s_addr = htonl(INADDR_ANY);
    address.sin_port = htons(self.port);
    if (fd < 0 || bind(fd, (struct sockaddr *)&address, sizeof(address)) != 0 || listen(fd, 16) != 0) {
        if (fd >= 0) close(fd);
        if (error) *error = [NSError errorWithDomain:@"RecoveredHTTPServer" code:errno userInfo:nil];
        return NO;
    }
    fcntl(fd, F_SETFL, fcntl(fd, F_GETFL, 0) | O_NONBLOCK);
    self.listenFD = fd;
    self.running = YES;
    dispatch_queue_t queue = dispatch_queue_create([[NSString stringWithFormat:@"com.recovered.http.%u", self.port] UTF8String], DISPATCH_QUEUE_SERIAL);
    self.acceptSource = dispatch_source_create(DISPATCH_SOURCE_TYPE_READ, (uintptr_t)fd, 0, queue);
    __weak typeof(self) weakSelf = self;
    dispatch_source_set_event_handler(self.acceptSource, ^{ [weakSelf acceptPending]; });
    dispatch_source_set_cancel_handler(self.acceptSource, ^{ close(fd); });
    dispatch_resume(self.acceptSource);
    return YES;
}

- (void)acceptPending {
    while (self.running) {
        int client = accept(self.listenFD, NULL, NULL);
        if (client < 0) return;
        dispatch_async(dispatch_get_global_queue(QOS_CLASS_UTILITY, 0), ^{ [self handleClient:client]; });
    }
}

- (void)handleClient:(int)client {
    NSMutableData *data = [NSMutableData data];
    NSData *headerEnd = [@"\r\n\r\n" dataUsingEncoding:NSASCIIStringEncoding];
    NSUInteger contentLength = 0;
    NSUInteger bodyOffset = NSNotFound;
    uint8_t block[8192];
    while (data.length < 32 * 1024 * 1024) {
        ssize_t count = recv(client, block, sizeof(block), 0);
        if (count <= 0) break;
        [data appendBytes:block length:(NSUInteger)count];
        if (bodyOffset == NSNotFound) {
            NSRange found = [data rangeOfData:headerEnd options:0 range:NSMakeRange(0, data.length)];
            if (found.location != NSNotFound) {
                bodyOffset = NSMaxRange(found);
                NSString *headerText = [[NSString alloc] initWithData:[data subdataWithRange:NSMakeRange(0, found.location)] encoding:NSUTF8StringEncoding];
                for (NSString *line in [headerText componentsSeparatedByString:@"\r\n"]) {
                    if ([line.lowercaseString hasPrefix:@"content-length:"]) contentLength = [[[line componentsSeparatedByString:@":"] lastObject] integerValue];
                }
            }
        }
        if (bodyOffset != NSNotFound && data.length >= bodyOffset + contentLength) break;
    }

    KAHTTPRequest *request = [self parseRequest:data bodyOffset:bodyOffset contentLength:contentLength];
    KAHTTPResponse *response = request ? [self.delegate httpServer:self handleRequest:request] : nil;
    if (!response) {
        response = [KAHTTPResponse text:@"not-found"];
        response.statusCode = 404;
    }
    [self writeResponse:response toSocket:client];
    shutdown(client, SHUT_RDWR);
    close(client);
}

- (KAHTTPRequest *)parseRequest:(NSData *)data bodyOffset:(NSUInteger)bodyOffset contentLength:(NSUInteger)contentLength {
    if (bodyOffset == NSNotFound) return nil;
    NSData *headerData = [data subdataWithRange:NSMakeRange(0, bodyOffset - 4)];
    NSString *headerText = [[NSString alloc] initWithData:headerData encoding:NSUTF8StringEncoding];
    NSArray<NSString *> *lines = [headerText componentsSeparatedByString:@"\r\n"];
    NSArray<NSString *> *first = [lines.firstObject componentsSeparatedByString:@" "];
    if (first.count < 2) return nil;

    NSURLComponents *components = [NSURLComponents componentsWithString:[@"http://localhost" stringByAppendingString:first[1]]];
    NSMutableDictionary *query = [NSMutableDictionary dictionary];
    for (NSURLQueryItem *item in components.queryItems) query[item.name] = item.value ?: @"";
    NSMutableDictionary *headers = [NSMutableDictionary dictionary];
    for (NSUInteger index = 1; index < lines.count; index++) {
        NSRange separator = [lines[index] rangeOfString:@":"];
        if (separator.location == NSNotFound) continue;
        NSString *key = [[lines[index] substringToIndex:separator.location] lowercaseString];
        NSString *value = [[lines[index] substringFromIndex:NSMaxRange(separator)] stringByTrimmingCharactersInSet:NSCharacterSet.whitespaceCharacterSet];
        headers[key] = value;
    }
    KAHTTPRequest *request = [KAHTTPRequest new];
    request.method = first[0];
    request.path = components.path ?: @"/";
    request.query = query;
    request.headers = headers;
    request.body = contentLength ? [data subdataWithRange:NSMakeRange(bodyOffset, MIN(contentLength, data.length - bodyOffset))] : [NSData data];
    return request;
}

- (void)writeResponse:(KAHTTPResponse *)response toSocket:(int)socketFD {
    NSString *reason = response.statusCode == 200 ? @"OK" : @"Not Found";
    NSString *header = [NSString stringWithFormat:@"HTTP/1.1 %ld %@\r\nContent-Type: %@\r\nContent-Length: %lu\r\nConnection: close\r\n\r\n", (long)response.statusCode, reason, response.contentType, (unsigned long)response.body.length];
    NSMutableData *wire = [[header dataUsingEncoding:NSASCIIStringEncoding] mutableCopy];
    [wire appendData:response.body];
    const uint8_t *bytes = wire.bytes;
    NSUInteger sent = 0;
    while (sent < wire.length) {
        ssize_t count = send(socketFD, bytes + sent, wire.length - sent, 0);
        if (count <= 0) return;
        sent += (NSUInteger)count;
    }
}

- (void)stop {
    if (!self.running) return;
    self.running = NO;
    dispatch_source_cancel(self.acceptSource);
}

- (void)dealloc { [self stop]; }
@end

