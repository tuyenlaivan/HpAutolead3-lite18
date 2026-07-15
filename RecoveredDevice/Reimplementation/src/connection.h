#import <Foundation/Foundation.h>

NS_ASSUME_NONNULL_BEGIN

@class connection;

@protocol connectionDelegate <NSObject>
- (void)connection:(connection *)client didReceiveName:(NSString *)name payload:(NSString *)payload;
- (void)connectionDidClose:(connection *)client;
@end

@interface connection : NSObject
@property(nonatomic, weak) id<connectionDelegate> delegate;
@property(nonatomic, readonly) int socketFD;
- (instancetype)initWithSocketFD:(int)socketFD delegate:(id<connectionDelegate>)delegate;
- (void)start;
- (void)sendResponseName:(NSString *)name result:(NSString *)result;
- (void)close;
@end

NS_ASSUME_NONNULL_END

