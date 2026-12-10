---
name: 逆向对标
description: 原厂（VisionMaster / VM / VM4）逆向对标技能。用于任何"和原厂对齐、原厂取证、逆向分析"的需求：节点/画布交互、参数页、状态语义、视觉样式、数据结构、端口与执行行为、默认值与显隐条件。强制先取证再改：证据分级（反编译源码行号 > 原厂配置 XML > 原厂实机截图），先复用已有证据再补取，证据写入对照文档，按证据实施，实测回归。内置工具链口径：原生用 REA MCP（自带 Ghidra 12.1.4）、托管用已反编译树/JEB、实机用 agent-desktop（须 PowerShell 调用）。触发场景（命中任一即用）：原厂、原厂VM、原厂VISIONMASTER、VisionMaster、VM4、VM 原厂、逆向、逆向分析、逆向对标、取证、原厂取证、原厂证据、证据链、反编译、反编译源码、decompiled、Ghidra、REA、原生反编译、原生库、算法库反编译、原厂怎么实现、原厂实现、原厂配置、原厂参数、原厂默认值、原厂触发条件、对照原厂、原厂对照、对标原厂、抄原厂、差异对照、样式/交互/状态/文案不一致、执行防呆、节点形状、端口、连线、框选、拖拽。
---

# 逆向对标技能

把"看起来像"变成"证据证明它是"。**任何对标改动，先取证，再动手。**

## 1 触发场景

**关键词命中即用**（用户原话里出现任一即可触发本技能）：原厂、原厂VM、VisionMaster、VM4、逆向、逆向分析、取证、原厂取证、原厂证据、反编译、decompiled、原厂怎么实现、原厂参数、原厂默认值、对照原厂、对标原厂、抄原厂、差异对照。

具体场景：

- 用户指某处"和原厂不一样"（样式/交互/状态/文案/流程）
- 需要产出原厂对照清单或差异表
- 需要判断某个行为"原厂到底怎么做"
- 需要原厂参数默认值、显隐条件、触发关系（Triggers）取证
- 正在实现某个原厂已有功能（画布、节点、参数页、执行、结果呈现）
- 手里已有原厂截图/XML/反编译产物，要把它变成可实施的差异清单

**执行途中必须回头调用本技能的时机（最常漏掉的一类）**：本技能是 pull 型，开局没命中关键词就不会加载，所以实施途中要按"有没有依据"二次自检——只要出现①正要写的行为/默认值/阈值/文案指不出 `文件:行号`；②要写「按原厂/与原件一致」；③要给没有证据的语义补测试断言；④有人说"这里不一样"而手上只有我方截图或旧结论；⑤自己开始用「大概/应该/看起来」——**立即停手，加载或回到本技能补证，再继续**。判定口径：能写出证据行 → 继续；写不出 → 停。详见 `AGENTS.md`「执行中的补证闸门」与 rule-023 §2.1。

## 2 铁律（违反即返工）

1. **无证据不修改**。没有源码/配置级证据时，只能提出取证请求，不能改代码。
2. **截图只是线索**。目测像素差异只能用于"发现差异"，定性必须落到源码行号。
3. **不把推断写成结论**。文档里区分"已证实 / 待取证"。
4. **证据与代码同批提交**（commit 里含文档或注释中的行号引用）。
5. **不靠用户喂图找问题**。要自己用"源码规格 → 逐项比对 → 产出差异"的方式主动找。

## 3 证据来源（统一库优先，2026-12-10 修订）

**取证第一步永远是先查已有证据，不是重新取证。** 唯一权威入口 = `E:\逆向证据库\`（用 `index.html` file:// 直开检索）：

| 分区 | 装什么 | 何时查 |
|---|---|---|
| `analysis\` | REA 源码级主体（32 万文件/23.9GB，含 27 个反编译程序集） | 找托管结构/语义/原生框架证据，首选 |
| `工具卡库\` | 162 工具卡 + 对照页 + 契约 | 找某工具的原厂参数/证据 |
| `运行界面反编译\` | FrontendUI Design/WPF + CodeBuild + Managed | 找运行界面相关 |
| `原生逆向\` | 原生 SDK/模块反编译、命令映射台账 | 找原生 dll / 命令码 |
| `文档证据\` | 报告类证据 | 找报告/审计结论 |

主线内补充位置：`.testdata/rea/`（原生函数伪代码，如 `imvs6000-pseudocode/*.c`，证据文档正文引用处）；`docs/07-工具逆向/` **仅是指针/README，不再是证据存放处**。

**外部原始工作区**（如 `D:\MyWork\Rea逆向\analysis`）仅是旧来源，内容已入统一库 `analysis\`；**只在统一库不足时才用，且必须说明理由**。禁止当首选。

**避免重复反编译**：动手前先按分区+文件名+SHA256 查统一库有无对应产物，有则复用；新增产物落统一库并记录源 DLL SHA256/来源，不写回产品仓库。映射细节见 `E:\逆向证据库\路径引用修正清单.md`。

| 级别 | 来源 | 路径（统一库） |
|---|---|---|
| ① | 原厂反编译源码（优先） | `E:\逆向证据库\analysis\` / `运行界面反编译\` / `原生逆向\` |
| ② | 原厂配置文件 | `C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64\<模块>\` 下的 `ToolItemInfo.xml`（`displayType`）、`*AlgorithmTab.xml`、`*Cs.xml`；`decompiled/ColorFun/colorstyle*.xaml`（色值）；`decompiled/Lang/zh-cn.xaml`（文案） |
| ③ | 原厂实机截图 | 运行原厂程序，agent-desktop 截图 |

反编译目录里与画布最相关的文件：

```
WpfControls/base/diagramitemtemplate.xaml        节点 5 套模板 + 全部状态触发器
WpfControls/VMControls.WPF.Base/DiagramItem.xaml.cs    节点容器：拖动/端口/菜单
WpfControls/VMControls.WPF.Base/ItemsPage.cs           画布 ListView：框选/落点/空白点击
WpfControls/VMControls.WPF.Base/DiagramPage.xaml.cs    框选面板、批量移动、寻路
WpfControls/VMControls.WPF.Base/DiagramArea.xaml.cs    画布外壳、缩放、锁定
WpfControls/VMControls.WPF.Base/Connector.xaml(.cs)    端口
WpfControls/VMControls.WPF.Base/Connection.xaml.cs     连线
Controls/VM.Controls.Core/UIElementAdorner.cs          Adorner 定位机制（SetOffsets/GetDesiredTransform）
base/connection/connectionstyle.xaml                   连线样式
base/rectdragpanalbasestyle.xaml                       框选虚线框样式
```

## 4 五步流程

```
1 取证    grep 到具体行号 / 读配置项 / （必要时）截原厂实机图
2 定基线  写进 docs/collaboration/acceptance/<主题>.md：证据表（文件:行号 → 行为/数值）
3 对照   逐项比对现有实现，产出"已一致 / 未实现 / 不一致"三分类清单
4 实施   一次改一项，每项都能指出对应的证据行；改完立即构建
5 回归   能自动验证的自动验证；不能的（OLE 拖拽、需手势）明确交回用户验，并说明原因
```

## 5 取证手册

### 5.1 模板 / 样式类（XAML）

```powershell
# 找某状态触发了哪些设置
Select-String -Path <xaml> -Pattern 'IsModuleFailed|IsModuleForbidden|RunState' -Context 0,14
# 提取全部 TargetName/Property/Value（可程序化生成对照表）
Select-String -Path <xaml> -Pattern 'TargetName="([^"]+)" Property="([^"]+)" Value="([^"]*)"'
# 找几何定义
Select-String -Path <xaml> -Pattern 'PathGeometry x:Key=|NormalModulePathStyle'
```

### 5.2 行为链路类（CS）

先找入口事件，再顺着调用链读，别单点看：

```powershell
Select-String -Path <cs> -Pattern 'OnMouseLeftButtonDown|PreviewMouseMove|OnDrop|IsMouseDown' -Context 0,12
```

必须确认的三件事：**谁触发、改了谁、何时提交**。

### 5.3 类型/配置类（XML）

```powershell
# 节点形状由模块声明的 displayType 决定；未声明 = DEFAULT
Get-ChildItem '<模块目录>' -Filter ToolItemInfo.xml | ForEach-Object { [xml](Get-Content $_) }
```

### 5.4 色值 / 文案

```powershell
Select-String -Path docs/07-工具逆向/decompiled/ColorFun/colorstyle1.xaml -Pattern 'Col_EditProcess_'
Select-String -Path docs/07-工具逆向/decompiled/Lang/zh-cn.xaml -Pattern 'Tab_|Lang_'
```

### 5.5 工具链（原生 / 托管 / 实机，版本固定）

> **适配版本＝Ghidra 12.1.4**（REA 内置的就是它）。12.2 **不是适配版本**，即使把本机那份残缺解压补全也不要切过去；版本只认 12.1.4。

| 目标 | 能取到哪一层 | 首选工具 | 已知限制（实测） |
|---|---|---|---|
| **原生 C++**（算法库、模块 dll） | **REA MCP**：`mcp__rea__open_binary` → `binary_overview` / `inspect_native_exports` / `inspect_analysis_view` / `analyze_function` / `decompile_all` / `list_strings` | REA **自带适配版本 Ghidra 12.1.4** headless，不需要设 `JAVA_HOME`。**不要自备 Ghidra 12.2**：它既不是适配版本，本机 `.tools\ghidra\ghidra_12.2_PUBLIC` 与 `.tools\ghidra-full\` 还是残缺解压（只有 `Ghidra\`、`docs\`，没有 `support\analyzeHeadless.bat`），照它跑会「无输出」，极易误判成 Ghidra 不可用 |
| 手工 headless（REA 不可用时才用） | `E:\SunEyeVision_V2\.tools\ghidra-12.1.4-full\ghidra_12.1.4_PUBLIC\support\analyzeHeadless.bat`，`JAVA_HOME=E:\SunEyeVision_V2\.tools\jdk21-full\jdk-21.0.13.0.2+1` | 版本固定 **12.1.4 + JDK21**（Ghidra 12.x 不支持 JDK8/11）；先 `ls support\` 确认安装完整再判断能力 |
| **托管 .NET 结构层** | SHA256、MVID、CLI 头、元数据表行数、类型/字段/方法签名、`call_edges`、`field_accesses`、`#US` 字符串字面量 | `mcp__rea__inspect_managed_artifact`（先 `detail:"summary"`）、`inspect_managed_members`（用 `type_names` 收窄） | **不反编译 C#**（官方 limitation 原文：did not decompile C#）；`path` 必须以 `/` 开头并解析到**当前盘**（`/C:/…` 被拼成 `d:\C:\…`），C 盘原厂件先复制到工作区临时目录再分析，用完删除 |
| **托管 .NET 语义层**（逐行行为） | 可读方法体、赋值与调用顺序 | 已反编译树 `docs/07-工具逆向/decompiled/**`（首选）；缺文件用 JEB / ILSpy 补 | 证据落 `文件:行号`。**托管 DLL 不要交给 Ghidra**：`search_procedures` / `procedure_pseudo_code` 回 `provider_unavailable: managed_target_unsupported`，这是能力边界，不是工具坏了 |
| 实机界面 | `E:\SunEyeVision_V2\.tools\agent-desktop\agent-desktop.cmd`（`launch` / `snapshot` / `find` / `click` / `set-value` / `press` / `screenshot`） | **只能用 PowerShell 调用**：Git Bash 会把 `D:\…` 改成 `D:/…` → `launch` 报 `INVALID_ARGS: use a full path … drive + backslash`。`AGENT_DESKTOP_HOME` 指到工作区内目录；若报 `lock directory owner is neither this process's token owner nor its token user`，是 `C:\ProgramData\agent-desktop\<SID>\interaction.lock` 曾被管理员会话创建（owner=`BUILTIN\Administrators`），把该 SID 目录改名后重试（agent-desktop 会用当前令牌重建） |

**补证顺序：先复用，再补取**

1. **先查已有资产（唯一权威入口 = `E:\逆向证据库\`）**：按 §3 五分区查——`analysis\`（REA 源码级主体）、`工具卡库\`（162 卡+evidence.json）、`运行界面反编译\`、`原生逆向\`、`文档证据\`。用 `index.html` 检索。主线补充：`.testdata\rea\`（原生伪代码）、`docs\07-工具逆向\`（仅指针）、`docs\collaboration\acceptance\`、`.testdata\agent-desktop\`（方案与截图）。已有结论直接引用，**不重复取证、不重复反编译**。**外部工作区（D:\MyWork\Rea逆向 等）仅在上述都不足时使用，并说明理由。**
2. **缺「托管结构」**（有哪些类型/成员、谁调用谁、加载了哪些字符串）→ 先用 REA 托管视图：`inspect_managed_artifact` 定身份（SHA256 + MVID），`inspect_managed_members` + `type_names` 取签名、`call_edges`、`field_accesses`、`#US` 字面量。**这一层能快速定位"该看哪个方法"，但不能替代源码。**
3. **缺「托管语义」**（方法体逐行做什么、赋值顺序、默认值）→ 查已反编译树 `docs/07-工具逆向/decompiled/**`；文件缺了用 JEB / ILSpy 补，落盘到同构目录并记录源程序集 SHA256。
4. **缺「原生语义」** → REA 打开**具体模块 dll**（不要一上来开 52MB 的公共依赖），先 `inspect_native_exports` 找工厂/入口，再顺 vtable 与调用链逐个反编译。
5. **缺「实机行为」** → agent-desktop 驱动，截图必须带版本 + 方案 + 操作 + 观察状态。
6. **REA 会话是临时库，关闭即丢**：分析结论必须当轮落文档（模块 sha256 + 地址 `0x…` + 函数名 + 导出的 C++ 签名；托管侧记录 MVID + `evidence_id`），否则下次要整段重跑。

### 5.6 交互链路七段清单（一次手势/一次点击必须取全，缺段不得进入实施）

任何「用户操作 → 界面/数据变化」的迁移，按下列七段各取一条证据；**任一段空缺即视为未取证**，不得声称"已对齐"。

| # | 段 | 必须回答 | 典型证据 |
|---|---|---|---|
| 1 | 入口 | 哪个事件/命令触发？触发前有哪些前置判定（能否绘制、是否已达上限、是否被别的组占用）？ | 按钮 Command、`MouseDown` 入口、`CanExecute` |
| 2 | 数据源 | 这次操作读写的是**哪一个对象**？同屏是否还有外观相似的第二实例（例如 ROI 区与屏蔽区各持一份 `CurROIData`）？ | 属性名 + 构造/赋值点、`Binding` 的 Source |
| 3 | 状态 | 操作前后哪些开关/标志变化？谁负责互斥（同一时刻只允许一个组处于绘制态）？ | `IsStateForDrawROI` 一类 setter |
| 4 | 列表变更 | 新增/替换/清除的**精确规则**：按什么比较（类型？label？id？）、清几条、顺序、是否继承旧值、上限多少 | `ClearOldROI` / `ReplaceOldROI` / 上限常量 + 调用顺序 |
| 5 | 写回 | 值最终写到哪个字段/文件？单位是像素还是 0–1？默认值由谁给 | 提交方法 + 字段写入点 |
| 6 | 显示 | 回读时用什么换算变回界面？参数区与图像区是否吃**同一份**数据（很可能一个吃归一化、一个吃像素） | `GetIROI` 一类回读 + 控件样式绑定 |
| 7 | 清除与上限 | 达上限的表现（提示文案/回滚）、删除后的选中态、整图/空集合兜底 | 上限分支 + 删除回执 |

**反例（2026-11-30 ROI 链，真实返工）**：只取了第 3、5 段（控件内部手势与归一化公式）就判定"已同构"，漏了第 2 段（ROI 区与屏蔽区各持一份 `CurROIData`）、第 4 段（`InitMap` 在 `SelectType` 单值时映射为空 → `ClearOldROI` 清空同组前项）、第 6 段（参数栈吃归一化、图像控件吃像素）。结果落库值正确、界面位置尺寸全错、屏蔽区串值、输入框红框。**七段齐了再谈实施。**

**门槛**：七段证据先落到 `docs/collaboration/acceptance/<主题>.md` 或台账对应小节，**先落再改**；每处改码都要引用所在段的证据行。

## 6 已验证的原厂核心机制（可直接引用，不必重查）

| 机制 | 证据 | 要点 |
|---|---|---|
| 节点模板族 | `diagramitemtemplate.xaml:1789-1848` | Style 按 `DisplayType` 切 Template（NORMAL/Square/PROCESS/GROUP/NONE） |
| 节点形状 | 同文件 `1166-1181` | 模板内按 `TargetDisplayType` 换 Path.Data；IFBRANCH 同时把高度改 40 |
| 节点状态 | 同文件 `1182-1234` | OK 绿 / NG 红 / 配置错误灰虚线 3,2 / 禁用灰渐变 / 失败米色渐变+文字0.4 / 选中橙实线 |
| 端口 | `Connector.xaml` | 20×30 命中区，5×8 橙条 #FFA719，三边描边，悬停 8.5×12 |
| 端口出现 | `diagramitemtemplate.xaml:1152-1161` | 仅节点 `IsHited && !IsLockWorkArea` 时注入 |
| 空白点击 | `ItemsPage.cs:582-592` | 只记录框选起点，**不清除选中**（重写不调 base） |
| 框选 | `ItemsPage.cs:642-651` + `DiagramPage.xaml.cs:382` | 只在松开时收集框内节点，从不改 IsSelected；框选是 CurBoxOfItems 机制 |
| 拖动预览 | `DiagramItem.xaml.cs:654-672` | 真实控件 + 0.7 VisualBrush，放进 AdornerPanel |
| 拖动位移 | `UIElementAdorner.GetDesiredTransform` | 叠加 `TranslateTransform`，`SetOffsets` 后 `AdornerLayer.Update` |
| 拖动吸附 | `DiagramItem.xaml.cs:762-788` | 3px 死区 + 5px 量化 + 只在变化时重绘 |
| 落点 | `DiagramItem.xaml.cs:727` | 直接取预览 offset，无二次取整 |
| 对齐线 | `DiagramItem.xaml.cs:855-944` | 6 组精确相等，LightGreen 1px 虚线 5,2.5，两端留 5px |
| 执行防呆 | 原厂实机截图 | 参数未配置完整 → 弹「流程:1:3 节点名 模块参数未配置完整」并中止 |
| **特征匹配系列的工具关系** | `IMVSHPFeatureMatchModuCs.xml` vs `IMVSContourMatchModuCs.xml` | **HP 参数 53 ⊂ CM 参数 59，HP 独有 = 空**；CM 多出 NMS 多模型（`MultiModelMaxOverlap`/`NMSMaxOverlap`/`NMSSortType`）、`SkewX*`、`OutLinePointEnable`。两者 `Algorithm.xml` 差 7%、`dialoguistyle.xaml` 差 5 行。**HP 是 CM 的参数子集，不存在「HP 独有功能」**；`DialogUI` 39 vs 1874 行是窗口实现风格差异（CM 逻辑在 Data + XAML 触发器）。推论：共用层 `FeatureMatchCommonControl` 虽有 2 个引用者，但功能上是一个包含另一个 |

## 7 已知陷阱（真实踩过）

| 陷阱 | 表现 | 正确做法 |
|---|---|---|
| 先改后取证 | 改完再找依据，方向全错（把预览改成"连续跟随"） | 先读源码，再定实现 |
| 用我方截图当标准 | 把"颜色抽取是胶囊"当成原厂事实 | 查 `ToolItemInfo.xml` 的 displayType |
| 看错对象 | 对照 `ExecutionPortShape` 得出"端口配色不一致"，实际渲染是 `ConnectionPort` 模板 | 先确认运行时真正用的控件/模板 |
| 状态多份不同步 | `Ghosts` 与 `GhostMap` 两套状态，一处清空另一处没清 → 预览永久消失 | 生命周期收成一个对象（Ensure/Update/Dispose） |
| 每帧改视觉树 | 每帧 Remove/Add Children → 拖动卡顿 | 只建一次，之后只改变换；Adorner 层不参与画布布局 |
| 把两层压成一层 | 节点尺寸/布局塞进投影、形状塞进模板触发器，互相牵制 | 按原厂分层：模板族定布局，模板内定形状 |
| **按代码相似度判断"重复"** | 见我方两个面板长得像，就断言"原厂也共用一个、可合并"；实际查 `.csproj` 引用者后发现原厂只给系列内两个工具共用，第三个工具一直是自有面板 | **先查原厂引用关系**（`.csproj` 的 `ProjectReference`、`using`、`MergedDictionaries` 来源），再判重复；相似 ≠ 同源 |
| **按名字顺序推断枚举值** | 以为 `EnumEntry` 第 1 个 = 值 1；实际 `BinaryImage`=1、`Single`=2、`Double`=3，按顺序推会整体错位一位 | 只读 `<EnumEntry Value="…">`，不按出现顺序推断 |
| **先说"做不到"再查能力** | 断言 WPF 侧做不到 `EventTrigger`，实际本项目早已引用 `Microsoft.Xaml.Behaviors.Wpf` 并在用；断言某工具要改算法，实际枚举早已支持 6 种 | 主张"做不到/缺失"前，**先搜本方是否已有该能力**（包引用、枚举定义、能力判定函数） |
| **小工具默认"无需取证"** | 认为像素统计/颜色抽取/图像分割这类小工具没有触发条件，从未取证；实测分别有 4/3 条 `Triggers` 与 3/3/2 处 `CanTriggerRun` | **每个工具逐个取证**，包括"看起来简单"的；没有取证记录就等于没做 |
| **`Setter.TargetName` 指向不存在的控件** | 折叠列表里列了 24 项，其中 `ScoreLimitEnable` 在原厂 XML 里没有对应节点（冗余声明）；照单补齐会造出幽灵字段 | 取证时**核对每个 `TargetName` 在原厂 XML 中是否真实存在**，不存在的记为"原厂冗余"并跳过 |
| **认为所有工具走同一套声明通道** | 以为都要迁到 manifest，实际 `ImageSource` 用嵌入 `ImageSourceParameters.xml` + `DeclaredParameterSchema`（`visibleWhen`），语义已对齐 | 先确认声明通道（manifest / XML / 表驱动），**通道不同不代表未对齐** |
| **沿用旧规模数字** | 反复引用"该文件 229 行"，实际已增长到 847 行，导致工作量与风险估算全错 | 规模、引用数**每轮实测**，不引用历史结论 |
| **把"单测全绿"当界面可用** | 显示装配类问题（缺 `*DisplayUi`、缺输入行、字段 id 前缀重复）单测全过，只有真实渲染才崩 | 涉及参数页/结果页的改动，**探针必跑**；单测不能替代渲染验证 |
| **把代码注释里的结论当设计依据** | 见到 `// 轮廓点由系统类型承载，显示合同不再声明通道` 就判定"这是有意设计、不该补"，实际该注释无任何原件引用；同一句话在 ContourMatch / MarkFind / BlobLabels 三个工具里分别对应「分类错误」「功能缺失」「架构事实」三种不同状况 | 注释必须指得出原件文件与行号，否则视同未取证。判"有意设计"前先问：**这句话是谁写的、依据是什么** |

| **拿残缺的 Ghidra 目录断定"工具不可用"** | `.tools\ghidra\ghidra_12.2_PUBLIC` 只有 `Ghidra\` 和 `docs\`，跑 `support\analyzeHeadless.bat` 无任何输出，据此说"Ghidra 用不了"；实际 REA 自带 12.1.4 一直能用 | 先 `ls <ghidra>/support/` 确认完整；原生逆向**首选 REA MCP**，手工才用 `ghidra-12.1.4-full` |
| **用 Git Bash 调 agent-desktop** | `launch 'D:\…'` 返回 `INVALID_ARGS: use a full path … drive + backslash`，像工具坏了 | 一律走 PowerShell 调用（见 5.5），并把 `AGENT_DESKTOP_HOME` 指到工作区内 |
| **先说"这些能力新对话就没了"** | 把 MCP 工具、CLI、记忆里的路径当成"这个会话临时具备"的东西，遇到一次失败就宣布不可用 | MCP（`mcp__rea__*`）与磁盘 CLI 都是跨会话的；失败先分类：工具不存在 / 参数形态错 / 环境权限（租约、owner、路径改写），不要归因为"能力缺失" |
| **把「声明无消费者」当成工具层缺陷** | `ToolSchema.RoiGroups` / `RoiAssistDeclaration` 两个声明通道齐全，`Plugin.Wpf` 里**零命中**（框架不读）；表现为工具 `AddToGroup("Tab_ROI Area")` 抛「Unknown declared presentation group.」，极易误判成工具分组名写错 | 判「工具层还是框架层」前，**先搜声明类型的消费点**：`grep "\.RoiGroups" src/Plugin.Wpf`。零消费 = 框架断线，工具只能 `groupOverride` 临时造组并反复踩锚点/可见性坑 |
| **把「契约有类型」当成「链路已生效」** | `RoiGroupDeclaration` / `IToolDefinition.RoiEdit` / `ToolResultColumn.geometryMember` 都在，注释都写着「平台据此建控件」，但装配层没接线：`ResultDisplayDescriptor.EditorSchema` 合并时丢 `RoiGroups`、`ToolDefinition.BuildProjection` 的 PropertyList 分支漏传 `Geometry`、宿主 `RuntimeNodeConfigurationControl` 没传 `RoiEdit` | 契约存在 ≠ 生效。**追到实际读取点**：谁 new、谁赋值、谁传给下一层。中间任一环漏传都等于没有；三个断点现象完全相同（声明写了但界面没反应） |
| **分组标题重复当成工具多次挂载** | 同一 `Category` 出现 3 个标题（`ROI区域×3`），第一反应是工具挂载了多次；实际是 `DeclaredFieldsView.AddToGroupCore` 找不到 `_groupMetadata` 就 `new NativeParameterGroup(key)`，每个控件各成一组 | 分组标题数 == 组实例数。注册分组键时**必须三者同进**：`_groups` / `_groupPageKeys` / **`_groupMetadata`** |
| **用隐藏行当挂载锚点** | 用 `SuppressedFieldRows` 里的行做 `AddAfterField` 锚点，内容跟着锚点一起 `Collapsed`（`followAnchorVisibility` 默认 true），表现为「整组 ROI 消失」 | 内容不应依赖锚点：原厂 `Category` 与参数行同源，组按声明归位。必须用锚点时显式 `followAnchorVisibility: false`（平台先例 `BlobUiComposition.cs:950`） |
| **把 `PageOnlyPages` 当成页过滤器** | 参数名像“只显示这些页”，实际 `ParameterPresentationTree.Create:37-46` **只做排序 + 补空页**；而显示行固定落在 `FieldLayout("结果显示", …)`（`ManifestCompiler.DisplaySchema:350`），于是原厂整段注释掉的 Tab 又冒出来（划片拆分多出第三页签） | **API 名字不算证据，读实现再信**。原厂整段注释的 Tab 用 `ToolSettingsViewOptions.HiddenPages`：命中页不建 `TabItem`、不组装内容，分组与字段取值保留（等同原厂参数仍在配置文件里） |
| **参数页只验结构不验操作** | 页签数、行集合、模板键、`displayType` 全绿，但真实程序里单选点不动、开关一点就红框——因为宿主写入链在抛异常并被转成行级 `EditError` | 参数页/结果页的**可操作项必须在真实节点会话里点一遍**（`DivideImageParameterInteractionTests` / `ParameterPageProbe` 模式）。结构断言只能证明“画出来了”，不能证明“能用” |
| **取证拿错模块** | 同一功能在原厂常有两个模块：`IMVSPixelCountModu`（`ToolItemInfo.xml` 里 `isVisible=false`，工具箱隐藏）与 `IMVSPixelCountModuVA`（用户实际看到的）。按隐藏那个取证会得出“原厂只有两个阈值、结果表两列一行”，与已对齐的 32 区间模型完全相反，差点推翻正确实现 | 取证前先读该模块 `ToolItemInfo.xml`：核对 `isVisible`、`priority`、名称后缀（`VA`/变体），再与本方 Catalog 名称、顺序比对，确认是**同一身份**的模块才写结论 |
| **同一 id 出现在多份 Schema 就按 `Single` 取** | 已知两处同源缺陷：`CandidateInputValidation:41-42`（编辑期校验）与 `DocumentSession.ReferenceSelections:38-42`（打开绑定/订阅时的来源查询），都用 `Single` 跨「执行 + 设置 + 显示」三份 Schema 解析端口，而执行契约**故意**把参数以可选副本写进去（`ManifestCompiler.ExecutionSchema:207-214`）。表现分别是“任何参数写入都抛 `Sequence contains more than one matching element`（点不动/红框）”和“点绑定就报‘目标字段缺失或正式声明身份不唯一’” | 多份声明是设计不是脏数据。按**最具体的声明**取：设置契约（参数行实际编辑的那份）→ 显示契约 → 执行契约（输入端口）；禁用 `Single` 做跨 Schema 解析。凡新增“按字段 id 找端口”的调用点，都按这条写 |
| **公式对但链路错**（2026-11-30 ROI） | 逐行抄对了 `CircleCaliperROI.cs:248-261` 的归一化公式，落库值实测与鼠标落点完全一致，就判定"绘制已同构"；实际漏了数据源分组、清除规则、显示值域三处，界面位置尺寸全错 | 公式只覆盖七段里的第 5 段。**先做题干链路表（5.6 七段），再抄公式**；落库正确不等于界面正确，必须另取"回读换算"证据 |
| **把原厂的可变列表操作塞进单对象提案** | 原厂绘制完成是「先 `ROIList.Add`，再 `ClearOldROI` 删旧」，一次手势改多项；我把它塞进 `RoiDocumentStore.TryApply` 的 `Create` 分支，实机立刻抛 `单对象提案必须回传一个受影响对象`（`NativeRoiSession.cs:535`） | 遇到"原厂一次改多项、我方契约只接受单对象"时，**先改契约语义（放宽校验并明确 `Affected` 含义），再实施**；不要在文档库层私自删行绕过校验 |
| **迁了状态字段却漏了置位点** | `VmIO.isNull` 与 `GetValueCount` 的短路判断逐行迁了过来，但**原厂在结果回调写入端口后置 `isNull=false`**（`VmSolution.cs:4278`）这一步没迁。结果所有端口「值个数」恒 0，表现为「先运行、后选中节点」时结果表与图形空白，而「选中后运行」正常（后者走订阅事件不查计数）。判断耗时三轮加日志才定位 | 迁移**带默认值的状态字段**时，必须同时找出它的**全部置位点**（`grep "<字段> ="` 覆盖全程序集，不止定义处），逐个确认是否落地；只迁定义 + 读取分支 = 状态永远停在默认值。同类高危字段：`isNull`/`needRebuild`/`isDirty` 一类布尔开关 |
| **刚整理完统一库却去旧路径找证据**（2026-12-10） | 统一库 `E:\逆向证据库\` 建好当天，找 `SM_SP_LoadLib` 证据时第一反应去了外部旧路径 `D:\MyWork\Rea逆向\analysis`；还把新证据 decompile/vm-evidence 误迁进主线 `docs/07-工具逆向/`（该处约定为指针，不是存放处）。用户直接指出矛盾 | **取证第一步强制查 §3 统一库五分区**，再主线 `.testdata\rea\`；外部工作区仅在上述不足时用且说明理由。**新证据只写统一库**，不写回产品仓库。动手反编译前先按分区+文件名+SHA256 查重，避免重复反编译 |

## 8 交付物格式

```markdown
## 证据
| 项 | 原厂值 | 证据 |
|---|---|---|
| … | … | diagramitemtemplate.xaml:1182 |

## 对照
| 项 | 原厂 | 我方 | 判定 |
|---|---|---|---|

## 结论
已一致 / 未实现 / 不一致（并给出实施顺序）
```

## 9 完成检查

### 9.0 门禁（先过这一条，否则不许改码）

- [ ] **本次涉及的每条链，5.6 七段各有证据行并已落文档**（台账/acceptance）。缺任一段 → 只允许继续取证，不允许改码
- [ ] 每处改动都能立刻说出"它对应哪一段的哪一行"；说不出 → 停手补证
- [ ] 涉及"原厂一次改多项、我方单对象/单值契约"时，已先写明契约怎么改，再动实现（不在下层私自绕过校验）

- [ ] 每条结论都有 `文件:行号`
- [ ] 本轮每个"决定行为"的改动都能指到证据行；确实无法取证的改动已标注"待取证"并单列，不混在"已对齐"里
- [ ] 文档区分"已证实 / 待取证"
- [ ] 未实现项列入清单，标注优先级
- [ ] 构建 0 错误、Release 产物已更新
- [ ] 无法自动化验证的部分，明确说明原因并交给用户验

### 9.1 取证完备性

- [ ] 该工具**逐个**取过证（含"看起来简单"的小工具），无遗漏
- [ ] 每个 `Setter.TargetName` 都在原厂 XML 里**核对过存在性**，冗余声明单独列出
- [ ] 枚举取值读的是 `<EnumEntry Value>`，不是按出现顺序推断
- [ ] 声明通道已确认（manifest / 嵌入 XML / 表驱动），未把"通道不同"当成"未对齐"
- [ ] 规模、引用数、行号为本轮**实测**，未沿用历史数字
- [ ] 原生证据带**模块 sha256 + 地址 `0x…`**（REA/Ghidra 会话是临时库，不落盘就等于没取）
- [ ] 托管结构层证据带 **SHA256 + MVID + `evidence_id`**；"成员存在/调用边存在"只能证明结构，逐行行为结论仍须落到 `decompiled/` 的 `文件:行号`

### 9.2 判断依据

- [ ] 主张"原厂共用一个实现、应予合并"前，已列出原厂 `.csproj` / `using` 的**引用者清单**
- [ ] 主张"做不到"前，已搜索本方是否存在该能力（包引用、枚举、能力判定函数）
- [ ] 主张"要改算法"前，已确认算法侧**真的不支持**（读枚举与 `IsSupported` 一类判定）
- [ ] 未把"我方代码相似"当作"原厂同源"的证据

### 9.3 验证方式

- [ ] 涉及参数页/结果页：探针跑过，四个 batch 全 PASS
- [ ] 参数页/结果页的**可操作项**（单选组、开关、数值、下拉、弹层）已在**真实节点会话**里逐个操作过，不只是断言结构
- [ ] 页签集合与顺序按原厂 `AlgorithmTab.xml` 的 `<Tab>` 逐条核对；原厂整段注释的 Tab 不得出现
- [ ] 涉及契约/声明：相关测试套件全绿，并**说明 SDK 既存失败项**
- [ ] 涉及发布载荷：确认新增程序集**已在载荷目录**（封存是按目录整体封，不是白名单）
- [ ] 单测全绿但界面可能崩的改动，已明确标注"需人工走查"
