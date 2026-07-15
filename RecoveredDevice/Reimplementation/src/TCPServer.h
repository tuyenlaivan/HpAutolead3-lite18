#import <Foundation/Foundation.h>
#import "connection.h"

NS_ASSUME_NONNULL_BEGIN

@class TCPServer;

@protocol TCPServerDelegate <NSObject>
- (void)tcpServer:(TCPServer *)server connection:(connection *)client didReceiveName:(NSString *)name payload:(NSString *)payload;
@end

@interface TCPServer : NSObject <connectionDelegate>
@property(nonatomic, weak) id<TCPServerDelegate> delegate;
@property(nonatomic, readonly, getter=isRunning) BOOL running;
@property(nonatomic, readonly) uint16_t port;
- (BOOL)startWithPort_8b8f:(uint16_t)port error:(NSError **)error;
- (void)stop_8b8f;
@end

NS_ASSUME_NONNULL_END

