using System.Collections.Generic;
using UnityEngine;

namespace com.opoinstall.unity
{
    public class DefaultOpoInstall : IOpoInstall
    {
        public override void config(OpoInstallParam param)
        {
            Debug.Log("OpoInstallUnity Unsupported Platform");
        }

        public override void clipBoardEnabled(bool enabled)
        {
            Debug.Log("OpoInstallUnity Unsupported Platform");
        }

        public override void init()
        {
            Debug.Log("OpoInstallUnity Unsupported Platform");
        }

        public override void getInstall(int s)
        {
            Debug.Log("OpoInstallUnity Unsupported Platform");
        }

        public override void getInstallCanRetry(int s)
        {
            Debug.Log("OpoInstallUnity Unsupported Platform");
        }

        public override void registerWakeupCallback()
        {
            Debug.Log("OpoInstallUnity Unsupported Platform");
        }

        public override void registerWakeupCallback(bool alwaysCallback)
        {
            Debug.Log("OpoInstallUnity Unsupported Platform");
        }

        public override void reportRegister()
        {
            Debug.Log("OpoInstallUnity Unsupported Platform");
        }

        public override void reportEffectPoint(string pointID, long pointValue)
        {
            Debug.Log("OpoInstallUnity Unsupported Platform");
        }

        public override void reportEffectPoint(string pointID, long pointValue, Dictionary<string, string> extraMap)
        {
            Debug.Log("OpoInstallUnity Unsupported Platform");
        }

        public override void reportShare(string shareCode, string sharePlatform)
        {
            Debug.Log("OpoInstallUnity Unsupported Platform");
        }

        public override string getOpid()
        {
            Debug.Log("OpoInstallUnity Unsupported Platform");
            return "";
        }
    }
}
