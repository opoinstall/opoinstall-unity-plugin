//
//  OpoInstallUnity3DBridge.m
//  Unity-iPhone
//

#import "OpoInstallUnity3DBridge.h"
#import "OpoInstallUnity3DCallBack.h"
#import "OpoInstallSDK.h"

#import <stdio.h>

#if __has_include("UnityInterface.h")
#import "UnityInterface.h"
#else
extern void UnitySendMessage(const char *, const char *, const char *);
#endif

static char OpoInstallOpidBuffer[512];

@implementation OpoInstallUnity3DBridge

#if defined (__cplusplus)
extern "C" {
#endif

    static void OpoInstallUnityInit(void)
    {
        OpoInstallUnity3DCallBack *callBack = [OpoInstallUnity3DCallBack defaultManager];
        if (!callBack.isInit) {
            callBack.isInit = YES;
            [OpoInstallSDK initWithDelegate:callBack];

            if (callBack.userActivity) {
                [OpoInstallSDK continueUserActivity:callBack.userActivity];
                callBack.userActivity = nil;
            }
            if (callBack.url) {
                [OpoInstallSDK handLinkURL:callBack.url];
                callBack.url = nil;
            }
        }
    }

    void _init(void)
    {
        OpoInstallUnityInit();
    }

    void _opoInstallGetInstall(int s)
    {
        OpoInstallUnityInit();
        NSTimeInterval time = s > 0 ? s : 15;

        [[OpoInstallSDK defaultManager] getInstallParmsWithTimeoutInterval:time completed:^(OpoInstallData * _Nullable appData) {
            NSString *channelCode = appData.channelCode ?: @"";
            NSString *bindData = @"";
            if (appData.data) {
                bindData = [OpoInstallUnity3DCallBack jsonStringWithObject:appData.data];
            }
            BOOL shouldRetry = (appData.opCode == OPOCode_timeout);
            NSDictionary *installDic = @{@"channelCode": channelCode,
                                         @"bindData": bindData,
                                         @"shouldRetry": @(shouldRetry)};
            NSString *installJson = [OpoInstallUnity3DCallBack jsonStringWithObject:installDic];
            UnitySendMessage([@"OpoInstall" UTF8String], "_installCallback", [installJson UTF8String]);
        }];
    }

    void _opoInstallRegisterWakeUpHandler(void)
    {
        OpoInstallUnityInit();
        OpoInstallUnity3DCallBack *callBack = [OpoInstallUnity3DCallBack defaultManager];
        callBack.isRegister = YES;
        if (callBack.wakeUpJson.length != 0) {
            UnitySendMessage([@"OpoInstall" UTF8String], "_wakeupCallback", [callBack.wakeUpJson UTF8String]);
            callBack.wakeUpJson = nil;
        }
    }

    void _opoInstallReportRegister(void)
    {
        OpoInstallUnityInit();
        [OpoInstallSDK reportRegister];
    }

    void _opoInstallReportEffectPoint(const char *pointId, long pointValue)
    {
        OpoInstallUnityInit();
        NSString *pointID = [NSString stringWithUTF8String:pointId];
        [[OpoInstallSDK defaultManager] reportEffectPoint:pointID effectValue:pointValue];
    }

    void _opoInstallReportEffectPointWithDictionary(const char *pointId, long pointValue, const char *json)
    {
        OpoInstallUnityInit();
        NSString *pointID = [NSString stringWithUTF8String:pointId];
        NSString *jsonStr = [NSString stringWithUTF8String:json];
        id result = [OpoInstallUnity3DCallBack jsonStringToObject:jsonStr];
        if (result && [result isKindOfClass:[NSDictionary class]]) {
            [[OpoInstallSDK defaultManager] reportEffectPoint:pointID
                                                  effectValue:pointValue
                                            effectDictionary:(NSDictionary *)result];
        } else {
            [[OpoInstallSDK defaultManager] reportEffectPoint:pointID effectValue:pointValue];
        }
    }

    void _opoInstallReportShare(const char *shareCode, const char *sharePlatform)
    {
        OpoInstallUnityInit();
        NSString *shareCodeStr = [NSString stringWithUTF8String:shareCode];
        NSString *platform = [NSString stringWithUTF8String:sharePlatform];

        [[OpoInstallSDK defaultManager] reportShareParametersWithShareCode:shareCodeStr
                                                             sharePlatform:platform
                                                                 completed:^(NSInteger code, NSString * _Nullable msg) {
            BOOL shouldRetry = (code == -1);
            NSDictionary *resultDic = @{@"shouldRetry": @(shouldRetry),
                                        @"message": msg ?: @""};
            NSString *shareJson = [OpoInstallUnity3DCallBack jsonStringWithObject:resultDic];
            UnitySendMessage([@"OpoInstall" UTF8String], "_reportCallback", [shareJson UTF8String]);
        }];
    }

    // 使用固定缓冲区，避免动态分配的内存被 Unity 字符串封送释放后再次 free
    const char * _opoInstallGetOpid(void)
    {
        OpoInstallUnityInit();
        OpoInstallOpidBuffer[0] = '\0';

        NSString *opid = [[OpoInstallSDK defaultManager] getOpId];
        if (opid.length > 0) {
            const char *utf8 = [opid UTF8String];
            if (utf8 != NULL) {
                snprintf(OpoInstallOpidBuffer, sizeof(OpoInstallOpidBuffer), "%s", utf8);
            }
        }
        return OpoInstallOpidBuffer;
    }

#if defined (__cplusplus)
}
#endif

@end
