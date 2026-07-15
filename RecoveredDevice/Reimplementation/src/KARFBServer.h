#import <Foundation/Foundation.h>

NS_ASSUME_NONNULL_BEGIN

@class KARFBServer;
@protocol KARFBServerDelegate <NSObject>
@optional
- (void)rfbServer:(KARFBServer *)server pointerMask:(uint8_t)mask x:(uint16_t)x y:(uint16_t)y;
- (void)rfbServer:(KARFBServer *)server keyDown:(BOOL)down key:(uint32_t)key;
- (void)rfbServer:(KARFBServer *)server receivedText:(NSString *)text;
@end

typedef NSData *_Nonnull (^KARFBFrameProvider)(uint16_t width, uint16_t height);

@interface KARFBServer : NSObject
@property(nonatomic, weak) id<KARFBServerDelegate> delegate;
@property(nonatomic, readonly) uint16_t port;
@property(nonatomic, readonly) uint16_t width;
@property(nonatomic, readonly) uint16_t height;
@property(nonatomic, copy, nullable) KARFBFrameProvider frameProvider;
- (instancetype)initWithPort:(uint16_t)port width:(uint16_t)width height:(uint16_t)height;
- (BOOL)start:(NSError **)error;
- (void)stop;
@end

NS_ASSUME_NONNULL_END

