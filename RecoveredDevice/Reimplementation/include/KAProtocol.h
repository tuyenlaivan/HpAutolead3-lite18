#import <Foundation/Foundation.h>

NS_ASSUME_NONNULL_BEGIN

static NSString *const KARequestTerminator = @"{|}";
static NSString *const KAResponseTerminator = @"{[|]}";
static const uint16_t KADefaultTCPPort = 2702;

static inline NSData *KAUTF16LEData(NSString *text) {
    return [text dataUsingEncoding:NSUTF16LittleEndianStringEncoding];
}

static inline NSString *KAResponseFrame(NSString *name, NSString *result) {
    return [NSString stringWithFormat:@"%@=%@%@", name, result ?: @"", KAResponseTerminator];
}

NS_ASSUME_NONNULL_END

