//
//  OpoInstallUnity3DCallBack.h
//  Unity-iPhone
//

#import <Foundation/Foundation.h>
#import "OpoInstallSDK.h"

@interface OpoInstallUnity3DCallBack : NSObject<OpoInstallDelegate>

@property (nonatomic, copy) NSString *wakeUpJson;
@property (nonatomic, assign) BOOL isRegister;
@property (nonatomic, assign) BOOL isInit;
@property (nonatomic, strong) NSURL *url;
@property (nonatomic, strong) NSUserActivity *userActivity;

+ (OpoInstallUnity3DCallBack *)defaultManager;

- (void)handLinkURL:(NSURL *)url;
- (void)continueUserActivity:(NSUserActivity *)userActivity;

+ (NSString *)jsonStringWithObject:(id)jsonObject;
+ (id)jsonStringToObject:(NSString *)jsonString;

@end
