//
//  CustomAppController.mm
//  Unity-iPhone
//

#import "UnityAppController.h"
#import "OpoInstallUnity3DCallBack.h"
#include "PluginBase/AppDelegateListener.h"

@interface CustomAppController : UnityAppController<AppDelegateListener>

@end

// 如果项目中已经使用了 IMPL_APP_CONTROLLER_SUBCLASS 自定义 AppController，
// 请删除本文件，并在自己的 AppController 中参考下面的实现添加 scheme 与 Universal Link 回调。
IMPL_APP_CONTROLLER_SUBCLASS(CustomAppController)

@implementation CustomAppController

- (BOOL)application:(UIApplication *)application didFinishLaunchingWithOptions:(NSDictionary *)launchOptions
{
    UnityRegisterAppDelegateListener(self);
    [super application:application didFinishLaunchingWithOptions:launchOptions];

    return YES;
}

- (void)onOpenURL:(NSNotification *)notification
{
    if (notification.userInfo && [notification.userInfo objectForKey:@"url"]) {
        NSURL *url = [notification.userInfo objectForKey:@"url"];
        [[OpoInstallUnity3DCallBack defaultManager] handLinkURL:url];
    }
}

- (BOOL)application:(UIApplication *)application continueUserActivity:(NSUserActivity *)userActivity restorationHandler:(void (^)(NSArray<id<UIUserActivityRestoring>> * _Nullable))restorationHandler
{
    [[OpoInstallUnity3DCallBack defaultManager] continueUserActivity:userActivity];
    Class unity = NSClassFromString(@"UnityAppController");
    if ([unity instancesRespondToSelector:@selector(application:continueUserActivity:restorationHandler:)]) {
        [super application:application continueUserActivity:userActivity restorationHandler:restorationHandler];
    }
    return YES;
}

@end
