# 变更日志

本文件记录每个发布版本的变更。格式参考 [Keep a Changelog](https://keepachangelog.com/zh-CN/1.1.0/)，
版本号遵循[语义化版本](https://semver.org/lang/zh-CN/)，渠道字段见版本真源 `version.json`（rule-022）。

> 维护约定：每次发布前由 `installer/Pack-Release.ps1` 的使用者在本文件顶部追加该版本条目；
> 草稿可用 `git log <上一个 tag>..HEAD --oneline` 生成。**未发布的改动写入 `[Unreleased]`。**

## [Unreleased]

## [2.0.0.12] - 2026-12-08

> 渠道：alpha（内测版）　|　版本真源：`version.json`（version=2.0.0，fileRevision 自增到 12）

### Added

- **Python 脚本模块可用**（PyShellModule）：进程内嵌 CPython（pythonnet 3.2.1），脚本写法与原厂一致
  ——`def Process(data) -> int` + `from ioHelper import *` + `IoHelper(data, INIT_MODULE_VAR)`；
  输入/输出变量在 `data[4]`/`data[5]` 元数据驱动下按属性访问，输出在脚本结束时回填端口，
  `PrintMsg` 输出与异常写入 `CompileResult` 参数，`Process` 返回非 0 判失败。
- **随包 CPython 运行时**：`libs/python/runtime`（python3*.dll + Lib + DLLs，29.7 MB / 691 文件）
  部署到应用目录 `python\`，用户无需自装 Python；部署源缺失时构建即失败，不会出缺运行时的包。
- **脚本资产随模块目录部署**：`libShTool.py`、`ShellOperate.py`、`ioHelper.py`、
  `组合数据类型字段定义.py`，与原厂 `Logic/PyShellModule` 目录结构一致。
- **脚本组合类型桥**：ROIBOX / CIRCLE / POINT / LINE / ROIANNULUS / ANNULUS / RECT / ELLIPSE /
  FIXTURE 的字段 ↔ 端口叶子双向映射（叶子名取自原厂 `libShTool.pyd` 内置字段表，
  坐标为像素口径，FIXTURE 保留原厂拼写 `runalgle`）；IMAGE 输入返回
  width / height / pixel_format / buffer / dataLen。
- 脚本参数页改为页签结构（脚本正文 / 输入变量 / 输出变量）+ 底栏「预编译 / 执行」，
  正文使用 AvalonEdit 编辑器并按脚本类型切换 C# / Python 高亮。

### Fixed

- **依赖锁不一致导致打包失败**：B4 为 `XmlUi` 引入 `SunEyeVision.CodeCompletion` 后，
  `PropertyGrid` 等工程锁文件未同步，`--locked-mode` 还原报 NU1004；已重建锁。

### Known limitations

- 脚本的 IMAGE 输出、POLYGON / pointset、全局变量与局部变量通道尚未接通，使用时显式报错，不伪造结果。
- 脚本参数页的引用程序集列表、脚本加密开关、脚本导入导出尚未实现。

## [2.0.0.11] - 2026-12-08

> 渠道：alpha（内测版）　|　版本真源：`version.json`（version=2.0.0，fileRevision 自增到 11）
> 2.0.0.9 与 2.0.0.10 两个构建均已作废：安装验收发现服务端为框架依赖版、卸载保护误判、
> 桌面与开始菜单入口缺失，均已修复后重出。

本次覆盖自 `v2.0.0.1-alpha` 以来的 v2 结构化重构成果（3174 个提交），要点：

### Added

- **工具工程全部进入解决方案**：`tools/` 下 80 个工具工程此前仅 29 个挂载，其余 51 个补齐，
  `SunEyeVision.slnx` 现共 181 个工程；整解决方案构建可覆盖全部工具。
- **网关 OPC UA 客户端能力**（新增能力，非原厂对标项）：设备页（端点/安全策略/安全模式/身份/超时）、
  地址空间浏览树、节点监控列表与写回、按地址类型自动识别、调试面板与地址列表分离。
- **网关通信协议驱动**：S7（TPKT+COTP+S7comm）、欧姆龙 FINS/HostLink、三菱 MC 3E/FX/MewTocol/PClink、
  基恩士/汇川、灯控 IO（缺帧定义的设备一律显式拒绝，不伪造应答）。
- **网关接收事件**：文本/字节规则、等于/不等于/上穿/下穿/变化、解析与组装模式、回调上报。

### Changed

- **统一开发基线**：`main`、`feature/parallel-dev`、`refactor/layer-restructure` 合并到同一提交，
  两线工具与框架改动并入主线；`ImageCombineProcess` 两套重复实现收敛为一份（链接复用已交付子算法）。
- **写入边界全部解禁**：不再在 Codex 开发，原禁区文件（构建属性/解决方案/SDK/主题/发布规则）可直接修改（rule-021 v2.0）。
- **依赖锁重建**：v2 目录重构后 `packages.lock.json` 缺失，本次为全部 181 个工程重建（含 win-x64 发布目标）。

### Fixed

- **桌面与开始菜单没有入口**：`[Tasks] desktopicon` 原先 `unchecked`，静默安装与默认向导都不创建桌面图标；
  改为默认创建（向导内仍可取消）。同时验收脚本增加「本机已有正式安装」检测，避免验收卸载按 AppId
  清掉在用安装的快捷方式与卸载登记。
- **安装版启动弹「You must install or update .NET」+ 主程序静态构造异常**：`SunEyeVision.Server.exe`
  原为框架依赖版（直接从构建输出拷贝），安装机没有 Windows Desktop 共享运行时导致服务端起不来；
  改为自包含发布，与主程序、日志服务三者统一为自包含。
- **安装布局补齐多进程**：按宿主 `Program.cs` 的定位方式部署——主程序与 `SunEyeVision.Server.exe`
  同目录，日志服务装到同级的 `SunEyeVision.LogService` 目录。
- **卸载被自身保护误拦**：旧实现按进程名判断「程序在运行」，机器上存在已退出但句柄未释放的僵尸进程时
  永远无法卸载；改为以全局互斥量为主判据，进程检查按可执行文件路径逐项容错。
- **双击任意节点闪退**：参数页资源字典 `paramusercontroldatatemplate.xaml` 与
  `ParamTemplates.FormatSaveText.xaml` 互相包含，加载时无限递归导致栈溢出（0xc00000fd）；
  已断开回含并改用 `DynamicResource` 解析。
- **调试监控列表不居中**：`DataGridCell` 的垂直对齐不传递到生成的 `TextBlock`，改为在单元格文本样式上设置。
- **OPC UA 地址点击崩溃**：服务端无该参数时返回空串被直接赋给整型参数抛 `FormatException`，
  改为取不到即保留界面默认值并记日志；同时修正部署目录中三份参数文件新旧不一致。

## [1.0.0.1] - 2026-09-18

> 渠道：alpha　|　提交：1eb5aad　|　版本号由 `installer/Pack-Release.ps1 -AutoVersion` 依据提交历史自动推导

### Added

- **版本号单一真源** `version.json`（rule-022）：版本 / 渠道 / 序号 / 发布日期 / 方案文件格式版本集中定义，提升版本只改一处。
- **打包脚本** `installer/Pack-Release.ps1`：一条命令完成 `构建 → 校验 → 打包 → 发布清单`；
  支持 `-FromSource`（读真源）、`-Coexist`（内测版与正式版并存）、`-Tag`（打 tag），
  并在打包前做 4 项硬校验（SemVer 格式、commit == HEAD、硬编码版本字面量扫描、源码不新于产物）。
- **图标构建脚本** `installer/Build-Icons.ps1`：从源图生成多尺寸 ICO（16/24/32/48/64/128/256）。
- **安装器注册 `.solution` 文件关联**（`[Registry]`，HKCU）：安装后即显示应用图标、可双击打开，不再依赖"程序首次运行"。
- **治理**：rule-022《版本号单一真源》、Skill《版本发布》。

### Changed

- `installer/SunEyeVision.iss`：版本号**参数化**（原硬编码 `1.0.0` 与载荷路径改为可注入；由 `Pack-Release.ps1` 生成 `.generated/version.iss` 注入，避免命令行传中文的编码问题）。
- `src/UI/Icons/app_logo.ico`：由单尺寸 256 重制为 **7 尺寸**（小图标视图不再依赖系统缩放）。
- `src/UI/Icons/solution.ico`：重制为 7 尺寸，**与软件图标同源同尺寸**。

### Fixed

- 解决方案文件图标与软件图标不一致（原 `solution.ico` 为占位图且仅 4 尺寸）。
- 安装包/程序集版本无单一真源、且曾在界面与安装包之间不一致。

### Known Issues

- `src/UI/Shell/Windows/SplashScreen.xaml:85`（`版本 2.0.0`）、`AboutWindow.xaml:37`（`v1.0.0.0`）、
  `SolutionConfigurationDialog.xaml.cs:53`（取 `AssemblyVersion`）仍为硬编码/取错字段 ⇒ **待改读 `AppVersionInfo`**
  （属 `src/UI` 禁区，需 Codex 或授权）。在此之前，打包脚本需显式传 `-AllowHardcodedVersion` 才能放行。
- `FileAssociationService.IsRegistered()` 仅比对 ProgID ⇒ 关联路径**不会自愈**（换安装目录后仍指向旧路径）；安装器注册可覆盖新装用户，程序侧自愈待改（`src/UI`）。
- 历史 `.solution` 方案文件在已迁移工具（ImageThreshold/ImageFilter/BlobAnalysis/Morphology）上**无法反序列化**
  （缺格式迁移器；`SchemaVersion` 机制待落地）。

### 交付物

- 安装包：`SunEyeVision-Setup-1.0.0.1-alpha-x64.exe`
- 发布清单：`release-manifest-1.0.0.1.json`
- SHA256：`8C929C0D59382A2A1D0C7B4F2D8E0B37455C8E2B3A7D34B5B0DFD6CA977886CA`
- 载荷：308 个文件 / 608.7 MB


## [1.0.1.0] - 2026-09-18

> 渠道：alpha　|　提交：49a59e4　|　本条目由 `installer/Pack-Release.ps1 -AutoVersion` 依据提交历史自动生成

### 新增（feat）

-（无）

### 修复与优化（fix / perf）

- fix(installer): 补齐安装包版本资源与 .solution 文件关联，图标改用应用图标

### 其他（docs / chore / refactor / test / build）

- docs(release): 新增内测版发布与版本管理最终方案
- chore(rules): 新增 rule-022 版本单一真源并落地版本发布技能
- chore(release): 引入版本单一真源与自动推导发布流水线

### 交付物

- 安装包：`SunEyeVision-Setup-1.0.1.0-alpha-x64.exe`
- 发布清单：`release-manifest-1.0.1.0.json`
- SHA256：`50E8FF171A752F4E5C75F8A2285E7225BB3F691ADBC29F5BB9B184B4509ED3EE`
- 载荷：308 个文件 / 608.7 MB


## [2.0.0.1] - 2026-09-19

> 渠道：alpha　|　提交：7c49b36　|　本条目由 `installer/Pack-Release.ps1 -AutoVersion` 依据提交历史自动生成

### 新增（feat）

- feat(ui): 全局变量绑定与执行快照适配
- feat(workflow): 执行链路接入参数绑定与运行快照
- feat(sdk): 参数契约与运行快照落地
- feat(workflow): 运行请求、依赖图、资源租约与工具执行画像
- feat(ui): 运行态输入快照与执行租约，连续执行统一由宿主驱动

### 修复与优化（fix / perf）

- fix(installer): 补齐安装包版本资源与 .solution 文件关联，图标改用应用图标
- fix(installer): 安装包图标改用应用程序图标并补 UTF-8 BOM

### 其他（docs / chore / refactor / test / build）

- refactor(release): 打包改为只读真源、构建号递增与单产物保证
- docs(release): 版本管理再设计与单产物方案
- docs: 新增参数契约与运行快照方案及架构审查文档
- refactor(tools): 工具参数纯值化与契约清单迁移
- test(e2e): 新增确定性灰度测试图用于阈值与面积判据
- docs(test): 新增全局变量运行快照端到端验证执行记录
- chore(release): 记录 1.0.1.0 内测版发布产物
- docs(release): 新增内测版发布与版本管理最终方案
- chore(rules): 新增 rule-022 版本单一真源并落地版本发布技能
- chore(release): 引入版本单一真源与自动推导发布流水线
- docs(方案设计): 新增参数契约与工具插件分层最终方案（总纲）
- docs(方案设计): A/B 子方案标注主从关系并上收待确认事项
- docs(方案设计): 更新方案文档，补充实测证据与判据落地依据
- docs(方案设计): 目标参数与全局变量绑定UI优化方案定稿（含可绑目标判据v3）
- docs(方案设计): 目标参数与全局变量绑定UI优化方案更新为最终版
- docs(方案设计): 新增目标参数与全局变量绑定UI优化方案
- docs(collab): 记录安装包重编译结果、图标验证并更正两处判断
- docs(workflow): 工作流运行引擎重构设计与审计文档
- docs(collab): 记录 Release 重建与安装包重打包结果
- chore(release): 生成 1.0.0 安装包并记录产物
- chore(collab): 落地 CodeBuddy 协作规则 rule-021 与协作文档
- docs: 更新验收总计划运行时项进展
- build(installer): 打包脚本与 HALCON 托管程序集部署

### 交付物

- 安装包：`SunEyeVision-Setup-2.0.0.1-alpha-x64.exe`
- 发布清单：`release-manifest-2.0.0.1.json`
- SHA256：`1ECCC8FCC22D75AC510B655897B332AA9B16750EE7BF0B487C1D3DA399F17C0B`
- 载荷：308 个文件 / 608.7 MB


## 版本索引

| 版本 | 渠道 | 日期 | 说明 |
|---|---|---|---|
| （待发布）1.0.0-alpha.1 | alpha | 2026-09-18 | 首个内测版：发布链路与版本真源落地 |



