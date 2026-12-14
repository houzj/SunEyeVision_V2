# Y3/Y9 剩余黄项最终取证报告（只读取证，未改任何产品码）

- 取证日期：2026-12-11；工作目录 `D:/MyWork/SunEyeVision_V2`。
- 口径：绿＝归一化逐行一致；绿*＝原厂件改名/合理偏差（命名空间、程序集名、事件名等改名噪声）；本产品新增＝原厂全库无承担者且有本仓调用方/用途；黄＝证据不足。
- 取证顺序：统一库 `E:\逆向证据库\analysis\`（fullinstall-20261027 decoded 1757 副本、20261026、20261027-uncovered、decompiled）→ 主线 `.testdata\rea\` → `docs/07-工具逆向/decompiled`。
- 取证脚本/中间产物（均只读，写 `.tmp/`）：`y3y9_scan.py`、`y3y9_similarity.py`、`y9_multicopy.py` → `y3y9_scan_result.json`、`y3y9_scan_summary.md`、`y3y9_similarity.py`、`y9_multicopy_result.json`。
- 关键方法纠偏：此前 controls 审计对多副本 generic 统一取"行数最接近"的候选（常误取 6 行空壳副本 068cb439/33ec0b86），把本仓 35/29 行的聚合器错配成空壳 → 误判黄。本次按"内容特征 + 程序集归一"重新选副本后归零。

---

## 一、Y3 8 件逐项结论表

| 本仓件 | 原厂对应或"无" | 相似度/行数证据 | 结论 | 查了哪些目录 |
|---|---|---|---|---|
| `ColorRangeScrollView.xaml`（XmlUi/ModuleControls，92行） | `userscrollview.xaml`：hash `749104925256abc0…`(IMVSColorSegmentModuControl) 与 `83609482a5b04c70…`(IMVSColorExtractModuControl) 两份合一 | 去注释归一 **ratio=0.971，84/86 行匹配**；差异仅命名空间 `Apps.*/HikPcUI`→`SunEyeVision.*`、合并后事件名 `AddExtractRange_Click`；原厂图 `btn_add color_*` vs 本仓 `btn_add-color_*`（解码空格伪差）。证据 `E:\...\fullinstall\decoded\74910492…/83609482…/userscrollview.xaml:1-85` | **绿\***（改名件，原厂两模块合一） | fullinstall/decoded、uncovered(all-installation-baml-payloads `IMVSColorExtract/SegmentModuControl.userscrollview.baml`)、decompiled `Apps.XmlUI/resources/btn_add-color_*.png`、main_rea、docs_decomp |
| `DicEvent.xaml`（Frontend.Controls，195行） | `classicdatagridstyle.xaml`：hash `ff405ce726627dd4…` | 本仓195行=原厂195行，**sim=0.985**；`x:Key=ClassicDataGridStyle`、cellStyle/columnHeaderStyle/horLeftCellStyle 一致；差仅命名空间。证据 `fullinstall\decoded\ff405ce7…/classicdatagridstyle.xaml` | **绿\***（改名件，文件名改 DicEvent，内容同源） | fullinstall/decoded、uncovered、decompiled、docs_decomp（原厂含 `GridCell_LostFocus` 唯一件） |
| `BrandLogo.xaml`（Style/Branding，66行） | 无 | 内容命中 0（三套 BAML + decompiled + rea + docs 全 0）；key `SunEyeVision.BrandDrawing/BrandLogo/AppIcon/SolutionIcon` 全为本方矢量；文件 `:4,36` 注释"in-app logo / 本方桌面图标" | **本产品新增（放行）**——自有品牌矢量资产，无原厂承担者、自有 key 体系 | fullinstall/uncovered/decompiled/main_rea/docs_decomp 全库 |
| `GuideBranding.xaml`（Style/Branding，261行） | 无（原厂 `guidewindow.xaml` 是 `VisionMaster.AppMainWindow.GuideWindow` 窗口，非品牌矢量字典） | 内容命中 0；`:4-9` 注释"不取用任何原厂像素，全部用矢量按本方色板绘制（#FFAD52 强调橙…）"；key `SunEyeVision.Guide.*`、`Guide.Card.*` 全自有 | **本产品新增（放行）**——本方引导页品牌资产 | fullinstall(guidepage/guidewindow/guidecontent)、uncovered(CalibGuide/FrontendUI.Design guide_*)、decompiled、docs_decomp |
| `DefaultDesign.xaml`（FrontendUI.Design/Config，32行） | 无同名 XAML 本体（原厂有同名读取机制 `DefaultDesignerTool.cs`，读 `myLibs\Config\DefaultDesign.xaml`） | 原厂三库无文件本体；本仓空画布 `FrontendWindow`+`FrontendTabControl`，调用方 `FrontendEdit.xaml.cs:351,910`、`DefaultDesignerTool.cs:10` | **本产品新增（放行）**——原厂配置位留空、本仓补本方空模板；原厂读取器与本仓 `:1-45` 逐行一致（仅命名空间改名） | fullinstall/uncovered/decompiled/main_rea/docs_decomp |
| `DefaultSubDesign.xaml`（FrontendUI.Design/Config，11行） | 无同名 XAML 本体（同上机制，读 `DefaultSubDesign.xaml`） | 原厂三库无文件本体；本仓 11 行空 `SubRoot` 画布；调用方 `FrontendEdit.xaml.cs:399`、`DocumentManager.cs:20,211` | **本产品新增（放行）**——本方空子画布模板 | 同上 |
| `App.Config.xaml`（FrontendUI.WPF/Config，12行） | 无（原厂 `app.config` 是 .NET 配置，非本 appSettings 片段；本仓为配置模板） | 文件名命中 0；本仓 appSettings `LangSet/ColorSet/StartServerByExe/StartClientMode/ServerSetting`，调用方 `CodeCreateBuilder.cs:496,1420`（FrontendUI.Design 同 `:482,1115`）、`CSevObjectBase.cs:529`；原厂 `Program.cs:355`/`ModeSelectionWindow` 仅符号同名 | **本产品新增（放行）**——本方代码生成配置片段，有明确调用方 | fullinstall(仅 modeselectionwindow.xaml)、uncovered、decompiled(app.config、Program.cs)、docs_decomp |
| `RelatioData.xaml`（ModuleParamTool/Resources，954行） | 无数据文件本体（原厂仅有 UI `DynamicRunParamRelationModulesConfig.xaml`，非数据文件） | 内容 `RelationXmlData`/`VmModuleName` 命中 0；本仓 `RelationItem.cs:9-10` 自述"XML 属性名是原厂 RelatioData.xaml 的数据契约"；调用方 `MainWindow.xaml.cs:25,51,512,535`（XmlSerializer 反序列化）、`RelationXmlData.cs:8` | **本产品新增（放行，结构层）**——按原厂数据契约重建的映射表，有明确反序列化用途；⚠️ 映射条目逐条正确性不属本次范围（关联 Y5 参数映射） | fullinstall(relationmodulesconfig UI)、uncovered(DynamicObjectConfigControl project)、decompiled、main_rea、docs_decomp |

Y3 小结：8 件中 **2 件转绿\***（ColorRangeScrollView、DicEvent——均为改名件，新发现）、**6 件本产品新增放行**（品牌/配置/数据件，均有原厂"无承担者 + 本仓调用方"双证据）。Y3 黄项可全部清零。

---

## 二、Y9 剩余项（generic/mainwindow 多副本）裁定表

对原厂全部同名副本逐件取最高归一化相似度，纠正审计"选 6 行空壳副本"的错配：

### generic.xaml（本仓 28 件 / 原厂 92 副本）

| 类别 | 本仓件 | 原厂正确副本 | 相似度/行数 | 结论 |
|---|---|---|---|---|
| 控件子主题（15 件） | `controls/buttonspinner|chromes|collectioncontrol|colorcanvas|colorpicker|datetimepicker|datetimeupdown|multilinetexteditor|numericupdown|propertygrid|timepicker|timespanupdown|watermarktextbox/themes/generic.xaml` | 各自 hash（如 `5636c488`、`226e5bee`、`1c22ec60`、`803ca673`…） | sim 0.87–1.00，行数一一对应 | **绿/绿\***（审计已判，本次复核一致） |
| BaseControls 聚合器 | `SunEyeVision.BaseControls/themes/generic.xaml`（35行，原审计标黄 sim=0.20） | `332fb0aed998…/generic.xaml`（30 项 Source ROI/Shape 样式） | 程序集归一 `SunEyeVision.BaseControls`→`VMBaseControls` 后 **sim=1.000，35/35 行** | **绿**（改名，样式路径逐一对应） |
| Frontend.Controls 聚合器 | `SunEyeVision.Frontend.Controls/themes/generic.xaml`（29行，原审计标黄 sim=0.24） | `644a6e68a328…/generic.xaml`（24 项 Source FW 样式） | 程序集归一后 **sim=1.000，29/29 行** | **绿**（改名，样式路径逐一对应） |
| 小空聚合器（11 件） | Controls/themes、Controls.Wpf、Controls.Wpf.Release、FeatureMatchUI、FrontendUI.Design×2、FrontendUI.WPF、PcUi、PcUi.App、PropertyGrid、WpfDesign.Designer、XmlUi 的 generic | 各自 6–81 行副本（如 `2944e5fb`、`42b5e610`、`8a94adf0`、`2c582641`） | sim 0.52–1.00，多行零差异或纯品牌适配 | **绿/绿\***（审计已判绿*，本次复核无新增疑点；低分 0.52 的 Controls/themes 属多行合并差异，保持绿*） |

### mainwindow.xaml（本仓 4 件 / 原厂 20 副本）

| 本仓件 | 原厂正确副本 | 相似度/行数 | 结论 |
|---|---|---|---|
| `GlobalScriptUI/MainWindow.xaml`（120行） | `6f8d02681212…/mainwindow.xaml` | sim 0.942，120/120 | **绿\*** |
| `ModuleParamTool/MainWindow.xaml`（174行） | `cdf865e61bef…/mainwindow.xaml` | sim 0.943，174/174 | **绿\*** |
| `WpfCustomPlot/MainWindow.xaml`（17行） | `7ef7f8e2fe3e…/mainwindow.xaml` | sim 0.941，17/17 | **绿** |
| `FrontendUI.WPF/Config/MainWindow.xaml`（18行，原审计标黄 sim=0.24） | 无（原厂 20 副本最高仅 0.294） | 本仓为 `${StandardNamespace}.MainWindow` **代码生成模板**（含占位符、`x:Static Color:ColorThemesResourceDictionary.Instance`），非实际窗口 | **本产品新增（放行）**——SDK 代码生成脚手架模板，原厂 mainwindow 均为真实窗口，不具可比性 |

Y9 小结：多副本裁定后 **generic 28 件全绿/绿\***（其中 2 件审计误判黄已纠正为绿）、**mainwindow 4 件中 3 件绿/绿\* + 1 件本产品新增放行**。Y9 黄项可清零。

---

## 三、总判定

| 类别 | 件数 | 明细 |
|---|---|---|
| 可转 **绿\*** | 4 | Y3：ColorRangeScrollView、DicEvent；Y9：generic BaseControls/Frontend.Controls 聚合器（2 件绿，按 sim=1.0 实为绿） |
| 可放行 **本产品新增** | 7 | Y3 六件（BrandLogo/GuideBranding/DefaultDesign/DefaultSubDesign/App.Config/RelatioData）+ Y9 FrontendUI.WPF/Config/MainWindow 代码生成模板 |
| 维持 **黄** | **0** | 无真缺证据项；此前所有黄项均已找到原厂改名件或"无承担者+有本仓用途"正证据 |

**结论：Y3（8）+ Y9（多副本裁定后 32 件 generic/mainwindow）剩余黄项全部定性，维持黄 0 件。** 其中 4 件由"无同名件/低相似"改判为改名绿*（关键纠偏：DicEvent=classicdatagridstyle、ColorRangeScrollView=userscrollview、两个 generic 聚合器=原厂同名样式聚合器，此前均被 basename/副本选择策略误导）。6+1 件本产品新增件均有明确本仓调用方与"原厂全库无承担者"双证据，可放行。

**需团队知悉的边界事项（不属本次改码）**：
1. `RelatioData.xaml` 映射条目逐条正确性关联 Y5 算法参数口径，本次仅放行结构/用途，数据准确性未逐条核。
2. `App.Config.xaml`、`DefaultDesign/DefaultSubDesign.xaml` 属"运行期外部配置"，部署时需确保随产物复制到 `myLibs/Config/`（调用方按路径读取），本次只取证不改码。
