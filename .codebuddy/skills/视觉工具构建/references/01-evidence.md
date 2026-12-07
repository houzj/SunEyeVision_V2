# 01 原厂证据：一份工具包对应哪些证据

> 证据先行（rule-023）在工具迁移上的具体落法：**一个原厂模块目录就是一份完整证据包**，
> 不需要先去别处找。先把包里的文件逐个定性，再决定要不要补实机。

## 1 原厂模块目录（唯一取证入口）

```
C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64\<分类>\<模块名>\
```

例如轮廓匹配：`Location\IMVSContourMatchModu\`。典型文件与用途：

| 文件 | 定什么 | 不可替代的原因 |
|---|---|---|
| `<模块>Algorithm.xml` | **参数名 + 默认值**（`AlgorithmParamList/ParamItem/Name` + `DefaultValue`） | 框架 `SevModuleDeclaration.GetDefaultParams` 按它灌默认值；写错名 = 参数页读不到 |
| `<模块>AlgorithmTab.xml` | **参数页结构**（Tabs → Tab → Categorys → Items）与控件元素（`Enumeration`/`Integer`/`Float`/`Boolean`/`RadioSelecterEx2`/`ROISelecter`/`GroupLinkItem`…）、底栏按钮 | 参数页 100% 由它生成，工具侧没有 UI 代码可对照 |
| `<模块>Display.xml` | **结果呈现**（`Category Name="Display"` → `Object Type=…` → `Features/Feature/Mapping`） | `Mapping` 写的是输出端口名，写错 = 结果图不显示 |
| `<模块>.xml` | **端口声明**（`Categorys` → `Category(Base/Input/Output/…)` → `Items`；端口为 `Filters/Filter` 与 `Combination`） | 框架按它建 `Inputs`/`Outputs`；端口名错 = 连线取不到值 |
| `ToolItemInfo.xml` | 工具箱条目与实例化类型（`name`/`priority`/`toolTip`/`helpUrl`/`customInstanceFullName`） | 没有它工具不进工具箱 |
| `Librarys.Config` | 程序集加载配置 | 属冻结文件，改前必须先沟通 |
| `<模块>Cs.dll` | **参数类**（`CModuleParamBase` 派生、ROI 管理器名、二进制参数格式） | 参数类语义只能从这里读 |
| `<模块>Modu.dll` | 原生算法入口 | 只用于理解算法步骤；**不得**作为发布依赖 |
| `*_NormalLogo.png` / `*_StateLogo.png` / `*ImageEnable.png` | 节点与工具箱图标 | 复制并按本方命名 |

`<模块>Control.dll`（部分工具带）是原厂工具自有面板；**当前实现不迁移工具自有 WPF**。
遇到它，先确认对应功能在当前实现里是否有框架承载（参数页/结果树/弹窗），没有则登记缺口，不要照着造控件。

## 2 本仓的对应位置

| 原厂 | 本仓 |
|---|---|
| `Module(sp)\x64\<分类>\<模块>\` | `modules/<分类>/<工具>/`（声明包，随宿主复制到输出 `Modules/`） |
| `<模块>Cs.dll` 里的参数类 | `tools/SunEyeVision.Tool.<工具>/<工具>Param.cs` |
| `<模块>Modu.dll` 的 `Process` | 同工程 `<工具>Module.cs` 的 `ExecuteModule()` |
| 反编译/静态源码 | `docs/07-工具逆向/decompiled/`（按程序集分目录） |
| 对照与证据记录 | `docs/collaboration/acceptance/` 下按主题新建 |

## 3 证据等级与"够不够"的判定

1. **静态证据优先**：上面第 1 节的文件 + 反编译源码（带文件:行号）。参数名、默认值、端口名、`Mapping`、
   控件元素类型都以静态证据为准，能直接落到声明文件。
2. **实机证据只补静态定不了的项**：控件实际顺序/可见性、页签展开态、弹窗层级、颜色与图标观感。
   取法见「逆向对标」技能（agent-desktop 驱动原厂），记录快照编号 + 截图。
3. **够不够的判据**：要写的每个参数名、端口名、`Mapping`、默认值，都能指到具体文件（最好带行号）。
   指不出来 → 停手补证，不许"大概""应该"。

## 4 缺口登记（必须显式，不许静默）

出现下列任一情况，在对照文档里记 `unconfirmed`，并写清影响面：

| 情况 | 登记内容 |
|---|---|
| 原厂行为依赖原生 dll 内部逻辑，反编译不可得 | 缺什么语义、本方用什么近似、差异可能出现在哪 |
| 参数页里有工具自有面板（`*Control.dll`） | 该面板承载哪些参数、当前实现由谁承载、未承载的部分 |
| 算法精度/判定阈值无原厂基准 | `AlgorithmUnconfirmed`，不得宣称同构 |

## 5 命名映射（中立化，rule-026）

| 原厂 | 本方 |
|---|---|
| 目录 `IMVSContourMatchModu` | `ContourMatch` |
| 文件 `IMVSContourMatchModuAlgorithm.xml` | `ContourMatchAlgorithm.xml` |
| 程序集 `IMVSContourMatchModuCs.dll` | `SunEyeVision.Tool.ContourMatch.dll` |
| 类型 `IMVSContourMatchModuTool` | `ContourMatchModule` |
| `ModuleName` 参数值 | `ContourMatch` |

**参数名、端口名、`Mapping` 值一律保持原厂字符串**（它们是数据契约，翻译就读不到）；只改目录/文件名/类型名/显示名。

> **工具名不要只取模块名尾词**：`IMVSBinaryModu` 的尾词 `Binary` 与语言包已有键冲突（`Binary` 早已译作「二进制」），
> 节点会显示成错误的词。定名前先查 `host/SunEyeVision.Host/Lang/*.xaml` 的 `x:Key`，撞键就换更具体的名字
> （如 `ImageBinarization`），并在三语语言包里补该键 → 原厂显示名（图像二值化 / 圖像二值化 / Image Binarization）。

## 6 取证命令（先跑，别猜）

```powershell
# 列分类与模块
Get-ChildItem "C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64" -Directory

# 看某工具声明规模（判断复杂度）
$d = "C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64\Location\IMVSContourMatchModu"
Get-ChildItem $d -Filter *.xml | ForEach-Object { '{0,-45} {1,5}' -f $_.Name, (Get-Content $_.FullName).Count }

# 取参数默认值清单
[xml]$a = Get-Content "$d\IMVSContourMatchModuAlgorithm.xml"
$a.AlgorithmParamList.ParamItem | ForEach-Object { '{0} = {1}' -f $_.Name, $_.DefaultValue }

# 取端口名
[xml]$m = Get-Content "$d\IMVSContourMatchModu.xml"
$m.ParamRoot.Categorys.Category | Where-Object { $_.Name -in 'Input','Output' } |
  ForEach-Object { $_.Name; $_.Items.Filters.Filter | ForEach-Object { '  ' + $_.Name } }
```

## 7 原生模块取证入口（执行顺序 / 区域用法，2026-12-07 固化）

声明 XML 只说明「有哪些参数和端口」，**说明不了运行时怎么用**（是否裁图、掩膜从哪来、ROI 取几条）。
这一层必须从模块原生 dll 取，成本很低：

1. `open_binary` 打开 `<分类>\IMVS<X>Modu\IMVS<X>Modu.dll`（别打开 `*Control.dll`/`*Cs.dll`）。
2. `inspect_native_exports`：找 `Process` / `ProcessAlg` / `SetInputImage` / `SetMaskImage` / `SetROI` /
   `GetResult` / `LimitJudge` / `ProcessOutput`。
3. `procedure_pseudo_code(<ProcessAlg 地址>)`：一次看清设置顺序。

已证实的通用骨架（轮廓匹配 `0x1800239b0` 实测）：

```
CreateToolInstance → SetMultiThread
→ SetInputImage(整幅图)
→ SetMaskImage(掩膜图, 使能标志)
→ if (形状列表非空) SetROI(形状列表[0])      // 只取第一条
→ GetResult → (Process 里) LimitJudge → ProcessOutput
```

可据此判定的典型问题：

| 问题 | 结论来源 |
|---|---|
| ROI 是否真的限制检测 | `SetROI` 有没有被调用、参数是不是形状对象 |
| 屏蔽区怎么生效 | 没有独立屏蔽 API → 只能合进 `SetMaskImage` 的掩膜图 |
| 是否裁图 | `SetInputImage` 传的是原图还是裁剪后的图 |
| 多条 ROI 是否都生效 | 传的是列表还是 `列表[0]` |

记证据时写：dll SHA-256 + 函数地址（`0x1800239b0`）+ 导出名；REA 会话关闭即丢，必须当轮落文档。
