using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace com.opoinstall.unity
{
#if UNITY_ANDROID
    public class AndroidOpoInstall : IOpoInstall
    {
        private AndroidJavaObject currentActivity;
        private AndroidJavaClass opoInstallHelperClass;

        public AndroidOpoInstall()
        {
            AndroidJavaClass jclass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            currentActivity = jclass.GetStatic<AndroidJavaObject>("currentActivity");

            opoInstallHelperClass = new AndroidJavaClass("com.opoinstall.unity.OpoInstallHelper");
        }

        // 配置
        public override void config(OpoInstallParam param)
        {
            if (param == null)
            {
                param = new OpoInstallParam();
            }
            AndroidJavaObject javaMap = null;
            FieldInfo[] paramFields = param.GetType().GetFields();
            for (int i = 0; i < paramFields.Length; i++)
            {
                object value = paramFields[i].GetValue(param);
                if (value != null)
                {
                    javaMap = opoInstallHelperClass.CallStatic<AndroidJavaObject>(
                        "put", javaMap, paramFields[i].Name, value.ToString());
                }
            }
            opoInstallHelperClass.CallStatic("config", javaMap);
        }

        // 关闭剪切板读取
        public override void clipBoardEnabled(bool enabled)
        {
            opoInstallHelperClass.CallStatic("clipBoardEnabled", enabled);
        }

        // 初始化
        public override void init()
        {
            opoInstallHelperClass.CallStatic("init", currentActivity);
        }

        // 获取安装数据
        public override void getInstall(int s)
        {
            opoInstallHelperClass.CallStatic("getInstall", s);
        }

        // 获取安装数据（兼容旧接口）
        public override void getInstallCanRetry(int s)
        {
            opoInstallHelperClass.CallStatic("getInstallCanRetry", s);
        }

        // 拉起回调
        public override void registerWakeupCallback()
        {
            opoInstallHelperClass.CallStatic("registerWakeup");
        }

        // 拉起回调
        public override void registerWakeupCallback(bool alwaysCallback)
        {
            if (alwaysCallback)
            {
                opoInstallHelperClass.CallStatic("registerWakeupAlwaysCallback");
            }
            else
            {
                opoInstallHelperClass.CallStatic("registerWakeup");
            }
        }

        // 注册上报
        public override void reportRegister()
        {
            opoInstallHelperClass.CallStatic("reportRegister");
        }

        // 效果点上报
        public override void reportEffectPoint(string pointID, long pointValue)
        {
            opoInstallHelperClass.CallStatic("reportEffectPoint", pointID, pointValue);
        }

        // 效果点明细
        public override void reportEffectPoint(string pointID, long pointValue, Dictionary<string, string> extraMap)
        {
            AndroidJavaObject javaMap = null;
            if (extraMap != null)
            {
                foreach (KeyValuePair<string, string> kv in extraMap)
                {
                    javaMap = opoInstallHelperClass.CallStatic<AndroidJavaObject>("put", javaMap, kv.Key, kv.Value);
                }
            }
            opoInstallHelperClass.CallStatic("reportEffectPoint", pointID, pointValue, javaMap);
        }

        // 分享统计
        public override void reportShare(string shareCode, string sharePlatform)
        {
            opoInstallHelperClass.CallStatic("reportShare", shareCode, sharePlatform, OPOINSTALL_REPORT_CALLBACK);
        }

        // 获取 opid
        public override string getOpid()
        {
            string opid = opoInstallHelperClass.CallStatic<string>("getOpid");
            return opid == null ? "" : opid;
        }
    }
#endif
}
