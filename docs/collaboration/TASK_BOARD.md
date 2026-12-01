# 任务板（TASK_BOARD）

> 2026-12-01 重整。会话任务列表已归并到这里：**后续只在本文件维护任务**，会话里只保留当前批次的活动卡。
> 原则（rule-004 / rule-008 / rule-023）：不做兼容层；一切对标以原厂证据为准；不引用原厂 dll，能力在本方框架逆向实现。

## 一、主线与边界

| 项 | 结论 |
|---|---|
| 主线 | A 路线：整块逆向迁移原厂**框架层**（壳/画布/参数页/数据模型），工具与算法用本方实现 |
| 不搬 | 原厂 498 个模块 dll、`myLibs`（VM.Core/VM.Controls 等）——已从发布目录移除，验证过：无它们壳仍可启动 |
| 外部数据 | `Module(sp)` 的 XML 声明、`ModulePathGenerate.txt`、`Lang/*.xaml`、`Resources/*`、`RelatioData.xaml` |
| 当前入口 | `SunEyeVision.UI.exe --native-shell`（探针），默认仍走自研壳，直到本板 P1 完成 |

## 二、批次与依赖

```
P0 资源自包含（已完成）
  └─ P1 主界面接管（进行中）──┬─ P2 本方工具接入框架
                              └─ P3 参数页/结果/执行链
                                    └─ P4 删除自研壳
                                          └─ P5 后续大块（全局变量/相机/通讯/隔离/标定）
```

## 三、任务清单

### P1 主界面接管（当前批次）

| 编号 | 任务 | 目标 | 验收口径 | 依赖 | 状态 |
|---|---|---|---|---|---|
| P1-1 | 原厂主窗接入 | 主窗 = `Views.Main.MainWindow` + `MainWindowData`，菜单/工具栏/工具箱/画布/结果区/状态栏全部来自本方迁移代码 | `--native-shell` 下 `templateNull=False`、`menuCount=6`、`menuToolCount=15`、`partView 1366×687` | — | 已完成 |
| P1-2 | 资源自包含 | 运行期不依赖 `C:\Program Files\VisionMaster4.4.0` | 移除 myLibs + 498 个原厂 dll 后仍能启动（已实测） | P1-1 | 已完成 |
| P1-3 | 本方工具声明接入 `Module(sp)` | 工具箱显示本方工具；`ModulePathGenerate.txt` 改本方工具名；为每个工具生成 `ToolGroup.xml` + `ToolItemInfo.xml`（Runtime 指向 `SunEyeVision.Tool.*`） | 工具箱 13 分类里出现本方工具；拖出节点后 `VmModule.ModuleTypeName` 为本方工具 ID | P1-2 | 进行中 |
| P1-4 | 交互验收（人工） | 拖工具→节点出现→参数页→单次执行 | 人工操作录像/截图；OLE 拖拽无法自动化（已记录边界） | P1-3 | 待开始 |
| P1-5 | 切默认路径 | `App.config` 写 `StartClientMode=0`，默认启动即原厂壳；自研壳同批回归 | 默认启动直达原厂主窗；起始页/方案管理器仍正常 | P1-4 | 待开始 |
| P1-6 | 删自研壳 | 删除 `ShellTopBarControl`、`DeferredWorkspaceHostControl`、`DeferredImageResultHostControl`、`StatusBarControl`、`SUNEYE_CANVAS`、`VmSolutionProbeWindow` 与 `MainWindow` 的 12 个 partial | 全量 Rebuild 0 错误；无残留引用 | P1-5 | 待开始 |

### P2 本方工具接入框架

| 编号 | 任务 | 目标 | 验收口径 | 依赖 | 状态 |
|---|---|---|---|---|---|
| P2-1 | 工具声明生成器 | 从 `ToolManifest` 批量生成 `ToolGroup.xml` + `ToolItemInfo.xml` | 18 个工具生成成功且字段与原厂 schema 对齐 | P1-3 | 待开始 |
| P2-2 | 工具 Runtime 加载接缝 | 框架按 `ModuleTypeName` 找到本方 Runtime 并实例化 | 拖出节点后参数页能拿到本方工具参数对象 | P2-1 | 待开始 |
| P2-3 | 工具三件套批量（18 个） | 每个工具补齐算法/参数页/结果显示三件套 | 每工具一条端到端用例 | P2-2 | 待开始 |

### P3 参数页 / 结果 / 执行链

| 编号 | 任务 | 目标 | 验收口径 | 依赖 | 状态 |
|---|---|---|---|---|---|
| P3-1 | 窗口壳替换 | `ParamsTabControlBase` 替换自研 `RuntimeToolEditorWindow` | 双击参数页打开原厂参数窗 | P1-5 | 待开始 |
| P3-2 | 参数页数据源 | `ParamsConfigControlBase` + `AlgorithmTabRoot` 接本方参数 | 参数读写往返一致 | P3-1 | 待开始 |
| P3-3 | 结果区 | `ModuleResultView` + `ModuleDisplayDecorator` 接本方结果 | 结果表与图像显示一致 | P3-1 | 待开始 |
| P3-4 | 执行四键 | `BottomCommand` 运行/连续/停止/确定 接本方执行引擎 | 单次/连续/停止可用 | P3-2 | 待开始 |
| P3-5 | ROI 链切换 | 生产链切原厂 ROI 链（`ROISelecter` 及四个子类 + `FromIROI` 转换器），删自研三件套 | 参数页 ROI 编辑与绘制一致；自研三件套 0 引用 | P3-2 | 待开始 |
| P3-6 | 修 30 个既有失败用例 | `Scope=Framework` 30 个失败项清零 | 定向套件全绿 | P3-1 | 待开始 |

### P4 画布与节点（可与 P2/P3 并行）

| 编号 | 任务 | 目标 | 验收口径 | 依赖 | 状态 |
|---|---|---|---|---|---|
| P4-1 | 节点/端口/画布容器四件转正 | 整组转正，替掉自研容器 | 节点可选/可拖/可连线 | P1-5 | 待开始 |
| P4-2 | 节点视觉主体换 `DiagramNodeHost` | 视觉与模板与原厂一致 | 六种 displayType 截图对照通过 | P4-1 | 待开始 |
| P4-3 | 改名通道兼容 adapter | 双击改名在主窗链路可用 | 改名后保存重开保持 | P4-1 | 待开始 |
| P4-4 | 删自研画布（约 6900 行） | 自研画布实现整块删除 | 全量 Rebuild 0 错误 + 画布用例全绿 | P4-2 | 待开始 |

### P5 后续大块

| 编号 | 任务 | 备注 |
|---|---|---|
| P5-1 | 全局变量 / 相机 / 通讯触发 | 依赖 P2（工具接入）完成 |
| P5-2 | 模块进程隔离 | 原厂 B8 |
| P5-3 | 标定引导与多语言/帮助 | 原厂 B9；标定引导当前为显式失败占位 |
| P5-4 | 外观对照与整体验收发版 | 最后一批，含原厂截图对照 |

### P6 命名与清理（贯穿）

| 编号 | 任务 | 备注 |
|---|---|---|
| P6-1 | 清除 `SourceControls` 的 Hik 厂商目录/命名空间/类型 | 架构边界要求 |
| P6-2 | `Vm` 前缀公开类型改名 | 同上 |
| P6-3 | 流程编号与归属统一、流程导入 | 对应既有流程删除干涉缺陷 |

## 四、已完成历史（归档，不再逐条维护）

2026-11 至 2026-12-01 已完成的大批次（细节见 `CURRENT_TASK.md` 与 `git log`）：

| 批次 | 内容 |
|---|---|
| A-base | SourceCommon 数据底座（约 700 文件）、Apps.BaseLog、starshipxac 文件对话框（172 文件） |
| A1–A8 | VM.Core 模型层（114 文件）、UIVersionControlManager、DynamicResourceDictionary、参数运行时闭包（103 类型）、SourceControls/SourceParameter 工程落地 |
| N0–N1 | Apps.UIHelper designer 扩展框架、DataForUI 装饰器族、VMControls.Interface（90 文件） |
| S1–S5 | 画布渲染/命令触发三层/共享图像租约取证；方案生命周期迁移方案 |
| P0–P1 | 方案扩展名改 `.Sev`、`.Sev` 保存/加载/关闭、`IMVS_*` 内核实现 |
| K1–K2 | 托管内核骨架与路由、参数存储域、全局变量命令处理 |
| L1–L6 | 流程内核（流程表/连接图/模块导出）、执行（单次/连续/停止）、输入通道、Blob 三件套、探针联调 |
| V/E | 运行入口与结果映射取证、20 个工具转三件套可行性、`IMVS_GetModuleState` 等 5 个内核导出 |
| 主界面 P0/P1 | 视图层 57 文件、数据层 19 类、主窗接入、资源自包含（本轮） |
| 其他 | 注释工具栏、剪贴板撤销粒度、节点右键菜单、样式族转正、参数页数值校验回退等 |

## 五、维护约定

1. 新任务先在本文件建条目（编号连续，不重用），再在会话里建对应活动卡；
2. 任务完成时更新本文件状态列，会话卡标完成；
3. 范围变更（拆分/合并/废弃）在本文件留一行说明，不静默删除；
4. 每条任务必须能回答"改了什么、怎么证明好了"。

## 六、挂起任务核实结论（2026-12-01，按代码现状判定）

核实方法：对每条任务提取"实现物"（类名/文件名/关键字符串），在 `src/`、`tools/` 里统计出现文件数；
出现且已在生产链上 → 已完成；出现但仍是自研在用/未接线 → 部分完成；完全不出现 → 未做。

### 6.1 已完成（实现物齐备，可从待办移除）

| 原编号 | 任务 | 核实依据 |
|---|---|---|
| `#99` | 参数运行时基类 NameValueItem / IROISelecter / IGroupRunParam | 213 / 9 / 10 个文件引用 |
| `#100` | ROISelecter 及四个子类 | `ROISelecter` 54 处、`ROISelecter_Extern` 8 处 |
| `#86` | ROISelecter_Extern（屏蔽区） | 已随 #100 落地 |
| `#106` | N2 派生壳（RectDragPanal/CommentBox/ResizeThumb） | 5 / 10 / 1 处 |
| `#107` | N3 视口与外围（ZoomArea/DiagramArea/SearchDryPopup/CommentSetting） | 14 / 7 / 3 / 6 处 |
| `#108` | N4 工具箱 ToolItemGrid | 已迁且运行中（主窗工具箱由它渲染） |
| `#71` | 节点/端口/画布容器四件 | 核心强连通块 #105 已完成，四件均在 |
| `#47` | 参数页控件组整组迁移 | ConfirmBaseWindow 3 / PerSuperImageButton 5 / EnumEntry 49 |
| `#59` | B1 基础控件与样式组 | #61–#66 已完成样式族转正与产物核验 |
| `#82` | 「图像输入」分组 | 本方工具 Manifest/Fields 已含该组（4 个工具命中） |
| `#173` | 全局变量窗口实机复核 | CURRENT_TASK 记录该窗口已可用并验收过变量编辑 |

### 6.2 部分完成（已在仓库但未接线/未验收，按"接线+验收"继续）

| 原编号 | 任务 | 现状 | 缺口 |
|---|---|---|---|
| `#60` | B3 画布控件组迁移与通道接线 | 控件已迁 | 通道未接（并入 P1-3/P4-1） |
| `#80` | 取证「图像输入」组链路 | 组已在 | 取证文档未闭（并入 P2-1） |
| `#81` | 迁移 ROI 形状按钮 | 按钮控件在 | 按原厂两态/顺序未验（并入 P3-5） |
| `#83` | 构建并实机对比基本参数页 | 未做 | 需人工截图对照（并入 P1-4） |
| `#104` | ROI 组声明与文档持久化接缝 | 未接 | 并入 P3-5 |
| `#109` | N5 生产链接线与验收 | 未验收 | 并入 P1-4 |
| `#219` | 编号与归属统一 | `FirstFree(global,…)` 仍是跨流程全局池（`DocumentSession.NodeClipboard.cs:161`） | 并入 P6-3 |
| `#220` | 流程导入（ImportProcess） | `ImportProcess` 7 处 | 接线与验收并入 P6-3 |
| `#141`/`#145`/`#154` | GateWay 通信族 / XmlParser.ParamTab / GateWay-T5 | `GateWayFrameworkMain` 仅 1 文件、`ParamTabControl` 132 处 | 未接线，独立线推进 |
| `#171` | 主题字典并入 PcUI/generic.xaml | `SourceControls.csproj` 无引用 | 并入 P6-4（新增） |
| `#230` | 工具三件套批量（18/19 个） | `tools/` 下 19 个工具工程 | 逐工具接线与用例（P2-3） |

### 6.3 未做（实现物缺失，保留为待办）

| 原编号 | 任务 | 依据 |
|---|---|---|
| `#89` | FromIROI 转换器 | `FromIROI` 0 处 |
| `#90` | 绘制链改消费 IROI | 依赖 #89 |
| `#101`/`#126` | 用原厂 ROI 链替换自研三件套 | 自研 `RoiEditor` 仍在（1 处） |
| `#72`/`#75`/`#76`/`#77`/`#78` | 节点视觉适配与改名通道（T2–T6） | `CanvasNodeVisualAdapter` 仍 5 处在用 |
| `#110` | 删除自研画布（约 6900 行） | `DocumentCanvasProjection` 仍 4 处 |
| `#176`–`#181` | 工具窗口/参数页/结果/执行四键 | `RuntimeToolEditorWindow` 仍 4 处在用 |
| `#222`/`#226`–`#229`/`#231` | 主界面接管与内核真源切换 | `Execution`/`Application` 无 `PlatformKernel` 引用 |
| `#162`/`#163` | 变量删除验收 / `.gvar` 导入导出 | `.gvar` 仅 2 处 |
| `#169`/`#174` | 账本回填与阶段提交 | 随各批次收尾进行 |
| `#184`/`#185` | 命名迁移（Hik / Vm 前缀） | Hik 命名仍 24 个文件 |
| `#148` | 修 30 个 `Scope=Framework` 失败用例 | 未动 |
| `#48`/`#49`/`#50`/`#51` | 后续大块与整体发版 | 依赖前置批次 |
| `#102` | 全仓盘点自研适配层 | 已被 P2/P3/P4 取代，关闭 |

### 6.4 归并结果

- 已完成 11 条 → 从待办移除（见 6.1）
- 部分完成 12 条 → 并入 P1–P3、P6 对应条目（见 6.2 的"并入"列）
- 未做 12 组 → 保留在 P1–P6（见 6.3）

## 七、工作流引擎迁移线（E 批，2026-12-01 补入）

> 之前只在 P2/P3 里粗提，漏建独立任务卡。此线独立于主界面线，可并行。

### 7.1 现状（代码证据）

| 事实 | 证据 |
|---|---|
| UI / Application / Execution **零引用** `PlatformKernel` | `grep -rl PlatformKernel src/Execution src/Application src/UI` → 空 |
| 运行按钮走自研引擎 | `DocumentSession.cs`、`DocumentRunBatch.cs` → `WorkflowExecutionEngine` |
| 内核只服务 SDK 接口层 | 引用者：`PlatformSDKCS/CVmObjectBase.cs`、`GlobalModuleManager.cs`、内核自身 |
| 编号仍是跨流程全局池 | `DocumentSession.NodeClipboard.cs:161` `FirstFree(global, …)` |

结论：**两套执行并存，真源未切**，不满足闭口条件（AGENTS.md「闭口」= 功能链完整贯通且自测通过）。

### 7.2 批次与顺序

| 编号 | 任务 | 为什么这个顺序 | 依赖 | 状态 |
|---|---|---|---|---|
| E1 | 复验内核执行链（`PlatformModuleProbe` + `Scope=Framework` 定向） | 不能拿历史 PASS 当结论；成本最低，先确认地基 | — | 待开始 |
| E2 | 修节点编号归属（跨流程干涉） | 独立缺陷，切真源前必须清掉，否则一起搬过去 | — | 待开始 |
| E3 | 内核最短链：UI 单次执行 → `ExecuteOnce`（图像源→Blob→结果），与自研引擎对比 | 切真源前先证明内核能跑出同样结果 | E1 | 待开始 |
| E4 | 真源切换（执行/结果走内核 + UI 切 `VmSolution` = #229 + #222） | 有了 E2/E3 的实证才敢切 | E2、E3 | 待开始 |
| E5 | 删除自研执行引擎（逐层，= #231 第一层） | 切换稳定后才删，保留回退期 | E4 | 待开始 |
| E6 | 内核桩盘点（206 条桩 / 140 处显式失败项分类：必做 / 可保留 / 不可达） | 不盘点就不知道"内核还缺什么"，也无法判断覆盖度 | E1 | 待开始 |
| E7 | 模块进程隔离（原厂 B8 / P5-2） | 原厂模块在 Server 进程执行，本方同进程；隔离属独立能力，不阻塞 E1–E5 | E4 | 待开始 |
| E8 | 图像共享空间与租约 | 工具间传图的核心机制；本仓当前**无** `ImageBuffer/ImagePool/ImageLease` 类，`#28` 做过取证但结论未落文档、未实现 | E1 | 待开始 |

### 7.3 闭口判定口径

- **可提前闭口**：`PlatformKernel` 组件本身（226 路由/219 错误码/206 显式桩）、`.Sev` 方案持久化
- **必须 E1–E5 全绿才闭口**：工作流引擎"迁移完成"——判据是「UI 运行入口 → 内核 → 结果」单链贯通，且自研引擎已删除或仅作显式回退
- 未验证项单列：内核执行链在 UI 路径下的表现、`IMVS_GetModuleState` 实现后的端到端效果

### 7.4 工具层服务链分段状态（2026-12-01 核实）

| # | 段 | 状态 | 证据 |
|---|---|---|---|
| 1 | 工具声明（参数/结果/端口） | ✅ 已迁 | `ToolManifest` + 各工具 `*Manifest.cs`（`PixelCount` 有 `ToolItemInfo.xml` 样例） |
| 2 | 工具进工具箱 | ⚠️ 部分 | 工具箱当前读原厂模块声明（`P1-3` 换本方） |
| 3 | 拖入画布 → 模块实例 | ✅ 迁移 | `VmModuleDecorator`(10)、`DiagramItem` |
| 4 | 参数页宿主 | ❌ 未接 | 自研 `RuntimeToolEditorWindow` 仍在 4 处使用（`#7` P3-1） |
| 5 | 参数读写/持久化 | ✅ | `AlgorithmTabRoot`(105)、`.Sev` 参数序列化 |
| 6 | 执行入口 | ❌ 未接 | UI 走自研引擎，`IMVS_ExecuteOnce_V30` 未被调用（`#15`/`#16`） |
| 7 | 输入通道（上下游传值/图） | ✅ 已迁 | `IMVS_SetInputInt/Float/String/Image`、`IMVS_SubscribeResultEx` |
| 8 | 图像共享空间/租约 | ❌ 未迁 | 无 `ImageBuffer/ImagePool/ImageLease` 类；取证(#28)未落文档（`E8`） |
| 9 | 结果发布/历史结果 | ✅ | `ModuleResultPublisher`、`ModuleResultView`(25)、`ModuleDisplayDecorator`(13) |
| 10 | 工具插件运行时 | ⚠️ 双轨 | 本方 `IToolPlugin`/`ToolRegistry`(自研) vs 内核模块体系（`P2-2` 接缝） |
| 11 | 全局变量/相机/通讯 | ❌ 未迁 | `P5-1` |
| 12 | 帮助/多语言 | ❌ 未迁 | 语言包已部署，帮助内容未接（`P5-3`） |

结论：**工具层服务链不完整**。硬断点三处：参数页宿主（#7）、执行入口（#15/#16）、图像共享空间（E8）；
另有两处双轨待归一：工具箱声明（#1）、工具插件运行时（#6）。

## 八、控件归属架构规则（2026-12-01 立，配合 P6-4）

对照原厂分库（实测：`VM.Controls` 333 类 / `VMControls.WPF` 376 类 / `Apps.XmlUI` 171 类 / `VM.PcUI` 179 类 / `Apps.Style` 1 类 930KB 纯资源 / `VMControls.Interface` 16 类契约），本方合为一库后按目录分层：

| 层 | 目录 | 允许放什么 | 原厂对应 |
|---|---|---|---|
| 基类 | `Controls/Foundation/` | `BaseWindow` 等基类 | `VM.Controls` |
| 迁移件 | `Controls/Native/**` | **只放迁移件**，保持原厂类型层级与命名空间 | `VMControls.WPF` / `Apps.XmlUI` / `VM.PcUI` |
| 公共呈现 | `Presenters/**` | 工具唯一可见面（自研） | — |
| 适配 | `Adapters/**` | 声明 → 控件映射（自研，内部） | — |
| 契约 | `SourceContracts` / `Plugin.Contracts` | 工具可见接口（`IToolResultView` 等） | `VMControls.Interface` |
| 样式 | `Themes/**` | 样式/图标/品牌 | `Apps.Style` |

### 硬规则

1. `Controls/Native/**` 不得出现自研类（迁移件专属）
2. 自研类命名不得使用 `Native` 前缀（它表示"迁移控件"，不是"面向迁移控件的适配器"）
3. 工具只允许引用 `Presenters/**` + 契约，禁止直引 `Controls/Native/**`
4. 迁移件的命名空间必须与原厂类型一一对应，便于回溯证据行号

### 当前实测违规

| 违规 | 数量 | 位置 |
|---|---|---|
| 自研件放在迁移目录 | 6 文件 | `Controls/Native/Composition/Parameters/NativeToolEditorFrame.xaml(.cs)`、`Controls/Native/Composition/Results/PropertyList/*`（4） |
| 自研类用 Native 前缀 | 61 文件 | `Adapters/*/Native*.cs`（20）、`Presenters/*/Native*.cs`（41） |
| 工具直引迁移内部类 | 10 工具 | `Controls.Native.Composition.Results.PropertyList` |

### 归位顺序

1. **S1 目录归位**（6 文件，低风险，先做）
2. **S3 边界收口**（工具改引公共面 + 迁移类型 `internal` 化，编译器守边界）
3. **S2 命名归位**（61 文件去 `Native` 前缀，纯机械，放最后，避免与功能改动冲突）
