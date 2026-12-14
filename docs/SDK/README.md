# SunEyeVision SDK 独立发布目录

对标原厂 `Development/V4.x` 的交付形态，本目录提供 SDK 的对外边界、接口清单、调用序列与最小示例。

```
docs/SDK/
  Includes/          对外程序集与稳定契约入口清单（源码边界说明）
  Libraries/         发布产物目录说明与拷贝命令
  Documentations/    对外 API 清单、调用序列
  Samples/CSharp/    最小可编译示例
```

## 对外引用边界

- 二次开发只引用 `SunEyeVision.Contracts.dll` 与 `SunEyeVision.PlatformSDKCS.dll`。
- `SunEyeVision.Contracts` 不依赖 WPF、宿主、工具或执行程序集。
- `SunEyeVision.PlatformSDKCS` 已移除 `SunEyeVision.Controls.RenderInterface` 依赖；`IImageData` 同形声明已收敛到 `SunEyeVision.Contracts`。
- `SunEyeVision.Controls.BaseInterface.ISevException` 仍因 Core/GlobalScriptUI 兼容调用点保留；SDK 侧同时实现 `SunEyeVision.Contracts.ISevException`，迁移边界见 `Documentations/API-Reference.md` 的未解决项。其宿主 DLL 为 `SunEyeVision.Controls.BaseInterface.dll`，已列入 `Libraries/README.md` 的传递依赖清单（依据 `framework/SunEyeVision.PlatformSDKCS/SunEyeVision.PlatformSDKCS.csproj:53`、`obj/project.assets.json:511-514`）。
- 不修改协议帧；服务链路与 T66 对齐结果保持不变。

## §7.4 三项遗留的固化结论

- **Min/Max 元数据**：原厂头文件零命中，属模块页签 XML 的运行时数据，不是对外接口声明；不影响与本仓已迁移能力同原厂能力的一一对应，按既有决策**保留**，不作缺陷/缺失处理。详见 `Documentations/API-Reference.md`「未解决项」与 `Documentations/Calling-Sequence.md` 末注。
- **`BaseInterface.ISevException`**：原厂无此面，属本仓兼容保留类型，不影响一一对应，**保留**；其 DLL 已补入 `Libraries/README.md`，二次开发优先用 `SunEyeVision.Contracts.ISevException`。
- **实机验收**（外部工程仅凭发布 DLL 跑通 `CreateHandle→Load→Execute→回调`）：样例接口签名已逐项匹配（`Samples/CSharp/MinimalWorkflow`），**代码条件具备**；但 `docs/SDK/Libraries/win-x64/` 是 SDK 样板/编译输入目录、不预置 DLL，产品产物由 `installer/Pack-Release.ps1` 自包含发布到 `dist/`（详见 `Libraries/README.md`「本目录与正式交付包的关系」）。故当前状态为**代码具备、产物走 Pack-Release**，尚未做实机跑通验证，不在本目录宣称"已跑通"。完整验收条件见 `Documentations/Calling-Sequence.md`「实机验收条件」。

## 发布步骤

```bash
dotnet build SunEyeVision.slnx -c Release
dotnet build framework/SunEyeVision.PlatformSDKCS/SunEyeVision.PlatformSDKCS.csproj -c Release
```

将 `SunEyeVision.Contracts.dll`、`SunEyeVision.PlatformSDKCS.dll` 及其运行依赖复制到 `docs/SDK/Libraries/win-x64/` 后即可分发。详细依赖见 `Libraries/README.md`。

## 证据入口

- 312 项接口覆盖表：`.workbuddy/sdk_api_coverage.md`
- 原厂头文件真源：`C:\Program Files\VisionMaster4.4.0\Development\V4.x\Includes\`
