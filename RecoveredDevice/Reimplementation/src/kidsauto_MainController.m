#import "kidsauto_MainController.h"
#import "KAIPCBridge.h"
#import "KADeviceHTTPServices.h"
#import "KARFBServer.h"
#import "KAProtocol.h"
#import <AdSupport/AdSupport.h>
#import <UIKit/UIKit.h>
#import <arpa/inet.h>
#import <ifaddrs.h>
#import <net/if.h>
#import <sys/sysctl.h>

@interface kidsauto_MainController () <KARFBServerDelegate>
@property(nonatomic, strong) KAIPCBridge *ipcBridge;
@property(nonatomic, strong) KADeviceHTTPServices *httpServices;
@property(nonatomic, strong) KARFBServer *rfbServer;
@end

@implementation kidsauto_MainController

- (instancetype)init {
    self = [super init];
    if (self) {
        _tcpServer_9015 = [TCPServer new];
        _tcpServer_9015.delegate = self;
        _ipcBridge = [[KAIPCBridge alloc] initWithMessagePortName:@"com.recovered.kidsdaemon.springboard"];
        _httpServices = [[KADeviceHTTPServices alloc] initWithIPCBridge:_ipcBridge];
        _rfbServer = [[KARFBServer alloc] initWithPort:5901 width:375 height:667];
        _rfbServer.delegate = self;
        __weak typeof(self) weakSelf = self;
        _rfbServer.frameProvider = ^NSData *(uint16_t width, uint16_t height) {
            NSError *error = nil;
            NSDictionary *reply = [weakSelf.ipcBridge commandWithReply:@"captureFrame" userInfo:@{ @"width": @(width), @"height": @(height) } error:&error];
            NSData *frame = [reply[@"frame"] isKindOfClass:NSData.class] ? reply[@"frame"] : nil;
            return frame ?: [NSData data];
        };
    }
    return self;
}

- (BOOL)kids_CHM5rEkAwTcpNfXu_1624538965_270292:(NSError **)error {
    if (![self.tcpServer_9015 startWithPort_8b8f:KADefaultTCPPort error:error]) return NO;
    if (![self.httpServices start:error]) {
        [self.tcpServer_9015 stop_8b8f];
        return NO;
    }
    if (![self.rfbServer start:error]) {
        [self.httpServices stop];
        [self.tcpServer_9015 stop_8b8f];
        return NO;
    }
    return YES;
}

- (void)tcpServer:(TCPServer *)server connection:(connection *)client didReceiveName:(NSString *)name payload:(NSString *)payload {
    [self dispatchCommand:name payload:payload stream:client];
}

- (void)analyData_8b8f:(NSString *)message withOutStream_8b8f:(connection *)stream {
    NSRange separator = [message rangeOfString:@"="];
    if (separator.location == NSNotFound) return;
    [self dispatchCommand:[message substringToIndex:separator.location]
                  payload:[message substringFromIndex:NSMaxRange(separator)]
                   stream:stream];
}

- (void)dispatchCommand:(NSString *)name payload:(NSString *)payload stream:(connection *)stream {
    NSString *key = name.lowercaseString;
    NSString *result = nil;
    NSString *responseName = [self responseNameForCommand:key payload:payload originalName:name];
    if ([key isEqualToString:@"authorisedevice"] || [key isEqualToString:@"getinfo"]) {
        result = [self deviceInfoJSON];
    } else if ([key isEqualToString:@"verifyaccount"]) {
        result = @"true";
    } else if ([key isEqualToString:@"getversion"]) {
        result = @"0.1.0-recovered";
    } else if ([key isEqualToString:@"getidfa"]) {
        result = ASIdentifierManager.sharedManager.advertisingIdentifier.UUIDString ?: @"";
    } else if ([key isEqualToString:@"getclipboard"]) {
        result = [self clipboardText];
    } else if ([key isEqualToString:@"getproxyinfo"]) {
        result = [self proxyInfo];
    } else if ([key isEqualToString:@"getipaddress"]) {
        result = [self localIPAddress] ?: @"notfound";
    } else if ([key isEqualToString:@"getsubfolder"]) {
        result = [self subfoldersAtPath:payload];
    } else if ([key isEqualToString:@"getallprotectdata"]) {
        result = [self allProtectData];
    } else if ([key isEqualToString:@"getapp"]) {
        result = [self applicationQuery:payload];
    } else if ([self isInteractionCommand:key]) {
        NSError *error = nil;
        NSDictionary *reply = [self.ipcBridge commandWithReply:name userInfo:@{ @"payload": payload ?: @"" } error:&error];
        result = reply[@"result"] ?: (error ? @"not_implemented" : @"true");
    } else {
        result = @"not_implemented";
    }
    [self returnResult_655aa067:responseName andResult_655aa067:result withOutStream_8b8f:stream];
}

- (NSString *)responseNameForCommand:(NSString *)key payload:(NSString *)payload originalName:(NSString *)name {
    NSDictionary<NSString *, NSString *> *mapping = @{
        @"getversion": @"version",
        @"getidfa": @"IDFA",
        @"getipaddress": @"IPAddress",
        @"getproxyinfo": @"ProxyInfo",
        @"getclipboard": @"clipboard",
        @"openurl": @"openurl",
        @"installapp": @"installapp",
        @"uninstallapp": @"uninstallapp",
        @"send": @"sendtext",
        @"sendfull": @"sendtext",
        @"getbackuplist": @"backuplist",
    };
    if ([key isEqualToString:@"getapp"]) {
        return [payload.lowercaseString isEqualToString:@"front"] ? @"getapp-front" : @"Applist";
    }
    return mapping[key] ?: name;
}

- (NSString *)deviceInfoJSON {
    NSString *stableID = UIDevice.currentDevice.identifierForVendor.UUIDString ?: @"";
    NSDictionary *info = @{
        @"Serial": stableID,
        @"Version": UIDevice.currentDevice.systemVersion ?: @"",
        @"DaemonVersion": @"0.1.0-recovered",
        @"OpenUDID": stableID,
        @"Model": [self hardwareModel],
        @"Name": UIDevice.currentDevice.name ?: @"",
        @"DaemonMD5": @"",
        @"DeviceID": stableID,
    };
    NSData *json = [NSJSONSerialization dataWithJSONObject:info options:0 error:NULL];
    return [[NSString alloc] initWithData:json encoding:NSUTF8StringEncoding] ?: @"{}";
}

- (NSString *)hardwareModel {
    size_t size = 0;
    sysctlbyname("hw.machine", NULL, &size, NULL, 0);
    if (!size) return UIDevice.currentDevice.model ?: @"";
    char *value = calloc(size, 1);
    sysctlbyname("hw.machine", value, &size, NULL, 0);
    NSString *model = [NSString stringWithUTF8String:value] ?: @"";
    free(value);
    return model;
}

- (NSString *)clipboardText {
    __block NSString *text = @"";
    void (^readBlock)(void) = ^{ text = UIPasteboard.generalPasteboard.string ?: @""; };
    if (NSThread.isMainThread) readBlock(); else dispatch_sync(dispatch_get_main_queue(), readBlock);
    return text;
}

- (NSString *)localIPAddress {
    struct ifaddrs *interfaces = NULL;
    NSString *fallback = nil;
    if (getifaddrs(&interfaces) != 0) return nil;
    for (struct ifaddrs *item = interfaces; item; item = item->ifa_next) {
        if (!item->ifa_addr || item->ifa_addr->sa_family != AF_INET || (item->ifa_flags & IFF_LOOPBACK)) continue;
        char host[INET_ADDRSTRLEN] = {0};
        struct sockaddr_in *address = (struct sockaddr_in *)item->ifa_addr;
        inet_ntop(AF_INET, &address->sin_addr, host, sizeof(host));
        NSString *value = [NSString stringWithUTF8String:host];
        NSString *interfaceName = [NSString stringWithUTF8String:item->ifa_name] ?: @"";
        if ([interfaceName.lowercaseString isEqualToString:@"en0"]) { fallback = value; break; }
        if (!fallback.length) fallback = value;
    }
    freeifaddrs(interfaces);
    return fallback;
}

- (NSString *)proxyInfo {
    NSString *path = @"/private/var/mobile/Library/com.apple.mobiletmp/com.kidsautopro.proxyinfo.plist";
    NSDictionary *info = [NSDictionary dictionaryWithContentsOfFile:path];
    NSString *host = [info[@"ProxyHost"] description];
    NSString *port = [info[@"ProxyPort"] description];
    if (!host.length || !port.length) return @"notfound";
    BOOL enabled = [info[@"ProxyEnable"] boolValue];
    return [NSString stringWithFormat:@"%@:%@:%@", host, port, enabled ? @"enable" : @"disable"];
}

- (NSString *)subfoldersAtPath:(NSString *)path {
    if (!path.length) return @"";
    NSArray<NSString *> *items = [[NSFileManager defaultManager] contentsOfDirectoryAtPath:path error:NULL] ?: @[];
    NSMutableArray<NSString *> *folders = [NSMutableArray array];
    for (NSString *item in items) {
        BOOL directory = NO;
        [[NSFileManager defaultManager] fileExistsAtPath:[path stringByAppendingPathComponent:item] isDirectory:&directory];
        if (directory) [folders addObject:item];
    }
    return [folders componentsJoinedByString:@"|"];
}

- (NSString *)allProtectData {
    NSString *root = @"/private/var/mobile/Library/ProtectData";
    NSArray<NSString *> *groups = [[NSFileManager defaultManager] contentsOfDirectoryAtPath:root error:NULL] ?: @[];
    NSMutableArray<NSString *> *records = [NSMutableArray array];
    for (NSString *group in groups) {
        NSString *path = [root stringByAppendingPathComponent:group];
        NSArray<NSString *> *items = [[NSFileManager defaultManager] contentsOfDirectoryAtPath:path error:NULL] ?: @[];
        [records addObject:[NSString stringWithFormat:@"%@{=}%@|", group, [items componentsJoinedByString:@"|"]]];
    }
    return [records componentsJoinedByString:@"$$"];
}

- (NSString *)applicationQuery:(NSString *)payload {
    NSError *error = nil;
    NSDictionary *reply = [self.ipcBridge commandWithReply:@"getapp" userInfo:@{ @"payload": payload ?: @"" } error:&error];
    NSString *result = reply[@"result"];
    if (result) return result;
    if ([payload.lowercaseString isEqualToString:@"front"]) return @"notfound";
    return @"com.apple.AppStore|AppStore;com.apple.mobilesafari|Safari;com.apple.mobilemail|Mail";
}

- (BOOL)isInteractionCommand:(NSString *)key {
    static NSSet<NSString *> *commands;
    static dispatch_once_t onceToken;
    dispatch_once(&onceToken, ^{
        commands = [NSSet setWithArray:@[@"touch", @"longtouch", @"swipe", @"swipefast", @"randomtouch", @"send", @"sendfull", @"open", @"close", @"openurl", @"mousedown", @"mouseup", @"movemouse"]];
    });
    return [commands containsObject:key];
}

- (void)rfbServer:(KARFBServer *)server pointerMask:(uint8_t)mask x:(uint16_t)x y:(uint16_t)y {
    [self.ipcBridge commandWithNoReply:@"rfbPointer" userInfo:@{ @"mask": @(mask), @"x": @(x), @"y": @(y) } error:NULL];
}

- (void)rfbServer:(KARFBServer *)server keyDown:(BOOL)down key:(uint32_t)key {
    [self.ipcBridge commandWithNoReply:@"rfbKey" userInfo:@{ @"down": @(down), @"key": @(key) } error:NULL];
}

- (void)rfbServer:(KARFBServer *)server receivedText:(NSString *)text {
    [self.ipcBridge commandWithNoReply:@"rfbText" userInfo:@{ @"text": text ?: @"" } error:NULL];
}

- (void)returnResult_655aa067:(NSString *)name andResult_655aa067:(NSString *)result withOutStream_8b8f:(connection *)stream {
    [stream sendResponseName:name result:result];
}

@end
