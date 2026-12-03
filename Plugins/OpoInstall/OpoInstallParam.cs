namespace com.opoinstall.unity
{
    [System.Serializable]
    public class OpoInstallParam
    {
        // for android
        // 传入设备的 android_id，SDK 将不再自行获取；传入空字符串表示不再获取
        public string androidId;
        // 是否禁止 SDK 检测模拟器
        public bool simulatorDisabled;
    }
}
