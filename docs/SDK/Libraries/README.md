# Libraries — 发布产物

SDK 发布目录按 win-x64 组织，对标原厂 `Libraries/win64`。

```
Libraries/win-x64/
  SunEyeVision.Contracts.dll
  SunEyeVision.PlatformSDKCS.dll
  SunEyeVision.Controls.BaseInterface.dll   ← ISevException 兼容面，SDK 消费者必需
  SunEyeVision.ErrorCode.dll
  SunEyeVision.ExternalCall.dll
  SunEyeVision.Localization.dll
  SunEyeVision.Log.dll
  SunEyeVision.Utility.dll
  SunEyeVision.Util.dll
```

拷贝命令（在仓库根目录执行）：

```bash
mkdir -p docs/SDK/Libraries/win-x64
cp framework/SunEyeVision.Contracts/bin/Release/net10.0/SunEyeVision.Contracts.dll docs/SDK/Libraries/win-x64/
cp framework/SunEyeVision.PlatformSDKCS/bin/Release/net10.0-windows/win-x64/SunEyeVision.PlatformSDKCS.dll docs/SDK/Libraries/win-x64/
cp artifacts/Release/SunEyeVision/SunEyeVision.Controls.BaseInterface.dll docs/SDK/Libraries/win-x64/
```

其余依赖按 `framework/SunEyeVision.PlatformSDKCS/bin/Release/net10.0-windows/win-x64/` 的实际输出一并复制；不要只复制两个 SDK 主程序集而漏掉传递依赖。

> 本仓不链接原厂 `iMVS-6000PlatformSDK.dll`；运行依赖是本仓托管程序集与运行时。

### 为什么必须带 `SunEyeVision.Controls.BaseInterface.dll`

`SunEyeVision.PlatformSDKCS.dll` 的 public 类型 `SevCoreException` 同时实现 `SunEyeVision.Controls.BaseInterface.ISevException`（见 `framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/SevCoreException.cs:13`），该接口定义在 `SunEyeVision.Controls.BaseInterface.dll`（源码 `controls/SunEyeVision.Controls.BaseInterface/ISevException.cs:1-8`，程序集名见同目录 `.csproj:10`）。引用链由 `framework/SunEyeVision.PlatformSDKCS/SunEyeVision.PlatformSDKCS.csproj:53` 的 `ProjectReference` 引入，并落在 `framework/SunEyeVision.PlatformSDKCS/obj/project.assets.json:511-514` 的解析结果里。因此外部工程虽只直接引用两个 SDK 主程序集，运行时仍按 CLR 类型加载需要该传递依赖 DLL——漏拷会在加载 `SevCoreException` 时抛 `FileNotFoundException`。新二次开发应改用 `SunEyeVision.Contracts.ISevException`；在 Core/GlobalScriptUI 兼容调用点迁走之前，该 DLL 仍须随发布包提供。

### 本目录与正式交付包的关系（勿混为一谈）

`docs/SDK/Libraries/win-x64/` 是 SDK 文档/样板目录，用于存放"二次开发按清单可引用的 DLL 集"与 `Samples` 编译输入，本身不预先落盘 DLL（当前仅有本 README）。产品的正式交付包由 `installer/Pack-Release.ps1` 以 `dotnet publish --self-contained -r win-x64` 产出到 `dist/`（自包含），与本目录角色不同。因此"本目录无 DLL"是 SDK 样板的预期状态，不等于产品产物缺失；外部工程实机验收时应从 `dist/` 载荷取 DLL，或按上方命令把 DLL 落盘到本目录后再编译 `Samples`。
