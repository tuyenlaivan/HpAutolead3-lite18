#import <Foundation/Foundation.h>
#import "TCPServer.h"

NS_ASSUME_NONNULL_BEGIN

@interface kidsauto_MainController : NSObject <TCPServerDelegate>
@property(nonatomic, strong) TCPServer *tcpServer_9015;
- (BOOL)kids_CHM5rEkAwTcpNfXu_1624538965_270292:(NSError **)error;
- (void)analyData_8b8f:(NSString *)message withOutStream_8b8f:(connection *)stream;
- (void)returnResult_655aa067:(NSString *)name andResult_655aa067:(NSString *)result withOutStream_8b8f:(connection *)stream;
@end

NS_ASSUME_NONNULL_END

