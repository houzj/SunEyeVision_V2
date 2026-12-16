---
name: 视觉工具构建
description: 视觉工具构建技能（2026-12 重构版）。按"代表工具带走同类"的方式迁移原厂工具：先判分类 → 取原厂模块包证据 → 预检已知错误台账 → 查框架共享能力 → 复制声明包 → 生成五件套 → 接通参数/端口 → 实现 HALCON 算法 → 构建与静态验收 → 回填分类卡与台账。适用于图像处理、区域/Blob、卡尺查找、匹配、测量、颜色、分割组合等算法工具的新建与同类批量复制。每个分支做到构建通过即交付，不自行启动程序。触发场景：新建视觉工具、迁移原厂工具、同类工具批量复制、工具声明包、工具参数页、工具执行链、工具差异清单、分类经验回填、框架共享能力查询、已知错误防复发。【强制扩展触发（2026-12-13）】任何"工具相关的操作"都必须触发本技能，不限于新建——包括：修工具的 bug/回归、参数页打不开/弹窗、StaticResource/资源找不到、Operation is unKnown、控件显示异常、换页报错、初始化字节缺失、工具增删行/订阅/下载行为异常、以及"照搬原厂后出问题"的排查。只要操作对象是 tools/ 或某个视觉工具的参数页/控件/解析类/模板，无论新建还是修复，一律先加载本技能并按 §12 的回归五步走，禁止直接局部改码。
---

# 视觉工具构建

> **一句话**：原厂模块目录是证据包，`modules/<分类>/<工具>/` 是接口，`tools/` 里只写参数类 + 执行 + 算法。
> 工具**没有 UI**，参数页与结果呈现全部由声明包驱动。
>
> **当前实现锚点**：`references/00-tool-anatomy.md`（五件套与真实契约）。技能里任何与本文件冲突的说法，
> 以 `00-tool-anatomy.md` 与代码为准，并当轮修正本文。

## 0 适用判定

| 适用 | 判据 |
|---|---|
| ✅ 算法工具 | 有图像输入端口 → 算法 → 输出端口/结果；参数页来自 `AlgorithmTab.xml` |
| ❌ 流程控制 / 脚本 / 子程序 / 组 | 无图像算法，或依赖动态编译、嵌套工作流 |
| ❌ 图像源类 | 取图与设备交互为主（`ImageSource` 已单独打通，不按本技能复制） |

### 0.1 成本结构（平台能力决定「工具薄」）

原厂的最大优势是：**平台能力厚、工具层薄**。落到本仓是同一口径：

| 层 | 谁负责 | 工具迁移成本 |
|---|---|---|
| 声明层（`modules/<分类>/<工具>`） | 原厂模块包逐字节复制 | ≈0 |
| 参数页 / 结果页 | 平台按 `AlgorithmTab.xml` + `Display.xml` 反射组装；控件来自公共控件库 | ≈0（**工具工程不写 XAML**） |
| 端口 / 执行 / 状态 / 保存 / 撤销 | 框架 `SevModule`/`SevModuleSet`/执行引擎 | ≈0（只填端口名与参数键） |
| 模块专属面板（仅当包内有 `<模块>Control.dll`） | 迁到**公共控件层**（控件工程），不放进工具 | 低，见 `10-ui-panel-migration.md` |
| **算法** | `tools/*/Algorithm.cs`，HALCON 等价实现 + 原厂证据 | **主要成本**；先用黑箱探针（`04-algorithm.md` §9），探不到才反编译，取不到就显式拒绝 |

因此：**新工具默认不产生 UI 代码**；若发现某个工具要写 XAML，先判断是「平台能力缺失」还是「模块专属面板」，
分别补框架 / 迁控件，不要退化成工具自带界面。

## 1 铁律（违反即返工）

1. **证据先行**：要写的每个参数名、端口名、`Mapping`、默认值，都能指到原厂文件（最好带行号）。
   指不出来就停手补证（rule-023）。
1.5 **工具薄**：工具工程只写参数类 + 执行 + 算法；**禁止在工具工程新增 XAML/WPF 面板**。
   界面需求先归位到「声明驱动」或「公共控件层」，见 0.1 与 `10-ui-panel-migration.md`。
2. **先查框架能力再写代码**：开工前过一遍 `07-framework-capabilities.md`；框架已有的（ROI、声明解析、
   参数页、结果显示、持久化、撤销重做、日志、错误码）一律复用，禁止在工具里另写一份。
3. **参数名/端口名/`Mapping` 保持原厂字符串**，只改目录、文件名、类型名、显示名（rule-026）。
4. **工具程序集不写 UI**：参数页归框架 `XmlParser`，结果显示归 `Display.xml`。
5. **执行入口只有 `ExecuteModule()`**；没实现完就让它抛异常，不许空实现冒充跑通（rule-015）。
6. **参数只走 `Params` / 二进制参数**；结果只走 `PublishOutputValue`。不建旁路存储、不静默兜底。
7. **输入图像只读；谁创建谁释放**（HALCON 对象必须闭合，含异常路径）。
8. **不引原厂二进制**（`IMVS*Modu.dll`、`PatCreateCSharp.dll`）**、不引 WPF/宿主**。
9. **只构建，不自行启动**：各分支做到构建通过即交付；**禁止 AI 自行启动产品程序**——程序是单实例，
   启动会顶掉其它分支正在验收的窗口（实测过混淆）。仅当用户明确要求“启动”时才启动，且启动前后核对进程路径。
10. 每个工具交付必须附**差异清单**（参数/端口/算法/UI/结果），未登记即视为"已对齐"声明。
11. 每完成一个工具必须按 `09-evolution.md` **回填**分类卡；框架能力有变化同轮回填 `07`，并删除失效内容。
12. **已知错误不再犯**：开工前扫 `08-pitfalls.md` 与 `06-acceptance.md` 的 L0 清单，交付前扫 L2；
    同一坑第二次出现必须固化成检查项，第三次出现必须重写检查方式（加"注意"不算固化）。
13. **区域必须作用到算法输入，不能只发布结果**。原厂 `ProcessAlg`（`IMVS<X>Modu.dll`）是
    「整幅图 + 掩膜（检测区域 − 屏蔽区）+ ROI 形状（只取第一条）」一起交给算法，不裁图；
    HALCON 没有掩膜通道，用 `ReduceDomain`（区域减去屏蔽区）等价实现。全屏且无屏蔽区时**不取域**。
    开工前核对：`grep -n 'RoiType\|ExternRoiType' 工具Module.cs` 是否既解析又真正用于算法。
14. **角度与框几何不许透传 HALCON 语义**。VM 手册口径：匹配框＝「将匹配对象框选起来的最小矩形框」，
    角度＝较长边到水平轴、**顺时针为正**；检测区域角度同样顺时针为正。HALCON 角度按其坐标系定义，
    与 WPF `RotateTransform` 是否同号取决于轴方向，直接透传会出现"框转向反了"。做法：用点集在图像坐标
    算几何（`atan2(dy,dx)`，y 向下即顺时针为正），或按该口径合成四角，不把 HALCON 角度交给渲染层。
15. **原生模块的执行顺序与区域用法从导出表取**：`IMVS<X>Modu.dll` 导出 `Process`/`ProcessAlg`/
    `SetInputImage`/`SetMaskImage`/`SetROI`/`GetResult`/`LimitJudge`/`ProcessOutput`。
    REA：`open_binary` → `inspect_native_exports` → `procedure_pseudo_code(ProcessAlg)`，
    一次拿到「谁在什么时机设置图像/掩膜/ROI/结果」；细节见 `01-evidence.md` §7。
16. **显示名与登记三件套同批交付**（2026-12-07 盘点后固化，缺一项就是半成品）：
    ① `ToolItemInfo.xml`：`name` = 英文标识（如 `CircleFind`），`toolTip` = `<name>_Tip`（禁止指向原厂键）；
    ② `Lang/zh-cn.xaml`、`Lang/zh-tw.xaml`、`Lang/en-us.xaml` 各写 `<name>` 与 `<name>_Tip` 两个键；
    ③ `host/SunEyeVision/ModulePathGenerate.txt` 一行 `<name> # Module(sp)\x64\<分类>\<name> # NORMAL`。
    缺 ① / ② → 工具箱显示英文标识；缺 ③ → 节点无图标、双击参数页报「模块XML缺失」。

## 2 工作流（顺序不可颠倒）

```
S0 判分类          → categories/README.md 找代表工具与同类清单
S1 取证据          → 原厂模块目录逐文件定性（01-evidence.md）
S1.5 预检          → 08-pitfalls.md A 段 + 06 的 L0 清单：已知坑逐条确认不会踩
S2 抄声明包        → modules/<分类>/<工具>/ 六件 + 图标，改名不改内容（02-declaration.md）
S2.5 查框架能力    → 07-framework-capabilities.md：能用的一律复用；缺的先补框架再开工
S2.6 UI 面板       → 包内有 <模块>Control.dll 才做：10-ui-panel-migration.md
                    （ilspycmd 反编译 → 脚本改名/补垫层 → 结构对比；无 Control.dll 则纯声明驱动，跳过本步）
S3 建工程骨架      → templates/ 四个模板 + 根 slnx 登记（05-build-deploy.md）
S4 接通参数/端口    → Params/二进制/ROI；Inputs/Outputs 名与声明对齐（03-params-io.md）
S5 实现算法        → HALCON 算子链，参数语义对齐 Algorithm.xml（04-algorithm.md）
S6 构建            → 单工具 0 错误；改声明/类型名时再构建宿主（05）
S7 静态验收 + 回填  → L2 六项核对（06）；分类卡与框架能力表回填（09）
```

顺序理由：**声明包先定结构**，参数与算法才有稳定落点；先写算法后补声明，端口名/参数名必返工。
**框架能力先查**：不查就写，十有八九会重造一个框架已有的 ROI/参数/显示实现，事后拆不干净。

## 3 分类路由

| 分类 | 代表工具 | 卡 | 状态 |
|---|---|---|---|
| 图像处理 | 二值化 | [image-processing](references/categories/image-processing.md) | 已落地（构建 + L2 通过，实机未验） |
| 区域/Blob | Blob 分析 | [blob-region](references/categories/blob-region.md) | 未开始 |
| 卡尺查找 | 直线查找 | [caliper-find](references/categories/caliper-find.md) | 已实机验证（2026-12-07） |
| 匹配 | 轮廓匹配 | [match](references/categories/match.md) | 已实机验证（2026-12-07；匹配算法用 HALCON 标准 shape model） |
| 测量 | 线-线 | [measurement](references/categories/measurement.md) | 未开始 |
| 颜色 | 颜色抽取 | [color](references/categories/color.md) | 未开始 |
| 分割组合 | 图像分割 | [split-combine](references/categories/split-combine.md) | 未开始 |

找不到分类 → 先在 `categories/README.md` 补一行（分类、代表工具、证据规模、状态），再开工。

## 4 references 索引

| 文件 | 内容 | 何时读 |
|---|---|---|
| [00-tool-anatomy](references/00-tool-anatomy.md) | 五件套、真实契约、生命周期、部署、硬边界 | **每次开工先读** |
| [01-evidence](references/01-evidence.md) | 原厂模块包逐文件用途、证据等级、缺口登记、命名映射、取证命令 | S1 |
| [02-declaration](references/02-declaration.md) | 六个声明文件的结构与规则、参数页/结果显示/工具箱 | S2 |
| [03-params-io](references/03-params-io.md) | 参数三通道、ROI 与二进制头、输入取值、输出发布 | S4 |
| [04-algorithm](references/04-algorithm.md) | HALCON 直用、图像生命周期、模型类工具、执行语义 | S5 |
| [05-build-deploy](references/05-build-deploy.md) | csproj、部署路径、构建命令与判定、分支纪律 | S3 / S6 |
| [06-acceptance](references/06-acceptance.md) | L0 预检 / L1 构建 / L2 静态 / L3 实机、差异清单模板 | S1.5 / S7 |
| [07-framework-capabilities](references/07-framework-capabilities.md) | 框架共享能力地图：执行/端口/参数/ROI/持久化/重做/日志/错误码/多语言，含实现状态 | S2.5 |
| [08-pitfalls](references/08-pitfalls.md) | 错误台账：症状 → 根因 → 一次性查法（证据/构建/执行/算法/协作五段） | **S1.5 必扫、S7 复查** |
| [09-evolution](references/09-evolution.md) | 回填时机、四类内容、删除规则、升级阶梯、成熟度指标 | S7 收口 |
| [10-ui-panel-migration](references/10-ui-panel-migration.md) | 模块专属 Control.dll 的 UI 迁移：ilspycmd 反编译、改名映射、垫层、资源映射、结构对比 | **S2.6（有 Control.dll 时必读）** |
| [11-gray-match-retro](references/11-gray-match-retro.md) | 灰度匹配七连坑完整复盘：现象→证据→判断逻辑→弯路→修复，含对标原厂的证据边界与 33 个历史副本遗留隐患 | 修 bug/回归遇多工具同类症状或改了不生效时 |
| [categories/](references/categories/README.md) | 分类 → 代表工具 → 同类清单 → 迁移顺序 | S0 |
| [templates/](templates/README.md) | csproj / Module / Param / Algorithm 模板与复制清单 | S3 |

## 5 验收口径

| 级别 | 内容 | 谁执行 |
|---|---|---|
| L0 预检 | `08` 台账 A 段 + `06` 的 L0 清单逐条确认；框架能力（`07`）已查 | AI，**开工前** |
| L1 构建 | 单工具（必要时 + 宿主）0 错误 | AI，**分支闭口条件** |
| L2 静态 | 参数名/端口名/`Mapping`/实例化/声明齐全/包无污染 六项 + 台账复查；有专属面板的另做**结构对比**（元素数/`x:Name`/触发器/绑定路径） | AI，脚本或命令 |
| L3 实机 | 工具箱→拖拽→参数页→执行→结果→保存重开 | 用户统一安排，AI 不自行启动 |

> **闭口与验收节奏（2026-12-03 用户要求）**：一个工具**完整闭口**（L1 + L2 + 差异清单 + 技能回填）后，
> 先通知用户做人工验收；**验收通过后才开始下一个工具**，不得边做下一个边等验收。

## 6 禁止清单

- 禁止按旧技能（`ToolDebugControlBase` / `ParamValue<T>` / 三 Tab XAML / `src/Plugin.Wpf`）写任何代码
- 禁止工具自带 WPF 面板、禁止自解析参数页 XML
- 禁止手抄/重画原厂面板：有 `Control.dll` 就从模块包反编译 + 改名（见 `10-ui-panel-migration.md`）
- 禁止为「能编译」删控件、改布局、改触发器或简化面板；缺依赖补垫层或登记缺口
- 禁止用"能打开/能编译"代替对齐结论
- 禁止在未取证时写默认值、阈值、文案、显隐条件
- 禁止把未实现写成 `return` / 空集合 / 默认成功
- 禁止只加文档不删失效内容（技能会重新跑偏）

## 12 工具回归修复五步（2026-12-13 新增，修 bug/回归必须走）

> 背景：2026-12-12~13 修工具 bug 时，同一类"资源找不到"错误反复出现 6 次，每次都局部试错、
> 每次都声称"照原厂"却只对照出问题那一处。根因是**修 bug 时绕过了本技能的取证流程**。
> 这一步把"修 bug"也纳入技能，禁止直接局部改码。

| 步 | 动作 | 禁止 |
|---|---|---|
| 1 定位真异常 | 看**用户操作时刻被业务 catch 的 ERROR 行**（如 `OpenParamsTabControl error`、`无法找到名为X的资源`）及 InnerException；不看 FirstChance 启动噪声 | 禁止只盯泛化外层消息（`StaticResourceHolder` 上提供值时引发异常）就动手 |
| 2 全链路取证 | 沿问题的类/模板往上追到原厂完整实现：**模板合并链（MergedDictionaries）、资源定义来源、程序集边界、DefaultStyleKey、x:Key 顺序、依赖闭包**，每项记 `文件:行号` | 禁止只 diff 出问题那一个文件就下"完全一致"结论 |
| 3 列差异表 | 原厂链 vs 本仓链**逐环节对照**，产出"一致/缺失/不一致+原因"；对照不出来就扩大维度（文件内容→合并链→程序集结构→运行时加载），不许猜机制 | 禁止"看着像""应该是加载顺序"这类无证据推断 |
| 4 成片实施 | 一次按原厂形态补齐整条链；每条改动指得出第2步的证据行 | 禁止"塞个 key 糊过去""删掉照搬的覆写"这类自研适配 |
| 5 验证+沉淀 | 构建 0 错 → 实机验证 → **按 §4 沉淀阶梯把坑升级**（08台账→L0→脚本门禁） | 禁止修完不回填，导致下次重踩 |

**判定红线**：任何一步出现"大概/应该/看起来/我先改一下试试"→ 停手回第2步补证。

## 13 已沉淀的关键教训（跨类，来自 2026-12-13 六连坑）

| 坑 | 症状 | 真因 | 一次性查法 | 沉淀级别 |
|---|---|---|---|---|
| B3-扩展 | `StaticResourceHolder` 弹窗，内层"无法找到名为X的资源"，点掉又弹、关程序进程泄露 | 用了 `BasedOn={StaticResource K}` 的字典**自身没合并 K 的来源**，靠"被合并进父字典时兄弟顺序"拿到——WPF MergedDictionary 是并行解析，兄弟字典的资源在它解析时不在作用域 | **`grep -rn "StaticResource K" 每个字典` → 检查该字典自己的 MergedDictionaries 是否含 K 的定义文件**；原厂凡用 K 的字典都自带合并（如 FeatureMatchCommon/base:5、datatemplate:4） | L0 + 脚本门禁（见下） |
| 跨程序集照搬 | 照搬原厂独立程序集的控件到合并程序集后，DefaultStyleKey/themes/generic 找不到样式 | 原厂每个控件有自己的程序集+generic.xaml；合并程序集后不能照搬 DefaultStyleKey 覆写 | 对照原厂控件所在程序集结构，确认本仓程序集边界是否一致 | 08 台账 |
| 方法论 | 反复"照搬了但还炸" | 只对照文件内容，没对照**资源合并链/程序集边界/运行时加载** | 按 §12 步2 的五个维度逐个取证 | §12 流程 |

**排查第一站（线索级，非硬门禁）**：`utilities/verify-xaml-resource-closure.py`——
列出"用了 `{StaticResource K}` 但自身+静态 MergedDictionaries 链没有 K 来源"的文件。
本轮真凶 `ParamTemplates.FullCoverage.xaml`（用了 BottomButtonStyle 却没合并它）被它排第一命中。
因运行时有 UserTempConverter 动态合并链静态看不到，输出混误报（41 项），**只作线索不作构建门禁**：
人工逐个确认静态链+动态链都没覆盖 → 才是真缺口，按 B3x 给该字典自身补合并。


## 14 已沉淀的关键教训（2026-12-15 灰度匹配七连坑）

> 背景：灰度匹配VA 从"Confirm 英文"到"框转向反了/结果 1;1"连续七个问题，
> 横跨工具层声明、框架层输入读取与结果回灌。七个都先静态猜错过方向，
> 靠"运行时日志一锤定音 + 逐行对照原厂反编译"才定位。按 §12 五步沉淀如下。

| 坑 | 症状 | 真因 | 一次性查法 | 层 |
|---|---|---|---|---|
| 按钮英文 | 灰度参数页底部"Confirm"，轮廓同类窗口是"确定" | `GMVABottomCommand` 无 DataTemplate → 落 Default 直绑 DisplayNameA 显示 XML 原文 | 在 `Lang:ResourceBinding.Convert` 加探针：轮廓触发/灰度不触发 → 模板缺失。注意字典**按内容对象所在程序集**加载（FeatureMatchUI 那份，不是 XmlUi） | 工具层资源 |
| 新模板红框 | 新建未训练模板整行红框 | 缺 PointsNums 时本仓 `throw NotSupportedException`，原厂降级空集返回成功 | 对照原厂 `FeaturepatMatchConfigPanalDataBase` 缺数据分支 | 工具层 |
| 训练后无结果 | 训练成功但运行报"没有模型数据"，节点红 | 原厂方案只存界面条目(BasicData+CurImageData)，无 CandidateData；灰度缺执行期重建 | 对照轮廓 `ContourTemplateModelRebuilder`，为灰度补 NCC 重建兜底 | 工具层 |
| 未取到输入图像 | 图像源出图正常，灰度VA 报未取到输入 | 只 `as ImageData`，上游走 chunk(共享内存)时转换失败 | 日志"图像源执行成功"但下游 null → 对照原厂 `VmModule.GetVmIOImageValue` | 框架层 |
| 框转向反了 | 匹配框旋转方向与物体相反 | HALCON 角度(Y下/逆时针为正)直接透传给渲染层(顺时针为正) | 对照轮廓 `MinimumAreaBox` 注释：框角与框中心偏移统一取反 | 工具层 |
| SubPixel 崩溃 | 模块执行失败 `input string 'true' was not in a correct format` | SubPixel 从 bool 改 0/1/2，代码按 int 读，XML 默认值还是 true | 全链路核对参数类型：声明默认值 ↔ 解析函数 | 工具层声明 |
| 结果 1;1 | 单节点正常，加下游后上游"状态/耗时"变 `1;1` | 下游取输入触发上游 RefreshResult 二次回灌；静态 `SevIO.SetValueFromServer(SevIO io,..)` 未清 `_valueList` → Add 累积 | 对照原厂 `VmSolution.SetValue`+`VmIO.SetValueFromServer`；注意本仓有实例版+静态版两个同名方法，回调走**静态版** | 框架层 |

### 14.1 本轮最重要的三条方法论

1. **"很多工具都有这问题"≠逐工具修**。先判断能否框架层一处解决。
   本轮曾派 4 个 agent 逐工具复制 40 行 chunk 兼容，及时停下并回退，
   改为基类 `SevModule.ReadInputImageValue` 一处实现 + 35 工具各一行调用。
   原厂 `VmModule.GetVmIOImageValue` 就是框架层一处的证据。
2. **"对标原厂"必须有反编译证据**。说某实现是原厂做法前，给出 decompiled 文件:行号。
   本轮 Confirm 问题曾误称"对标原厂"，实际原厂工具是 C++ 不可见，
   正确说法是"还原逻辑对标原厂平台层 `GetVmIOImageValue`"。
3. **改了不生效 = 走的是另一条路径**。加全局探针(放最上层公共入口)一次覆盖所有调用方，
   探针不触发本身就是根因线索。定位后必须用 git diff 确认只留真修复、清掉所有试验改动。

### 14.2 新增框架层公共能力（本轮产物）

- `SevModule.ReadInputImageValue(...)`：统一读输入图像，兼容 ImageData/chunk，
  所有 140 个模块继承 SevModule 可直接调用。宽高格式叶子用 uint.MaxValue 读最新值。
- `SevIO.ClearValueList()` + 静态 `SetValueFromServer` 写前调用：结果回灌按替换语义，
  防二次回灌累积。

### 14.3 递归自查（改框架层公共方法后必做）

改了 `SevModule`/`SevIO` 这类被所有工具继承的基类：
- [ ] 全解决方案 `dotnet build SunEyeVision.slnx -c Release --no-restore` 0 错误
- [ ] 抽样验证 2-3 个不相关工具未受影响
- [ ] 新增 .cs 文件确认被 SDK 风格 csproj 自动包含（无需改 csproj）
