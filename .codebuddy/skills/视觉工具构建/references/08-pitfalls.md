# 08 错误台账（开工前逐条扫，别第二次踩）

> 用途：**已经踩过的坑不再踩**。每个新工具开工前把本表扫一遍；交付前再扫一遍。
> 每条都必须能一次性查出来（给命令或文件位置），查不出来的不算条目。
>
> 维护：新坑同轮入账（`09-evolution.md`）；已固化成脚本/检查项的标 ✅；
> 被框架修掉的标"已消除"并注明提交，仍保留一行说明"为什么不会再犯"。

## A 证据与声明（最高频，先看这段）

| # | 症状 | 根因 | 一次性查法 | 来源 |
|---|---|---|---|---|
| A1 | 参数页整页打不开（`0xE0000001`） | 只出现在界面声明（`AlgorithmTab.xml`/`Group.xml`）里的参数没有被建出来 | 对比 `AlgorithmTab.xml` 的 `Name` 与 `Params` 实际键；缺的走 `SevModuleDeclaration.GetDeclaredDefaults` 或 `OnModuleCreated` 补 | CURRENT_TASK 2026-12-01 参数页批次 |
| A2 | 屏蔽区控件显示"读取失败" | 只写了检测区 ROI，没写 `ExternRoiType` 空头（`[0][0]`） | `HasBinaryParam("ExternRoiType")`；写默认见 `ContourMatchParam.EnsureEmptyExternRoi` | 轮廓匹配 |
| A3 | 参数页改了值，算法不生效 | 参数名与 `Algorithm.xml` 不一致；或代码里另写 fallback 覆盖声明值 | `grep -n 'Params\[' 工具.cs` 与 `Algorithm.xml` 的 `Name` 逐一对照 | 03-params-io §2 |
| A4 | 结果图/结果表不显示 | `Display.xml` 的 `Mapping` 与输出叶子名不一致 | 把 `Mapping` 全量导出，与 `<工具>.xml` 输出叶子名做差集 | 02-declaration §5 |
| A5 | 工具不进工具箱 | 缺 `ToolItemInfo.xml`，或声明包没进 `Modules/<分类>/<工具>/` | `ls modules/<分类>/<工具>/ToolItemInfo.xml`；`ls artifacts/Release/SunEyeVision.Host/Modules/<分类>/<工具>/` | 00-tool-anatomy §4 |
| A6 | 拖出节点时报创建失败 | `customInstanceFullName` 写错，或构造函数签名不是 `(object, string)` | `ActivatorWrap.CreateInstance` 传的是 `new object[2]{param, Name}`；核对类型全名与 ctor | `ToolBoxItemData.cs:286` |
| A7 | 端口取不到值/发布抛错 | 端口名或子项名与 `<工具>.xml` 不一致（大小写、层级） | `Inputs["…"].Children["…"]` 与声明逐层对照 | 03-params-io §4/§5 |
| A8 | 参数页画的 ROI 对执行不生效 | 参数页把 ROI 写成 `RoiType` 二进制（归一化），执行侧没有框架读取入口 | **口径**：工具侧 `TryGetBinaryParam("RoiType")` 后按 `RoiBox`/`RoiLineCaliper` 解析并乘图像宽高（`ImageBinarizationModule.cs:190`、`ContourMatchModule.cs:293`、`LineFindModule.cs`）；优先级：输入端口（继承）> 参数页绘制 > 整幅图 | 二值化/轮廓匹配/直线查找 |
| A8.1 | 画了 ROI / 屏蔽区，执行结果完全没变 | ROI 只当结果发布（`PublishRoiOutput`），匹配/检测仍跑整幅图 | 查 `ExecuteModule` 里 ROI 解析后是否**传给算法**（取域/掩膜/裁剪三选一）；原厂是整幅图+掩膜（ROI−屏蔽）+ROI 形状首条（`IMVSContourMatchModu.dll ProcessAlg:0x1800239b0`） | 轮廓匹配 2026-12-07 |
| A8.2 | 屏蔽区在多边形路径上抛异常/显示正常但不生效 | 只写空头 `[0][0]`；或只解析 `InputBlindPolygonString` 端口、未读参数页 `ExternRoiType` | 真实屏蔽区在 `ExternRoiType`，用 `SevRoiCodec.ParseBlindAreas`（归一化顶点×图像宽高）；未绘制时空头长度 2，`<6` 直接跳过 | 轮廓匹配 2026-12-07 |
| A13 | 匹配框看着比目标大、角度也不对 | 用**轴向包围盒**（`maxX-minX`）当宽高，再叠命中位姿角去旋转＝旋转算了两遍 | 原厂框＝最小外接矩形：用匹配轮廓点做凸包+旋转卡壳，中心取框中心，宽取长边 | 轮廓匹配 2026-12-07 |
| A14 | 矩形框转向反了（画出来的倾斜比数值大或镜像） | 把 HALCON 的 `find_shape_model`/`smallest_rectangle2` 角度直接交给 WPF `RotateTransform` | 角度按 VM 手册口径（较长边到水平轴、顺时针为正）用图像坐标 `atan2(dy,dx)` 自己算；HALCON 角度只用于点集变换 | 轮廓匹配 2026-12-07 |
| A15 | 工具箱里工具显示英文名（如 `CircleFind`） | 语言包缺该工具的 `name` 键；`ToolItemInfo.xml` 的 `name` 被直接当显示名兜底 | 三个语言文件各查一次：`Select-String -Path host\SunEyeVision\Lang\*.xaml -Pattern 'x:Key="<工具>"'`，必须三语都有 | 全工具盘点 2026-12-07 |
| A16 | 节点没图标；双击参数页弹「模块XML缺失」 | `host/SunEyeVision/ModulePathGenerate.txt` 没有该工具行 → `SevModule.ModuleDir` 为空 | `Select-String -Path host\SunEyeVision\ModulePathGenerate.txt -Pattern '^<工具> # '`；应为 `<工具> # Module(sp)\x64\<分类>\<工具> # NORMAL` | 同上 |
| A17 | toolTip 显示成别的工具说明 / 显示 `IMVSPixelCountModu_Tip` 原文 | `toolTip` 指向原厂键（原厂令牌进产品文案，且键可能不存在） | 每个 `ToolItemInfo.xml` 的 `toolTip` 必须是 `<name>_Tip`，并在三语里存在 | 同上 |
| A9 | 参数页某分组空白/整页失败 | `AlgorithmTab.xml` 的 `LinkName` 在 `Modules/Group.xml` 里没有同名分组 | `grep -c "Name=\"<分组>\"" modules/Group.xml`；缺则不复制该 LinkName 或补 Group.xml | 二值化实施发现 |
| A10 | 整个分类在工具箱里不出现（工具本身声明齐全） | 分类根目录缺 `ToolGroup.xml`（`ToolBoxData.LoadData` 只认带该文件的目录，`Global` 除外） | `ls modules/<分类>/ToolGroup.xml`；同时补 `<分类>ImageEnable.png` / `<分类>ImageHover.png` | 二值化验收发现 |
| A11 | 节点没有图标、状态条红色；双击参数页弹「模块XML缺失」 | 工具没登记到 `ModulePathGenerate.txt` → `SevModule.ModuleDir` 为空（回退扫描写死 `Module(sp)\x64`，扫不到 `Modules\`） | `grep -n "^<工具> # " host/SunEyeVision.Host/ModulePathGenerate.txt`；应为 `<工具> # Modules\\<分类>\\<工具> # NORMAL` | 二值化验收发现 |
| A12 | 节点/工具箱显示的名字不是原厂名（如「二进制」） | 工具 `name` 撞上语言包里已有的同名资源键（`Binary` 早已存在且译作「二进制」） | 先在 `host/SunEyeVision.Host/Lang/*.xaml` 查 `x:Key="<工具名>"`；撞键就换更具体的名字（`ImageBinarization`）并补三语资源 | 二值化验收发现 |
| A18 | 参数页按钮显示英文原文（如 `Confirm`）而不是中文 | 命令类（如 `GMVABottomCommand`）缺 DataTemplate → 落 Default 直绑 DisplayNameA 显示 XML 原文 | 在 `Lang:ResourceBinding.Convert` 加探针：别的工具按钮触发、此按钮不触发 → 模板缺失；确认字典**按内容对象所在程序集**加载（如 FeatureMatchUI 那份），不是全局搜名字 | 11-gray-match-retro §坑1 |
| A19 | 模块执行失败 `input string 'true' was not in a correct format` | 参数类型从 bool 改 int/三态，代码改 `ParseInt`，但 `Algorithm.xml` 默认值还是 `true` | 全链路核对：声明 `<DefaultValue>` ↔ 解析函数类型；`grep ParseInt` 该参数 | 11-gray-match-retro §坑6 |

## B 工程与构建

| # | 症状 | 根因 | 一次性查法 | 来源 |
|---|---|---|---|---|
| B1 | 栈溢出 `0xC00000FD`（dwm/dwrite 崩） | 反编译出的 `OnApplyTemplate`/`BeforSaveBaseNode`/`AfterSaveBaseNode` 被写成自调用 | 搜索这些方法体是否为裸 `方法名(`；一律改 `base.` | 交接 20261203 §3 |
| B2 | 区域空白、隐式样式不生效 | 新程序集带 `themes/generic.xaml` 但没声明 `ThemeInfo` | 查 `[assembly: ThemeInfo(None, SourceAssembly)]` | 同上 |
| B3 | 资源找不到（`StaticResource` 异常） | 迁移时资源路径仍指原厂程序集（`/Apps.XmlUI;component/` 等），或按目录名拼 `LogicalName` | 全量搜 `;component/` 前缀；核对 csproj 的 `LogicalName` | 同上 |
| B3x | `StaticResourceHolder` 弹窗关不掉、内层"无法找到名为K的资源"、关进程泄露（2026-12-13 踩 6 次） | 字典 A 用了 `BasedOn={StaticResource K}`，但 A 自己的 `MergedDictionaries` 没有 K 的来源，指望"被合并进父字典 B 时从 B 拿到 K"——**WPF MergedDictionary 并行解析，兄弟字典的 K 在 A 解析时不在作用域**。原厂凡用 K 的字典都自带合并（FeatureMatchCommon/base:5、datatemplate:4）。本仓 FullCoverage 用了 BottomButtonStyle 却只合并 Normal/ListView | `grep -rn "StaticResource K" 各字典` → 对每个用了 K 的字典，确认 K 定义在**它自己或它自己的 MergedDictionaries 链**里，不看父字典兄弟顺序；脚本 `utilities/verify-xaml-resource-closure.py` | 2026-12-13 六连坑；**L0 门禁 + 脚本** |
| B4 | 样式 `TargetType` 不匹配/找不到类型 | 同名类型在两个命名空间各有一份（`SevTextBox`） | 查样式引用的命名空间与元素实际类型是否同一个 | 同上 |
| B5 | "找不到资源"但资源明明在文件里 | 资源定义在引用它的元素之后（.NET 下不宽容） | 把 `StaticResource` 改为构造后绑定或调整顺序 | 同上（`ROIItem.xaml`） |
| B6 | 普通异常被放大成栈溢出 | 全局异常处理器递归重入 | 查 `App_DispatcherUnhandledException` 是否有重入保护 | 同上 |
| B7 | `Librarys.Config` 显示已修改但内容没变 | `core.autocrlf` 归一化假象（文件按 CRLF 入库） | `git diff --stat` 看是否只有行尾；**不要提交** | 交接 20261203 §7 |
| B8 | 某个工程一直没编进去/找不到源码 | `.gitignore` 的 `*.user` 把整个 `SunEyeVision.User/` 目录忽略 | `git check-ignore -v <路径>`；规则应为 `*.csproj.user` | CURRENT_TASK 2026-12-03 标题栏批次 |
| B9 | 启动即抛 `DirectoryNotFoundException` | 发布目录缺 `Module(sp)\x64`（`SevSolution` 静态构造依赖） | 查输出目录是否有该路径；宿主构建期建目录 | 同上 |
| B10 | 类型进不了 `TypeTable`、节点被当未登记类型丢弃 | `ActivatorWrap` 按 `Librarys.Config` 里的 `.exe` 加载，但 .NET 下是原生 apphost | 查 `LoadAssembly` 是否做 `.exe`→`.dll` 解析 | 同上 |
| B11 | 构建报 `MSB3027/MSB3021` 文件锁 | 构建与测试并发争用同一 `Release/` 载荷 | 串行执行；不要一边 test 一边 build | rule-024 §4 |
| B12 | 大批用例同时红（`Payload SHA mismatch`） | 源码已改但载荷未重建 | 先 `-t:Rebuild`，再只重跑受影响套件 | rule-024 §5 |
| B13 | 新建工程首次构建报 `NETSDK1004`（找不到 `project.assets.json`） | 新工程尚未还原就用 `--no-restore` | 首次构建去掉 `--no-restore`；之后可加回 | 二值化实施发现 |
| B14 | 改了工具代码，实机行为一点没变 | 只跑了工具专项构建（产物在 `artifacts/obj/...`），或全量构建被增量跳过，`Module(sp)\x64\<分类>\<工具>\*.dll` 还是旧的 | 构建后必须核对时间戳：`Get-Item 'artifacts\Release\SunEyeVision\Module(sp)\x64\<分类>\<工具>\<工具>Cs.dll' \| Select LastWriteTime`，早于源码修改时间就是没铺载荷 | 轮廓匹配 2026-12-07 |

## C 执行与结果

| # | 症状 | 根因 | 一次性查法 | 来源 |
|---|---|---|---|---|
| C1 | 用户点某个功能就崩 | 业务代码调用了仍抛 `NotImplementedException` 的框架入口（合计 139 处调用点） | 查「同步合并影响面」文档的调用点表；新工具只走已验证入口 | `acceptance/同步合并影响面与残留接缝-20261203-121150.md` |
| C2 | 输入端口拿不到上游数据 | 端口写入系列（`SetInputImage` 等）部分未实现 | 确认连线取值走的是 `RelateIO` 还是 `SetInput*` | 同上 §4 |
| C3 | 连续执行行为不对/未验证 | 参数页有按钮，但连续执行语义与单次未统一 | 任务板 P0 缺口项；未验证前不要宣称可用 | 同上 §4 |
| C4 | 保存重开模型丢失 | 模型未写入模型参数（每次执行重建） | 查 `ExecuteModule` 是否每次 `CreateModel`；模型参数是否入库 | 交接 20261203 §4 |
| C5 | 删一个流程的节点，另一个流程受影响 | 节点编号用跨流程全局池分配 | 查编号分配是否把其它流程节点并入 `FirstFree` | 任务板 P1-2 |
| C6 | 先执行→再连线→再执行，第 1 轮还是旧图/旧依赖 | `SevModule.PreModules` 懒加载只载一次（`SevModule.cs:521-546` 的 `nextAndPreModules_IsLoaded`），连线后不重载 → 拓扑快照过期 | 连线/断线命令里回落该标志并重载；排查时看执行日志的模块先后顺序是否与连线一致 | 执行串行化 2026-12-07 |
| C7 | 执行顺序与连线不一致 | 曾用"整层成批 + 同层按 ID"推进，与原厂"就绪即跑"不同 | 原厂 `CWorkFlow::ScheduleHelper`（ModuleFrame `0x180100090`）：后继剩余前驱计数减到 0 立即执行，同线程同步递归（串行） | 执行串行化 2026-12-07 |
| C8 | 新建未训练模板整行红框（提示加载失败） | 缺 PointsNums/边缘点时本仓 `throw`，原厂降级空集返回成功 | 对照原厂 `FeaturepatMatchConfigPanalDataBase` 缺数据分支；缺数据应返回空集+成功，真损坏才报错 | 11-gray-match-retro §坑2 |
| C9 | 单节点正常，加下游后上游"模块状态/耗时"变 `1;1` 双值 | 下游取输入触发上游 RefreshResult 二次回灌；静态 `SevIO.SetValueFromServer(io,..)` 未清 `_valueList` → Add 累积（原厂靠 `VmSolution.SetValue:4255` 清空判据） | 注意有实例版+静态版两个同名方法，回调走**静态版**；静态版写前须 `io.ClearValueList()` | 11-gray-match-retro §坑7 |

## D 算法与资源

| # | 症状 | 根因 | 一次性查法 | 来源 |
|---|---|---|---|---|
| D1 | 下游拿到空图/图像被改坏 | 算法里释放了输入 `ImageData` 或改了 `ImageBuffer` | 搜 `Dispose()` 是否作用到输入；输入只读 | 04-algorithm §1 |
| D2 | 长时间运行内存持续上涨 | HALCON 句柄未释放（模型/区域/图像） | 每个 `Create*/Gen*` 是否有对应释放（含异常路径） | 04-algorithm §2 |
| D3 | 彩色图结果明显错 | 按 `MONO8` 处理彩色/16 位输入 | 查 `GenImage1("byte", …)` 前的像素格式判断 | 04-algorithm §1 |
| D4 | 发布包混入原厂 dll | 算法走了原厂原生实现 | `ls Config`/发布目录搜 `IMVS*Modu.dll`、`PatCreateCSharp.dll` | 交接 20261203 §7 |
| D5 | 画布禁用节点/流程没反应或抛 `NotImplementedException` | `SevModule.IsForbidden` setter 会反向调 `IMVS_EnableModule`，该入口曾是未实现占位 | 查 `NativeMethods.IMVS_EnableModule` 是否转接到 `SevPlatformHost.EnableModule`（seam 开关表） | 2026-12-03 框架对齐 |
| D6 | 点「连续执行」无反应或崩 | `IMVS_ContinousRunStart_V30` / `SetContinousRunInterval_V30` / `StopExecute_V30` 曾是未实现占位 | 三个入口应转接 `SevPlatformHost.ContinousRunStart/SetContinuousInterval/StopExecute`；周期默认 100ms | 2026-12-03 框架对齐 |
| D7 | 参数页点执行后结果区不刷新 | 模块结果回调载荷 `bIsSelfExecute` 必须为 1（流程执行才是 0），传 null 或 0 时 UI 不做缓存交换 | `SevExecutionEngine.ReportModuleState(..., isSelfExecute: true)` | 2026-12-03 框架对齐 |
| D8 | 多流程方案下结果错位/耗时栏为 0 | 执行计数必须是**流程内**递增；`ReportIdle` 需回填 `fProcessTime` | 查 `ExecuteProcedure` 是否 `set.ExecuteCount + 1`；查 `ReportIdle` 的 `nIsTimeValid/fProcessTime` | 2026-12-03 框架对齐 |
| D9 | 参数页点执行报「未取到输入图像」 | `SevIO.GetValue(count,…)` 要求「传入计数 == 端口计数 == 上游输出计数」，否则返回 null 并清值；参数页自执行若把模块计数 +1 就必然不匹配 | 自执行路径沿用模块当前计数（不要 +1）；`ExecuteSingleModule` 已按此实现 | 2026-12-03 19:00 日志定位 |

## E 协作与流程

| # | 症状 | 根因 | 一次性查法 | 来源 |
|---|---|---|---|---|
| E1 | 按文档写完代码全废 | 文档描述的是已删除的旧架构 | 技能一致性检查（`00` §6 / `09` §6）；旧契约命中即删文档 | 2026-12-03 技能重构 |
| E2 | 候选构建被当正式验收 | 两条分支互相复制 `artifacts/` | 产物只在自己的工作树产出；合并后由主线统一构建 | 交接 20261203 §1 |
| E3 | 改完又返工 | 没取证就先动手（"看起来应该"） | 开工前必须能写出证据行；写不出就停 | rule-023 |
| E4 | 技能/文档越写越偏 | 只加不删，旧结论留着 | 每轮回填时同步删失效条目 | 09-evolution §3 |

## 使用方式

1. **开工前**：A 段必扫（每条都可能在第一天遇到）；B/C/D 段挑与本工具相关的扫。
2. **交付前**：扫 B/C 段，确认没有踩到已知坑。
3. **收口时**：本工具新踩的坑入账；同一坑第二次出现 → 在 `06-acceptance.md` 增一条 L2 检查项或脚本；
   第三次出现 → 说明检查方式失效，重写检查方式（不是加一句"注意"）。
