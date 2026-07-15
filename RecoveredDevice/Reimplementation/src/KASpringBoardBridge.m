#import <Foundation/Foundation.h>
#import <UIKit/UIKit.h>
#import <CoreFoundation/CoreFoundation.h>
#import <dlfcn.h>
#import <spawn.h>
#import <sys/wait.h>
#import <unistd.h>

extern char **environ;

typedef void (*KAMouseMoveFn)(int, int);
typedef void (*KAButtonFn)(int);
typedef void (*KATextFn)(const char *);
typedef void (*KAKeyFn)(int);

@interface KASpringBoardBridge : NSObject
@property(nonatomic) CFMessagePortRef port;
@property(nonatomic, strong) NSMutableDictionary<NSString *, NSNumber *> *scripts;
@property(nonatomic) void *touchLibrary;
@property(nonatomic) KAMouseMoveFn mouseMove;
@property(nonatomic) KAButtonFn buttonDown;
@property(nonatomic) KAButtonFn buttonUp;
@property(nonatomic) KATextFn injectText;
@property(nonatomic) KAKeyFn keyDown;
@property(nonatomic) KAKeyFn keyUp;
@end

static CFDataRef KABridgeCallback(CFMessagePortRef local, SInt32 messageID, CFDataRef data, void *info);

@implementation KASpringBoardBridge

+ (void)load {
    dispatch_async(dispatch_get_main_queue(), ^{
        static KASpringBoardBridge *bridge;
        bridge = [KASpringBoardBridge new];
        [bridge start];
    });
}

- (instancetype)init {
    self = [super init];
    if (self) _scripts = [NSMutableDictionary dictionary];
    return self;
}

- (void)start {
    [self loadTouchAdapter];
    CFMessagePortContext context = {0, (__bridge void *)self, NULL, NULL, NULL};
    Boolean shouldFree = false;
    self.port = CFMessagePortCreateLocal(kCFAllocatorDefault, CFSTR("com.recovered.kidsdaemon.springboard"), KABridgeCallback, &context, &shouldFree);
    if (!self.port) return;
    CFRunLoopSourceRef source = CFMessagePortCreateRunLoopSource(kCFAllocatorDefault, self.port, 0);
    CFRunLoopAddSource(CFRunLoopGetMain(), source, kCFRunLoopCommonModes);
    CFRelease(source);
}

- (void)loadTouchAdapter {
    self.touchLibrary = dlopen("/usr/local/lib/libtouch.dylib", RTLD_NOW | RTLD_LOCAL);
    if (!self.touchLibrary) return;
    self.mouseMove = (KAMouseMoveFn)dlsym(self.touchLibrary, "hid_inject_mouse_abs_move");
    self.buttonDown = (KAButtonFn)dlsym(self.touchLibrary, "hid_inject_button_down");
    self.buttonUp = (KAButtonFn)dlsym(self.touchLibrary, "hid_inject_button_up");
    self.injectText = (KATextFn)dlsym(self.touchLibrary, "hid_inject_text");
    self.keyDown = (KAKeyFn)dlsym(self.touchLibrary, "hid_inject_key_down");
    self.keyUp = (KAKeyFn)dlsym(self.touchLibrary, "hid_inject_key_up");
}

- (NSDictionary *)handle:(NSDictionary *)request {
    NSString *command = [request[@"command"] lowercaseString] ?: @"";
    NSDictionary *info = [request[@"userInfo"] isKindOfClass:NSDictionary.class] ? request[@"userInfo"] : @{};
    NSString *payload = [info[@"payload"] description] ?: @"";
    if ([command isEqualToString:@"captureframe"]) return [self captureWidth:[info[@"width"] unsignedIntegerValue] height:[info[@"height"] unsignedIntegerValue]];
    if ([command isEqualToString:@"scriptstatus"]) return [self scriptStatus];
    if ([command isEqualToString:@"startscript"] || [command isEqualToString:@"runlua"]) return [self launchPath:[info[@"path"] description]];
    if ([command isEqualToString:@"send"] || [command isEqualToString:@"sendfull"] || [command isEqualToString:@"rfbtext"]) return [self sendText:payload.length ? payload : [info[@"text"] description]];
    if ([command isEqualToString:@"touch"] || [command isEqualToString:@"longtouch"] || [command isEqualToString:@"randomtouch"]) return [self touchPayload:payload];
    if ([command isEqualToString:@"swipe"] || [command isEqualToString:@"swipefast"]) return [self swipePayload:payload];
    if ([command isEqualToString:@"rfbpointer"]) return [self pointerX:[info[@"x"] intValue] y:[info[@"y"] intValue] mask:[info[@"mask"] intValue]];
    if ([command isEqualToString:@"rfbkey"]) return [self key:[info[@"key"] intValue] down:[info[@"down"] boolValue]];
    if ([command isEqualToString:@"openurl"]) return [self openURL:payload];
    if ([command isEqualToString:@"getclipboard"]) return @{ @"result": UIPasteboard.generalPasteboard.string ?: @"" };
    return @{ @"result": @"not_implemented", @"error": @"unknown-command", @"command": command };
}

- (NSDictionary *)captureWidth:(NSUInteger)width height:(NSUInteger)height {
    if (!width || !height || width > 2048 || height > 2048) return @{ @"result": @"error", @"error": @"invalid-frame-size" };
    __block UIImage *image = nil;
    NSArray<UIWindow *> *windows = UIApplication.sharedApplication.windows;
    CGSize output = CGSizeMake(width, height);
    UIGraphicsBeginImageContextWithOptions(output, YES, 1.0);
    CGContextRef context = UIGraphicsGetCurrentContext();
    CGSize screen = UIScreen.mainScreen.bounds.size;
    CGContextScaleCTM(context, output.width / MAX(screen.width, 1), output.height / MAX(screen.height, 1));
    for (UIWindow *window in windows) {
        if (!window.hidden && window.alpha > 0) [window drawViewHierarchyInRect:window.bounds afterScreenUpdates:NO];
    }
    image = UIGraphicsGetImageFromCurrentImageContext();
    UIGraphicsEndImageContext();
    if (!image.CGImage) return @{ @"result": @"error", @"error": @"frame-unavailable" };
    NSMutableData *rgba = [NSMutableData dataWithLength:width * height * 4];
    CGColorSpaceRef color = CGColorSpaceCreateDeviceRGB();
    CGContextRef bitmap = CGBitmapContextCreate(rgba.mutableBytes, width, height, 8, width * 4, color, kCGImageAlphaPremultipliedLast | kCGBitmapByteOrder32Big);
    CGColorSpaceRelease(color);
    if (!bitmap) return @{ @"result": @"error", @"error": @"frame-context" };
    CGContextDrawImage(bitmap, CGRectMake(0, 0, width, height), image.CGImage);
    CGContextRelease(bitmap);
    NSMutableData *rgb332 = [NSMutableData dataWithLength:width * height];
    const uint8_t *source = rgba.bytes; uint8_t *target = rgb332.mutableBytes;
    for (NSUInteger i = 0; i < width * height; i++) target[i] = (source[i * 4] & 0xE0) | ((source[i * 4 + 1] & 0xE0) >> 3) | ((source[i * 4 + 2] & 0xC0) >> 6);
    return @{ @"result": @"success", @"frame": rgb332, @"pixelFormat": @"RGB332", @"width": @(width), @"height": @(height) };
}

- (NSDictionary *)pointerX:(int)x y:(int)y mask:(int)mask {
    if (!self.mouseMove) return @{ @"result": @"error", @"error": @"touch-adapter-unavailable" };
    self.mouseMove(x, y);
    static int previousMask = 0;
    if ((mask & 1) && !(previousMask & 1) && self.buttonDown) self.buttonDown(1);
    if (!(mask & 1) && (previousMask & 1) && self.buttonUp) self.buttonUp(1);
    previousMask = mask;
    return @{ @"result": @"done" };
}

- (NSDictionary *)touchPayload:(NSString *)payload {
    NSArray *parts = [payload componentsSeparatedByCharactersInSet:NSCharacterSet.whitespaceCharacterSet];
    NSMutableArray *values = [NSMutableArray array]; for (NSString *part in parts) if (part.length) [values addObject:part];
    if (values.count < 2) return @{ @"result": @"error", @"error": @"invalid-touch-payload" };
    NSDictionary *result = [self pointerX:[values[0] intValue] y:[values[1] intValue] mask:1];
    if ([result[@"result"] isEqualToString:@"error"]) return result;
    usleep(values.count > 2 ? MAX(10000, [values.lastObject doubleValue] * 1000000) : 50000);
    return [self pointerX:[values[0] intValue] y:[values[1] intValue] mask:0];
}

- (NSDictionary *)swipePayload:(NSString *)payload {
    NSArray *parts = [payload componentsSeparatedByCharactersInSet:NSCharacterSet.whitespaceCharacterSet];
    NSMutableArray *v = [NSMutableArray array]; for (NSString *part in parts) if (part.length) [v addObject:part];
    if (v.count < 4 || !self.mouseMove) return @{ @"result": @"error", @"error": v.count < 4 ? @"invalid-swipe-payload" : @"touch-adapter-unavailable" };
    int x0=[v[0] intValue], y0=[v[1] intValue], x1=[v[2] intValue], y1=[v[3] intValue];
    [self pointerX:x0 y:y0 mask:1];
    for (int step=1; step<=12; step++) { self.mouseMove(x0 + (x1-x0)*step/12, y0 + (y1-y0)*step/12); usleep(16000); }
    return [self pointerX:x1 y:y1 mask:0];
}

- (NSDictionary *)sendText:(NSString *)text { if (!self.injectText) return @{ @"result": @"error", @"error": @"touch-adapter-unavailable" }; self.injectText(text.UTF8String ?: ""); return @{ @"result": @"done" }; }
- (NSDictionary *)key:(int)key down:(BOOL)down { KAKeyFn function = down ? self.keyDown : self.keyUp; if (!function) return @{ @"result": @"error", @"error": @"touch-adapter-unavailable" }; function(key); return @{ @"result": @"done" }; }
- (NSDictionary *)openURL:(NSString *)value { NSURL *url = [NSURL URLWithString:value ?: @""]; if (!url) return @{ @"result": @"error", @"error": @"invalid-url" }; [UIApplication.sharedApplication openURL:url options:@{} completionHandler:nil]; return @{ @"result": @"true" }; }

- (NSDictionary *)launchPath:(NSString *)path {
    if (!path.length || ![[NSFileManager defaultManager] isExecutableFileAtPath:path]) return @{ @"result": @"error", @"error": @"script-not-executable" };
    pid_t pid = 0; const char *argv[] = {path.fileSystemRepresentation, NULL};
    int code = posix_spawn(&pid, path.fileSystemRepresentation, NULL, NULL, (char *const *)argv, environ);
    if (code != 0) return @{ @"result": @"error", @"error": @"script-start-failed", @"code": @(code) };
    self.scripts[path] = @(pid);
    dispatch_async(dispatch_get_global_queue(QOS_CLASS_UTILITY, 0), ^{ int status = 0; waitpid(pid, &status, 0); dispatch_async(dispatch_get_main_queue(), ^{ [self.scripts removeObjectForKey:path]; }); });
    return @{ @"result": @"success", @"pid": @(pid) };
}

- (NSDictionary *)scriptStatus { return @{ @"result": @"success", @"running": self.scripts.allKeys, @"status": self.scripts.count ? @"f01" : @"f00" }; }

@end

static CFDataRef KABridgeCallback(CFMessagePortRef local, SInt32 messageID, CFDataRef data, void *info) {
    KASpringBoardBridge *bridge = (__bridge KASpringBoardBridge *)info;
    NSDictionary *request = [NSPropertyListSerialization propertyListWithData:(__bridge NSData *)data options:0 format:NULL error:NULL];
    NSDictionary *response = [request isKindOfClass:NSDictionary.class] ? [bridge handle:request] : @{ @"result": @"error", @"error": @"invalid-request" };
    NSData *encoded = [NSPropertyListSerialization dataWithPropertyList:response format:NSPropertyListBinaryFormat_v1_0 options:0 error:NULL];
    return encoded ? CFBridgingRetain(encoded) : NULL;
}
