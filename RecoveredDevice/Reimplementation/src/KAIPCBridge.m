#import "KAIPCBridge.h"
#import <CoreFoundation/CoreFoundation.h>

@implementation KAIPCBridge

- (instancetype)initWithMessagePortName:(NSString *)messagePortName {
    self = [super init];
    if (self) _messagePortName = [messagePortName copy];
    return self;
}

- (NSDictionary *)commandWithReply:(NSString *)command userInfo:(NSDictionary *)userInfo error:(NSError **)error {
    CFMessagePortRef port = CFMessagePortCreateRemote(kCFAllocatorDefault, (__bridge CFStringRef)self.messagePortName);
    if (!port) {
        if (error) *error = [NSError errorWithDomain:@"RecoveredIPC" code:1 userInfo:@{NSLocalizedDescriptionKey: @"IPC endpoint unavailable"}];
        return nil;
    }
    NSDictionary *request = @{ @"command": command ?: @"", @"userInfo": userInfo ?: @{} };
    NSData *payload = [NSPropertyListSerialization dataWithPropertyList:request format:NSPropertyListBinaryFormat_v1_0 options:0 error:error];
    if (!payload) { CFRelease(port); return nil; }

    CFDataRef responseData = NULL;
    SInt32 status = CFMessagePortSendRequest(port, 1, (__bridge CFDataRef)payload, 3.0, 3.0, kCFRunLoopDefaultMode, &responseData);
    CFRelease(port);
    if (status != kCFMessagePortSuccess || !responseData) {
        if (error) *error = [NSError errorWithDomain:@"RecoveredIPC" code:status userInfo:@{NSLocalizedDescriptionKey: @"IPC request failed"}];
        return nil;
    }
    NSDictionary *response = [NSPropertyListSerialization propertyListWithData:(__bridge_transfer NSData *)responseData options:0 format:NULL error:error];
    return [response isKindOfClass:NSDictionary.class] ? response : nil;
}

- (BOOL)commandWithNoReply:(NSString *)command userInfo:(NSDictionary *)userInfo error:(NSError **)error {
    return [self commandWithReply:command userInfo:userInfo error:error] != nil;
}

@end

