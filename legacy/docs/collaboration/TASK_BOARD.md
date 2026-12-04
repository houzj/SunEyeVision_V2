# 任务板（TASK_BOARD）

> 2026-12-01 重新整合。整合依据：本会话实测的代码状态 + 原厂对照结论。
> 旧任务板内容已归入文末「附录：历史结论存档」，不丢信息。
> 维护约定：任务只在本文件登记；会话任务列表只放当前阶段活动卡；完成时回填状态并留验证证据。

## 一、当前状态（2026-12-01 收口时点）

| 领域 | 已完成 | 关键缺口 |
|---|---|---|
| 主界面 | 原厂主窗接入（`--native-shell` 可跑）、资源自包含（移出 myLibs/498 个原厂 dll 仍可启动）、菜单 6 项/工具栏 15 项/13 分类/画布/结果区/状态栏 | 默认启动仍走自研壳；工具箱显示原厂模块 |
| 控件迁移 | 原厂 4 库真实类型 680 个、缺 29（14 个真缺）；卡尺 41 类缺 0；节点/连接/画布/工具箱/结果视图/参数页外壳均已迁 | 参数页宿主仍用自研 `RuntimeToolEditorWindow`；自研件混入迁移目录 6 文件；自研 `Native` 前缀 61 文件；10 个工具直引迁移内部类 |
| 工具服务链 | 声明/画布模块/参数持久化/输入通道/结果发布 5 段已迁 | 硬断点 3 处：参数页宿主、执行入口、图像共享空间（无任何实现） |
| 执行内核 | `PlatformKernel` 226 函数路由、`ExecuteOnce/ExecuteOnceEX`、输入通道、`.Sev` 持久化、L1–L6 流程执行 | 执行三层**零引用**内核（UI 仍走自研引擎）；206 桩中 140 处显式失败未分类；进程隔离未做 |
| 启动链 | **已完成**：默认启动走 AppBoot（原厂 App.cs 编排）+ ProgramHostSeam 三钩子 + 引导页 WecPage；看门狗超时根因已修（提交 267e57c8c） | — |
| 现存缺陷 | — | 节点编号跨流程全局池（`DocumentSession.NodeClipboard.cs:161`） |

## 二、优先级规则

| 级别 | 判据 | 含义 |
|---|---|---|
| **P0** | 阻塞"用户能用"的完整链 | 打开软件 → 看到**本方工具** → 打开参数 → 执行出结果。缺任何一环，前面的迁移都看不到效果 |
| **P1** | P0 的前置或会引发 P0 返工 | 不修它，P0 做完也要回炉（编号缺陷、图像传递机制、内核可用性） |
| **P2** | 质量与边界收口 | 不影响功能可用，但欠账会随规模放大（架构归位、命名、pending、失败用例） |
| **P3** | 后续能力 | 依赖 P0 完成才有意义（进程隔离、全局变量、帮助、桩盘点） |

## 三、P0 关键路径（串行，当前阶段）

| 编号 | 任务 | 目标 | 验收 | 依赖 | 状态 |
|---|---|---|---|---|---|
| P0-1 | 切默认路径到原厂壳 | 双击 exe 即原厂主界面 | 默认启动直达主窗（AppBoot 编排，用户已验收）；无引导页/闪屏残留；全量 Rebuild 0 错误 | — | **已完成**（2026-12-01 前漏记，实测 `App.xaml.cs:572` 默认走 AppBoot） |
| P0-2 | 本方工具声明接入 `Module(sp)` | 工具箱 13 分类里显示**本方工具**；`ModulePathGenerate.txt` 改本方工具名 | 拖出节点后 `VmModule.ModuleTypeName` 为本方工具 ID；无原厂模块声明残留 | P0-1 | 待开始 |
| P0-3 | 参数页宿主换 `ParamsTabControlBase` | 调试窗口从自研 `RuntimeToolEditorWindow` + `NativeToolEditorFrame` 切到迁移版参数配置窗口 | 打开参数页显示本方工具参数；四键（运行/连续/停止/确定）可用 | P0-2 | 待开始（**前置渲染断点已修**：原厂 XML 行 → 真实控件，`--params-probe` 取证 2026-12-01，见 CURRENT_TASK 顶部批次） |
| P0-4 | 执行入口接内核最短链 | UI 单次执行 → `IMVS_ExecuteOnce_V30`，跑通"图像源→Blob→结果表"，与自研引擎结果对比 | 同方案下两路径结果逐项一致；不一致项有差异表 | P0-3 | 待开始 |
| P0-5 | 真源切换 | 执行/结果走内核；UI 数据源从 `DocumentSession` 切到 `VmSolution` | 全部运行入口走内核；流程树/画布绑 `VmSolution`；保存重开一致 | P0-4 | 待开始 |

## 四、P1 支撑（可与 P0 并行部分）

| 编号 | 任务 | 为什么在 P1 | 验收 | 依赖 | 状态 |
|---|---|---|---|---|---|
| P1-1 | 复验内核执行链 | 现有结论来自历史 PASS；当前代码未复验。地基不明就接 P0-4 会返工 | `PlatformModuleProbe` 跑通 + `Scope=Framework` 与基线一致 | — | 待开始 |
| P1-2 | 修节点编号归属 | 现存缺陷；切真源前不修，缺陷会被搬进内核路径 | 两流程各建节点→删其一→另一个不受影响；保存重开一致 | — | 待开始 |
| P1-3 | 图像共享空间与租约 | 工具间传图机制缺失（无 `ImageBuffer/ImagePool/ImageLease` 任何实现），P0-4 的对比结论会因传递机制不同而失真 | 多模块串联时图像只保留一份；删除/关闭无泄漏 | — | 待开始 |
| P1-4 | 删自研壳 | 纯删除；主窗不引用任何自研壳控件 | 全量 Rebuild 0 错误；无残留引用 | P0-1 | 待开始 |

## 五、P2 质量收口

| 编号 | 任务 | 内容 | 状态 |
|---|---|---|---|
| P2-1 | 架构归位 S1（目录） | 自研件移出迁移目录：`NativeToolEditorFrame`、`PropertyList`（6 文件）；迁移目录只留原厂件 | 待开始 |
| P2-2 | 控件补齐 | ROI 形状按钮族 5 个（Cross/Rect/XY/Arrow/AssistCross RadioButton）+ `ROIConfigControl` + `RealTimeAcqControl` 转正 | 待开始 |
| P2-3 | pending 残留清理 | 全仓扫描"正式文件已存在"的 `.pending`（已知 7 个卡尺类）并删除 | 待开始 |
| P2-4 | 工具结果呈现收敛 | 工具改引公共面结果呈现；`PropertyList` UI 在 P0-5 后删除 | 待开始 |
| P2-5 | 命名迁移 | 清除 `SourceControls` 的 Hik 厂商命名（24 文件）；`Vm` 前缀公开类型改名；自研类去 `Native` 前缀（61 文件） | 待开始 |
| P2-6 | 修 30 个失败用例 | `Scope=Framework` 失败项定性并清零。2026-12-01 实测剩 **4**（节点图标路径×2、参数窗口 ContextMenu、Blob ROI 命令；stash 基线对照确认存量，与参数页修复无关） | 进行中 |

## 六、P3 后续能力

| 编号 | 任务 | 说明 |
|---|---|---|
| P3-1 | 模块进程隔离 | 原厂模块在 Server 进程执行，本方同进程；隔离属独立能力 |
| P3-2 | 内核桩盘点 | 206 桩 / 140 处显式失败项分类：必做 / 可保留 / 不可达 |
| P3-3 | 全局变量收尾 | 窗口内删除变量验收 + `.gvar` 导入导出（当前仅 2 处引用） |
| P3-4 | 帮助与多语言 | 帮助内容未接（语言包已部署）；标定引导仍为显式失败占位 |
| P3-5 | 删自研执行引擎 | P0-5 稳定后逐层删除 `WorkflowExecutionEngine` |

## 七、闭口口径

| 范围 | 闭口条件 |
|---|---|
| 主界面接入 | P0-1 + P0-2 + P1-4 完成，默认启动即原厂壳且工具箱为本方工具 |
| 工具链 | P0-3 完成，参数页/四键/ROI 可在**真实节点会话**里操作通过 |
| 工作流引擎迁移 | P0-4 + P0-5 + P1-1 + P3-5 完成（UI 入口 → 内核 → 结果单链贯通，自研引擎退役） |
| 组件级（可提前闭口） | `PlatformKernel` 路由/错误码/桩、`.Sev` 持久化、迁入控件本身（构建+定向用例通过） |

**未验证项须单列**，不得混入"已完成"：节点拖动/连线/框选（OLE 拖拽，无法自动化）、图像共享空间、进程隔离、帮助内容。

---

## 附录：历史结论存档（2026-12-01 前）

### A. 原厂控件库分法（实测）

| dll | 类数 | 大小 | 职责 |
|---|---|---|---|
| `VM.Controls` | 333 | 744KB | 基础控件（BaseWindow/HikMessageBox/IconMenuItem…） |
| `VMControls.WPF` | 376 | 2226KB | 工作区（ModuleResultView/DiagramArea/DiagramPage/DiagramItem/Connector/Connection/ToolBox/ParamsTabControlBase…） |
| `Apps.XmlUI` | 171 | 1015KB | 参数页 UI（ParamTabControl/ParamTabUI/EaVmModuleTreeNode/PreLoadPage） |
| `VM.PcUI` | 179 | 916KB | PcUI 控件族（HikPcUI.*） |
| `Apps.Style` | 1 | 930KB | 纯资源库（样式/图标） |
| `VMControls.Interface` | 16 | 37KB | 契约层（IModuleResultView/IROISelecter） |
| `Apps.Data` | 142 | 150KB | 数据模型 |
| `Apps.UIHelper` | 50 | 51KB | 附加行为 |

工具侧拆三个 dll：`XxxModule.dll`（算法，零 UI）／`XxxModuleControl.dll`（UI，引 6 个控件库）／`XxxModuleCs.dll`（参数模型，只引 Interface）。

### B. 本方控件归属规则

| 层 | 目录 | 允许放什么 |
|---|---|---|
| 基类 | `Controls/Foundation/` | `BaseWindow` 等 |
| 迁移件 | `Controls/Native/**` | 只放迁移件，保持原厂层级 |
| 公共呈现 | `Presenters/**` | 工具唯一可见面 |
| 适配 | `Adapters/**` | 声明→控件映射 |
| 契约 | `Plugin.Contracts` / `SourceContracts` | 工具可见接口 |
| 样式 | `Themes/**` | 样式/图标/品牌 |

四条硬规则：迁移目录不放自研、自研不用 `Native` 前缀、工具不直引迁移内部、迁移命名空间对应原厂。

### C. 工具服务链分段

已迁：工具声明、画布模块实例、参数持久化、输入通道（`IMVS_SetInput*`、`IMVS_SubscribeResultEx`）、结果发布。
硬断点：参数页宿主（P0-3）、执行入口（P0-4）、图像共享空间（P1-3）。
双轨：工具箱声明（P0-2）、工具插件运行时与内核模块体系（P0-4 一并归）。

### D. 启动链（原厂序列，待迁）

`App.OnStartup`（`App.cs:92-231`）：WelcomeDialog 线程 → `BeforeStartPart`（SoftEncrypt/InitColor/TrialVersionInit/CPUConfig/LoadAccessInfo/VmSolution 接管/Ioc 注册）→ `BeforeStartMian`（MainWindowData + PreLoad + `ServerManager.InitServer`）→ 关闪屏 → `AppAfterStart`（命令行方案/GuideWindow）→ `ShowMainWindow`（`App.cs:354-366`）→ 最近方案 → 授权提醒 → `UpdateTitleBinding` → 最大化。

本方现状：启动视图齐备（WelcomeDialog/PreLoadPage/GuideWindow/MainWindow/SolutionManagerDialog/LoginWindow），编排未迁；引导页已换本方矢量资源、版本读 `AppVersionInfo`。

### E. 已完成的重大批次

资源自包含验证（移出 `myLibs` + 删 498 个原厂模块 dll 仍可启动）、引导页 S2（17 个矢量图标 + `Generic.xaml` 并入 BaseWindow 治本 + `ShowEnable` 配置）、`PlatformKernel` 与 `.Sev` 持久化、卡尺 41 类迁移、画布核心强连通块、注释层、参数页数值校验回退等（细节见 `CURRENT_TASK.md` 与 `git log`）。

## 八、原厂壳接入路线（一步一步接实际实现）

### 8.0 前提

原厂壳（`MainWindow` + `VmMainViewConfigControl`）本身只是**视图**，它不认识我们的工具与引擎。实际实现通过 6 个接缝注入，每个接缝可独立接、独立验证、独立回退——不要一次全接。

### 8.1 六个接缝（实测位置）

| # | 接缝 | 位置 | 现状 |
|---|---|---|---|
| S1 | 窗口与区域装配 | `Views/Main/MainWindow.xaml` → `VmMainViewConfigControl` → `MainViewControl` | ✅ 已通（壳能显示各区域） |
| S2 | 工具箱数据源 | `Shell/External/ToolBoxData.cs:268 LoadData()`（读 `Module(sp)` + `ModulePathGenerate.txt`） | ⚠️ 读的是原厂模块声明 |
| S3 | 节点创建 | `ToolItemGrid.cs:145 PreviewMouseMove` → `DiagramPage._dragDrop`（OLE 拖拽） | ⚠️ 拖拽链未验证；依赖 `ExtensionItemDecorator.Services` |
| S4 | 参数页 | `MainWindowRuntimeEditing.cs:152` `new RuntimeToolEditorWindow(control, node.ToolType)` | ⚠️ 自研窗口；迁移版 `ParamsTabControlBase` 未接（**渲染层已通**：原厂 XML 行 → 真实控件，UserTempConverter 机制还原，`--params-probe` 取证） |
| S5 | 执行 | `RootWorkflowConfigurationWindow` 构造注入 `_run/_repeat/_stop` 委托（`xaml.cs:24`），按钮调 `await (_run ?? throw ...)()`（`:98`） | ⚠️ 委托目标是自研引擎；内核 `IMVS_ExecuteOnce_V30` 未被调用 |
| S6 | 结果 | `ModuleResultView.xaml:238 resultTreeView.ItemsSource="{Binding ResultData}"`；`ModuleDisplayDecorator.cs:1199 ResultData.Add(vmModule)` | ⚠️ 行对象必须是 `VmModule`，本方工具尚未是 `VmModule` |

### 8.2 接入顺序（每步都能独立看到效果）

| 阶段 | 接什么 | 怎么接 | 验证（看得见的现象） | 失败表现 |
|---|---|---|---|---|
| **A. 工具上架** | S2 | 生成 `Module(sp)` 声明（`ToolGroup.xml` + `ToolItemInfo.xml`）+ `ModulePathGenerate.txt` 指向本方工具 | 工具箱分类里出现**本方工具名** | 工具箱空 / 仍是 IMVS* 原厂模块 |
| **B. 拖出节点** | S3 | 先解决 `ExtensionItemDecorator.Services` 在 Popup 内取不到画布服务；再验证拖拽落点 | 画布出现本方工具节点，双击无异常 | 拖不动（已确认现象）/ 节点出现但 `ModuleTypeName` 错 |
| **C. 打开参数** | S4 | 把 `MainWindowRuntimeEditing.cs:152` 的目标换成 `ParamsTabControlBase`（携带 `AlgorithmTabRoot` 数据源） | 参数页显示本方工具的参数分组 | 空窗 / 参数不显示 / 四键不可用 |
| **D. 执行一次** | S5 | 把构造时传入的 `_run` 委托改指内核 `IMVS_ExecuteOnce_V30`（同方案与自研引擎对比） | 点击单次执行，结果表出现数值 | 抛 `正式执行入口尚未接入` / 结果表空 |
| **E. 结果显示** | S6 | 让工具成为 `VmModule` 后，`ResultData` 自动有行；工具声明→结果行映射接上 | 结果树/结果表显示工具声明的字段 | 结果树空（`ResultData` 无行） |
| **F. 真源统一** | S1+S5+S6 | UI 数据源统一 `VmSolution`，`DocumentSession` 退场 | 保存/重开后流程与结果一致 | 双份数据不同步 |

### 8.3 关键约束

1. **B 必须在 A 之后**：没有本方工具声明，拖出来的还是原厂模块。
2. **D 必须在 C 之后**：参数没接上，执行时模块参数为空，结果没有意义。
3. **E 依赖 D**：`ResultData` 的行是 `VmModule`，只有工具走内核模块体系才有行。
4. **S3 的 OLE 拖拽无法自动化**：B 阶段验证必须人工拖一次，或用代码直接构造 `VmModule` 走"模型级"验证再回到 UI。
5. 每阶段完成都要**全量 Rebuild + Release 运行**，不要累积到 F 才验。

## 九、完整生态接入蓝图（以原厂框架为骨架）

### 9.1 骨架（已就位）

```
原厂壳（MainWindow/TitleBar/VmMainViewConfigControl/画布/工具箱/结果区）
  + 数据模型 VmSolution / VmProcedure / VmModule（SourceModel，已迁）
  + 执行内核 PlatformKernel（226 路由 + ExecuteOnce + 输入通道 + 结果发布）
  + 启动序列（--native-boot 已跑通）
```

### 9.2 生态域落点与状态（实测文件数）

| 域 | 本仓落点 | 状态 | 接入顺序 |
|---|---|---|---|
| 工具 | `tools/*`（19 个）+ `Plugin.Contracts` | 已建工具，未接框架（P0-2/P0-3） | ① |
| 图像源 | `ImageSource` 相关 138 文件 | 已迁 | ② 执行的前置 |
| 执行 | `PlatformKernel` | 已迁，UI 未接（P0-4/P0-5） | ② |
| 通讯 | `GateWay` 357 文件、`SerialPort` 15、`Plc` 6、`ModbusTcp` 2 | 框架已迁，触发未接 | ③ |
| 全局变量 | `GlobalVariable` 88 文件 | 已迁，窗口可用（P3-3 收尾） | ③ |
| 标定 | `Calib` 29 文件 | 已迁，未接工具输入 | ④ |
| 逻辑控制 | `IfBranch` 2、`GroupModule` 7 | 部分 | ④ |
| 脚本 | `ScriptEngine` **0**（`GlobalScriptUI` 已迁） | 引擎缺 | ⑤ 需补 |
| 结果导出/历史 | `ResultExport` **0** | 缺 | ⑤ |
| 帮助/多语言 | `HelpDocument` 8、Lang 已部署 | 部分 | ⑥ |
| 权限/授权 | `AccessManager` 13 | 已迁（AccessInfo 已补） | 已通 |

### 9.3 接入原则（与前面各章一致）

1. **骨架不动**：壳、模型、内核都是迁移件，生态能力通过接缝挂上去，不新造并行结构
2. **资源和品牌用本方**：所有页面用本方样式/图标/LOGO（已做：闪屏、引导页、主窗 logo、版本）
3. **工具只依赖公共面**：`Presenters` + 契约，不直引 `Controls/Native/**`
4. **每个域接入必须有可见验证**：能在一个真实方案里跑出结果，不是"编译通过"
5. **未取证不动手**：缺原厂证据的域（脚本引擎、结果导出）先取证再实施

### 9.4 与 P0 的关系

P0（工具→参数→执行→结果）是生态的**第一条竖切**：它把"骨架"与"一个真实工具"打通。
打通之后，其余域（图像源/通讯/标定/变量/逻辑/脚本）都是横向扩展，复用同一条链，不需要重做骨架。

---

## 十、框架层对齐批次（2026-12-03 新增，先定义再实施）

> 依据：`docs/collaboration/acceptance/框架能力清单与迁移状态-20261203.html`（57 项）、`节点运行服务语义契约-20261203.html`。
> 范围：画布节点、工具、执行、结果工作区；**不含**标题栏/菜单/工具栏/启动/权限/帮助/脚本。

### 10.1 能力现状

| 状态 | 数量 | 主要项 |
|---|---|---|
| 完整迁移 | 6 | 节点模型、选中/拖动/连线、双击参数页、工具箱上架、参数页渲染、日志错误码 |
| 语义实现 | 19 | 节点创建/命名/删除/就绪校验、工具声明/装载/默认值/ROI/结果发布、单次/连续执行、状态回调、计数、停止、持久化、装载路径 |
| 未实现/未对齐 | 16 | 禁用剪枝、依赖调度、并行、分支、组、耗时、全屏 ROI；渲染：开窗 ROI、执行刷新、关窗残留、运行遮罩、下拉序号 |
| 证据不足 | 16 | 选中/切换渲染、停止复位、删除后清理、页签切换、结果树/历史、状态刷新、参数订阅、NG 传播、子程序、撤销、缓存 |

### 10.2 执行语义已取证（原厂实测）

- 执行是**异步消息投递**（`CProcedureMngForSp::ExecuteOnce` → `SPExecuteOnce` 组消息发送），不是就地调用
- 分支**并行**：5 个 Blob 实例同毫秒、5 线程；扇入节点等待上游；末端扇出并行
- 组是容器：组内**串行**、组耗时为子模块聚合、算法耗时为 0
- 连续执行：**固定周期 ≈100 ms**（起点到起点），停止为**排空当前轮**
- 禁用：**递归跳过下游整支路**
- 执行前 `CheckBeforeRun`：空流程报“等待添加组件”；非禁用且 `IsReady=false` 报“流程名:模块ID 模块名 模块参数未配置完整”，拒绝执行
- 节点状态 6+1 态；NG 不阻断后续（`StopWhenNG` 默认关）；耗时需按**关键路径**统计
- **本方**：`SevExecutionEngine` 166 行为自研最小实现；`CheckBeforeRun` 存在但无调用点

### 10.3 批次任务

| 编号 | 任务 | 状态 | 依赖 | 验收 |
|---|---|---|---|---|
| F1 | 执行调度器（依赖/并行/分支/组/禁用/耗时/停止） | 已完成（`e0a8dbbd4`） | — | 依赖图并行波次、禁用剪枝、组作用域、计数按流程；实机待验 |
| F2 | 状态与结果回调对齐 | 已完成（`865ecdcf2`） | F1 | 连续运行三入口、模块结果回调（bIsSelfExecute）、执行前校验；实机待验 |
| F3 | 渲染与缓存对齐（含实例序号、叠层） | 进行中（流程耗时已回填 `753ca4133`） | F2 | 余：算法/模块耗时分离、下拉实例序号（缺命名规则证据） |
| F4 | 交互与 ROI（选中/切节点/开窗/关窗） | 进行中 | F3 | 开窗 ROI 已接；关窗逻辑与原厂同源；全屏 ROI 缺原厂截图证据 |
| R3 | 修“开窗切换输入图 + ROI 可绘制” | 已实现（`b2eb77a16`），待实机复验 | — | 参数页可画 ROI，图像为上游输入 |
| R5 | 修“关窗后检测区叠加” | 无需改码（与原厂同源 `:844/845/854`），待实测确认 | — | 与原厂关窗后表现一致 |
| R10 | 修“图像下拉实例序号” | 阻塞：缺原厂命名规则证据 | — | 需原厂新建/删除/重开各一次记录编号 |

### 10.4 待补证

1. NG 传播（失败节点带下游，`StopWhenNG` 开/关各一次）
2. 子程序（Subroutine，非组）
3. 参数订阅条件、结果订阅条件
4. 缓存交换时序与实例序号
5. 全屏 ROI 成对截图（选中/开窗/关窗）
