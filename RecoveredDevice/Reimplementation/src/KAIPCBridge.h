#import <Foundation/Foundation.h>

NS_ASSUME_NONNULL_BEGIN

@interface KAIPCBridge : NSObject
@property(nonatomic, copy) NSString *messagePortName;
- (instancetype)initWithMessagePortName:(NSString *)messagePortName;
- (nullable NSDictionary *)commandWithReply:(NSString *)command userInfo:(NSDictionary *)userInfo error:(NSError **)error;
- (BOOL)commandWithNoReply:(NSString *)command userInfo:(NSDictionary *)userInfo error:(NSError **)error;
@end

NS_ASSUME_NONNULL_END

