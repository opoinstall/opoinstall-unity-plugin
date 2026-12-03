using System.Collections.Generic;
using System;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

namespace com.opoinstall.unity
{
#if UNITY_IPHONE
    public class IOSOpoInstallImpl : IOpoInstall
    {
        [DllImport("__Internal")]
        private static extern void _init();

        [DllImport("__Internal")]
        private static extern void _opoInstallGetInstall(int s);

        [DllImport("__Internal")]
        private static extern void _opoInstallRegisterWakeUpHandler();

        [DllImport("__Internal")]
        private static extern void _opoInstallReportRegister();

        [DllImport("__Internal")]
        private static extern void _opoInstallReportEffectPoint(string pointID, long pointValue);

        [DllImport("__Internal")]
        private static extern void _opoInstallReportEffectPointWithDictionary(string pointID, long pointValue, string jsonString);

        [DllImport("__Internal")]
        private static extern void _opoInstallReportShare(string shareCode, string sharePlatform);

        [DllImport("__Internal")]
        private static extern IntPtr _opoInstallGetOpid();

        public override void config(OpoInstallParam param)
        {
            // iOS 无需额外配置
        }

        public override void clipBoardEnabled(bool enabled)
        {
            // iOS 不支持
        }

        public override void init()
        {
            _init();
        }

        public override void getInstall(int s)
        {
            _opoInstallGetInstall(s);
        }

        public override void getInstallCanRetry(int s)
        {
            _opoInstallGetInstall(s);
        }

        public override void registerWakeupCallback()
        {
            _opoInstallRegisterWakeUpHandler();
        }

        public override void registerWakeupCallback(bool alwaysCallback)
        {
            // iOS 暂不支持 alwaysCallback，拉起成功时才会回调
            _opoInstallRegisterWakeUpHandler();
        }

        public override void reportRegister()
        {
            _opoInstallReportRegister();
        }

        public override void reportEffectPoint(string pointID, long pointValue)
        {
            _opoInstallReportEffectPoint(pointID, pointValue);
        }

        public override void reportEffectPoint(string pointID, long pointValue, Dictionary<string, string> extraMap)
        {
            if (extraMap == null || extraMap.Count == 0)
            {
                _opoInstallReportEffectPoint(pointID, pointValue);
                return;
            }
            _opoInstallReportEffectPointWithDictionary(pointID, pointValue, DictionaryToJson(extraMap));
        }

        public override void reportShare(string shareCode, string sharePlatform)
        {
            _opoInstallReportShare(shareCode, sharePlatform);
        }

        public override string getOpid()
        {
            // 使用 IntPtr 手动封送，避免 Unity 自动字符串封送释放本地缓冲区
            IntPtr pointer = _opoInstallGetOpid();
            if (pointer == IntPtr.Zero)
            {
                return "";
            }
            string opid = Marshal.PtrToStringAnsi(pointer);
            return opid ?? "";
        }

        private static string DictionaryToJson(Dictionary<string, string> map)
        {
            StringBuilder builder = new StringBuilder("{");
            bool first = true;
            foreach (KeyValuePair<string, string> kv in map)
            {
                if (!first)
                {
                    builder.Append(',');
                }
                first = false;
                builder.Append('"').Append(EscapeJson(kv.Key)).Append("\":\"")
                       .Append(EscapeJson(kv.Value)).Append('"');
            }
            builder.Append('}');
            return builder.ToString();
        }

        private static string EscapeJson(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return "";
            }
            StringBuilder builder = new StringBuilder(value.Length + 8);
            foreach (char c in value)
            {
                switch (c)
                {
                    case '"':
                        builder.Append("\\\"");
                        break;
                    case '\\':
                        builder.Append("\\\\");
                        break;
                    case '\b':
                        builder.Append("\\b");
                        break;
                    case '\f':
                        builder.Append("\\f");
                        break;
                    case '\n':
                        builder.Append("\\n");
                        break;
                    case '\r':
                        builder.Append("\\r");
                        break;
                    case '\t':
                        builder.Append("\\t");
                        break;
                    default:
                        if (c < 0x20)
                        {
                            builder.AppendFormat("\\u{0:x4}", (int)c);
                        }
                        else
                        {
                            builder.Append(c);
                        }
                        break;
                }
            }
            return builder.ToString();
        }
    }
#endif
}
