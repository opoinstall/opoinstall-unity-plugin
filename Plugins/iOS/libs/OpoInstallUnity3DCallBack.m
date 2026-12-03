//
//  OpoInstallUnity3DCallBack.m
//  Unity-iPhone
//

#import "OpoInstallUnity3DCallBack.h"
#import "OpoInstallSDK.h"

#if __has_include("UnityInterface.h")
#import "UnityInterface.h"
#else
extern void UnitySendMessage(const char *, const char *, const char *);
#endif

@implementation OpoInstallUnity3DCallBack

static OpoInstallUnity3DCallBack * _instance = nil;

+ (OpoInstallUnity3DCallBack *)defaultManager
{
    static dispatch_once_t onceToken;
    dispatch_once(&onceToken, ^{
        _instance = [[OpoInstallUnity3DCallBack alloc] init];
    });
    return _instance;
}

- (void)handLinkURL:(NSURL *)url
{
    if (self.isInit) {
        [OpoInstallSDK handLinkURL:url];
        self.url = nil;
    } else {
        self.url = url;
    }
}

- (void)continueUserActivity:(NSUserActivity *)userActivity
{
    if (self.isInit) {
        [OpoInstallSDK continueUserActivity:userActivity];
        self.userActivity = nil;
    } else {
        self.userActivity = userActivity;
    }
}

- (void)getWakeUpParams:(OpoInstallData *)appData
{
    NSString *channelCode = appData.channelCode ?: @"";
    NSString *bindData = @"";
    if (appData.data) {
        bindData = [OpoInstallUnity3DCallBack jsonStringWithObject:appData.data];
    }
    NSDictionary *wakeUpDic = @{@"channelCode": channelCode, @"bindData": bindData};
    NSString *wakeUpJson = [OpoInstallUnity3DCallBack jsonStringWithObject:wakeUpDic];

    if (self.isRegister) {
        UnitySendMessage([@"OpoInstall" UTF8String], "_wakeupCallback", [wakeUpJson UTF8String]);
        self.wakeUpJson = nil;
    } else {
        self.wakeUpJson = wakeUpJson;
    }
}

+ (NSString *)jsonStringWithObject:(id)jsonObject
{
    id arguments = (jsonObject == nil ? [NSNull null] : jsonObject);

    NSArray *argumentsWrappedInArr = [NSArray arrayWithObject:arguments];

    NSString *argumentsJSON = [self cp_JSONString:argumentsWrappedInArr];

    if (argumentsJSON.length > 2) {
        argumentsJSON = [argumentsJSON substringWithRange:NSMakeRange(1, [argumentsJSON length] - 2)];
    }

    return argumentsJSON;
}

+ (NSString *)cp_JSONString:(NSArray *)array
{
    NSError *error = nil;
    NSData *jsonData = [NSJSONSerialization dataWithJSONObject:array
                                                       options:0
                                                         error:&error];

    NSString *jsonString = [[NSString alloc] initWithData:jsonData
                                                 encoding:NSUTF8StringEncoding];

    if ([jsonString length] > 0 && error == nil) {
        return jsonString;
    } else {
        return @"";
    }
}

+ (id)jsonStringToObject:(NSString *)jsonString
{
    if (jsonString == nil || jsonString.length == 0) {
        return nil;
    }

    NSData *jsonData = [jsonString dataUsingEncoding:NSUTF8StringEncoding];
    NSError *error = nil;
    id result = [NSJSONSerialization JSONObjectWithData:jsonData
                                                options:NSJSONReadingMutableContainers
                                                  error:&error];
    if (error) {
        NSLog(@"OpoInstall: jsonStringToObject error: %@", error);
        return nil;
    }
    return result;
}

@end
