# SDK 对外 API 清单

## 入口类型

### `SunEyeVision.PlatformSDKCS.ServerSDKAPI`

原厂 `IMVS_*` 公开 API 主入口，包含句柄、方案、参数、执行、回调、结果查询等静态方法。核心分组：

- 句柄：`IMVS_PF_CreateHandle`、`IMVS_CreateHandle`、`IMVS_PF_DestroyHandle`
- 方案：`IMVS_LoadSolution`、`IMVS_SaveSolution`、`IMVS_CloseSolution`、`IMVS_GetSolutionPath`
- 参数：`IMVS_GetParamValue`、`IMVS_SetParamValue`、`IMVS_PF_SetParamValue_L`、`IMVS_GetParamList`、`IMVS_SetParamList`、`IMVS_PF_SetParamList_L`
- 执行：`IMVS_ExecuteOnce`、`IMVS_ExecuteOnce_V30`、`IMVS_ContinousRunStart`、`IMVS_StopExecute`
- 回调：`IMVS_RegisterOutputPlatformInfoCallBack`、`IMVS_PF_CtrlCallBackModuResult`
- 结果与导出：`IMVS_QueryCurrentModuleResult`、`IMVS_ExportProcess`

完整 312 项原厂接口与承担者映射见 `.workbuddy/sdk_api_coverage.md`。

### `SunEyeVision.PlatformSDKCS.ImvsPlatformSDK_API`

原厂 `_CS` 包装入口的托管 seam，保持脚本侧调用名，例如：

- `IMVS_PF_ExecuteOnce_CS`
- `IMVS_PF_ExecuteOnce_V30_CS`
- `IMVS_PF_GetAllProcessList_CS`
- `IMVS_PF_GetErrorMsg_CS`

### 契约类型（`SunEyeVision.Contracts`）

- `IToolAlgorithm`、`IAlgorithmContext`、`IParameterReader`、`IResultWriter`
- `IImageData`、`ISevException`

SDK 二次开发只针对这些契约与上述公开门面编程，不引用内部 UI/App/Execution 程序集。

兼容保留项（不影响与原厂能力一一对应，按下表结论保留）：

| 项 | 结论 | 依据 |
|---|---|---|
| `SunEyeVision.Controls.BaseInterface.ISevException` | 原厂无此面，属本仓兼容类型，保留；其 DLL `SunEyeVision.Controls.BaseInterface.dll` 已列入 `Libraries/README.md` 传递依赖清单 | `SevCoreException.cs:13` 实现该接口；引用来自 `SunEyeVision.PlatformSDKCS.csproj:53`、`obj/project.assets.json:511-514`；兼容调用点 `framework/SunEyeVision.Core/Sev.Core/SevSolution.cs:4039`、`controls/SunEyeVision.GlobalScriptUI/.../MainWindow.xaml.cs:707` |
| Min/Max（参数数值上下限元数据） | 原厂头文件零命中，属模块页签 XML 运行时数据，非对外接口声明，保留；不影响一一对应 | `iMVS-6000PlatformSDKC.h:338/465` 仅声明签名；详见 `.workbuddy/sdk_api_coverage.md:341` |

`SevCoreException` 仍实现 `SunEyeVision.Controls.BaseInterface.ISevException` 以维持上述 Core/GlobalScriptUI 调用点兼容（本任务边界禁止改 Core/controls，故未移除）；新代码应使用 `SunEyeVision.Contracts.ISevException`。

## 参数与结果结构

- `ImvsSdkDefine`：模块、流程、参数、输入/输出项、图像与结果结构。
- `ImvsSdkPFDefine`：PF 层句柄、方案、模块、回调结构。
- `PfDelegates`：对外回调委托。

## 新增补齐接口

| 接口 | 原厂声明 | 说明 |
|---|---|---|
| `ServerSDKAPI.IMVS_PF_SetParamValue_L(IntPtr, uint, string, string, uint)` | `iMVS-6000PlatformSDKC.h:338` | 按 `nDataType`（1 整型 / 2 浮点型）判断参数值合法性后写参 |
| `ServerSDKAPI.IMVS_PF_SetParamList_L(IntPtr, uint, IntPtr)` | `iMVS-6000PlatformSDKC.h:465` | 批量写参并判断上下限；批次约束与路径参数跳过名单按原厂实现迁移 |
