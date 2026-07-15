#import "KARFBServer.h"
#import <arpa/inet.h>
#import <dispatch/dispatch.h>
#import <fcntl.h>
#import <netinet/in.h>
#import <sys/socket.h>
#import <unistd.h>

static BOOL KAReadExact(int fd, void *buffer, size_t length) {
    uint8_t *bytes = buffer;
    size_t received = 0;
    while (received < length) {
        ssize_t count = recv(fd, bytes + received, length - received, 0);
        if (count <= 0) return NO;
        received += (size_t)count;
    }
    return YES;
}

static BOOL KAWriteExact(int fd, const void *buffer, size_t length) {
    const uint8_t *bytes = buffer;
    size_t sent = 0;
    while (sent < length) {
        ssize_t count = send(fd, bytes + sent, length - sent, 0);
        if (count <= 0) return NO;
        sent += (size_t)count;
    }
    return YES;
}

@interface KARFBServer ()
@property(nonatomic, readwrite) uint16_t port;
@property(nonatomic, readwrite) uint16_t width;
@property(nonatomic, readwrite) uint16_t height;
@property(nonatomic) int listenFD;
@property(nonatomic) dispatch_source_t acceptSource;
@property(nonatomic) BOOL running;
@end

@implementation KARFBServer

- (instancetype)initWithPort:(uint16_t)port width:(uint16_t)width height:(uint16_t)height {
    self = [super init];
    if (self) { _port = port; _width = width; _height = height; _listenFD = -1; }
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
    if (fd < 0 || bind(fd, (struct sockaddr *)&address, sizeof(address)) != 0 || listen(fd, 4) != 0) {
        if (fd >= 0) close(fd);
        if (error) *error = [NSError errorWithDomain:@"RecoveredRFBServer" code:errno userInfo:nil];
        return NO;
    }
    fcntl(fd, F_SETFL, fcntl(fd, F_GETFL, 0) | O_NONBLOCK);
    self.listenFD = fd;
    self.running = YES;
    dispatch_queue_t queue = dispatch_queue_create("com.recovered.rfb.accept", DISPATCH_QUEUE_SERIAL);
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
        dispatch_async(dispatch_get_global_queue(QOS_CLASS_USER_INITIATED, 0), ^{ [self serveClient:client]; });
    }
}

- (void)serveClient:(int)client {
    const char version[] = "RFB 003.008\n";
    char clientVersion[12];
    if (!KAWriteExact(client, version, 12) || !KAReadExact(client, clientVersion, 12)) goto finish;
    uint8_t security[] = {1, 1};
    uint8_t selected = 0;
    if (!KAWriteExact(client, security, sizeof(security)) || !KAReadExact(client, &selected, 1) || selected != 1) goto finish;
    uint32_t securityResult = htonl(0);
    uint8_t shared = 0;
    if (!KAWriteExact(client, &securityResult, 4) || !KAReadExact(client, &shared, 1)) goto finish;
    if (![self sendServerInit:client]) goto finish;

    while (self.running) {
        uint8_t type = 0;
        if (!KAReadExact(client, &type, 1)) break;
        if (type == 0) {
            uint8_t rest[19]; if (!KAReadExact(client, rest, sizeof(rest))) break;
        } else if (type == 2) {
            uint8_t header[3]; if (!KAReadExact(client, header, 3)) break;
            uint16_t count = ((uint16_t)header[1] << 8) | header[2];
            NSMutableData *encodings = [NSMutableData dataWithLength:(NSUInteger)count * 4];
            if (!KAReadExact(client, encodings.mutableBytes, encodings.length)) break;
        } else if (type == 3) {
            uint8_t request[9]; if (!KAReadExact(client, request, sizeof(request))) break;
            uint16_t x = ((uint16_t)request[1] << 8) | request[2];
            uint16_t y = ((uint16_t)request[3] << 8) | request[4];
            uint16_t width = ((uint16_t)request[5] << 8) | request[6];
            uint16_t height = ((uint16_t)request[7] << 8) | request[8];
            if (![self sendFramebuffer:client x:x y:y width:width height:height]) break;
        } else if (type == 4) {
            uint8_t event[7]; if (!KAReadExact(client, event, sizeof(event))) break;
            uint32_t key = ((uint32_t)event[3] << 24) | ((uint32_t)event[4] << 16) | ((uint32_t)event[5] << 8) | event[6];
            if ([self.delegate respondsToSelector:@selector(rfbServer:keyDown:key:)]) [self.delegate rfbServer:self keyDown:event[0] != 0 key:key];
        } else if (type == 5) {
            uint8_t event[5]; if (!KAReadExact(client, event, sizeof(event))) break;
            uint16_t x = ((uint16_t)event[1] << 8) | event[2];
            uint16_t y = ((uint16_t)event[3] << 8) | event[4];
            if ([self.delegate respondsToSelector:@selector(rfbServer:pointerMask:x:y:)]) [self.delegate rfbServer:self pointerMask:event[0] x:x y:y];
        } else if (type == 6) {
            uint8_t header[7]; if (!KAReadExact(client, header, sizeof(header))) break;
            uint32_t length = ((uint32_t)header[3] << 24) | ((uint32_t)header[4] << 16) | ((uint32_t)header[5] << 8) | header[6];
            if (length > 1024 * 1024) break;
            NSMutableData *textData = [NSMutableData dataWithLength:length];
            if (!KAReadExact(client, textData.mutableBytes, length)) break;
            NSString *text = [[NSString alloc] initWithData:textData encoding:NSUTF8StringEncoding] ?: @"";
            if ([self.delegate respondsToSelector:@selector(rfbServer:receivedText:)]) [self.delegate rfbServer:self receivedText:text];
        } else {
            break;
        }
    }
finish:
    shutdown(client, SHUT_RDWR);
    close(client);
}

- (BOOL)sendServerInit:(int)client {
    NSMutableData *data = [NSMutableData data];
    uint16_t width = htons(self.width), height = htons(self.height);
    [data appendBytes:&width length:2]; [data appendBytes:&height length:2];
    uint8_t format[16] = {8, 8, 0, 1, 0, 7, 0, 7, 0, 3, 5, 2, 0, 0, 0, 0};
    [data appendBytes:format length:16];
    NSData *name = [@"Recovered Device Framebuffer" dataUsingEncoding:NSUTF8StringEncoding];
    uint32_t nameLength = htonl((uint32_t)name.length);
    [data appendBytes:&nameLength length:4]; [data appendData:name];
    return KAWriteExact(client, data.bytes, data.length);
}

- (BOOL)sendFramebuffer:(int)client x:(uint16_t)x y:(uint16_t)y width:(uint16_t)width height:(uint16_t)height {
    if (!width || !height) { width = self.width; height = self.height; x = 0; y = 0; }
    width = MIN(width, self.width - MIN(x, self.width));
    height = MIN(height, self.height - MIN(y, self.height));
    NSData *fullFrame = self.frameProvider ? self.frameProvider(self.width, self.height) : nil;
    if (fullFrame.length != (NSUInteger)self.width * self.height) {
        fullFrame = [NSMutableData dataWithLength:(NSUInteger)self.width * self.height];
    }
    NSMutableData *pixels = [NSMutableData dataWithLength:(NSUInteger)width * height];
    for (uint16_t row = 0; row < height; row++) {
        NSRange source = NSMakeRange((NSUInteger)(y + row) * self.width + x, width);
        [fullFrame getBytes:(uint8_t *)pixels.mutableBytes + (NSUInteger)row * width range:source];
    }
    uint8_t header[] = {0, 0, 0, 1};
    uint16_t values[] = {htons(x), htons(y), htons(width), htons(height)};
    uint32_t encoding = htonl(0);
    NSMutableData *wire = [NSMutableData dataWithBytes:header length:sizeof(header)];
    [wire appendBytes:values length:sizeof(values)]; [wire appendBytes:&encoding length:4]; [wire appendData:pixels];
    return KAWriteExact(client, wire.bytes, wire.length);
}

- (void)stop {
    if (!self.running) return;
    self.running = NO;
    dispatch_source_cancel(self.acceptSource);
}

- (void)dealloc { [self stop]; }
@end
