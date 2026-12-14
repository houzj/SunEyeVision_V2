# 最小调用序列

对标原厂 CHM 公开面，二次开发主链路为：

```
CreateHandle → RegisterCallback → LoadSolution → Execute → Callback → DestroyHandle
```

## 1. 建立句柄

```csharp
IntPtr handle = IntPtr.Zero;
int code = ServerSDKAPI.IMVS_PF_CreateHandle(ref handle);
```

或带连接信息：

```csharp
var info = new ImvsSdkDefine.IMVS_PLATFORM_BASIC_INFO();
int code = ServerSDKAPI.IMVS_CreateHandle(ref handle, ref info);
```

## 2. 注册结果回调

```csharp
delegateOutputCallBack callback = (pInfo, user) =>
{
    // pstOutputPlatformInfo 指向 IMVS_PF_OUTPUT_PLATFORM_INFO
};
ServerSDKAPI.IMVS_RegisterOutputPlatformInfoCallBack(handle, callback, IntPtr.Zero);
```

单模块结果回调需要再打开对应模块的上报开关：

```csharp
ServerSDKAPI.IMVS_PF_CtrlCallBackModuResult(handle, moduleId, 1u);
```

## 3. 加载方案

```bash
IMVS_LoadSolution(handle, solutionPath, string.Empty)
```

实际签名：

```csharp
int code = ServerSDKAPI.IMVS_LoadSolution(handle, solutionPath, string.Empty,
    bCheckSolFlag: true, bReportSilenceRunFlag: true);
```

## 4. 执行

```csharp
// 单流程执行一次
int code = ServerSDKAPI.IMVS_ExecuteOnce_V30(handle, processId, null, false);
```

## 5. 接收回调

回调在 `delegateOutputCallBack` 中接收 `IntPtr pstOutputPlatformInfo`；结果内容由回调结构决定，调用方按 `ImvsSdkPFDefine` / `ImvsSdkDefine` 解析。回调被引用期间必须保持委托实例不被 GC 回收。

## 6. 释放句柄

```csharp
ServerSDKAPI.IMVS_PF_DestroyHandle(handle);
```

## 完整顺序

1. `IMVS_PF_CreateHandle`
2. `IMVS_RegisterOutputPlatformInfoCallBack`
（可选）`IMVS_PF_CtrlCallBackModuResult`
3. `IMVS_LoadSolution`
4. `IMVS_ExecuteOnce_V30`
5. 回调中解析结果
6. `IMVS_PF_DestroyHandle`

注意：`IMVS_PF_SetParamValue_L` / `IMVS_PF_SetParamList_L` 与写参相关，可在加载方案后、执行前按需调用；其数值上下限（Min/Max）元数据不在原厂对外头文件、属模块页签 XML 的运行时数据，按既有决策保留，不影响与原厂能力一一对应（见 `.workbuddy/sdk_api_coverage.md:341`、`Documentations/API-Reference.md`）。

## 实机验收条件（外部工程仅凭发布 DLL 跑通本链路）

- **代码条件：已具备**。最小样例 `Samples/CSharp/MinimalWorkflow` 的 `CreateHandle → RegisterCallback → LoadSolution → ExecuteOnce_V30 → Callback → DestroyHandle` 各调用与 `ServerSDKAPI` 实际签名逐项匹配，可直接作为外部工程骨架。
- **产物条件：走 Pack-Release**。样例 `MinimalWorkflow.csproj:9-14` 以 HintPath 指向 `../../../Libraries/win-x64/`，该 SDK 样板目录不预置 DLL；二次开发实机验证需从 `installer/Pack-Release.ps1` 产出的 `dist/` 自包含载荷取 DLL，或按 `Libraries/README.md` 拷贝命令把两张主 DLL 及全部传递依赖（含 `SunEyeVision.Controls.BaseInterface.dll`）落盘到 `Libraries/win-x64/` 后再编译。两者角色不同，勿以 SDK 样板目录无 DLL 判定产品产物缺失。
- **测试数据**：需一份有效方案文件 + 合法流程 ID 作为 `args[0]/args[1]`；回调真实性需一份有输出的方案验证（样例仅打印 `pInfo` 指针）。
- **当前状态**：代码具备、产物走 Pack-Release，尚未做实机跑通验证；此处不宣称"已跑通"，实机排期由上层安排。
