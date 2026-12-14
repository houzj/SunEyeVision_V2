# 核心层红项复核 + 算法层语义对表（只读取证，2026-12-11）

基线=原厂；用户裁定：C++→C#+Halcon 语义迁移=绿*（需逐参数对表）、.NET 4.6.1→10 跨代适配=绿*；仅「能照抄却换实现」为红。本报告未改代码、未构建、未启动程序。

## A. SevModule/SevModuleSet/SevSolution 五项复核

| # | 项 | 原厂对应 | 本仓实现 | 判定 |
|---|---|---|---|---|
| A1 | `SevModule.cs:2202` GetCustomData | 无同名方法；承担者为 `UserData.this[string key]` → `GetUIParamValue(key)`（`E:/逆向证据库/analysis/decompiled/VM.Core/VM.Core/UserData.cs:26-37`） | `SevModule.cs:75` `UIParams` 即引擎表 UI 参数镜像；文件层写入 `SevSolutionFileStore.cs:896`、读回 `:1066`；后端同步 `SevCorePlatformBackend.cs:572-574` | **绿***（薄读包装，语义=按名取 UI 参数字节）。附带的段名 `V440VarData`（`SevModule.cs:2196-2199`）仍无证据，见 C3 |
| A2 | `SevModule.cs:3917` ReFlashReadyState 日志 | `VmModule.cs:3775-3778` 仅 `IsReady = Inputs.IsReady;` | `SevModule.cs:3919` 主语句逐字一致；`:3920-3941` 仅在 false 分支追加诊断日志且包 try/catch | **绿***（诊断补强，不改判定/状态/副作用）。注：代码自标「临时」，清理前需确认非调试残留 |
| A3 | `SevModule.cs:4555` Import 去重分支 | `VmModule.cs:4082-4087`：`ImportModuleDataEx` → `Init` → `AllModules.AddOrUpdate(ID,this,…)` | `SevModule.cs:4557-4574` 增加「`created.nNodeID` 已在 AllModules 则复用并挂父」分支 | **绿***（单进程必要适配）。证据：后端 `TryImportModuleDataEx` 已先建节点 `SevCorePlatformBackend.cs:1084-1114` → `SevSolutionFileStore.cs:1093-1131` → `ImportNode :1214-1249`（`:1231 AddModuleByInfo`）；不去重会被 `AddOrUpdate` 覆盖、参数丢失 |
| A4 | `SevModuleSet.cs:822-830` BeginConstruct/EndConstruct | `VmModuleSet.cs:749-758` 直接 `LoadModuleDLL` + `ActivatorWrap` | `SevModuleSet.cs:822-836` 包裹，实际建模仍在 `CreateModuleToolReCore :838-840`；标记定义 `SevEngineWorld.cs:325-347` | **绿***（非「等价改写」）。消费点 `SevCorePlatformBackend.cs:2066-2070`：构造期允许 ctor 写默认参数按 ID 暂存；原厂服务端此时已有节点，本仓没有 |
| A5 | `SevSolution.cs:3392` Import SDK 分支 | `VmSolution.cs:2924-2934` 恒 `SyncLoadSolution`（已 Obsolete，推荐 `Load :2190-2196`） | `SevSolution.cs:3401-3408` **仍保留** SDK 分支；SDK→`SyncLoadSolution`，UI→`LoadSolution` | 更正队友描述：「去掉 SDK 分支恒走 SyncLoadSolution」与代码相反。UI 走非阻塞属 **绿***（线程互等适配）；但「上报必须 UI 线程」仅自述 `:3398-3400`，无独立行号 → **证据不足**，需补原生回调派发线程证据。原厂自旋证据 `VM.PlatformSDKCS.Audit/SolutionManager.cs:272-291`（`SyncWaitor.Wait`）与回调置位 `:1096-1105`、派发 `CVmObjectBase.cs:652/785-801` |

## B. 算法层逐参数语义对表

### B0 证据边界（必须先说明）

任务点名的 `IVmFastFeatureMatch.h`、`IVmHPFeatureMatch.h`、`GrayPatMatchV2Cpp.h` 在 `E:\逆向证据库` **无实体文件**（全库仅 `MVDImageCpp.h` 一个 `.h`；`find` 结果）；`PatCreateCSharp.dll` 也未反编译入库。因此无法给出「头文件逐行」证据，改用原厂反编译参数声明、建模入口与 HALCON 官方 XML 做语义对表。头文件级逐行核对仍属**证据不足**，需补原厂 SDK `Includes/Algorithms/*.h`。

### B1 CvEngine（引擎中立门面，无原厂同类；架构补位）

HALCON 形参证据取 `libs/halcon/net/halcondotnetxl.xml`。

| 本仓门面 | HOperatorSet 调用 | 原厂 C++ 对应 | 判定 |
|---|---|---|---|
| `ReadImage(path)` `ICvEngine.cs:39` | `ReadImage` `HalconCvEngine.cs:80` | 无原厂同名门面 | 绿*（引擎抽象） |
| `Threshold(img,min,max)` `ICvEngine.cs:42` | `Threshold(img,out region,min,max)` `HalconCvEngine.cs:91`；形参 `Image/Region/MinGray/MaxGray` XML `:34874` | 头文件缺 | 绿*（语义等价；min>max 显式报错 `:87-90`） |
| `Connection(region)` `:45` | `Connection` `:97`；XML `:35224` | 头文件缺 | 绿* |
| `SelectShapeArea(region,min,max)` `:48` | `SelectShape(…,"area","and",min,max)` `:103`；XML `:44048` | 头文件缺 | 绿*（feature="area"、operation="and" 固定） |
| `Opening(region,radius)` `:51` | `GenCircle(disk,0,0,radius)` `:109` + `Opening(region,element)` `:111` | 头文件缺 | 绿*（radius=圆形结构元素半径） |
| `RegionAreas(region)` `:54` | `AreaCenter(region,out areas,out row,out col)` `:117`；XML `:44242` | 头文件缺 | 绿*（只取 areas） |

### B2 FeatureMatch.Core（参数快照；无 HOperatorSet 调用）

| 本仓参数 | 原厂依据 | 取值/映射 | 判定 |
|---|---|---|---|
| `FeatureMatchPatternMode.PatE/Fast/GrayVA` `FeatureMatchModelEngine.cs:8-24` | P/Invoke `CreateDipolePatE` `PatCreateManager.cs:83-94`、`CreateFastPatE :70-81`、`CreateGrayPatE :96-107`；`CreateDipolePyramid` 经 PatCreateCSharp.dll 动态调用（原厂 `HPPyramidFeaturepatMatchDialogData.cs:195`） | 一一对应 | 绿* |
| `Polarity` :36 | `FastFeatureMatchParam.PolarityEnum` No=0/Yes=1（`E:/逆向证据库/工具卡库/decompiled/Managed/FastFeatureMatch/IMVSFastFeatureMatchModuCs/FastFeatureMatchParam.cs:13-23`） | 本仓 0/1/2/3 四值（`FeatureMatchModelEngine.cs:35`），0/1 与原厂一致；2/3 来源为轮廓匹配 XML（闭口文档 `:329`） | 绿*（0/1 逐值对齐）；2/3 头文件缺，证据不足 |
| `Optimization` :48 | 原厂 `OptimizedFlag` NONE=0/IMG=1（闭口文档 `:274`，源 `MVD_AlgoParamDefine.h:213-217`、`ContourPatMatchCpp.h:122-129`） | 本仓 0 auto/1 none/2-4 point_reduction_*（`HalconFeatureMatchEngine.cs:167-184`） | **红（语义偏差）**：原厂管「导出是否带原图」，HALCON 管「点数优化」，非同一语义 |
| `AngleStepDegrees` :42 | 原厂无用户入口（闭口文档 `:273`） | ×π/180 → CreateShapeModel 第 5 形参（`HalconFeatureMatchEngine.cs:158-160`） | 绿*（HALCON 侧新增能力） |
| `MinContrast` :51 | 原厂无对等项（闭口文档 `:277`） | 原样传 `:163` | 绿*（HALCON 侧新增能力） |
| `MatchingPolarity` :59 | `GrayMatchVAParam.MatchingPolarityEnum` No=0/Yes=1（`E:/逆向证据库/工具反编译/ToolPackages/Location-GrayMatchVA/IMVSGrayMatchModuVACs.decompiled.cs:414-424`；getter :630-634） | 0→ignore_global_polarity / 1→use_polarity（`HalconNccMatchModel.cs:381-394`） | 绿* |
| `NccAutoPyramidLevel/NccPyramidLevel/NccAngleStartDegrees/NccAngleEndDegrees` :66-75 | 原厂控件初值 `pyramidNumLevelFlag=1 / pyramidNumLevel=5 / modelAngleStep=2 / modelAngleStart=-45 / modelAngleEnd=45`（`Location-GrayMatchModuVAControl/IMVSGrayMatchModuVAControl.decompiled.cs:80-88`） | 默认一一对应；`AngleStepDeg` 由 `FeatureMatchTrainOptions.AngleStepDegrees` 承接（`:251`） | 绿*（默认值逐项对齐） |

### B3 FeatureMatch.Halcon — CreateShapeModel 十形参逐项

调用点：`HalconFeatureMatchEngine.cs:97-98`（PatE/Fast）、`:138-139`（Pyramid）；形参定义/默认 `halcondotnetxl.xml:38372-38384`。

| # | HALCON 形参 | 原厂参数/含义 | 本仓取值 | 判定 |
|---|---|---|---|---|
| 1 | template | ROI 并入/扣除 + 掩膜（`GetMaskImage`，闭口文档 `:421`） | `BuildRegion :286-338`（Union2 :310/322、Difference :331）+ `ReduceDomain :52`；ROI 四类 :348-386 | 绿* |
| 2 | numLevels | `GetPyramidLevel` 训练产物，原厂无用户入口（`:271`） | PatE/Fast `"auto"`；Pyramid `PyramidScaleFlag==0` 取 `PyramidScaleLevel`（`:112-123`；字段 `HPPyramidFeaturepatMatchDialogData.cs:35-58`） | 绿*（本仓多开放手动项） |
| 3-4 | angleStart/angleExtent | `AngleStart/AngleEnd` ±180，**运行参数**（`:272`） | 固定 `-π` / `2π` 建模；查找端收窄 `FeatureMatchModuleBase.cs:526-527` → `FindShapeModel :269-271` | 绿*（不在模型烘角度） |
| 5 | angleStep | 无对应（`:273`） | `AngleStepDegrees×π/180` 或 `"auto"`（`:158-160`） | 绿* |
| 6 | optimization | `OptimizedFlag` 0=NONE/1=IMG，导出是否带原图（`:274`） | 0 auto/1 none/2-4 point_reduction_*（`:161,167-184`） | **红（语义偏差，同 B2）** |
| 7 | metric | `Polarity` No=0/Yes=1（`FastFeatureMatchParam.cs:13-23`）；轮廓族四值（`:329`） | 0 ignore_global / 1 use_polarity / 2 ignore_local / 3 ignore_color（`:186-202`） | 绿*（0/1 对齐）；2/3 证据不足 |
| 8 | contrast | `MatchThresholdFlag` Auto=0/Model=1/Manual=2 + `MatchThresholdHigh` 1–255（`:276`；原厂声明 `FastFeatureMatchParam.cs:59-73,911`） | Auto→`"auto"`；Manual→`EdgeThreshold` 或 `[EdgeThreshold,EdgeThreshold,MinChainLen]`（`:126-131`）；Model 模式无对应 | **红（Model 模式不可对齐）**；Manual 低阈值原厂不外露，属部分对齐 |
| 9 | minContrast | 无对等项（`:277`） | `"auto"` 或运行页值（`:163`） | 绿*（新增能力） |
| 10 | modelID | 训练产物句柄 | out `HTuple modelId`，随后序列化/清理（`:70-76`） | 绿* |

ROI→区域与结果表补充：矩形 `GenRectangle2(center.Y,center.X,angle×π/180,w/2,h/2)` `:357-358`；圆/环 `GenCircle`+`Difference` `:365-370`；扇环 `ToSectorRegion :390+`；多边形 `GenRegionPolygon` `:382`。归一化口径 `INormalizedROI` `:350`（证据 `RectROI.cs:265-272` 等，见闭口文档 `:390`）。

结果/运行期：`FindShapeModel` `ContourMatchAlgorithm.cs:624`、`FindShapeModels :645`；`FeatureMatchCore.cs:269-271`（minScore/numMatches/maxOverlap/subPixel/numLevels/greediness），来源 `FeatureMatchModuleBase.cs:524-550`。原厂 `MinScore/MaxMatchNum/MaxOverlap/TimeOut` 见 `Location-HPFeatureMatch/IMVSHPFeatureMatchModuCs.decompiled.cs:1103-1121`。已知偏差：`maxOverlap` 曾把 50 当 0.5 直传，已修（闭口文档 `:341`）。`FixPoint` 参考点：形状模型当前固定用域重心，原厂「匹配中心」可手改，逐项对照未完成（闭口文档 `:427`）→ **黄，待补原厂结果端口赋值证据**。

### B4 FeatureMatch.Ncc — CreateNccModel / FindNccModel 逐项

调用点 `HalconNccMatchModel.cs:163-167` / `:284-287`；形参定义 `halcondotnetxl.xml:38879-38888` / `:38857-38872`。原厂字段名来自 `GrayPatMatchV2Cpp.h:65-135`（本仓注释 `HalconNccMatchModel.cs:12-15`），**头文件实体缺**，默认值取自反编译控件 `IMVSGrayMatchModuVAControl.decompiled.cs:80-88`。

| 原厂（GrayMatchVA） | 含义/默认 | HALCON 形参 | 本仓取值 | 判定 |
|---|---|---|---|---|
| `PyramidNumLevelFlag` / `PyramidNumLevel` | 1 自动 / 0 手动，默认 5，范围 1–8（`:80,:82`；训练示例 `GrayPatMatchTrainForm.cs:426-430`） | numLevels | 自动→`"auto"`，手动→`ValidatePyramidLevel`（1–8）`:112-114,433-440` | 绿* |
| `ModelAngleStart` / `ModelAngleEnd` | −45 / 45 度（`:84-88`） | angleStart / angleExtent | 度→弧度，extent=end−start `:164-165`；校验 `:442-452` | 绿* |
| `ModelAngleStep` | 默认 2 度（`:84`） | angleStep | `AngleStepDeg×π/180` `:166`；运行期改值会报需重训 `ValidateAngleStep :353-379` | 绿* |
| `MatchingPolarity` | No=0 / Yes=1，默认 1（`IMVSGrayMatchModuVACs.decompiled.cs:414-424,1052`） | metric | 0→ignore_global / 1→use_polarity `:381-394`；运行期不一致报需重训 `:322-345` | 绿* |
| `MinScore` / `MaxMatchNum` / `MaxOverlap` | `IMVSGrayMatchModuVACs.decompiled.cs:1045-1049` | minScore / numMatches / maxOverlap | 原样传 `:285-286`，范围校验 `:263-274` | 绿* |
| `EndPyramidLevel` | 0–8，默认 8（`:1054`） | numLevels（两值 `[模型层,结束层]`） | `BuildFindLevels :396-422`，0→单值 0 | 绿* |
| `TimeOut` | 默认 10000（`:1053`） | 无 find 形参 → `SetNccModelParam(id,"timeout",ms)` | `ApplyTimeOut :425-431` | 绿*（承载方式不同；支持性待实测） |
| `FixPointX/Y` | 模板基准点（像素，0=未设） | 无直接形参 → `SetNccModelOrigin` | `CreateNccPattern :254-259` → `HalconNccMatchModel.cs:159-174`；框中心偏移 `:176-182` | 绿*（偏移口径仅本仓注释，头文件缺 → 证据不足） |
| 结果 row/col/angle/score | 匹配点/匹配框中心原厂分两个量（本仓注释 `:31`） | 出参 row/column/angle/score | 角度弧度转度 `:297`；容器存偏移 `:455-466` | 绿*（头文件缺，量名对照证据不足） |

序列化/反序列化：`SerializeNccModel` / `CreateSerializedItemPtr` `:469+`；容器魔数 `SEVNCC01` `:36`。模型字节与原厂不互通（闭口文档 `:425`），按用户口径允许。

## C. SevSolution 带*与证据不足项补证

| 项 | 新证据 | 结论 |
|---|---|---|
| MarkModified | 找到写标记 API：`VM.PlatformSDKCS.Audit/SolutionManager.cs:673-676`、`ServerSDKAPI.cs:1522-1524`、`NativeMethods.cs:419`；本仓命令号 1080 见 `framework/.../Transport/SevPlatformClient.cs:173-176` | **部分转绿***：API 与原厂命令号证实；**置位方（服务端在每次改动时置位的调用点）仍未找到**——全库 grep `SetSolModifyFlag` 无客户端调用者，native `05962_1806a6c80:52-53` 文件不在证据库 → 策略仍缺行号，保留黄 |
| NextProcedureId | 原生段：`PlatformManager/02017_1805f8300.c:28`（`*param_5=10999` 根）、`:32-33`（type==1 且 `param_4-10000U<999` → 10000–10998）、`:34` 查节点；`VmSolution.cs:3827` 上界 10999 | **绿***（ID 段与根 ID 证实）。「最小空闲/删后复用」策略仍无原生分配循环行号 → 策略部分保留黄 |
| ExportCustomData / `V440VarData` | 对 `E:\逆向证据库` 的 `工具反编译`、`原生逆向`、`文档证据` 三处逐一 grep `V440VarData`：**零命中** | **保持黄**。仍需原厂方案文件 13000 块样例或原生写段代码 |
| NextGroupId | 原生段：`PlatformManager/01349_18058fb60.c:27-30`（type 0x14、合法 `param_3-21000U<999`、越界报错）、`02017_1805f8300.c:92-94`（type==0x14 且 `param_4-21000U<999`）、`01573_1805a5240.c:23,38`（遍历 21000..21998）、`01576_1805a57a0.c:37-39`（落入该段则 type=0x14）、`02922_18069a3d0.c:53` | **绿***（ID 段证实，原生上界 21000+998=**21998**）。本仓常量 `SevSolution.cs:149-151` / `SevEngineWorld.cs:175,220` 用 21999 上界，差 1，建议收敛。分配策略仍无行号 → 策略保留黄 |
| NextNameIn | 找到原生「按节点 ID 生成名称」：`PlatformManager/01317_18058b990.c:109,127`、`01724_1805bc0f0.c:428-442,453-462`（`_snprintf(&UNK_1807ca560, id)`）；但格式串 `UNK_1807ca560` 内容未取得，未找到「基础名+最小空闲序号」循环；且 `NextNameIn` 全仓**无调用点**（仅 `SevSolution.cs:211` 定义） | **保持黄**（命名序号策略无证据）。建议删除或标「本产品新增未使用」；若要转绿需补格式串内容与服务端命名分配函数 |
| IsTransientParam / SetRuntimeBinaryParamValue | 未取得新的独立行号 | 维持原判（部分自述，带*） |
| ClearModified / IsModified | 读侧 `VmSolution.cs:2570`、`SolutionManager.cs:657-666` 已足；写侧同 MarkModified | 保持原判 |

### 补证后仍需的证据清单
1. 服务端 `SM_SetSolModifyFlag`（1080）/ `IMVS_SetSolModifyFlag` 的**调用点**原生行号（不是 API 声明）。
2. 流程/组/模块 ID「最小空闲、删后复用」的原生分配循环行号；并核对组上界 21998 vs 21999。
3. `UNK_1807ca560` 格式串内容与服务端命名序号分配函数。
4. 原厂 SDK `Includes/Algorithms/*.h`（IVmFastFeatureMatch / IVmHPFeatureMatch / GrayPatMatchV2Cpp）与 `PatCreateCSharp.dll` 反编译件，用于完成头文件级逐参数核对。
5. 方案文件 13000 块 `V440VarData` 段样例或原生写入代码。
