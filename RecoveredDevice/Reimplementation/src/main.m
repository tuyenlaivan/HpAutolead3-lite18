#import <Foundation/Foundation.h>
#import "kidsauto_MainController.h"

int main(int argc, char *argv[]) {
    @autoreleasepool {
        kidsauto_MainController *controller = [kidsauto_MainController new];
        NSError *error = nil;
        if (![controller kids_CHM5rEkAwTcpNfXu_1624538965_270292:&error]) {
            NSLog(@"Unable to start protocol service: %@", error);
            return 1;
        }
        NSLog(@"Recovered protocol service listening on port 2702");
        [[NSRunLoop currentRunLoop] run];
    }
    return 0;
}
