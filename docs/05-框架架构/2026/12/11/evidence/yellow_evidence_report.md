# 黄项 Y2-Y9 取证报告（只读取证，不改码）

- 取证口径：统一库 `E:\逆向证据库\`（analysis 主库、原生逆向分区）→ 主线 `.testdata\rea\` + `docs/07-工具逆向/` → 外部工作区 `D:\MyWork\Rea逆向\`（仅在统一库/主线不足时使用，已注明）。
- 三分结论定义：**已证实**＝有原厂行号级证据且与本仓一一对应；**推断**＝有间接证据/同族证据，缺直接行号；**未确认**＝查遍上述目录仍缺关键证据。
- 重要通用发现（影响 Y3/Y9）：此前 controls 审计 `.workbuddy/_xaml_forensic.py` 的别名映射只覆盖 `Sev→Vm`，**漏掉原厂的 `Hik*` 前缀**（原厂 ImageView 族 basename 为 `hik*.xaml`）。本次补齐该别名后，大量“无同名件”实为改名件。原厂 basename 索引存 `.tmp/y3_orig_names.txt`（796 项，来自 `control-appearance-baml-fullinstall-20261027/decoded/`）。

---

## Y2 XmlParser/PlatformSDKCS/controls XAML 全量 diff —— **已证实**（无未解释真实差异）

核验三份 audit json，结论与主对话 17:24 一致；所谓“真实差异”逐项归零或归因红项（另案 R）。

| 块 | 审计文件 | 统计 | 核验结论 |
|---|---|---|---|
| Core | `.workbuddy/audit_core_full.json:1`（total=71, zero=66） | 5 个“real_diff”文件 | 已证实：5 项全为改名噪声（见下），**实际 71/71 归一后一致** |
| XmlParser | `.workbuddy/xmlparser_diff_verdict.md:3-14` | 239→308，补归一 0 真实 | 已证实：红0/黄0，绿50/绿*19 |
| PlatformSDK | `.workbuddy/audit_platformsdk_diff_report.md:9-12` | 151 同名、132 零差、强归一 6 真实 | 已证实：6 项归因为红项①②③（InputItem/CollectionManager/ImvsSdkDefine），非黄 |
| controls | `.workbuddy/audit_controls_xaml_full.md:11-18` | 778 总数，绿326/绿*379/黄73 | 已证实（黄项另见 Y3/Y9） |

Core 5 项逐行归因（`.workbuddy/audit_core_full.json` samples）：
- `DynamicInput.cs`：原厂 `using VmExternalCall.Common;` / `VmException` → 本仓 `HikExternalCall.Common` / `VmCoreException`（绿*，命名空间+异常类改名）。
- `DynamicOutput.cs`：`VmException(-536870911)` → `VmCoreException`（绿*）。
- `IMVSGroup.cs`：`IVMGroup`→`IVmGroup`、`vmModuleDataInfo`→`sevModuleDataInfo`、`$"{...}"`→字符串拼接（绿*）。
- `ModuleParam.cs` / `UserData.cs`：`string.Format("{0}{1}{2}")`→`+` 拼接，`GetVmException`→`GetSevException`（绿/绿*，语义等价）。
- 结论：**Core 可从黄转绿/绿\***；PlatformSDK 6 项属红项不属黄；controls 黄项按 Y3/Y9 处理。

## Y3 26 个 XAML 无原厂同名件 —— **已证实（改名件）+ 推断（本产品新增）**

在 `control-appearance-baml-fullinstall-20261027/decoded/`（796 basename）+ `control-appearance-baml-20261026/` + `...-uncovered/` 全库检索。**Sev→Hik 别名是本轮关键补证**；归一化相似度实测 0.79–0.96，行数一一对应：

| 本仓件（黄） | 原厂别名件（hash 目录） | 行号/行数 | 相似度 | 结论 |
|---|---|---|---|---|
| `MartrixCircleBackControl.xaml` | `6b18a362…/matrixcirclebackcontrol.xaml`（原厂拼写正确） | 47/47 | 0.958 | 已证实·改名（拼写） |
| `GloablTriggleConfigUI.xaml` | `5191bf92…/globaltriggerconfigui.xaml` | 25/25 | 0.923 | 已证实·改名（拼写） |
| `SevImageView.xaml` | `8342aaec…/hikimageview.xaml` | 220/220 | 0.932 | 已证实·改名 |
| `UILogManager.xaml` | `73bec06b…/logmanager.xaml` | 94/94 | 0.957 | 已证实·改名 |
| `EdgePairPatMatchConfigPanel.xaml` | `50cf717b…/edgepatmatchconfigpanel.xaml` | 54/54 | 0.796 | 已证实·改名 |
| `SevQuadraCover.xaml` | `38a6ea36…/hikquadruplecover.xaml` | 7/7 | 0.857 | 已证实·改名 |
| `SevMessageBox/CheckBox/Histogram/HistogramSingle` → | `hikmessagebox/hikcheckbox/hikhistogram/hikhistogramsingle.xaml`（存在） | — | — | 已证实·改名 |
| `SevCircleArc/Caliper/Measure, Cover/Circle/Circle2/Hollow, Cross, Cruciform, DoubleCover, IndexPoint, Line, LineCaliper, Paster, Path, Point, Polygon, ShowCross, XY`（PcUi 24 项主体） → | 对应 `hik*.xaml` 全部存在（`grep -i "^hik" .tmp/y3_orig_names.txt` 得 27 项） | — | — | 已证实·改名 |
| `ColorStyle1/2/3.xaml` → | `colorstyle.xaml`（单件拆分） | — | 推断·品牌拆分 |
| `luna.*/royale.normalcolor.xaml` → | `aero.normalcolor.xaml`/`aero2.normalcolor.xaml` 等 WPF 标准主题族 | — | 推断·主题换肤 |
| `BrandLogo/GuideBranding/DefaultDesign/DefaultSubDesign/DicEvent/App.Config/RelatioData/ColorRangeScrollView.xaml` | 三套 BAML + decompiled 全库无别名 | — | 推断·本产品新增（品牌/配置件），无原厂能力承担者 |
| `ParamTemplates.Branch/Comm/DataSortClassify/FormatSaveText/GraphicsPoint/Shell.xaml`（6） | 见 `.workbuddy/audit_controls_xaml_full.md:36-50` | — | 红 R1 自研分叉，**不是黄**，勿放行 |

## Y4 framework 基础设施 120+ 项无原厂件 —— **部分推断，部分未确认**

- 本仓计数：`framework/SunEyeVision.AppInterface` 43、`Framework.Container` 258、`Util` 114、`Utility` 83、`Data` 125（`.cs` 非 obj）。
- `AppInterface` 43 接口（`IAccessMode.cs`/`ICanTriggerExecute.cs`/`IGetResultValue.cs`/`ISelectable.cs` 等）在 `decompiled/` 26 子集按 `interface I…` 声明检索 **零命中**。
- `Framework.Container`：`UnityContainer.cs:11-25` 明示 `SunEyeVision.Framework.Container.*` 为完整 Unity IoC 容器移植（第三方 Unity 开源实现），原厂 decompiled 与 `工具反编译/` 均无同名类 → **推断：第三方容器移植，非迁移缺件**。
- `Util/Utility/Data`：属本仓公共基础层，`decompiled/VM.Core`(114)/`VM.Controls`(289) 中无同名文件。
- 判定：**已证实**（Container 第三方来源）+ **推断**（接口/工具类为本产品抽象层，非原厂件）；**未确认**＝AppInterface 43 接口与 Util/Utility/Data 113 件缺“原厂承担者”逐项行号，需人工裁决是按本产品新增放行还是逐项补 decompiled 件。查遍目录：统一库 26 decompiled 子集、`工具反编译/ToolPackages`、`原生逆向/exports-ledger.tsv` 均无。

## Y5 算法头文件级证据 —— **未确认（头文件本身全库缺失）**

- 三处目录全查：统一库 `analysis/`（无 `Includes/Algorithms/*.h`，`find -name "*.h"` 仅命中 ghidra 自身 class）、主线 `.testdata/rea/`、外部 `D:\MyWork\Rea逆向\`（26 个 .h 均为 DistortionProbe trace 头，无算法 SDK 头）→ **SDK Includes/Algorithms/*.h 不存在于任何可达证据库**。
- 现有替代证据（行号齐全，来源于 decompiled 参数声明 + 闭口文档 + HALCON XML）：
  - `utilities/_core_algorithm_forensics.md:39,57`：`Polarity` No=0/Yes=1 原厂 `FastFeatureMatchParam.cs:13-23`；2/3 来自轮廓 XML（闭口文档 `:329`），头文件缺 → **未确认（2/3）**，0/1 已证实。
  - `utilities/_core_algorithm_forensics.md:58`：`contrast` Manual 低阈值原厂不外露，属部分对齐 → **未确认**。
  - `utilities/_core_algorithm_forensics.md:64`：`FixPoint` 参考点“匹配中心”可手改，逐项对照未完成（闭口文档 `:427`）→ **未确认**；`:79` Ncc `FixPointX/Y` 偏移口径仅本仓注释。
  - `docs/collaboration/acceptance/直线查找-原厂取证与开工预检-20261206-112100.html:84,173,191`：EdgePolarity 1黑→白/2白→黑/3任意，原厂 Enumeration(74) 逐值行号齐全 → 该工具极性已证实（不依赖头文件）。
- 结论：**需人工裁决**——裁决“闭口文档 + decompiled 声明已足”即可闭口；否则 Polarity 2/3、FixPoint、contrast Manual 三项头文件证据确实缺失，无法自行补齐。R2/R3 由另一队员处理，本项只补头文件证据、不改码。

## Y6 SevSolution 8 项 —— **已证实（原生补证到位），含 1 行明确修正记录**

原生证据 `E:\逆向证据库\原生逆向\PlatformManager\02017_1805f8300_FUN_1805f8300.c`：
- `:28` `*param_5 = 10999`（流程段上界返回）；`:33` `param_4 - 10000U < 999` → 流程段 **10000–10998**（上界 10999 开区间）。
- `:93` `param_4 - 21000U < 999` → 普通组段 **21000–21998**：**组 ID 真实上界是 21998，21999 为开区间哨兵**。本仓 `SevSolution.cs:151`/`CModuleParamBase.cs:14`/`ImvsSdkDefine.cs:14228` 用 `21999`、`SevEngineWorld.cs:220` 用 `id <= 21999` → **上界 21999→21998 为 1 行明确修正**（按任务边界仅记录，不改码）。
- `:151-152` `param_4 - 0x18a88U < 4000`（0x18a88=101000）→ 命名段 101000–104999，`*param_5 = 100000`（NextNameIn 命名序号区间原生证据）。
- 与 `utilities/_sev_member_verdict.md:40-59` 交叉：MarkModified 置位方（服务端原生，读侧 VmSolution.cs:2570）、V440VarData（全库 grep 无命中，`:71` 记录为自述）→ 该项仍 **未确认**。
- 结论：NextGroupId/区间、NextNameIn 区间、流程上界 **已证实**；V440VarData 段名 **未确认**；上界修正待主对话回填（不改码）。

## Y7 1013 命令号 / 两个 native 函数体 / RelateIO —— **部分已证实，部分未确认**

- 1013 = `0x3f5`：原生分发 `PlatformManager/02119_180602df0_FUN_180602df0.c:3402` 有 `case 0x3f5` 分支（含 `FUN_1805a7250`/`FUN_1805a8000` 调用链），即命令号在 native 侧确有处理 → **已证实**。
- 符号存在：`原生逆向/iMVS-6000PlatformSDK/functions.tsv:5256-5261`（`IMVS_PF_RegisterResultCallBack` 及 `_U/_V30/_V32` 家族，@0x1806424b0 等）、`:5325`（`IMVS_SubscribeResultEx` @0x1806462c0）、`:1015`（序号 1013 → `180100160 FUN_180100160`）。
- 函数体：`iMVS-6000PlatformSDK/` 仅 26 个反编译 .c，`find *RegisterResultCallBack*.c` / `*SubscribeResultEx*.c` **零命中** → 两个 SDK 导出函数体 **未确认**（只有符号/账本，无反编译体）。但回调注册链有体：`PlatformManager/02970_1806a0180_PF_M_SetRunResultCallback.c:9-24`（`FUN_18063c2a0` 注册回调）、`02969_PF_M_SetMsgCallback.c:8-23`、`02975_PF_M_SetReportModuleDataCallback.c:8-23`；`ModuleFrame/05803_1801dea30 / 05804_1801deb50` 与 `PlatformManager/05803_1807547f0 / 05804_1807548a0` 为 Subscribe/UnSubscribe 服务端体。
- RelateIO：`原生逆向/exports-ledger.tsv:117-122,189-190,198,212-213` 逐条给出“等价/不适用”裁决，本仓承担者为 `framework/SunEyeVision.Core/Sev.Core/SevIO.cs`（`RelateIO`）、`SevCorePlatformBackend.cs`、`SevEngineWorld.cs`、`SevSolutionFileStore.cs` → **已证实（能力承担者）**；服务端关系表原生实现体未在 `ModuleFrame/` 反编译中定位到独立“关系表”结构 → **推断**。
- 未确认项缺什么：`IMVS_PF_RegisterResultCallBack` / `IMVS_SubscribeResultEx` 在 0x1806424b0 / 0x1806462c0 的反编译 C 体（当前统一库只导出 26 个 SDK 函数，需补导出或外部反编译）。

## Y8 ShellScriptVarItem.cs 2092 行 —— **已证实（原厂件在别处，本仓为空壳别名 + 自研扩展）**

- 原厂对应件找到：`E:\逆向证据库\analysis\control-appearance-baml-20261027-uncovered\ShellModuleControl\project\Apps.XmlParser.ParamTab\`：
  - `ShellDynamicIO.cs`（219 行，`class ShellDynamicIO : DynamicIO`）— 原厂脚本行类型本体；
  - `ShellModuleDynamicIO.cs`（270 行，`DynamicIOContainer<ShellDynamicIO>`）；
  - `ButtonSelecter_Shell.cs`（766 行）、`ShellHepler.cs`（25 行）。
- 本仓 `framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/ShellScriptVarItem.cs`：
  - `:30-38` 注释 + `class ShellScriptVarItem : ShellDynamicIO` **空派生类**（无自研逻辑，兼容旧签名）→ 原厂件即 `ShellDynamicIO.cs`，能力一一对应，**已证实，非“无原厂件”**；
  - `:48` `ShellScriptParamItemBase : NameValueItem`、`:1947` `ShellScriptDisplayContainer : BaseNode`、`:1969` `ShellDisplayParamRow` 为本产品自研的脚本参数项/显示容器（原厂 ParamTab 无同名件）→ **推断·本产品新增**，逐方法承担者为 `NameValueItem`/`BaseNode` 基类与 `ShellCodeEditor.AddShellVariable`（别名注释 `:33-34`）。
- 本仓另有 `ShellDynamicIO.cs`(8258B)/`ShellModuleDynamicIO.cs`(9810B) 与原厂同名件，属正常迁移。

## Y9 controls XAML 73 黄项 —— **大部分可转绿/绿\*，少数需人工裁决**

`.workbuddy/audit_controls_xaml_full.md:30-34` 的 73 项 = 52 无同名 + 21 相似度/差异不明；`audit_controls_xaml_full.json` records 精确分类已核（黄=73，含 52 cand=0 / 21 cand>0）：
- **无同名 52 项**：按 Y3 的 Hik 别名 + 拼写纠错，PcUi 24 项 ROI 全部找到 `hik*` 原厂件（已证实·改名），XmlUi 10 项中 6 份 ParamTemplates 归红 R1、4 项（UILogManager/EdgePair*）找到别名（已证实），ColorTheme3/Style2/BrandLogo 等为品牌新增（推断）。→ **约 40 项可从黄转绿\***。
- **有同名 21 项**：多为高相似度品牌适配，已有逐行证据可判绿*：
  - `imagelistpanel.xaml`（sim 0.93）、`paramstabcontrolbase.xaml`（0.89）→ `.workbuddy/audit_controls_xaml_full.md:54-57` F13 复核；`ImageListPanelBase.resolved.cs`（统一库 full-audit）有解析件。
  - `hppyramidfeaturepatmatchdialoguistyle.xaml`（0.94）→ `.workbuddy/audit_controls_xaml_full.md:57`：936行=936行，164 diff 中 93 行为 xmlns/Source 适配，余 CRLF 伪差 → 绿*。
  - `paramusercontroldatatemplate.xaml`（Frontend.Controls 0.984 / XmlUi 0.858）→ R1 模板分叉（红，非黄）。
  - `generic.xaml`/`aero2.normalcolor.xaml`/`mainwindow.xaml`（sim 0.20–0.24，多候选）→ **未确认**：同名件过多（generic 92 副本、mainwindow 20 副本），无法唯一匹配，需人工按所属程序集裁定。
  - `fw_normal_button_style_ex.xaml`(0.72)/`fw_normal_togglebutton_style_ex.xaml`(0.67)/`normalbuttonstyle.xaml`(0.99)/`arrangeitemscontextmenu.xaml`(0.72)/`ocrlocationmodelpage.xaml`(0.95×2)/`locationmodelpage.xaml`(0.94) 等 → 差异性质为品牌资源/样式键，缺逐项归一确认，维持黄或转绿*（逐行证据未在本次复查中重算）。

---

## 汇总表（8 项）

| 项 | 结论 | 可否转绿/绿* | 需人工裁决 |
|---|---|---|---|
| Y2 | 已证实：Core 5 项改名噪声、XmlParser 0 真实、PlatformSDK 6 项归红、controls 统计属实 | Core/XmlParser → 绿/绿* | 无（红项走 R 通道） |
| Y3 | 已证实（Sev→Hik 别名 30+）+ 推断（品牌/配置新增）+ 6 份 ParamTemplates 归红 | 改名件 → 绿* | 本产品新增 8 件是否放行 |
| Y4 | 已证实（Unity 第三方）+ 推断（接口/工具类本产品新增） | 部分可 | AppInterface 43 + Util/Data 113 逐项 |
| Y5 | 未确认（头文件全库缺失；闭口文档/decompiled 声明有行号） | 否 | **裁决闭口文档是否足够** |
| Y6 | 已证实（原生 02017 ID 段）；V440VarData 未确认 | 已证实项可 | **上界 21999→21998 回填（不改码）**；V440VarData 段名 |
| Y7 | 部分已证实（1013/case、RelateIO 承担者、回调注册体）；两个 SDK 函数体未确认 | RelateIO 可 | 补 0x1806424b0/0x1806462c0 反编译体 |
| Y8 | 已证实：原厂件=ShellDynamicIO.cs，本仓空壳别名 + 自研扩展 | 空壳别名 → 绿* | 自研 ShellScriptParamItemBase 是否放行 |
| Y9 | 大部分已证实（Hik 别名/高相似品牌适配），少数多候选未确认 | 约 40+ 项 → 绿* | generic/mainwindow 多副本裁定；红 R1 |

**可黄转绿/绿\***：Y2 全部、Y3 改名件约 30+、Y8 空壳别名、Y9 约 40+ 项。
**仍需人工裁决**：Y4 接口/工具类放行范围、Y5 头文件闭口裁决、Y6 上界修正回填+V440VarData、Y7 两个 SDK 函数体补反编译、Y3/Y9 本产品品牌/配置新增件放行、Y9 多副本 generic/mainwindow。
