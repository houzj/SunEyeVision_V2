# 当前任务与三线分工（2026-12-06）

> 统一基线：`204b6692e`（main / refactor/layer-restructure / feature/parallel-dev 与远端全部一致）
> 原则：**原厂是唯一基准**；平台能力已收口，工具线只消费平台，不自造接缝。

## 一、分工总表

| 线 | 分支 / 工作区 | 负责范围 | 不碰的文件 |
|---|---|---|---|
| 菜单/工具栏线（本对话） | `main` + `D:/MyWork/SunEyeVision_V2-dev-refactor`（集成时用） | 菜单栏、工具栏、标题栏、设置窗口弹页、三个未迁子系统、共享层、集成验收 | `tools/**`、`modules/**` 里的工具实现（除菜单接线所需的最小改动） |
| 工具线 A | `refactor/layer-restructure`（`D:/MyWork/SunEyeVision_V2-dev-refactor`） | 定位/测量/标定/计算/识别类工具 | 菜单/工具栏文件、共享层 Core/公共控件 |
| 工具线 B | `feature/parallel-dev`（`D:/MyWork/SunEyeVision_V2-dev-parallel`） | 图像处理/检测/逻辑/颜色/生成/拆分/全局类工具 | 同上 |

共享层（`framework/**`、`controls/SunEyeVision.Controls.Wpf/**` 公共控件、`host/SunEyeVision/SunEyeVision.csproj`、`SunEyeVision.slnx`、`Directory.Build.*`）**只有菜单/工具栏线改**；工具线需要新能力时提清单，由本线批量实现并回归，避免三线同时改 Core 产生冲突。

## 二、工具线分派（按原厂分类，共 161 包，已迁 8 包，剩 153）

| 线 | 原厂分类 | 剩余包数 |
|---|---|---|
| A | Location 26 + Measurement 11 + Calibration 10 + Calculation 11 + Recognition 4 + Collection 4 + Communication 5 + DeepLearning 2 | 73 |
| B | ImageProcessing 20 + DefectDetection 13 + Logic 19 + ColorProcessing 6 + ImageGeneration 4 + SplitCombination 6 + Global 12 | 80 |

单工具交付口径（平台已提供，工具只需声明 + 实现）：

1. `modules/<分类>/<工具>/`：`ToolItemInfo.xml`、`<工具>.xml`、`<工具>Algorithm.xml`、`<工具>AlgorithmTab.xml`、`<工具>Display.xml`、图标；
2. `tools/SunEyeVision.Tool.<工具>/`：模块类（`ExecuteModule` 读输入端口 → 算 → `PublishOutputValue`）、参数页（`Parameter` 模板驱动）；
3. 参数读写走 `ParamValues`（= 引擎参数表），结果发布走 `PublishOutputValue`，连接/订阅/执行/保存都走平台入口，不自造状态；
4. 算法用 HALCON，不复制原厂 DLL。

工具线不再重复造：模块创建、参数存取、结果缓存、方案持久化、IO/订阅、图像槽位。这些已在平台层，`5_check_consumers.py` 会挡住绕过（锚 A 失败即退出码 1）。

## 三、菜单/工具栏线的工作顺序

1. **菜单自身能力补齐**（不依赖子系统）：最近方案子菜单 `GetRecentlySolutions` 未注册、工具栏图标/启用条件逐项与原厂 `menuitems.xml`（422 行）核对；本项先做。
2. **查找表工具 `ModuleParamTool.exe`（52 KB）**：菜单 `OpenModuleParamTool` 目前是占位，按原厂窗口 1:1 迁，接线后去掉占位提示。
3. **标定引导 `VM.CalibGuide.dll`（240 KB）**：菜单 `CreateCalibGuide`；已有 `controls/.../SevControls.WPF.CalibGuide`（`CalibHelper`/`CalibrationGuideData`/`IGuidePage`）作基础，补类型选择与向导页。
4. **前端设计器 `FrontendUI.Design.dll`（2.98 MB）**：菜单 `EditFrontendUI`，量级最大，放最后。

三个入口在迁完前保留显式占位提示，不得静默成功。

## 四、合并与验收节奏

- 工具线：每批（同分类 3–5 个工具）自测通过、`host Release 0 错误` 后合并到 `main`；合并前先 `git merge main` 追平基线。
- 菜单/工具栏线：负责 `4_check_coverage.py`、`5_check_consumers.py`、`6_map_state.py` 三个守卫通过，以及合并后的集成构建。
- 三方合并冲突口径：**取更接近原厂的实现**；两边都是原厂等价实现时保留功能并集，共享层以本线为准。
- 台账：`docs/05-框架架构/2026/12/06/服务端与SDK导出能力台账-554项-20261206-095038.html`（批次进展）、`消费侧自造接缝清理台账-20261206-100138.html`（接缝）、`docs/07-工具逆向/native/consumer-matrix.tsv`（消费方矩阵）。

## 五、基线现状（截至 `204b6692e`）

已闭口（代码 + 构建验证）：

- 平台 SDK 入口：`245 项 / 缺 0 / 待核 0 / 部分 0 / 实现 223 / 等价 56`，`4_check_coverage.py` PASS。
- 服务端导出台账：242 项无「缺」；21 项「待核」全部是工具层原生契约（`VM_M_*`），随工具迁移销账。
- 消费侧自造接缝批 1–3：执行历史删除；工具箱建模块改走 `ISevModuleSet.AddModuleByName`；静态存储判定不合并（`state-readwrite-map.tsv`）。
- 多分支合流：并行分支的全局变量/相机/通信模块分支与 `ProcedureComm` 并存；二进制参数钩子按主分支单参收敛；全局变量创建收敛到 `EnsureGlobalVariableModule`。
- 三个守卫脚本：`4_check_coverage.py`、`5_check_consumers.py`（锚 A 内部符号 / 锚 B 家族调用点）、`6_map_state.py`。

未闭口：

| 项 | 状态 |
|---|---|
| 菜单三个入口（标定引导 / 查找表工具 / 前端设计器） | 占位提示，依赖子系统未迁 |
| 子集导出/导入仍写旧 `solution.json` 容器 | 证据阻塞（SDK 载荷内部形态） |
| 绑定表仍用 `SolutionFile/ModuleBindings` 条目 | 证据阻塞（每条 404 字节字段布局） |
| 模式 2 对象同步 11 条命令两进程往返 | 代码已接完，验证未跑；`RemoteBusinessOperationsEnabled` 保持 false |
| 循环容器 | 按用户决定暂停 |
| `GetOrCreateGlobalVariableModule` 名字仍留并行分支痕迹 | 已委托 `Ensure`，仅名字待收 |

## 六、分工外的约束

- 三个工具入口迁移前保留显式占位，不得静默成功；迁移按原厂窗口 1:1，不做简化版。
- 工具线不复制原厂 DLL；算法用 HALCON。
- 提交信息用中文 Conventional Commits，经 UTF-8 文件 `git commit -F` 提交。

## 七、工具线 A 进展（2026-12-06）

直线查找 `LineFind` 已完成 S1–S7（构建 + 静态验证，待人工实机）：

- 声明包 `modules/Location/LineFind/`（5 XML + `Librarys.Config` + 3 图标，端口/参数/参数页/显示全量沿用原厂）。
- 工程 `tools/SunEyeVision.Tool.LineFind/`（`LineFindCs.dll`），参数读取走 `Params`，结果走 `PublishOutputValue`，ROI 解析 `RoiLineCaliper`，算法 HALCON 卡尺 + `fit_line_contour_xld`。
- 宿主 `Release` 构建 0 错误；部署在 `artifacts/Release/SunEyeVision/Module(sp)/x64/Location/LineFind/`。
- 证据与差异清单：`docs/collaboration/acceptance/直线查找-原厂取证与开工预检-20261206-112100.html`。
- **待菜单/工具栏线**：`SunEyeVision.slnx` 增加 `tools/SunEyeVision.Tool.LineFind/SunEyeVision.Tool.LineFind.csproj`；可选补框架 ROI 读取/线卡尺默认写入入口（证据文档 §13 G1–G3）。
- **未实现**：位置修正（Fixture*）、屏蔽区（`InputBlindPolygonString`/`ExternRoiType` 非空）连接即抛异常；不做静默降级。


