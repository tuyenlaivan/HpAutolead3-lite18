#import <Foundation/Foundation.h>

NS_ASSUME_NONNULL_BEGIN

@interface KAHTTPRequest : NSObject
@property(nonatomic, copy) NSString *method;
@property(nonatomic, copy) NSString *path;
@property(nonatomic, copy) NSDictionary<NSString *, NSString *> *query;
@property(nonatomic, copy) NSDictionary<NSString *, NSString *> *headers;
@property(nonatomic, copy) NSData *body;
@end

@interface KAHTTPResponse : NSObject
@property(nonatomic) NSInteger statusCode;
@property(nonatomic, copy) NSString *contentType;
@property(nonatomic, copy) NSData *body;
+ (instancetype)text:(NSString *)text;
+ (instancetype)jsonObject:(id)object;
@end


@class KAHTTPServer;
@protocol KAHTTPServerDelegate <NSObject>
- (KAHTTPResponse *)httpServer:(KAHTTPServer *)server handleRequest:(KAHTTPRequest *)request;
@end

@interface KAHTTPServer : NSObject
@property(nonatomic, weak) id<KAHTTPServerDelegate> delegate;
@property(nonatomic, readonly) uint16_t port;
- (instancetype)initWithPort:(uint16_t)port delegate:(id<KAHTTPServerDelegate>)delegate;
- (BOOL)start:(NSError **)error;
- (void)stop;
@end

NS_ASSUME_NONNULL_END

