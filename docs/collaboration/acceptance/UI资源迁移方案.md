# 原厂 UI 资源迁移方案（SharedStyles 引用修正批次）

> 制定日期：2026-12-01　触发：P2-D 接线时 `moduleviewstyle.xaml` 加载失败
> 修正记录：初稿曾判定“7 个样式不存在”，实测为**取证错误**——文件存在，只是目录名为小写，
> 而检索用了大写路径（Git Bash 的 find 区分大小写）。实际工作量是“改引用”，不是“从零复制”。

## 一、真实缺口

| 项 | 现状 |
|---|---|
| 样式文件 | `src/Plugin.Wpf/Themes/Native/Composition/SharedStyles/` **已存在**，含 `buttonstyle/normalbuttonstyle.xaml` 等 |
| `moduleviewstyle.xaml` | 现存为 `.pending`（内容完整），未被启用 |
| 引用写法 | XAML 里写的是原厂程序集 URI `Source="/SharedStyles;component/ButtonStyle/NormalButtonStyle.xaml"`；本方没有 `SharedStyles` 程序集，只有同名目录 |
| 因此 | 不是文件缺失，而是**pack URI 指向了不存在的程序集** |

## 二、需要改的三类引用

### 2.1 `moduleviewstyle.xaml.pending` 本身

| 原写法 | 应改为 |
|---|---|
| `Source="/SharedStyles;component/X"` | `Source="/SunEyeVision.Plugin.Wpf;component/Themes/Native/Composition/SharedStyles/X"` |
| `Source="/ParameterPresentation;component/ResourceDictionaries/GlobalResources.xaml"` | 同上目录下的 `resourcedictionaries/globalresources.xaml` |
| `xmlns:VMInterface="clr-namespace:PresentationControls.Interface;assembly=PresentationControls.Interface"` | `clr-namespace:SunEyeVision.SourceContracts;assembly=SunEyeVision.SourceContracts`（`IVmIO.DisplayValue`） |

### 2.2 `SharedStyles` 下被引用的 7 个文件内部

这些文件里仍有原厂命名空间，启用后才会暴露：

| 原厂 | 本方 | 状态 |
|---|---|---|
| `clr-namespace:Apps.ColorFun;assembly=Apps.ColorFun` | `clr-namespace:SunEyeVision.SourceCommon.ColorFun;assembly=SunEyeVision.SourceCommon` | 已确认存在 |
| `clr-namespace:VM.Utility.Convert;assembly=VM.Controls` | `clr-namespace:SunEyeVision.SourceCommon.Utility.Convert;assembly=SunEyeVision.SourceControls` | 已确认（`CheckedConvert`） |
| `clr-namespace:VM.Controls;assembly=VM.Controls` | `clr-namespace:SunEyeVision.SourceCommon.Controls;assembly=SunEyeVision.SourceControls` | 已确认（`PasswordBoxWaterMark.IsMonitoring`） |
| `clr-namespace:System.Windows.Interactivity;assembly=System.Windows.Interactivity` | `clr-namespace:Microsoft.Xaml.Behaviors;assembly=Microsoft.Xaml.Behaviors` | 包已引用 |
| `clr-namespace:Microsoft.Expression.Interactivity.Core;assembly=Microsoft.Expression.Interactions` | 待定（`ChangePropertyAction` 是否等价） | **未确认** |
| `clr-namespace:Apps.Localization;assembly=Apps.Localization` | 待定（`LocalizationResourceDictionary`） | **未确认** |
| `clr-namespace:Apps.UIHelper.Extern;assembly=Apps.UIHelper` | 待定（`ParamsEventCommand`） | **未确认** |

## 三、执行顺序

1. 先改 2.1 的三类引用，启用 `moduleviewstyle`，构建。
2. 构建暴露哪个文件的原厂命名空间，就按 2.2 改哪个；**待定项**（Interactions / Localization / UIHelper）先查本方是否存在等价类型，没有则评估是否移除对应样式段。
3. 每改一个文件立即构建，避免一次改多个难以定位。

## 四、验收

| 项 | 标准 |
|---|---|
| 构建 | Rebuild 0 错误 |
| 启动 | `--vmsol-probe` 无 XamlParseException |
| 画布 | 显示流程树与节点 |

## 五、教训（写进流程）

- `find` / `grep` 在 Git Bash 下**区分大小写**，而 Windows 文件系统与 WPF pack URI 不区分。检索“文件是否存在”时必须用不区分大小写的匹配（`-iname`），否则会得出“文件缺失”的错误结论。
- 排查时不能整目录搬移来“回退”，会连带移走已跟踪文件；本次已通过 `git checkout` 恢复，工作区已干净。
