using System.Collections.Generic;
using UnityEngine;

namespace com.opoinstall.unity
{
    /// <summary>
    /// OpoInstall Unity 插件入口。
    /// 请将 OpoInstall.prefab 拖入场景，并在用户同意隐私政策后调用 Init()。
    /// </summary>
    public class OpoInstall : MonoBehaviour
    {
        public const string VERSION = "1.0.0";

        private static bool isInit;
        private static OpoInstall instance;
        private static IOpoInstall opoInstall;

        private static event OpoInstallDelegate installDelegate;
        private static event OpoInstallDelegate wakeupDelegate;
        private static event OpoInstallDelegate reportDelegate;

        private void Awake()
        {
            if (!isInit)
            {
#if UNITY_ANDROID
                opoInstall = new AndroidOpoInstall();
#elif UNITY_IPHONE
                opoInstall = new IOSOpoInstallImpl();
#else
                opoInstall = new DefaultOpoInstall();
#endif
                isInit = true;
            }

            if (instance != null)
            {
                Destroy(instance);
            }
            instance = this;
            DontDestroyOnLoad(instance);
        }

        // Android 初始化前配置
        public void Config(OpoInstallParam param)
        {
            opoInstall.config(param);
        }

        // Android：关闭剪切板读取
        public void ClipBoardEnabled(bool enabled)
        {
            opoInstall.clipBoardEnabled(enabled);
        }

        // 初始化（请确保用户已同意隐私政策）
        public void Init()
        {
            opoInstall.init();
        }

        // 获取安装参数
        public void GetInstall(int s, OpoInstallDelegate opoInstallDelegate)
        {
            installDelegate = opoInstallDelegate;
            opoInstall.getInstall(s);
        }

        // 获取安装参数，Android 旧版本接口，保留兼容
        public void GetInstallCanRetry(int s, OpoInstallDelegate opoInstallDelegate)
        {
            installDelegate = opoInstallDelegate;
            opoInstall.getInstallCanRetry(s);
        }

        // 安装参数回调方法
        public void _installCallback(string result)
        {
            if (string.IsNullOrEmpty(result))
            {
                return;
            }
            if (installDelegate == null)
            {
                Debug.Log("OpoInstallUnity _installCallback : installDelegate is null !");
                return;
            }
            OpoInstallData data = JsonUtility.FromJson<OpoInstallData>(result);
            installDelegate(data);
        }

        // 注册拉起回调
        public void RegisterWakeupHandler(OpoInstallDelegate opoInstallDelegate)
        {
            wakeupDelegate = opoInstallDelegate;
            opoInstall.registerWakeupCallback();
        }

        // 注册拉起回调，alwaysCallback 为 true 时无拉起参数也会回调（仅 Android 生效）
        public void RegisterWakeupHandler(OpoInstallDelegate opoInstallDelegate, bool alwaysCallback)
        {
            wakeupDelegate = opoInstallDelegate;
            opoInstall.registerWakeupCallback(alwaysCallback);
        }

        // 拉起参数回调方法
        public void _wakeupCallback(string result)
        {
            if (string.IsNullOrEmpty(result))
            {
                return;
            }
            if (wakeupDelegate == null)
            {
                Debug.Log("OpoInstallUnity _wakeupCallback : wakeupDelegate is null !");
                return;
            }
            OpoInstallData data = JsonUtility.FromJson<OpoInstallData>(result);
            wakeupDelegate(data);
        }

        // 注册量上报
        public void ReportRegister()
        {
            opoInstall.reportRegister();
        }

        // 效果点上报
        public void ReportEffectPoint(string pointID, long pointValue)
        {
            opoInstall.reportEffectPoint(pointID, pointValue);
        }

        // 效果点明细上报
        public void ReportEffectPoint(string pointID, long pointValue, Dictionary<string, string> extraMap)
        {
            opoInstall.reportEffectPoint(pointID, pointValue, extraMap);
        }

        // 分享统计
        public void ReportShare(string shareCode, string sharePlatform, OpoInstallDelegate opoInstallDelegate)
        {
            reportDelegate = opoInstallDelegate;
            opoInstall.reportShare(shareCode, sharePlatform);
        }

        // 分享统计回调方法
        public void _reportCallback(string result)
        {
            if (string.IsNullOrEmpty(result))
            {
                return;
            }
            if (reportDelegate == null)
            {
                Debug.Log("OpoInstallUnity _reportCallback : reportDelegate is null !");
                return;
            }
            OpoInstallData data = JsonUtility.FromJson<OpoInstallData>(result);
            reportDelegate(data);
        }

        // 获取 opid（请初始化后调用）
        public string GetOpid()
        {
            return opoInstall.getOpid();
        }

        public delegate void OpoInstallDelegate(OpoInstallData opoInstallData);
    }
}
