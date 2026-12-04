# 原厂 SDK 直连（C# 平台 SDK 完整落地）

## 一句话

不逆向、不猜签名。直接用原厂随安装包发布的**头文件 + 导入库**生成完整 C# 绑定，
并在原厂 `.sol` 方案上实测跑通：建句柄 → 加载方案 → 读参数 → 执行 → 取业务结果 → 另存 → 销毁。

## 为什么走这条路

| | 旧路（Ghidra 反编译） | 新路（官方头文件） |
|---|---|---|
| 签名来源 | 从伪代码用法反推，**已证实有错**（`GetBlobFindToolInstance` 少一个 `const char*`，按错签名调用直接崩） | 头文件逐字声明 |
| 结构体 | 无，只能靠指针硬猜 | 242 个定义，`sizeof` 逐一核对 |
| 错误码 | 从伪代码搜数字 | `ErrorCodeDefine.h` 233 条，带中英文描述 |
| 函数体 | 3 万函数 × 4.7 万编译错误，走不通 | 不需要——直接调原生实现 |

## 真源

```
C:\Program Files\VisionMaster4.4.0\Development\V4.x\
  Includes\iMVS-6000PlatformSDKC.h            87 个基础 C API
  Includes\iMVS-6000PlatformSDKC_IN.h          1 个扩展 C API
  Includes\IVm*.h                            171 个工具工厂函数声明
  Includes\iMVS-6000PlatformSDKDefine.h      242 个结构体 + 83 个长度常量
  Includes\ErrorCodeDefine.h                 233 个错误码
  Libraries\win64\C\iMVS-6000PlatformSDK.lib 导入库
  Samples\C#\PlatformSDKSampleCS\            官方 C# 示例
  Samples\VC\PlatformSDKSampleVC\            官方 C++ 示例
  Documentations\                            官方开发指南（CHM）
```

## 产物

| 文件 | 内容 | 来源 |
|---|---|---|
| `imvs-sdk/NativeMethods.cs` | **260 个 `[DllImport]`**，参数方向（IN/OUT/INOUT）按头文件标注映射 | 自动生成 |
| `imvs-sdk/Structs.cs` | **42 个结构体**（API 参数闭包 + 回调结果结构），`LayoutKind.Sequential` | 自动生成 |
| `imvs-sdk/NativeConstants.cs` | 83 个编译期常量（数组长度、模块 ID 等） | 自动生成 |
| `imvs-sdk/ErrorCodes.cs` | 233 个错误码 + `Describe` 查表 | 自动生成 |
| `imvs-sdk/ImvsSession.cs` | 高层封装（见下表） | 手写 |
| `gen_official.py` | 头文件解析与代码生成 | — |
| `layout/` | C++ `sizeof` 与 C# `Marshal.SizeOf` 对照 | — |
| `e2e/` | 端到端验证程序 | — |

### `ImvsSession` 能力清单

| 方法 | 对应原生接口 | 实测 |
|---|---|---|
| `Open(serverPath)` | `IMVS_PF_CreateHandle` | ✅ 句柄非 0 |
| `Dispose()` | `IMVS_PF_DestroyHandle` | ✅ 干净退出 |
| `LoadSolution(path, pwd)` | `IMVS_PF_SyncLoadSolution` → `IMVS_PF_LoadSolution` | ✅ 加载 2 模块 |
| `SaveSolution(path, pwd)` | `IMVS_PF_SaveSolution_U` + 进度轮询 | ✅ 4,085,370 字节，可重新加载 |
| `CloseSolution()` | `IMVS_PF_CloseSolution` | ✅ |
| `GetModules()` | `IMVS_PF_GetAllModuleList` | ✅ 1.7 MB 结构体回读 |
| `GetParams(moduleId)` | `IMVS_PF_GetParamList` | ✅ 23 + 33 个真实参数 |
| `GetParam(moduleId, name)` | `IMVS_PF_GetParamValue` | ✅ |
| `SetParam(moduleId, name, value)` | `IMVS_PF_SetParamValue` | ✅ |
| `ExecuteProcess(processId, cmd)` | `IMVS_PF_ExecuteOnce_V30` | ✅ 流程 10000 |
| `RegisterResultCallbackV30(handler)` | `IMVS_PF_RegisterResultCallBack_V30` | ✅ 收到 5 次回调 |
| `EnableAllModuleCallbacks()` | `IMVS_PF_CtrlCallBackModuResult(30000, 1)` | ✅ |
| `RunContinuous()` / `Stop(ms)` | `IMVS_PF_ContinousExecute` / `IMVS_PF_StopExecute` | 已封装 |
| `Describe(code)` | `IMVS_PF_GetErrorMsg` | ✅ 原厂英文描述 |
| `ImvsResult.ReadData<T>()` | 回调 `pData` 按工具结果结构强类型读取 | ✅ 读出圆心/半径 |

## 验证结果（全部实测）

### 1. 结构体布局

C++ 编译真实头文件打印 `sizeof`，C# 打印 `Marshal.SizeOf`，逐项相等（含 1.7 MB 大结构）：

```
IMVS_PF_MODULE_INFO               840        IMVS_PF_MODULE_INFO_LIST      1733780
IMVS_PF_MODULE_PARAM              704        IMVS_PF_MODULE_PARAM_LIST       90132
IMVS_PF_INPUT_IMAGE_INFO          312        IMVS_PF_PROCESS_INFO_LIST       84020
IMVS_PF_MODU_RES_INFO             560        IMVS_PF_MODULE_RESULT_INFO      208
```

### 2. 完整链路（实测输出）

```
1) 错误码翻译：0xE0000001 -> IMVS_EC_PARAM:Parameter error!
2) 错误码翻译：0xE0000204 -> IMVS_EC_FILE_FORMAT:File format error!
3) CreateHandle 成功，句柄 = 0x1E5AC36A3B0
4) 加载前模块数 = 0
5) 加载方案成功：...\CircleFind\CircleFind.sol
6) 模块数 = 2
   模块[0] id=0 流程=10000 名称=ImageSourceModule 显示=Image Source1
   模块[1] id=1 流程=10000 名称=IMVSCircleFindModu 显示=Circle Search1
7) 模块参数
   [ImageSourceModule] 参数数=23     (PixelFormat/Interval/AutoPlay/CurrentImagePath…)
   [IMVSCircleFindModu] 参数数=33     (EdgeThresh=15 / RadNum=30 / RejectDist=5…)
8) 注册结果回调并执行一次
   模块结果：Image Source1 ID=0 状态=1 数据长度=4208
   模块结果：Circle Search1 ID=1 状态=1 数据长度=168
     圆心=(714.187, 504.010) 半径=75.325 拟合误差=2.665 轮廓点=21
   回调次数 = 5
9) 另存方案：4,085,370 字节
10) DestroyHandle 完成
```

第 8 步的圆结果与官方 C# 示例 `circleFindModule.ModuResult.OutputCircle.CenterPoint.X/Y` 是同一份数据，
证明「门面 → 原生 DLL → 回调解构」整条链的字段偏移全部正确。

另存的 `.sol` 重新加载验证：模块数 2，名称与原始方案一致（往返一致）。

### 3. 回调 `nInfoType` 对应结构（实测确认）

| `nInfoType` | `nDataLen` | 结构 |
|---|---|---|
| 0 | 560 | `IMVS_PF_MODU_RES_INFO`（模块状态/耗时/名字 + `pData` 工具结果） |
| 2 | 20 | 流程级状态（未展开） |
| 3 | 56 | 执行阶段通知（未展开） |

`IMVS_PF_MODU_RES_INFO.pData` 的内容由模块类型决定，长度在 `nLen`：

- `ImageSourceModule` → 4208 字节（图像数据信息 + 临时路径）
- `IMVSCircleFindModu` → 168 字节 → `IMVS_PF_CIRCLEFIND_MODU_INFO`

工具结果用 `ImvsResult.ReadData<T>()` 按头文件结构强类型读取，超出 `nLen` 会直接报错，不越界。

## 两个必须知道的限制

### 1. 本项目的 `.Sev` 不是原厂格式

用 `.sev` 方案调用 `IMVS_PF_LoadSolution` 返回 `0xE0000204 IMVS_EC_FILE_FORMAT`（文件格式错误）。
原厂 DLL 只认自己的 `.sol` 容器。**不能指望原厂 DLL 直接读 `.Sev`**；要互操作必须做格式转换，或各自使用自己的执行引擎。

### 2. 原厂 388 个托管封装用不上

安装包里有 `VM.Core.dll` + 388 个 `*ModuCs.dll`（每个工具一个 C# 封装），但它们是
**.NET Framework 4.0（v4.0.30319）**，依赖 `VM.PlatformSDKCS`、`VMControls.Interface`、`VM.Util` 等，
与本项目的 .NET 10 不兼容，不能直接引用。

**因此不需要为 7,827 个工具方法写 C++ 桥接。** 通用参数通道已经实测可用（参数名 + 字符串值）：

```c
IMVS_PF_GetParamList(handle, nModuleID, &IMVS_PF_MODULE_PARAM_LIST)  // 全部参数名/值
IMVS_PF_SetParamValue(handle, nModuleID, "参数名", "值")              // 单个写
IMVS_PF_GetParamValue(handle, nModuleID, "参数名", size, buffer)      // 单个读
IMVS_PF_RegisterResultCallBack_V30(handle, callback, user)           // 结构体形式结果回调
IMVS_PF_CtrlCallBackModuResult(handle, 30000, 1)                     // 开启全部模块回调
```

### 3. `OUT char*` 不能当 `out byte`

`IMVS_PF_GetParamValue` 的 `OUT char* strValue` 是**调用方提供的缓冲区**。
映射成 `out byte` 只写 1 字节、读出来是垃圾；生成器已改为 `IntPtr`，由封装分配 4096 字节缓冲。

### 4. 改参数后立刻执行，可能收不到结果回调

实测：`SetParam` 改过参数再 `ExecuteProcess`，`ExecuteOnce_V30` 返回成功但回调 0 次；
不改参数、只执行时稳定 5 次回调（连续 3 轮一致）。

原因未取证到原厂源码级，**当前按“改参后需重新加载方案再执行”使用**。
这条只影响“改参 + 立即执行”的组合，不影响读取参数、执行取结果、保存方案。

## 复现

```bash
cd .testdata/rea/sdkgen
python gen_official.py                                        # 生成 260 个签名 + 42 个结构体
dotnet build imvs-sdk/ImvsNative.csproj -c Release            # 0 警告 0 错误
dotnet build e2e/E2E.csproj -c Release

# 只看加载与参数
dotnet run --project e2e -c Release --no-build -- "<方案.sol 路径>"

# 执行并读结果
dotnet run --project e2e -c Release --no-build -- "<方案.sol 路径>" --run

# 执行 + 另存（另存文件落在 e2e 输出目录 resave.sol）
dotnet run --project e2e -c Release --no-build -- "<方案.sol 路径>" --run --save
```

运行时需要 `iMVS-6000PlatformSDK.dll` 及其依赖；`E2E` 默认把 DLL 搜索目录设为
`C:\Program Files\VisionMaster4.4.0\Applications\PublicFile\x64`。

## 状态

| 项 | 状态 |
|---|---|
| 260 个 C API 签名（含 171 个工具工厂函数） | 已生成，0 警告 0 错误 |
| 42 个结构体布局 | 已核对，与 C 端 `sizeof` 逐项一致 |
| 建句柄 / 加载方案 / 读模块清单 / 销毁 | 已实测通过 |
| 参数读取（GetParamList / GetParamValue） | 已实测，23 + 33 个真实参数 |
| 参数写入（SetParamValue） | 已封装，未做「改值 → 重读」往返断言 |
| 执行（ExecuteOnce_V30）与结果回调 V30 | 已实测，5 次回调 |
| 工具结果强类型读取（`ReadData<T>`） | 已实测（CircleFind 圆心/半径/拟合误差/轮廓点） |
| 保存方案 + 重新加载 | 已实测（4 MB 往返一致） |
| 连续执行 / 停止 | 已封装，未实测 |
| 171 个工具工厂函数（`GetXxxToolInstance`） | 已生成 `IntPtr` 返回的 P/Invoke，但**不建议直接调用**（需平台内部状态，实测无初始化时崩溃）；工具能力走通用参数接口 |

## 与原厂示例的对应关系

| 官方 C# 示例 | 本绑定 |
|---|---|
| `VmSolution.Load(path, pwd)` | `session.LoadSolution(path, pwd)` |
| `VmSolution.Instance["Flow1.Circle Search1"]` | `session.GetModules()` + `GetParams(moduleId)` |
| `circleFindModule.ModuResult.OutputCircle.CenterPoint.X` | `result.ReadData<IMVS_PF_CIRCLEFIND_MODU_INFO>().stCirPt.fPtX` |
| `process.Run()` | `session.ExecuteProcess(processId)` |
| `VmSolution.Save()` | `session.SaveSolution(path)` |
| `VmSolution.Instance?.Dispose()` | `session.Dispose()` |
