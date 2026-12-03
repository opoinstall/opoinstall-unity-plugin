# OpoInstall Unity 插件

版本：**v1.0.0**

方便 Unity 项目集成 OpoInstall，实现携带参数安装、一键拉起、渠道统计、效果点上报等功能。

- Android 原生 SDK：`OpoInstall_v2.1.0.jar`
- iOS 原生 SDK：`libOpoInstallSDK.a`
- 插件不包含 IDFA、ATT 等广告归因能力，正常初始化即可
- 新版本原生 SDK 不再读取 imei、mac 地址、oaid、gaid、serialNumber 等设备信息

## 目录结构

```
opoinstall-untiy-plugin/
├── opoinstall.unitypackage         # Unity 导入包（推荐）
├── Plugins/
│   ├── OpoInstall/                 # C# API 与 OpoInstall.prefab
│   ├── Android/
│   │   ├── libs/
│   │   │   ├── OpoInstall_v2.1.0.jar    # OpoInstall 原生 SDK
│   │   │   └── opoinstall-unity.jar     # Unity 桥接，由 openinstall-unity-library 构建
│   │   └── proguard-user.txt       # Release 构建保留规则
│   └── iOS/
│       ├── OpoInstallSDK/          # libOpoInstallSDK.a 与头文件
│       └── libs/                   # Unity 桥接代码
├── sample/
│   ├── Android/AndroidManifest.xml # Android 配置示例
│   └── OpoInstallSample.cs         # 使用示例
└── README.md
```

## 导入插件

### 方式一：导入 unitypackage（推荐）

1. 打开 Unity 项目，菜单选择 `Assets` → `Import Package` → `Custom Package...`
2. 选择 `opoinstall.unitypackage`，点击 `Import`
3. 将 `Assets/Plugins/OpoInstall/OpoInstall.prefab` 拖入启动场景
4. 通过 `GameObject.Find("OpoInstall").GetComponent<OpoInstall>()` 获取实例

> 升级插件前，请先删除项目中已有的 `Assets/Plugins/Android`、`Assets/Plugins/iOS`、`Assets/Plugins/OpoInstall`，再导入新的 unitypackage，避免旧资源和新包 GUID 不一致产生重复文件。

### 方式二：拷贝 Plugins 目录（源码/手动集成）

1. 将 `Plugins` 目录拷贝到 Unity 项目的 `Assets` 目录下。
2. 将 `Assets/Plugins/OpoInstall/OpoInstall.prefab` 拖入启动场景。
3. 通过 `GameObject.Find("OpoInstall").GetComponent<OpoInstall>()` 获取实例。

> 两种方式选择一种即可，不要同时导入 unitypackage 和拷贝 `Plugins` 目录，否则可能出现重复资源。

> 请勿修改 `OpoInstall.prefab` 的 GameObject 名称，iOS/Android 原生回调依赖该名称。

## 平台配置

前往 [OpoInstall 官网](https://www.opoinstall.com/) 注册并创建应用，在控制台的“应用配置”中获取 `appkey`、`scheme` 以及 iOS 的关联域名。

### iOS 平台

在 `Info.plist` 中配置 appkey：

```xml
<key>com.opoinstall.APP_KEY</key>
<string>OpoInstall 为应用分配的 appkey</string>
```

在 `Info.plist` 的 `CFBundleURLTypes` 中添加 scheme：

```xml
<key>CFBundleURLTypes</key>
<array>
    <dict>
        <key>CFBundleTypeRole</key>
        <string>Editor</string>
        <key>CFBundleURLName</key>
        <string>opoinstall</string>
        <key>CFBundleURLSchemes</key>
        <array>
            <string>OpoInstall 为应用分配的 scheme</string>
        </array>
    </dict>
</array>
```

在 Apple 开发者后台为 AppID 开启 `Associated Domains`，并在 Xcode 工程的 `Capabilities` 中添加 OpoInstall 控制台给出的关联域名：

```
applinks:xxxx.opowakeup.com
```

> 当 AppID 重新编辑后，需要重新生成并更新 mobileprovision 证书。

插件默认通过 `Plugins/iOS/libs/CustomAppController.mm` 处理 scheme 与 Universal Link 回调。如果项目已经使用 `IMPL_APP_CONTROLLER_SUBCLASS` 自定义了 AppController，请删除 `CustomAppController.mm`，并在自己的 AppController 中参考该文件添加 `onOpenURL` 与 `continueUserActivity` 回调。

### Android 平台

将 `sample/Android/AndroidManifest.xml` 拷贝到项目的 `Assets/Plugins/Android/` 目录，并修改以下内容：

- `com.opoinstall.APP_KEY` 的 value 改为 OpoInstall 分配的 appkey
- `data android:scheme` 改为 OpoInstall 分配的 scheme
- 启动 Activity 使用 `com.opoinstall.unity.OpoInstallUnityActivity`
- Application 使用 `com.opoinstall.unity.OpoInstallUnityApplication`

```xml
<uses-permission android:name="android.permission.INTERNET" />
<uses-permission android:name="android.permission.ACCESS_NETWORK_STATE" />
<uses-permission android:name="android.permission.ACCESS_WIFI_STATE" />

<application android:name="com.opoinstall.unity.OpoInstallUnityApplication">
    <activity
        android:name="com.opoinstall.unity.OpoInstallUnityActivity"
        android:exported="true"
        android:launchMode="singleTask">
        <intent-filter>
            <action android:name="android.intent.action.MAIN" />
            <category android:name="android.intent.category.LAUNCHER" />
        </intent-filter>
        <intent-filter>
            <action android:name="android.intent.action.VIEW" />
            <category android:name="android.intent.category.DEFAULT" />
            <category android:name="android.intent.category.BROWSABLE" />
            <data android:scheme="yourscheme" />
        </intent-filter>
    </activity>

    <meta-data
        android:name="com.opoinstall.APP_KEY"
        android:value="yourappkey" />
</application>
```

> `ACCESS_WIFI_STATE` 必须配置，否则 SDK 初始化可能无法完成，`GetInstall` 会一直返回超时。

如果项目使用自己的启动 Activity，请参考 `OpoInstallUnityActivity`，在 `onCreate` 和 `onNewIntent` 中调用：

```java
OpoInstallHelper.getWakeUp(getIntent());
```

如果项目已有自定义 Application，请删除 `android:name`，或在自定义 Application 的 `onCreate()` 中调用 `OpoInstall.initialize(this)`。

`Plugins/Android/proguard-user.txt` 已包含 SDK 与桥接类的 keep 规则，Release 构建勾选 Minify 时会自动生效。

## 使用指南

导入命名空间：

```csharp
using com.opoinstall.unity;
```

获取实例：

```csharp
private OpoInstall opoinstall;

void Start() {
    opoinstall = GameObject.Find("OpoInstall").GetComponent<OpoInstall>();
}
```

### 1. 初始化

请确保用户已阅读并同意《隐私政策》后再初始化：

```csharp
opoinstall.Init();
```

### 2. 快速安装和一键拉起

```csharp
void Start() {
    opoinstall.RegisterWakeupHandler(getWakeupFinish);
}

public void getWakeupFinish(OpoInstallData wakeupData) {
    Debug.Log("渠道编号=" + wakeupData.channelCode + "，自定义数据=" + wakeupData.bindData);
}
```

如需无拉起参数时也回调（仅 Android）：

```csharp
opoinstall.RegisterWakeupHandler(getWakeupFinish, true);
```

### 3. 携带参数安装

```csharp
opoinstall.GetInstall(10, getInstallFinish);

public void getInstallFinish(OpoInstallData installData) {
    Debug.Log("渠道编号=" + installData.channelCode
            + "，自定义数据=" + installData.bindData
            + "，是否需要重试=" + installData.shouldRetry);
}
```

> 建议在业务需要参数时调用 `GetInstall`。iOS 首次启动时若本地网络或隐私授权尚未完成，可能拿不到参数，可稍后重试。

### 4. 渠道统计

#### 4.1 注册上报

```csharp
opoinstall.ReportRegister();
```

#### 4.2 效果点上报

```csharp
opoinstall.ReportEffectPoint("effect_test", 1);
```

#### 4.3 效果点明细上报

```csharp
Dictionary<string, string> extraDict = new Dictionary<string, string>();
extraDict.Add("k1", "v1");
extraDict.Add("k2", "v2");
opoinstall.ReportEffectPoint("effect_detail", 1, extraDict);
```

### 5. 裂变分享

```csharp
opoinstall.ReportShare("123456", "QQ", reportFinish);

public void reportFinish(OpoInstallData shareData) {
    Debug.Log("shouldRetry=" + shareData.shouldRetry + "，message=" + shareData.message);
}
```

### 6. 获取 opid

```csharp
string opid = opoinstall.GetOpid();
```

> 请在初始化完成后调用。

### 7. Android 初始化前配置（可选）

```csharp
OpoInstallParam param = new OpoInstallParam();
param.androidId = "传入设备的 android_id";  // 传空字符串表示不再获取
param.simulatorDisabled = true;             // 禁止 SDK 检测模拟器
opoinstall.Config(param);

// 关闭剪切板读取（仅 Android）
opoinstall.ClipBoardEnabled(false);

opoinstall.Init();
```

> 新版本 SDK 仅支持 `androidId` 与 `simulatorDisabled` 配置，`adEnabled/oaid/gaid/imei/macAddress/serialNumber` 等旧配置已移除。

## 导出安装包并上传

代码集成完毕后，导出 apk/ipa 并上传到 OpoInstall 控制台，OpoInstall 会自动完成应用配置。上传完成后即可在线模拟测试完整的安装/拉起流程。
