# P0 平台能力迁移：托管程序集反编译来源

本目录存放 P0 批次（脚本链 + 基础件）的原厂托管程序集反编译源码，用于 1:1 迁移对照。

- 反编译工具：`ilspycmd 11.2.0.10050`（ICSharpCode.Decompiler 11.2.0），命令 `ilspycmd -p -o <目录> <DLL>`
- 源目录：`C:\Program Files\VisionMaster4.4.0\Applications\`
- 采集时间：2026-12-05

## 来源与校验

| 反编译目录 | 源 DLL | 体积 | SHA256 |
|---|---|---|---|
| `Apps.Json.Project/` | `myLibs\Apps.Json.dll` | 642KB | `a7123fe5851dc4102f31a449430643cd155fdc9de4fbe9163302810302bae5c8` |
| `VM.CommonData.Project/` | `myLibs\VM.CommonData.dll` | 6KB | `04a4dcec84c3871b0c927af1fdbc4da568d87d5f590505c159c75efb2d142bdc` |
| `VM.ExtensionMethod.Project/` | `myLibs\VM.ExtensionMethod.dll` | 15KB | `404a5f3a30f81357f1b24e61ac751a44a8c4c405025754bf07c8d53765abc4e1` |
| `VM.CodeBuild.Project/` | `myLibs\VM.CodeBuild\VM.CodeBuild.dll` | 608KB | `5c5b760cd2f3e713dbb3aba80acc05b8859e9938a726603c2d6b6926c10b342b` |
| `VM.GlobalScript.Project/Support/` | `GlobalScript\VM.GlobalScript.Support.dll` | 119KB | `0fce1df273176aa4d5d42a17337cebf9b66b5ff995459784fbc53354dca833db` |
| `VM.GlobalScript.Project/Methods/` | `GlobalScript\VM.GlobalScript.Methods.dll` | 36KB | `e07f45f79457cbf9d51e8dd19a61e7c455ebf8d1d217a1dd157311ff6801ad62` |
| `VM.GlobalScript.Project/GlobalUserScript/` | `GlobalScript\GlobalUserScript.dll` | 4KB | `e73e82e461a8ec7d88dbe436121cd2680625c325db5b7fec1f6de6e099a51637` |
| `VM.GlobalScript.Project/GScriptComponent/` | `GlobalScript\GScriptComponent.dll` | 6KB | `695a82f21602522e9f83a40952057028b9a39ab4b6bca00d5abac9770697ef09` |

## 已核实的关键事实

1. **`Apps.Json` 是 Newtonsoft.Json 的改名副本**，不是原厂自研：目录结构（Bson / Converters / Linq / JsonPath / Schema / Serialization / Utilities）与 Newtonsoft 完全一致，`JsonConvert` / `JsonSerializerSettings` / `DefaultSettings` 等 API 同名，源码里残留 `Newtonsoft` 字样。结论：**用 NuGet `Newtonsoft.Json`，不迁这 261 个文件**；`VM.GlobalScript.Support` 内的 `Apps.Json.*` 引用改为 `Newtonsoft.Json`（API 同名，改动集中在命名空间）。

2. **脚本是 C# 用户工程，不是解释型脚本**：
   - 模板 `GlobalScript.txt`：`public class UserGlobalScript : UserGlobalMethods, IScriptMethods`，实现 `Init()` / `Process()`，可重写 `ResultDataCallBack`；
   - 工程样例 `GlobalUserScript/GlobalUserScript.csproj` + `UserGlobalScript.cs`；
   - 编译入口 `VM.CodeBuild`（引用 `Microsoft.Build` / `Microsoft.Build.Framework` / `Microsoft.CSharp`）。

3. **脚本数据是 JSON**（`GlobalScript.temp`）：
   `{"Version":"V3.4.0","ScriptPassword":"","ScriptContent":"<C# 源码>","ScriptRefences":null}`
   `ScriptRefences` 为附加引用清单。

4. **两种运行形态**（`VM.GlobalScript.Support/VMGlobalScript/GloablScriptMode.cs`）：
   - `EXE`：`GlobalManager.StartByExe(msg)`，`IsSingleProcess=false`，由 `GlobalScript.exe` 独立进程 + ZeroMQ/hkr 通信；
   - `DLL`：`GlobalManager.StartByDll(sdkHandle)`，`IsSingleProcess=true`，进程内运行（`UserGlobalScriptManger(isSingleMode:true)`）。
   单进程产品对应 DLL 形态；EXE 形态的主进程侧代码同属 `GlobalManager`。

5. **`IMVS_StartGlobalScript` 的载荷是一个整数串，不是脚本内容**：
   `CServerManager::SM_StartGlobalScript`（`iMVS-6000PlatformSDK` 伪代码 `06003_1806b0320`）里用 `_snprintf_s(buf,0x400,0x3ff,"%d")` 组装请求，把 `strTransData` 当输入输出缓冲区：请求发出后按 `'*'` 拆分返回串，再把结果 `strcpy_s` 写回同一缓冲。脚本正文来自方案条目 `GlobalScript_0` / `Global_0.txt`。

6. **脚本编译的默认引用清单**（`UserGlobalScriptManger.DefaultRefrences`）：
   系统程序集 `mscorlib / System / System.Core / System.Drawing / System.Windows.Forms`（type=0）+ 原厂程序集 `VM.GlobalScript.Methods.dll` / `iMVS-6000PlatformSDKCS.dll`（type=1）。
   迁移时对应改为 `SunEyeVision.GlobalScript.dll` / `SunEyeVision.PlatformSDKCS.dll`；老脚本里的 `using VM.GlobalScript.Methods;` 与 `using iMVS_6000PlatformSDKCS;` 需在编译前做命名空间适配（改写为新命名空间，或在工程里生成别名）。

7. **脚本管理器核心文件**：`UserGlobalScriptManger.cs`（1627 行），负责 `Global_0.txt` / `GlobalScript.txt` / `GlobalComplie.txt` / `GlobalScript.temp` 四个文件、编译互斥、单次/连续运行、ZMQ 通信对象与共享内存句柄。

## 未取证项

- `EXE` 形态的通信协议细节（`BaseZmqCommunicate` / `HkrCommunicate` 的消息格式）尚未逐条核对；实施 EXE 形态前需补。
- `hkr.dll` 为原厂原生通信库，本产品不得引用；能否用开源 `NetMQ` 复刻其协议行为需单独验证。
