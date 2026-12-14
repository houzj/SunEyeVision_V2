# 消费层声明层盘点 — 队员 B（剩余 9 族，58 项）

> 真源：`docs/05-框架架构/2026/12/12/消费层举证清单-20261212-013726.md` §2；状态证据：`.builds/audit/module-packages.csv`；改名依据：`utilities/verify-module-packages.ps1:28-37`。只读盘点，未改产品码、未改清单正文。

## 口径与结论

- 清单 §2 实际列出本范围 **58 项**（逻辑19 / 计算13 / 组合拆分6 / 颜色5 / 图像生成拟合4 / 识别2 / 采集光源4 / 通信4 / 全局1），与任务描述「约58项」一致；队员A的71项不重复。
- CSV `identical` = 4 个 key XML（`{N}.xml`/`{N}Algorithm.xml`/`{N}AlgorithmTab.xml`/`{N}Display.xml`）按 BOM/换行/脚本命名空间归一后哈希逐字一致（`verify-module-packages.ps1:39-58,95-110`）。本次另做**全量 XML 文件集**比对（原厂 `C:/Program Files/VisionMaster4.4.0/Applications/Module(sp)/x64/<族>/<包>/` vs 本仓 `modules/<族>/<包>/`），不只查 4 个 key 文件。
- 声明状态合计：**逐字一致 55 / 改名一致 1（ImageSource）/ 有意适配 2（ShellModule、PyShellModule）/ 自建-需核 0 / 缺声明包 0**。58 项均有 `ToolItemInfo.xml`，无缺声明包。
- **UI 相关声明文件仅 2 处内容差异**：`ShellModuleAlgorithm.xml`、`PyShellModuleAlgorithm.xml` 均新增 `<ParamItem><Name>ScriptRefrence</Name>`（原厂为空表），属自建脚本宿主为读取默认值所做有意适配，非迁移遗漏。
- **唯一需核项**：`DataRecordModule` 缺原厂 `DataRecordConfig.ini`（`MaxDataNum=1000`），本仓 `tools/SunEyeVision.Tool.DataRecordModule/DataRecordModuleModule.cs:22` 写死 `MaxRowCount=32`；为行为偏差，非 UI 声明偏差。

### 注1：全量 XML 比对发现的「缺文件」为何不判 UI/声明缺口

原厂包内 `*Cs.xml`、`*ModuleControl.xml` 均为 `<doc><assembly>` **代码侧 API 文档 XML**（示例：`DataRecordModuleControl.xml` 全篇为 `<member name="T:Apps.XmlParser...">`），`utilities/migrate/Import-DeclarationPackage.ps1:23` 明确「参数对象资源（*Cs.xml）与 dll 同属代码侧，随 Import-ManagedPanel 处理」。故这类文件缺失**不影响参数页渲染**，表内仅作事实记录、判「不需修」。原厂 `IfModule/IfBranchModuleCs.xml` 经 SHA256 核实与 `IfModule` 无关，是原厂把 `IfBranchModule` 文档误放的遗留副本，本仓 `modules/Logic/IfBranchModule/IfBranchModuleCs.xml` 已含同一文件。

### 注2：参数名静态核查

对 58 个 `tools/SunEyeVision.Tool.*` 做了「代码读取键 vs 声明 XML 名称集合」扫描。命中的 `DataCount/DeleteIO/varN/typeN`（DataRecord）、`UpdateIOData`（GraphicsSet）、`SetShellContent`（Shell）、`GetAllExecutePic/ImageNumber/ImagePathN`（ImageSource）、`ExternRoiType`（ColorExtract）、`var0`（Calculator）均为**控件写入的动态/命令键或动态 IO 子字段**，原厂声明 XML 同样不列这些键（在 x64 原厂包全目录 grep 零命中），不是声明层遗漏。`ScriptRefrence` 已由本仓 `Algorithm.xml` 显式声明（`modules/Logic/ShellModule/ShellModuleAlgorithm.xml:7`、`modules/Logic/PyShellModule/PyShellModuleAlgorithm.xml:7`），并有代码消费证据（`framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/ShellScriptVarItem.cs`、`docs/collaboration/handoff/层间接缝对照取证-20261211.md:16`）。**未发现「算法里有、声明里没有」的真实声明缺口。**

---

## 一、逻辑与流程控制族（19 项）

| 工具 | 族 | 声明层状态 | 证据(哈希/CSV行) | 迁移缺口(具体文件/参数名) | 是否需修 |
|---|---|---|---|---|---|
| AndModule | 逻辑与流程控制 | 迁移-逐字一致 | CSV:4 identical；4 key XML 哈希同原厂 | 无 | 否 |
| BranchModule_STD | 逻辑与流程控制 | 迁移-逐字一致 | CSV:5 identical | 无 | 否 |
| BranchStringCpmL | 逻辑与流程控制 | 迁移-逐字一致 | CSV:6 identical | 无 | 否 |
| DataClassificationModule | 逻辑与流程控制 | 迁移-逐字一致 | CSV:13 identical | 无 | 否 |
| DataFilterModule | 逻辑与流程控制 | 迁移-逐字一致 | CSV:14 identical | 无 | 否 |
| DataRecordModule | 逻辑与流程控制 | 迁移-逐字一致 | CSV:15 identical（4 key XML 全同） | **缺 `DataRecordConfig.ini`（原厂 `MaxDataNum=1000`，范围500–100000）**；本仓 `DataRecordModuleModule.cs:22` `MaxRowCount=32`，:118 超32抛异常；另缺代码侧文档 `DataRecordModuleControl.xml` | **需核（非UI行为偏差）** |
| DataSetModule | 逻辑与流程控制 | 迁移-逐字一致 | CSV:16 identical | 无（动态键 `DataCount/varN/typeN` 原厂亦未在声明 XML 列出） | 否 |
| DataSortModule | 逻辑与流程控制 | 迁移-逐字一致 | CSV:17 identical | 无 | 否 |
| FormatModule | 逻辑与流程控制 | 迁移-逐字一致 | CSV:18 identical | 无 | 否 |
| GraphicsSetModule | 逻辑与流程控制 | 迁移-逐字一致 | CSV:22 identical | 代码侧文档 `GraphicsSetModuleCs.xml:69` `VM.Core.VmModule`→`SunEyeVision.Core.SevModule`（归一化 sha 原 `b3463609…` / 本 `8e17a02c…`），属允许改名；动态键 `UpdateIOData` 非声明缺口 | 否 |
| IfBranchModule | 逻辑与流程控制 | 迁移-逐字一致 | CSV:23 identical | 无 | 否 |
| IfModule | 逻辑与流程控制 | 迁移-逐字一致 | CSV:24 identical | 代码侧文档 `IfModuleCs.xml:107` `VM.PlatformSDKCS.ParamItem`→`SunEyeVision.PlatformSDKCS.ParamItem`（原 `eafe539b…` / 本 `320320e9…`，允许改名）；缺原厂误放的 `IfBranchModuleCs.xml`（已在本仓 IfBranchModule 包内，哈希相同） | 否 |
| PointSetMODU_STD | 逻辑与流程控制 | 迁移-逐字一致 | CSV:121 identical | 无 | 否 |
| PyShellModule | 逻辑与流程控制 | **有意适配** | CSV:2 content-diff；`PyShellModuleAlgorithm.xml` 归一 sha 原 `c82a2cea…` / 本 `d0c0138e…` | 唯一文件差异：`:7` 新增 `ScriptRefrence` 默认值项（原厂空表），供 C# 脚本宿主开窗读参；另代码侧文档 `PyShellModuleCs.xml` 改写为本仓命名空间（原 `77f42cc2…` / 本 `dc1d4a7b…`，:7/:22），非声明层 | 否（已取证） |
| SaveTextModule | 逻辑与流程控制 | 迁移-逐字一致 | CSV:125 identical | 无 | 否 |
| ShellModule | 逻辑与流程控制 | **有意适配** | CSV:3 content-diff；`ShellModuleAlgorithm.xml` 归一 sha 原 `c82a2cea…` / 本 `d0c0138e…` | 唯一 key XML 差异：`:7` 新增 `ScriptRefrence` 项（原厂空表）；另缺原厂脚本宿主模板/配置 `ShellCodeFile.cs`/`ScriptDemo.cs`/`Shell.txt`/`ShellConfig.ini`/`LogHelper.config`/`Apps.BaseLog.config`/`*.dll.config`，由自建 C# 宿主替代，非参数页声明 | 否（已取证） |
| StringCompareModule | 逻辑与流程控制 | 迁移-逐字一致 | CSV:130 identical | 无 | 否 |
| TimeStatisticModule | 逻辑与流程控制 | 迁移-逐字一致 | CSV:131 identical | 无 | 否 |
| TriggerModule | 逻辑与流程控制 | 迁移-逐字一致 | CSV:132 identical | 无 | 否 |

族小计（19）：逐字一致 17 / 改名一致 0 / 有意适配 2 / 自建-需核 0 / 缺声明包 0；需核 1（DataRecordModule，非 UI）。

## 二、计算与坐标变换族（13 项）

| 工具 | 族 | 声明层状态 | 证据(哈希/CSV行) | 迁移缺口(具体文件/参数名) | 是否需修 |
|---|---|---|---|---|---|
| Calculator | 计算与坐标变换 | 迁移-逐字一致 | CSV:7 identical（CalculatorModule） | 无；`var0` 为动态变量键，原厂声明亦不列 | 否 |
| CalibTransform | 计算与坐标变换 | 迁移-逐字一致 | CSV:39 identical | 无 | 否 |
| ColorImageGeneration | 计算与坐标变换 | 迁移-逐字一致 | CSV:49 identical | 缺代码侧文档 `IMVSColorImageGenerationModuCs.xml`（见注1） | 否 |
| CoordinateTransform | 计算与坐标变换 | 迁移-逐字一致 | CSV:10 identical | 无 | 否 |
| DataAssemble | 计算与坐标变换 | 迁移-逐字一致 | CSV:12 identical | 无 | 否 |
| LineAlign | 计算与坐标变换 | 迁移-逐字一致 | CSV:89 identical | 无 | 否 |
| MultiPointAlign | 计算与坐标变换 | 迁移-逐字一致 | CSV:101 identical | 无 | 否 |
| RotateCalculate | 计算与坐标变换 | 迁移-逐字一致 | CSV:113 identical | 无 | 否 |
| ScaleTransform | 计算与坐标变换 | 迁移-逐字一致 | CSV:114 identical | 无 | 否 |
| SinglePointAlign | 计算与坐标变换 | 迁移-逐字一致 | CSV:116 identical | 无 | 否 |
| SinglePointGrab | 计算与坐标变换 | 迁移-逐字一致 | CSV:127 identical | 无 | 否 |
| SinglePointMapAlign | 计算与坐标变换 | 迁移-逐字一致 | CSV:128 identical | 无 | 否 |
| SinglePointRectify | 计算与坐标变换 | 迁移-逐字一致 | CSV:129 identical | 无 | 否 |

族小计（13）：逐字一致 13 / 改名一致 0 / 有意适配 0 / 自建-需核 0 / 缺声明包 0；需修 0。

## 三、组合拆分族（6 项）

| 工具 | 族 | 声明层状态 | 证据(哈希/CSV行) | 迁移缺口(具体文件/参数名) | 是否需修 |
|---|---|---|---|---|---|
| Array2dCorrect | 组合拆分 | 迁移-逐字一致 | CSV:27 identical | 缺代码侧文档 `IMVS2dArrayCorrectModuCs.xml`（见注1） | 否 |
| BoxFilter | 组合拆分 | 迁移-逐字一致 | CSV:35 identical | 缺代码侧文档 `IMVSBoxFilterModuleCs.xml`（见注1） | 否 |
| BoxMerge | 组合拆分 | 迁移-逐字一致 | CSV:36 identical | 缺代码侧文档 `IMVSBoxMergeModuCs.xml`（见注1） | 否 |
| BoxOverlapCalculation | 组合拆分 | 迁移-逐字一致 | CSV:37 identical | 缺代码侧文档 `IMVSBoxOverlapCalculationModuCs.xml`（见注1） | 否 |
| DivideImage | 组合拆分 | 迁移-逐字一致 | CSV:55 identical | 缺代码侧文档 `IMVSDivideImageModuCs.xml`（见注1） | 否 |
| MultiLabelFilter | 组合拆分 | 迁移-逐字一致 | CSV:99 identical | 缺代码侧文档 `IMVSMultiLabelFilterModuCs.xml`（见注1） | 否 |

族小计（6）：逐字一致 6 / 其余 0；需修 0。

## 四、颜色处理族（5 项）

| 工具 | 族 | 声明层状态 | 证据(哈希/CSV行) | 迁移缺口(具体文件/参数名) | 是否需修 |
|---|---|---|---|---|---|
| ColorExtract | 颜色处理 | 迁移-逐字一致 | CSV:48 identical | 缺代码侧文档 `IMVSColorExtractModuCs.xml`（见注1）；`ExternRoiType` 为控件写入二进制键，原厂声明亦不列 | 否 |
| ColorMeasure | 颜色处理 | 迁移-逐字一致 | CSV:50 identical | 缺代码侧文档 `IMVSColorMeasureModuCs.xml`（见注1） | 否 |
| ColorRecognition | 颜色处理 | 迁移-逐字一致 | CSV:51 identical | 无（清单红=算法主线拒绝执行，不属声明层） | 否 |
| ColorSegment | 颜色处理 | 迁移-逐字一致 | CSV:52 identical | 无 | 否 |
| ColorTransform | 颜色处理 | 迁移-逐字一致 | CSV:53 identical | 缺代码侧文档 `IMVSColorTransformModuCs.xml`（见注1） | 否 |

族小计（5）：逐字一致 5 / 其余 0；需修 0。

## 五、图像生成与拟合族（4 项）

| 工具 | 族 | 声明层状态 | 证据(哈希/CSV行) | 迁移缺口(具体文件/参数名) | 是否需修 |
|---|---|---|---|---|---|
| CircleFit | 图像生成与拟合 | 迁移-逐字一致 | CSV:47 identical | 缺代码侧文档 `IMVSCircleFitModuCs.xml`（见注1） | 否 |
| EllipseFit | 图像生成与拟合 | 迁移-逐字一致 | CSV:64 identical | 缺代码侧文档 `IMVSEllipseFitModuCs.xml`（见注1） | 否 |
| GeometryCreate | 图像生成与拟合 | 迁移-逐字一致 | CSV:19 identical | 无 | 否 |
| LineFit | 图像生成与拟合 | 迁移-逐字一致 | CSV:94 identical | 缺代码侧文档 `IMVSLineFitModuCs.xml`（见注1） | 否 |

族小计（4）：逐字一致 4 / 其余 0；需修 0。

## 六、识别族（2 项）

| 工具 | 族 | 声明层状态 | 证据(哈希/CSV行) | 迁移缺口(具体文件/参数名) | 是否需修 |
|---|---|---|---|---|---|
| Bcr | 识别 | 迁移-逐字一致 | CSV:31 identical | 无 | 否 |
| Bcr2d | 识别 | 迁移-逐字一致 | CSV:28 identical | 无 | 否 |

族小计（2）：逐字一致 2 / 其余 0；需修 0。

## 七、采集与光源族（4 项）

| 工具 | 族 | 声明层状态 | 证据(哈希/CSV行) | 迁移缺口(具体文件/参数名) | 是否需修 |
|---|---|---|---|---|---|
| ImageBuffer | 采集与光源 | 迁移-逐字一致 | CSV:25 identical | 无 | 否 |
| ImageSource | 采集与光源 | **迁移-改名一致** | CSV:26 identical；`verify-module-packages.ps1:34` `ImageSource→ImageSourceModule` | 无（现目录/文件已是原厂名 `ImageSourceModule`，4 key XML 哈希同原厂）；`GetAllExecutePic/ImageNumber/ImagePathN` 为控件写回键，非声明缺口 | 否 |
| LightModule | 采集与光源 | 迁移-逐字一致 | CSV:120 identical | 缺代码侧文档 `LightModuleCs.xml`（见注1） | 否 |
| SaveImage | 采集与光源 | 迁移-逐字一致 | CSV:124 identical | 缺代码侧文档 `SaveImageCs.xml`（见注1） | 否 |

族小计（4）：逐字一致 3 / 改名一致 1 / 其余 0；需修 0。

## 八、通信族（4 项）

| 工具 | 族 | 声明层状态 | 证据(哈希/CSV行) | 迁移缺口(具体文件/参数名) | 是否需修 |
|---|---|---|---|---|---|
| CameraIO | 通信 | 迁移-逐字一致 | CSV:8 identical | 无 | 否 |
| DataAnalysis | 通信 | 迁移-逐字一致 | CSV:11 identical | 无 | 否 |
| ReadDatas | 通信 | 迁移-逐字一致 | CSV:123 identical | 无 | 否 |
| SendDatas | 通信 | 迁移-逐字一致 | CSV:126 identical | 无 | 否 |

族小计（4）：逐字一致 4 / 其余 0；需修 0。

## 九、全局与系统族（1 项）

| 工具 | 族 | 声明层状态 | 证据(哈希/CSV行) | 迁移缺口(具体文件/参数名) | 是否需修 |
|---|---|---|---|---|---|
| GlobalVariableModule | 全局与系统 | 迁移-逐字一致 | CSV:21 identical | 无 | 否 |

族小计（1）：逐字一致 1 / 其余 0；需修 0。

---

## 总计（58 项）

| 声明层状态 | 数量 |
|---|---|
| 迁移-逐字一致 | 55 |
| 迁移-改名一致 | 1（ImageSource） |
| 有意适配 | 2（ShellModule、PyShellModule） |
| 自建-需核 | 0 |
| 缺声明包 | 0 |

## 所有需修项（单列）

| # | 工具 | 具体问题 | 证据 | 建议 | 优先级 |
|---|---|---|---|---|---|
| 1 | DataRecordModule | 原厂声明包内 `DataRecordConfig.ini` 缺失；原厂上限 `MaxDataNum=1000`（注释范围 500–100000），本仓代码上限 32，超过即抛异常——同类工具中唯一可定位的行为偏差 | 原厂 `Module(sp)/x64/Logic/DataRecordModule/DataRecordConfig.ini`；本仓 `modules/Logic/DataRecordModule/` 无此文件；`tools/SunEyeVision.Tool.DataRecordModule/DataRecordModuleModule.cs:22,118-120` | 核实 32 是否为有意裁剪；若无依据，按原厂 1000 对齐或把上限做成可配置；**不影响参数页 UI** | 中（非 UI） |

> 除上项外，本范围 **无 UI 相关迁移缺口**：56 项 4 个 key XML 与原厂归一化哈希逐字相同；2 项 content-diff 均为自建脚本宿主新增 `ScriptRefrence`，有注释与接缝文档支撑，不判遗漏。

## 范围外说明（不计入本表缺口）

- CSV 30 项 `missing-package`（`ImageAcquisitionModule`/`LightControl`/`LocalVariableModule`/`SolutionModule`/`IMVSOcrModu` 等）均为原厂有、本仓未做工具，不在清单 §2 的 129 项内；与本范围 58 项无对应，不判「缺声明包」。
- CSV:163-165 的 3 项 `not-original` 中 `IMVSGrayMatchModu`/`IMVSMarkInspModu` 属队员A范围，`Module` 为顶层目录误命中；本范围 58 项无 not-original。
- 全量 XML 比对发现的代码侧文档 XML 缺失共 17 个文件（15 个 `*Cs.xml`、`DataRecordModuleControl.xml`、`IfBranchModuleCs.xml` 遗留副本；`DataRecordConfig.ini` 另计），均按注1/需修项处理，不另列「需修」。

## 差异文件完整归一化 SHA256（供复核）

| 文件 | 原厂 | 本仓 |
|---|---|---|
| `Logic/ShellModule/ShellModuleAlgorithm.xml` | `c82a2cea197be02d2b1fb21a5964fc9359493e7c711f17de879be4ce5010b9eb` | `d0c0138e5eabff0a9760be263c425dee19604b468173b74e116eb6c031cd5ccc` |
| `Logic/PyShellModule/PyShellModuleAlgorithm.xml` | `c82a2cea197be02d2b1fb21a5964fc9359493e7c711f17de879be4ce5010b9eb` | `d0c0138e5eabff0a9760be263c425dee19604b468173b74e116eb6c031cd5ccc` |
| `Logic/PyShellModule/PyShellModuleCs.xml` | `77f42cc2b2c4245d7a085de51995f8d7d21dc841bf6fdb45fb90310cac7b1247` | `dc1d4a7bb1c63c0b5066e94838882f5d77b558418ccde34b96c616ff39d02348` |
| `Logic/GraphicsSetModule/GraphicsSetModuleCs.xml` | `b3463609721aa04951a674ffc0fad4bde9ed9691ea918f1da7430e22aeade551` | `8e17a02c4c006a594e1034755ab778ba7ce6decafc61745c6388379d94196361` |
| `Logic/IfModule/IfModuleCs.xml` | `eafe539bb6ac8e392524b8f9f1e14449e24f4cac9ce3de4752cb3e9fde95b68f` | `320320e9e86884a2394d6d44aebf41d7d7f73c11a97e2806a753295b05d34887` |
