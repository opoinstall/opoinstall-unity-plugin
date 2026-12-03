using System.Collections.Generic;

namespace com.opoinstall.unity
{
    public abstract class IOpoInstall
    {
        // Unity 场景中挂载 OpoInstall 组件的 GameObject 名称
        public const string OPOINSTALL_OBJECT = "OpoInstall";
        public const string OPOINSTALL_WAKEUP_CALLBACK = "_wakeupCallback";
        public const string OPOINSTALL_INSTALL_CALLBACK = "_installCallback";
        public const string OPOINSTALL_REPORT_CALLBACK = "_reportCallback";

        // Android 配置：androidId、simulatorDisabled
        public virtual void config(OpoInstallParam param)
        {
        }

        // Android：关闭剪切板读取
        public virtual void clipBoardEnabled(bool enabled)
        {
        }

        // 初始化
        public virtual void init()
        {
        }

        // 获取安装参数
        public virtual void getInstall(int s)
        {
        }

        // 获取安装参数（保留接口，新 SDK 已不再区分）
        public virtual void getInstallCanRetry(int s)
        {
        }

        // 注册拉起回调
        public virtual void registerWakeupCallback()
        {
        }

        // 注册拉起回调
        public virtual void registerWakeupCallback(bool alwaysCallback)
        {
        }

        // 注册量上报
        public virtual void reportRegister()
        {
        }

        // 效果点上报
        public virtual void reportEffectPoint(string pointID, long pointValue)
        {
        }

        // 效果点明细上报
        public virtual void reportEffectPoint(string pointID, long pointValue, Dictionary<string, string> extraMap)
        {
        }

        // 分享统计
        public virtual void reportShare(string shareCode, string sharePlatform)
        {
        }

        // 获取 opid
        public virtual string getOpid()
        {
            return "";
        }
    }
}
