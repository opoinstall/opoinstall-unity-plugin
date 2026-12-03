using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using com.opoinstall.unity;

public class OpoInstallSample : MonoBehaviour
{
    private OpoInstall opoinstall;

    public Text installResult;
    public Text wakeupResult;

    void Start()
    {
        Debug.Log("OpoInstall Sample Start");
        opoinstall = GameObject.Find("OpoInstall").GetComponent<OpoInstall>();

        // 请确保用户已阅读并同意《隐私政策》后再初始化
        opoinstall.Init();

        // 注册拉起监听
        opoinstall.RegisterWakeupHandler(getWakeupFinish);

        // 获取安装参数
        opoinstall.GetInstall(8, getInstallFinish);
    }

    public void getInstallButtonClick()
    {
        opoinstall.GetInstall(8, getInstallFinish);
    }

    public void reportRegisterButtonClick()
    {
        opoinstall.ReportRegister();
    }

    public void reportEffectPointButtonClick()
    {
        opoinstall.ReportEffectPoint("effect_test", 1);
    }

    public void reportEffectPointDetailButtonClick()
    {
        Dictionary<string, string> extraDict = new Dictionary<string, string>();
        extraDict.Add("k1", "v1");
        extraDict.Add("k2", "v2");
        opoinstall.ReportEffectPoint("effect_detail", 1, extraDict);
    }

    public void reportShareButtonClick()
    {
        opoinstall.ReportShare("123456", "QQ", reportFinish);
    }

    public void configButtonClick()
    {
        OpoInstallParam param = new OpoInstallParam();
        param.androidId = "传入设备的 android_id";
        param.simulatorDisabled = true;
        opoinstall.Config(param);
    }

    public void clipBoardButtonClick()
    {
        // 传入 false 表示关闭剪切板读取（仅 Android）
        opoinstall.ClipBoardEnabled(false);
    }

    // callback
    public void getInstallFinish(OpoInstallData installData)
    {
        Debug.Log("OpoInstallSample getInstallFinish : 渠道编号=" + installData.channelCode
                  + "，自定义数据=" + installData.bindData
                  + "，是否需要重试=" + installData.shouldRetry);
        if (installResult != null)
        {
            installResult.text = "安装参数：" + JsonUtility.ToJson(installData);
        }
    }

    public void getWakeupFinish(OpoInstallData wakeupData)
    {
        Debug.Log("OpoInstallSample getWakeupFinish : 渠道编号=" + wakeupData.channelCode
                  + "，自定义数据=" + wakeupData.bindData);
        if (wakeupResult != null)
        {
            wakeupResult.text = "拉起参数：" + JsonUtility.ToJson(wakeupData);
        }
    }

    public void reportFinish(OpoInstallData reportData)
    {
        Debug.Log("OpoInstallSample reportFinish : shouldRetry=" + reportData.shouldRetry
                  + "，message=" + reportData.message);
    }
}
