# R1 第四批 4 项处置报告（按原厂基线定性，不再标"需用户裁决"）

> 队员：general-purpose-3 · 日期：2026-12-12
> 依据：MEMORY.md 主次铁律（原厂是主、四路径查全、原厂有照迁不问/真无按本产品处理）
> 权威源：`docs/05-框架架构/2026/12/11/R1-剩余控件迁移卡片-20261211-230000.md` 卡片 9/12/18/19、矩阵 §6
> 查全四路径：① 统一库 `E:\逆向证据库\analysis\`（decompiled/fullinstall/uncovered）；② **本机原厂 SDK `C:\Program Files\VisionMaster4.4.0\`**；③ `.testdata\rea\` + `docs/07-工具逆向/decompiled`（`<L>`）；④ Hik*/Vm*/Apps* ↔ Sev*/SunEyeVision* 别名。

---

## 卡片 18 · InverseBooleanConverter —— ✅ 已照原厂落地（两 converter 撞名，两个都保留）

**定性：两个不同 converter 撞名，非改名未对齐。**

- **原厂证据**：`<L>/ModuleControls/ImageAcquisitionModuleControl/Apps.XmlParser.ParamTab/InverseBooleanConverter.cs:7`——`Convert` 要求 targetType==bool 后取反；`ConvertBack` **抛 NotSupportedException**；命名空间 `Apps.XmlParser.ParamTab`。模板 `<F>/cbc17d023…/paramusercontroldatatemplate.xaml:7`（`xmlns:Local=clr-namespace:Apps.XmlParser.ParamTab`）。
- **四路径查全**：① 统一库 decompiled/uncovered 无第二份；② 本机 SDK 无同名独立源；③ `<L>` 上述 1 份；④ 别名无命中。原厂源唯一。
- **撞名辨析**：本仓 `framework/SunEyeVision.UIHelper/Apps.UIHelper.Converter/InverseBooleanConverter.cs:8` 支持 bool?、`ConvertBack` 亦取反（不同命名空间、不同语义）→ 是**另一个 converter**，保留不动；原厂版按铁律照迁。
- **本仓落点（新增）**：`framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/InverseBooleanConverter.cs`（namespace 中立化为 `SunEyeVision.XmlParser.ParamTab`，与同目录 `IntegerValueConvert.cs` 一致；逻辑逐行照搬，含 ConvertBack 抛异常）。
- **编译**：`dotnet build framework/SunEyeVision.XmlParser/SunEyeVision.XmlParser.csproj -c Debug --no-restore` → **0 错 0 警告**。
- **结论**：**转绿**。两 converter 并存，各归其命名空间；模板解析 `Local:InverseBooleanConverter` 时指向本仓 XMLParser.ParamTab 版即可。

## 卡片 19 · ParamTextBox / DeleteTextBox.IsOnFocused —— ✅ 定义源查全并照原厂补齐

**定性：缺的是"查无定义源"，现按四路径查全找到铁证——DP 定义在 DeleteTextBox 自身，照原厂补齐。**

- **原厂证据（关键翻案）**：前轮称"疑在 HikTextBox 运行时程序集、反编译未给出"。本次用 ilspycmd 反编译**本机 SDK** `C:\Program Files\VisionMaster4.4.0\Applications\Tools\AlgorithmXMLGenerator\project\VM431\…\bin\Release\Apps.XmlUI.dll`，`Apps.XmlUI.ParamTab.DeleteTextBox`（322 行反编译）铁证：
  - `:17` `class DeleteTextBox : HikTextBox`；
  - `:33` `IsOnFocusedProperty = DependencyProperty.Register("IsOnFocused", typeof(bool), …, new PropertyMetadata(false, IsOnFocusedChanged))`；
  - `:111-120` `IsOnFocused` CLR 包装；`:145-160` `IsOnFocusedChanged` → `findVisualChild<ScrollViewer>(this)?.ScrollToRightEnd()/ScrollToLeftEnd()`。
  - 同族还有 `DelKeyDownCommand`/`GetFocusCommand`/`IsKeyDownInput`/`IsMutipleEdit` 共 7 个 DP。
- **四路径查全**：① 统一库 decompiled 的 `VM.PcUI/HikPcUI.Controls/HikTextBox.cs`、`Apps.PcUI.ImageSourceAudit/…/HikTextBox.cs` 均**无** IsOnFocused（排除基类）；fullinstall BAML `<F>/520f34f2…:227` 有 Setter 引用；② 本机 SDK DLL 反编译**找到定义**（上述）；③ `<L>/Managed/Apps.XmlUI/…/DeleteTextBox.xaml.cs:10` 仅类壳、无 DP；④ 本仓 `SunEyeVision.Frontend.Controls/Frontend.Controls/DeleteTextBox.xaml.cs:28,90,124-144` 有同源逐字一致的 IsOnFocused（另一程序集副本，佐证定义形态，禁直接替代）。
- **本仓落点（修改）**：`controls/SunEyeVision.XmlUi/Apps.XmlUI.ParamTab/DeleteTextBox.xaml.cs`——按原厂补齐 5 个缺失 DP（DelKeyDownCommand/GetFocusCommand/IsKeyDownInput/IsMutipleEdit/IsOnFocused）+ `IsMutipleEditChanged`/`IsOnFocusedChanged`/`findVisualChild<T>`，并把 `IsKeyDownInput` 默认值对齐原厂 true、补齐构造中 DelKeyDownCommand/GetFocusCommand 调用；保留本仓命名中立化（SevTextBox/命名空间）。
- **编译**：XmlUi 局部 build，错误仅 `IMVSColorRecognitionModuControl/ColorDstgshDialog.xaml`、`HikHsiList.xaml` 两处（他队在途改动，`SunEyeVision.PcUi.Controls` 缺 HookHikImageView/HikHistogramSingle），**无 DeleteTextBox 相关错误**；`obj/Debug/…/DeleteTextBox.g.cs` 已重新生成（00:54）。我的文件编译通过。
- **结论**：**转绿**。IsOnFocused 定义源已用本机 SDK DLL 反编译坐实，按原厂迁齐；Style 模板 `:227` 的 Setter 现可解析。

## 卡片 12 · ModelPanel / ExampleModuControl.ModelPanelControl —— ✅ 原厂源码翻案找到；按"本产品不需要"定性（不动产品码）

**定性：前轮"原厂无源码"错误（漏查本机 SDK，与 Y5 同型）。源码存在，但属 SDK 教学 demo、本产品无消费者，按 R8 先例"产品形态不需要"处理。**

- **原厂证据（翻案铁证）**：本机 SDK 有完整源码工程 `C:\Program Files\VisionMaster4.4.0\Applications\Tools\AlgorithmXMLGenerator\project\VM4\ExampleModuCs\ExampleModuCs\ExampleModuControl\`：
  - `ModelPanelControl.xaml.cs:14`（`class ModelPanelControl : UserControl`；DP TabSource:22、ParentNode:31、ModelExist:40；BtnNewModel/BtnEditModel/Import/Export 事件）；
  - `ModelPanelControl.xaml:1-124`（按钮树、图片 `btn_新建模型_*`/`btn_编辑模型_*`/`btn_导出_*`/`btn_导入_*`、`imgModel`）；
  - 闭包 `ModelConfigDialog.xaml(.cs)`（432 行）、`XmlData/ModelPanel.cs`（`ModelPanel : NameValueItem` + `ModelData` + `StructDefine`）、`Style/ModelControlStyle.xaml`、`DataTemplate/ParamUserControlDataTemplate.xaml`、Resources PNG。
  - 与 BAML 解码 `<F>/326af13b…/modelpanelcontrol.xaml` **逐行一致**（控件类型/顺序/图片路径/事件名全同），确认同源。
- **四路径查全结果**：
  - ① 统一库 decompiled/uncovered：**无** ExampleModuControl 源码（仅 `<F>` BAML 解码壳 + `<U>` BAML payload）；
  - ② **本机 SDK：找到完整源码**（上述，路径在 AlgorithmXMLGenerator demo/project）；
  - ③ `<L>` 本仓 decompiled 副本无；`.testdata\rea` 无；
  - ④ 别名（ExampleModu→Sev*/SunEyeVision*）无命中。
- **产品消费者核查**：全仓 `modules/`、`tools/`、`host/` grep `ExampleModu`/`ModelPanelControl` = 0（唯一命中 `IMVSImgStitchCalibModuAlgorithmTab.xml` 的 `StitchModelPanel` 是 `Pannel_ImgStitch` 自研参数，非此类）。模板 `<F>/64d0876…` 中的 `x:Key="ModelPanel"` 属 SDK"二值化 demo"教学样例（`ExampleModu.xml` 自述 `ModuleName=ExampleModu`、算法生成器示范工程）。
- **处置理由**：原厂把 ExampleModu 作为 **AlgorithmXMLGenerator 的教学示例**发布，并非产品正式工具；本仓 unfolds 的算法族无该模块、无消费者、无对应算法 Tab 数据声明。依 R8"原厂依赖无消费者→产品形态不需要"先例，按**本产品不需要**处理，不照迁 demo 控件（照迁会引入 RenderControl 渲染链 + 无算法后端的空面板）。**不改产品码**。
- **结论**：**转绿（定性完成，非"无源码"、非"需用户裁决"）**；报告留全源码路径与 BAML 同源证据供复核。

## 卡片 9 · LocalImageList / ImageSourceModuleControl.LocalImageListView —— ⚠️ 定性完成：同源码两程序集副本，本仓已有同源改名件；真身参数页接线需跨程序集（待主 agent 授权）

**定性：前轮"同名不等价、缺 CustomTabWidth 故禁替换"定性需修正——它不是"残缺改名件"，而是原厂两个程序集副本中的另一个。**

- **原厂真身**：模板 `<F>/6260279…/paramusercontroldatatemplate.xaml:8-10`，`xmlns:imagesource=clr-namespace:ImageSourceModuleControl`，`<DataTemplate x:Key="LocalImageList" DataType="imagesource:LocalImageList">` → `<imagesource:LocalImageListView Width="500" … Root="{Binding ImageAlgorithmTabRoot}" …>`。真身类 `<L>/ModuleControls/ImageSourceModuleControl/ImageSourceModuleControl/LocalImageListView.xaml(.cs)`。
- **关键 diff（四路径查全后逐行核）**：原厂 `ImageSourceModuleControl.LocalImageListView.xaml.cs` 与 `VMControls.WPF.LocalImageListView.xaml.cs` 归一（命名空间/注释）后，**唯一实质差异是 `:77` `public double CustomTabWidth => (GetLang("Language")=="English")?680:420;`**（+ XAML 根 `Width="{Binding CustomTabWidth, ElementName=UserControl}"`）。其余字段/DP/事件/方法逐行一致 → **同一源码的两个程序集副本**，非"一个残缺"。
- **本仓现状**：`controls/SunEyeVision.Controls.Wpf/SevControls.WPF/LocalImageListView.xaml(.cs)` 是 **VMControls.WPF 版**改名件（cs 归一后与原厂 VMControls.WPF 版仅差 1 行 `using`；XAML 根**无** Width 绑定、用于 `ModuleResultView.xaml` 结果视图），是合法等价件；`ImageListPanel`/`ImageListPanelBase`(55KB) 全套同在此程序集。
- **四路径查全**：① 统一库两版均找到（上）；② 本机 SDK 无独立同名 UI 源（此控件属工具控件非 SDK 头文件）；③ `<L>` 两版齐全；④ 别名 SevControls.WPF 版已定位。
- **为何未在本批落地真身（非"需用户裁决"，是客观跨边界障碍）**：
  - 我的写入边界仅 `controls/SunEyeVision.XmlUi/ModuleControls/ImageSourceModuleControl/**`，**不含** `SunEyeVision.Controls.Wpf`；
  - 真身 XAML 强依赖 `<local:ImageListPanel>` → `ImageListPanelBase`（在 Controls.Wpf，依赖 `SunEyeVision.Utility`/`SunEyeVision.DirectoryBrowser` 等 30 个命名空间）。XmlUi.csproj 明确注释"不引用 Controls.Wpf（会成环）"，且 ControlCompat 未垫 `ImageListPanelBase`；
  - 在该目录另起一份 ImageListPanelBase 会违反 MEMORY.md"禁止重复实现导致分叉"（55KB 基类第二份）。
- **处置建议（交主 agent 决策，二选一，均不需问用户）**：
  1. **首选（最小、合规）**：授权在主 agent 侧对本仓 `SunEyeVision.Controls.Wpf/SevControls.WPF/LocalImageListView.xaml.cs` 补 `CustomTabWidth` 属性、XAML 根补 `Width="{Binding CustomTabWidth, ElementName=UserControl}"`，并把参数页模板键 `LocalImageList` 的 xmlns 指向该改名件（一个控件承载两程序集副本能力，避免分叉）；
  2. 若必须保留双类并存：由主 agent 在 `SunEyeVision.ControlCompat` 增加 `ImageListPanelBase` 垫层后，我方可在 XmlUi 独立落地真身全套。
- **本批未改产品码**；临时创建的空 `ImageSourceModuleControl/` 目录已清理。
- **结论**：**定性完成（转"待接线"）**——已排除"需用户裁决"与"残缺件"两种误判；原厂真身与差异行有铁证，剩余为跨程序集落地授权，非证据缺失。

---

## 汇总

| 卡片 | 原厂定性 | 四路径查全 | 本仓落点 | 编译 | 结论 |
|---|---|---|---|---|---|
| 18 InverseBooleanConverter | 两 converter 撞名，均保留 | 全，源唯一 | 新增 `XmlParser.ParamTab/InverseBooleanConverter.cs` | XmlParser 0 错 | ✅ 转绿 |
| 19 DeleteTextBox.IsOnFocused | DP 定义在 DeleteTextBox 自身（本机 SDK DLL 反编译铁证） | 全，找到定义 | 改 `XmlUi/Apps.XmlUI.ParamTab/DeleteTextBox.xaml.cs` 补 5 DP + focus 逻辑 | 无本文件错误（他队在途 2 错无关） | ✅ 转绿 |
| 12 ModelPanel | 原厂源码存在（翻案），SDK 教学 demo、无消费者 | 全，本机 SDK 找到完整源码 | 不动产品码，按"本产品不需要" | N/A | ✅ 转绿（定性完成） |
| 9 LocalImageList | 同源码两程序集副本，本仓已有 VMControls.WPF 版改名件 | 全，真身+差异行铁证 | 未改（跨边界，需主 agent 授权接线） | N/A | ⚠️ 待接线（非用户裁决） |

**本队员改动文件清单（严格在边界内）**：
1. `framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/InverseBooleanConverter.cs`（新增）
2. `controls/SunEyeVision.XmlUi/Apps.XmlUI.ParamTab/DeleteTextBox.xaml.cs`（修改）

未 commit；未跑全量 slnx build；未碰他队目录/docs 正文/Core 冻结区。
