#import <Foundation/Foundation.h>
#import "KAHTTPServer.h"

NS_ASSUME_NONNULL_BEGIN

@class KAIPCBridge;

@interface KADeviceHTTPServices : NSObject <KAHTTPServerDelegate>
@property(nonatomic, strong) KAIPCBridge *ipcBridge;
@property(nonatomic, copy) NSString *fileRoot;
@property(nonatomic, copy, nullable) NSString *luaPath;
- (instancetype)initWithIPCBridge:(KAIPCBridge *)ipcBridge;
- (BOOL)start:(NSError **)error;
- (void)stop;
@end

NS_ASSUME_NONNULL_END

