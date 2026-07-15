#import "connection.h"
#import "KAProtocol.h"
#import <dispatch/dispatch.h>
#import <sys/socket.h>
#import <unistd.h>

@interface connection ()
@property(nonatomic) int socketFD;
@property(nonatomic) dispatch_queue_t readQueue;
@property(nonatomic) dispatch_queue_t writeQueue;
@property(nonatomic) NSMutableData *receiveBuffer;
@property(nonatomic) BOOL closed;
@end

@implementation connection

- (instancetype)initWithSocketFD:(int)socketFD delegate:(id<connectionDelegate>)delegate {
    self = [super init];
    if (self) {
        _socketFD = socketFD;
        _delegate = delegate;
        _receiveBuffer = [NSMutableData data];
        _readQueue = dispatch_queue_create("com.recovered.kidsdaemon.connection.read", DISPATCH_QUEUE_SERIAL);
        _writeQueue = dispatch_queue_create("com.recovered.kidsdaemon.connection.write", DISPATCH_QUEUE_SERIAL);
    }
    return self;
}

- (void)start {
    __weak typeof(self) weakSelf = self;
    dispatch_async(self.readQueue, ^{
        [weakSelf readLoop];
    });
}

- (void)readLoop {
    uint8_t bytes[4096];
    while (!self.closed) {
        ssize_t count = recv(self.socketFD, bytes, sizeof(bytes), 0);
        if (count <= 0) break;
        [self.receiveBuffer appendBytes:bytes length:(NSUInteger)count];
        [self drainFrames];
    }
    [self close];
}

- (void)drainFrames {
    NSData *terminator = KAUTF16LEData(KARequestTerminator);
    while (self.receiveBuffer.length >= terminator.length) {
        NSRange search = NSMakeRange(0, self.receiveBuffer.length);
        NSRange found = [self.receiveBuffer rangeOfData:terminator options:0 range:search];
        if (found.location == NSNotFound) return;

        NSData *frameData = [self.receiveBuffer subdataWithRange:NSMakeRange(0, found.location)];
        NSUInteger consumed = NSMaxRange(found);
        [self.receiveBuffer replaceBytesInRange:NSMakeRange(0, consumed) withBytes:NULL length:0];

        NSString *frame = [[NSString alloc] initWithData:frameData encoding:NSUTF16LittleEndianStringEncoding];
        NSRange separator = [frame rangeOfString:@"="];
        if (!frame || separator.location == NSNotFound || separator.location == 0) continue;
        NSString *name = [frame substringToIndex:separator.location];
        NSString *payload = [frame substringFromIndex:NSMaxRange(separator)];
        [self.delegate connection:self didReceiveName:name payload:payload];
    }
}

- (void)sendResponseName:(NSString *)name result:(NSString *)result {
    NSData *data = KAUTF16LEData(KAResponseFrame(name, result));
    dispatch_async(self.writeQueue, ^{
        const uint8_t *bytes = data.bytes;
        NSUInteger sent = 0;
        while (!self.closed && sent < data.length) {
            ssize_t count = send(self.socketFD, bytes + sent, data.length - sent, 0);
            if (count <= 0) {
                [self close];
                return;
            }
            sent += (NSUInteger)count;
        }
    });
}

- (void)close {
    @synchronized (self) {
        if (self.closed) return;
        self.closed = YES;
        shutdown(self.socketFD, SHUT_RDWR);
        close(self.socketFD);
    }
    [self.delegate connectionDidClose:self];
}

- (void)dealloc {
    [self close];
}

@end
