# ShellRun 整文件迁移报告（待实测）

迁移源：`E:\逆向证据库\analysis\control-appearance-baml-20261027-uncovered\ShellModuleControl\project\ShellModuleControl\`
- `ShellRun.xaml` 166 行 → `controls/SunEyeVision.XmlUi/ModuleControls/Shell/ShellRun.xaml`（180 行，含 13 行说明注释）
- `ShellRun.xaml.cs` 1181 行 → 同目录 `ShellRun.xaml.cs`（1165 行）

编译：`dotnet build controls/SunEyeVision.XmlUi` 与 `dotnet build host/SunEyeVision` 均 **0 错误**。

## ① XAML 逐行对应（原 → 本仓）

除下列行外，其余 153 行一一对应、只改命名空间/类型名（记 A = 仅命名空间改名）：

| 原行 | 本仓行 | 差异 |
|---|---|---|
| 2 | 14 | xmlns：`ShellModuleControl`→本仓 ns；`VM.Controls`→`SunEyeVision.Controls`；`Apps.PcUI`→`SunEyeVision.PcUi.App.Controls`；删除原厂拼错的 `xmlns:hikCompletion`（`clr-namesapce`/`assemblye`，BAML 死引用，XAML 无法编译） |
| 6-9 | 18-21 | `/Apps.Style;component/`→`/SunEyeVision.Style;component/` |
| 66,95,107,124,151 | 78,107,119,136,163 | `Grid Column=` → `Grid.Column=`（BAML 类型限定属性还原） |
| 101,130 | 113,142 | `Grid Row=` → `Grid.Row=`（同上） |
| 132 | 144 | `control:ShellCodeEditor`→`shell:ShellCodeEditor`（本仓编辑器在 Frontend.Controls）；`Control.FontFamily/FontSize`→`FontFamily/FontSize`；`TextEditor.ShowLineNumbers/IsReadOnly`→`avalonedit:TextEditor.*`（BAML 限定写法还原） |
| 138 | 150 | `release:VmRenderControl`→`control:SevScriptRenderHostControl`（**唯一结构性差异**：Wpf.Release 引用 XmlUi，XmlUi 不能反向引用；宿主同位置同属性，另加 `AttachToRenderManager="False"`，因原厂由 ShellRun 自注册渲染出口）；`Name`→`x:Name`（自定义 ContentControl 加 Name 不生成字段） |
| 144,146 | 156,158 | `controls1:HikContextMenu`→`controls1:SevContextMenu` |

## ② code-behind 方法清单（35 项，全部存在）

| 方法 | 原行 | 本仓行 | 逐行一致 |
|---|---|---|---|
| 8 个 DP 注册 | 48-62 | 59-73 | 一致 |
| 11 个属性（CodeFileName…IsEditCode） | 88-282 | 101-300 | 一致 |
| OnPropertyChanged | 350 | 361 | 一致 |
| TargetValueChanged | 358 | 369 | 一致 |
| DrawShape | 368 | 381 | 签名 void→bool（契约 ISevScriptRenderSink），体一致 |
| ShowVersionWarn | 373 | 386 | 一致 |
| 构造函数 | 384 | 397 | 一致 |
| inputParamCtrl_AddVariableCompleted | 394 | 407 | 一致 |
| AddVariableCompleted | 399 | 412 | 一致 |
| OnLoad | 413 | 426 | 一致（仅事件名/GetSevModule） |
| OnUnload | 468 | 482 | 一致 |
| ServerManager_OnReportDataToVM | 473 | 487 | 一致 |
| UpdateSourceCode | 488 | 502 | 一致 |
| InitTextEdit | 502 | 516 | 一致 |
| InitPassward | 507 | 521 | 一致 |
| ClearRichText_OnClick | 518 | 532 | 一致 |
| EditRefrences_OnClick | 523 | 537 | 体一致（删 22 行反编译 `//IL_xxx` 残留注释） |
| BtnExportSoluion_Click | 598 | 590 | 一致 |
| GetShellPath | 605 | 597 | 一致 |
| ExportSolution | 640 | 632 | 一致 |
| CopyDir | 713 | 705 | 一致 |
| textEditorControl_TextChanged | 738 | 730 | 一致 |
| ScrollViewer_PreviewMouseWheel | 743 | 735 | 一致（14 行全同） |
| ShellControl_Unloaded | 758 | 750 | 一致（+1 行注释说明事件名） |
| OnModuleResultCallBack | 779 | 772 | 一致 |
| OnModuleCallBackArrived | 787 | 780 | 一致 |
| GetModuleResult | 792 | 785 | 一致 |
| GetRealResult | 800 | 793 | 体一致（63 行 vs 63 行，仅类型名） |
| SetInputModuleResult | 864 | 857 | 体一致（40/40） |
| GetLatestResult | 905 | 898 | 一致（vmIO→sevIO 变量名） |
| btnInportCode_Click | 977 | 970 | 一致 |
| CheckShell | 1040 | 1033 | 一致 |
| btnExportCode_Click | 1053 | 1046 | 一致 |
| btnEnablePermissions_Click | 1109 | 1102 | 体一致（删 2 行 IL 残留） |
| btnCancelPermissions_Click | 1136 | 1127 | 体一致（删 2 行 IL 残留） |
| btnEditCode_Click | 1162 | 1151 | 体一致（删 2 行 IL 残留） |
| _CreateDelegate | 1177 | — | **未写出**：XAML 编译器已在 `ShellRun.g.cs` 生成同名同签名，重复即 CS0111（本仓唯一省略项） |

## ③ 依赖缺失标注（方法体保留，就地注释）

1. `IRender.Dispatcher`（:284）：本仓 `ISevScriptRenderSink` 无该成员，投递在 `SevScriptRenderManager` 内部，不声明。
2. `RenderManager.Instance.IsForbiddenRender`（:294-298）：本仓无该标志（加密狗校验在服务端），`ShowImage` 其余逐行保留。
3. `IRender.Image` setter → `ISevScriptRenderSink.ShowImage(width,height,buffer,format)`（构造 `ImageData`）。
4. `DrawShape` 返回 bool（契约要求）。
5. `mSolutionManager.OnReportDataToVM` → 本仓 SDK 同名事件 `OnReportDataToSev`（委托 `ReportDataCallBack` 参数类型相同）。
6. `ShellHelper` → `ShellVariableResultHelper`；其中 `GetVarResult` 本仓原先缺失，已按原厂 `ShellHelper.cs:21-241` 逐行补入（仅类型改名，`PointF` 显式限定 `SunEyeVision.PlatformSDKCS`）。

## ④ 为“让原厂行直接编译”而补的同签名依赖（非重写）

- `ShellVariableResultHelper.GetVarResult(SevIO)`：原厂逐行迁入。
- `SevScriptRenderHostControl`：补 `IImageSource` DP（转发内层 `IImageSource`）、`ChangeImageComboBoxVisibility`、`DrawShape`、`AttachToRenderManager`。
- `ISevScriptRenderControl` + `SevRenderControl.ScriptRender.cs`：补 `SetImage(object)`、`ChangeImageComboBoxVisibility(bool)`（镜像原厂 VmRenderControl 同名成员）。
- `ShellCodeEditor.AddShellVariable(DynamicIOContainer<ShellDynamicIO>, int)`：原厂 `ShellCommonControl/ShellCodeEditor.cs:484-529` 逐行迁入（原 from 只有 VM 版重写签名）；`Accessibility` 显式限定 NRefactory 类型。
- `ButtonSelecter_Shell.CompileShellCode(out bool)`：原厂 `ButtonSelecter_Shell.cs:554` 的入口，本仓预编译主流程已在 `ShellScriptParamItemBase.CompileShellCode()`，故只做 2 行桥接（调用 + `IsCompileResultOK` 判定），未改编译逻辑。

## ⑤ ParamTemplates.Shell.xaml 的改法（本次更新）

`ButtonSelecter_Shell` 键的 `DataTemplate` 由 `ContentControl + ShellScriptParamPane`（内联重写 Pane，285 行）改为**实例化真控件**，且按原厂真实集成（`legacy/.../ShellModuleControl/datatemplate/paramusercontroldatatemplate.xaml:6-8`）绑定 6 个参数：

```xml
<shellRun:ShellRun Margin="0"
    TargetValue="{Binding ShellContentA, Mode=TwoWay}"
    CodeFileName="{Binding ShellCodeFilePathA, Mode=OneWay}"
    IsPasswordEnabled="{Binding IsPasswordEnabledA, Mode=TwoWay}"
    IsShowPassword="{Binding IsShowPasswordA, Mode=TwoWay}"
    Password="{Binding PasswordA, Mode=TwoWay}"
    Refrences="{Binding ScriptRefrenceA, Mode=TwoWay}" />
```

- 原厂模板仅 8 行（`<local:ShellRun .../>`），无内联 Pane；整页 UI 全在 `ShellRun.xaml`（166 行 UserControl）里。
- `TargetValue` 必须绑定：原厂 `ShellRun.xaml.cs:436` 的 OnLoad 会 `textEditorControl.Text = TargetValue`，不绑则被清空。原厂绑 `TextinshellA`，本仓活动正文属性为 `ShellContentA`。
- `Refrences` 原厂为 JSON 字符串；本仓新增 `ScriptRefrenceA`（`ShellScriptParamItemBase`）在 JSON ↔ `RefrenceItems` 间桥接，落库仍走原厂文本格式参数 `ScriptRefrence`。
- `ButtonSelecter_PyShell` 仍走 `ShellScriptParamPane`（未动）：原厂 PyShell 外壳是 `<local:PyShellRun/>`（`PyShellModuleControl/datatemplate/paramusercontroldatatemplate.xaml:6-8`），本仓无 `PyShellRun` 控件（需单独迁移 PyShellRun.xaml+.cs），故“保留现状”。

### 与「144 行 ButtonSelecter_Shell」的关系（重要，实话）

用户指向的 `paramusercontroldatatemplate.xaml:1772-1915`（144 行 `ButtonSelecter_Shell`）属于**旧世代**外壳：左栏是 `InputNameA`/`OutputNameA` 扁平列表 + 右栏 editor-only `ShellRun`，绑定 `CurValueA`/`ValueChangedCommand`/`Operation.CompilerResultsA`/`InputNameA`/`OutputNameA`——这些属性在本仓数据层（`ShellInVarContainerA`/`CompileResultA`/容器体系）**均不存在**。该旧世代配套的 ShellRun 是「纯编辑器」，与本仓源码（166 行整页 `ShellRun.xaml`，含 Input/Out/Display 三页签 + 渲染槽 + 编译结果区）是**不同世代**。二者组合会双重渲染（旧外壳左栏列表 + ShellRun 自身左栏页签）且旧绑定全空。

本仓 `legacy/.../ShellModuleControl/` 与 `control-appearance-baml-...-uncovered/.../project/ShellModuleControl/` 两份**同世代**证据都是：「166 行整页 `ShellRun.xaml` + 8 行 `<ShellRun/>` 模板」。故本次照搬的是**该同世代**（源码完整可逐行迁移），未采用不兼容的旧 144 行外壳。

## ⑥ ShellScriptVarItem.cs（未改动）里应与 code-behind 去重、暂留清单

UserControl 从数据层读的：`ShellInVarContainerA` / `ShellOutVarContainerA` / `ShellDisplayContainerA`、`CompileResultA`、`SelectedTabIndex`、`IsInputParamTabVisible` / `IsOutputParamTabVisible` / `IsDisplayParamTabVisible`、`GetSevModule()`。
数据层现重复实现了原属 code-behind 的逻辑（迁移后应从 VM 删除、只留数据）：`ImportScript`、`ExportScript`、`EditRefrences`、`ExportProject`（含 `EnsureExportWatch`/`RefreshExportArtifacts`/`BuildExportScriptPath`）、`ShowVersionWarn` 等密码三件套（`SavePassword`/`LoadPassword`/`EnablePassword`/`DisablePassword`/`UnlockScript`）、`CompileShellCode()` 轮询与 `WaitCompileResult`、`CompileResultPreviewMouseWheel`、`RefreshDisplayItems`/`UpdateDisplayItems`、`StopExportWatch`。

## 备注（实测需重点看）

- 原厂默认引用清单里的 `Script.Methods.dll` 按原样保留（本仓对应 `SevScriptReferencePaths.ScriptModuleAssemblyFileName`），首次「编辑引用程序集」可能报未解析，需实测确认。
- 渲染出口：本页由 `ShellRun.OnLoad` 注册（原厂 `:415`），宿主 `AttachToRenderManager="False"` 避免双注册。
