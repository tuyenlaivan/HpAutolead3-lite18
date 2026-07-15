#import "KADeviceHTTPServices.h"
#import "KAIPCBridge.h"

@interface KADeviceHTTPServices ()
@property(nonatomic, copy) NSArray<KAHTTPServer *> *servers;
@property(nonatomic, strong) NSMutableSet<NSString *> *runningScripts;
@property(nonatomic, copy) NSString *luaStatus;
@end

@implementation KADeviceHTTPServices

- (instancetype)initWithIPCBridge:(KAIPCBridge *)ipcBridge {
    self = [super init];
    if (self) {
        _ipcBridge = ipcBridge;
        _fileRoot = @"/var/mobile/Media";
        _runningScripts = [NSMutableSet set];
        _luaStatus = @"f00";
        _servers = @[
            [[KAHTTPServer alloc] initWithPort:60 delegate:self],
            [[KAHTTPServer alloc] initWithPort:8080 delegate:self],
            [[KAHTTPServer alloc] initWithPort:50005 delegate:self],
        ];
    }
    return self;
}

- (BOOL)start:(NSError **)error {
    for (KAHTTPServer *server in self.servers) {
        if (![server start:error]) { [self stop]; return NO; }
    }
    return YES;
}

- (void)stop { for (KAHTTPServer *server in self.servers) [server stop]; }

- (KAHTTPResponse *)httpServer:(KAHTTPServer *)server handleRequest:(KAHTTPRequest *)request {
    if (server.port == 60 && [request.method isEqualToString:@"POST"] && [request.path isEqualToString:@"/rdwifidrive/upload"]) {
        return [self handleUpload:request];
    }
    if (server.port == 8080) return [self handleScriptService:request];
    if (server.port == 50005) return [self handleLuaService:request];
    return nil;
}

- (KAHTTPResponse *)handleUpload:(KAHTTPRequest *)request {
    NSString *contentType = request.headers[@"content-type"] ?: @"";
    NSRange marker = [contentType rangeOfString:@"boundary="];
    if (marker.location == NSNotFound) return [KAHTTPResponse jsonObject:@{ @"success": @NO, @"error": @"missing-boundary" }];
    NSString *boundary = [contentType substringFromIndex:NSMaxRange(marker)];
    NSString *text = [[NSString alloc] initWithData:request.body encoding:NSISOLatin1StringEncoding] ?: @"";
    NSRegularExpression *filenameExpression = [NSRegularExpression regularExpressionWithPattern:@"name=\\\"files\\[\\]\\\"; filename=\\\"([^\\\"]+)\\\"" options:0 error:NULL];
    NSTextCheckingResult *match = [filenameExpression firstMatchInString:text options:0 range:NSMakeRange(0, text.length)];
    if (!match) return [KAHTTPResponse jsonObject:@{ @"success": @NO, @"error": @"missing-file" }];
    NSString *filename = [[text substringWithRange:[match rangeAtIndex:1]] lastPathComponent];
    NSString *partHeader = @"\r\n\r\n";
    NSRange headerEnd = [text rangeOfString:partHeader options:0 range:NSMakeRange(NSMaxRange(match.range), text.length - NSMaxRange(match.range))];
    NSString *endMarker = [NSString stringWithFormat:@"\r\n--%@", boundary];
    NSRange contentEnd = headerEnd.location == NSNotFound ? NSMakeRange(NSNotFound, 0) : [text rangeOfString:endMarker options:0 range:NSMakeRange(NSMaxRange(headerEnd), text.length - NSMaxRange(headerEnd))];
    if (headerEnd.location == NSNotFound || contentEnd.location == NSNotFound) return [KAHTTPResponse jsonObject:@{ @"success": @NO, @"error": @"invalid-multipart" }];
    NSRange byteRange = NSMakeRange(NSMaxRange(headerEnd), contentEnd.location - NSMaxRange(headerEnd));
    NSData *fileData = [text dataUsingEncoding:NSISOLatin1StringEncoding];
    fileData = [fileData subdataWithRange:byteRange];
    [[NSFileManager defaultManager] createDirectoryAtPath:self.fileRoot withIntermediateDirectories:YES attributes:nil error:NULL];
    BOOL written = [fileData writeToFile:[self.fileRoot stringByAppendingPathComponent:filename] atomically:YES];
    return [KAHTTPResponse jsonObject:@{ @"success": @(written), @"filename": filename }];
}

- (void)refreshScriptStatus {
    NSDictionary *reply = [self.ipcBridge commandWithReply:@"scriptStatus" userInfo:@{} error:NULL];
    NSArray *running = [reply[@"running"] isKindOfClass:NSArray.class] ? reply[@"running"] : nil;
    if (running) self.runningScripts = [NSMutableSet setWithArray:running];
    NSString *status = [reply[@"status"] isKindOfClass:NSString.class] ? reply[@"status"] : nil;
    if (status) self.luaStatus = status;
}

- (KAHTTPResponse *)handleScriptService:(KAHTTPRequest *)request {
    if ([request.path isEqualToString:@"/runningScripts"]) { [self refreshScriptStatus]; return [KAHTTPResponse jsonObject:self.runningScripts.allObjects]; }
    if ([request.path isEqualToString:@"/files"]) {
        NSArray *files = [[NSFileManager defaultManager] contentsOfDirectoryAtPath:self.fileRoot error:NULL] ?: @[];
        return [KAHTTPResponse jsonObject:files];
    }
    if ([request.path isEqualToString:@"/file/delete"]) {
        NSString *relative = [request.query[@"path"] lastPathComponent];
        BOOL removed = relative.length && [[NSFileManager defaultManager] removeItemAtPath:[self.fileRoot stringByAppendingPathComponent:relative] error:NULL];
        return [KAHTTPResponse text:removed ? @"success" : @"notfound"];
    }
    if ([request.path isEqualToString:@"/control/start_playing"]) {
        NSString *path = request.query[@"path"] ?: @"";
        NSError *error = nil;
        NSDictionary *reply = [self.ipcBridge commandWithReply:@"startScript" userInfo:@{ @"path": path } error:&error];
        NSString *result = reply[@"result"] ?: @"not_implemented";
        if ([result.lowercaseString containsString:@"success"]) [self.runningScripts addObject:path];
        return [KAHTTPResponse text:result];
    }
    return nil;
}

- (KAHTTPResponse *)handleLuaService:(KAHTTPRequest *)request {
    if ([request.path isEqualToString:@"/setLuaPath"] && [request.method isEqualToString:@"POST"]) {
        NSDictionary *json = [NSJSONSerialization JSONObjectWithData:request.body options:0 error:NULL];
        self.luaPath = [json[@"path"] isKindOfClass:NSString.class] ? json[@"path"] : nil;
        return [KAHTTPResponse text:self.luaPath.length ? @"ok" : @"invalid"];
    }
    if ([request.path isEqualToString:@"/runLua"]) {
        if (!self.luaPath.length) return [KAHTTPResponse text:@"invalid"];
        self.luaStatus = @"f01";
        NSError *error = nil;
        NSDictionary *reply = [self.ipcBridge commandWithReply:@"runLua" userInfo:@{ @"path": self.luaPath } error:&error];
        NSString *result = reply[@"result"] ?: @"not_implemented";
        if (error) self.luaStatus = @"f00";
        return [KAHTTPResponse text:result];
    }
    if ([request.path isEqualToString:@"/status"]) { [self refreshScriptStatus]; return [KAHTTPResponse text:self.luaStatus]; }
    return nil;
}

@end
