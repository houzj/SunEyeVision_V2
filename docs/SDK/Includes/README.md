# Includes — 对外声明入口

本目录不复制原厂闭源头文件；原厂 C 声明真源为：

- `C:\Program Files\VisionMaster4.4.0\Development\V4.x\Includes\iMVS-6000PlatformSDKC.h`
- 同目录 `iMVS-6000PlatformSDKDefine.h`、`ErrorCodeDefine.h`、`IVm*.h`

本仓托管 SDK 的对外声明入口：

| 入口 | 作用 |
|---|---|
| `contracts/SunEyeVision.Contracts/IAlgorithmContext.cs` | 算法宿主上下文契约 |
| `contracts/SunEyeVision.Contracts/IParameterReader.cs` | 参数读取契约 |
| `contracts/SunEyeVision.Contracts/IResultWriter.cs` | 结果写入契约 |
| `contracts/SunEyeVision.Contracts/IToolAlgorithm.cs` | 工具算法契约 |
| `contracts/SunEyeVision.Contracts/IImageData.cs` | SDK 图像数据最小契约 |
| `contracts/SunEyeVision.Contracts/ISevException.cs` | SDK 异常最小契约 |
| `framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/ServerSDKAPI.cs` | 原厂 `IMVS_*` 公开 API 主入口 |
| `framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/ImvsPlatformSDK_API.cs` | 原厂 `_CS` 包装入口的托管 seam |
| `framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/ImvsSdkDefine.cs` | 对外结构体定义 |
| `framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/ImvsSdkPFDefine.cs` | PF 结构体定义 |
| `framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/PfDelegates.cs` | 对外回调委托 |
| `controls/SunEyeVision.Controls.BaseInterface/ISevException.cs` | 兼容保留面（非新开发入口）；宿主 DLL 见 `Libraries/README.md`，新代码用 `SunEyeVision.Contracts.ISevException` |

312 项原厂接口的逐个承担者与证据见 `.workbuddy/sdk_api_coverage.md`。

> 兼容说明：`RenderInterface` 引用已移除；`BaseInterface.ISevException` 因 Core/GlobalScriptUI/Core 调用点暂留（原厂无此面，保留不影响一一对应），新二次开发应优先使用 `SunEyeVision.Contracts.ISevException`。其宿主程序集 `SunEyeVision.Controls.BaseInterface.dll` 由 `SunEyeVision.PlatformSDKCS.csproj:53` 传递引入，已列入 `Libraries/README.md`，不得从发布包漏拷。
