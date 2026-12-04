# 00 工具包解剖（当前实现的唯一事实源）

> 锚点：仓库根 `7318b509c`（`v2/` 已提升为产品根目录）。
> 本文只写**当前树里能 grep 到**的东西。任何一条断言都能在文末「自查命令」复现。
> 配套：`07-framework-capabilities.md`（框架能给什么）、`08-pitfalls.md`（哪些坑已经踩过）。
> 旧技能里 `ToolDebugControlBase` / `ParamValue<T>` / `NativeStandardBasicPage` / `src/Plugin.Wpf` 三件套，
> 在当前树**已不存在**，禁止再按那套写工具。

## 1 一个工具的五个组成（缺一不可）

| # | 组成 | 位置 | 职责 |
|---|---|---|---|
| 1 | 工程 | `tools/SunEyeVision.Tool.<Tool>/SunEyeVision.Tool.<Tool>.csproj` | 只引 Core/Contracts/Data + HALCON 托管程序集；构建后把 dll 铺到 `Modules/<分类>/<工具>/` |
| 2 | 模块类 | `<Tool>Module.cs` | `: SevModule`，构造函数 `(object param, string typeName = null)`；覆写 `ExecuteModule()` / `OnModuleCreated()` |
| 3 | 参数类 | `<Tool>Param.cs` | `: CModuleParamBase`，声明 ROI 管理器、二进制参数 |
| 4 | 算法类 | `<Tool>Algorithm.cs` | `internal`，HALCON 算子链；不出现 `HMat`/WPF 类型 |
| 5 | 声明包 | `modules/<分类>/<Tool>/` | 端口、参数默认值、参数页、结果显示、工具箱条目、加载配置 |

**没有第 6 件**：当前实现**没有工具侧 WPF**。参数页由框架按 `AlgorithmTab.xml` 生成，结果呈现由
`Display.xml` 映射，工具程序集里不写 XAML、不写调试窗口控件。历史遗留的"三件套 + 调试控件"写法不适用。

## 2 真实契约（逐个可查）

| 成员 | 位置 | 用途 / 约束 |
|---|---|---|
| `SevModule.ExecuteModule()` | `framework/SunEyeVision.Core/Sev.Core/SevModule.cs:3876` | 执行入口；基类默认抛 `NotSupportedException("模块 … 未实现执行入口")`，不许空实现冒充跑通 |
| `SevModule.OnModuleCreated()` | 同上 `:1806` | 创建后钩子；补 ROI 默认值、补声明缺省参数 |
| `SevModule.Params` → `ModuleParam` | 同上 `:317`；`ModuleParam.cs:20` 索引器 | 字符串参数按**声明名**读写（`Params["MinScore"]`） |
| `SevModule.Inputs` / `Outputs` | `:356` / `:328` | `SevIOCollection`；按端口名 → `Children[子项名]` 取叶子 |
| `SevIO.GetValue(uint executeCount, int index)` | `SevIO.cs:978` | 取叶子端口值；组合端口按 index 取元素 |
| `SevModule.PublishOutputValue(SevIO, object[])` | `:3968` | **唯一**输出通道；端口为 null 直接抛错；写值后触发 `ValueChanged` 驱动显示 |
| `SevModule.HasBinaryParam(string)` | `:3943` | 判断二进制参数（ROI）是否已存在 |
| `SevModule.SetBinaryParamDefault(string, byte[])` | `:3952` | 只在不存在时写默认，重开方案不覆盖用户设置 |
| `SevModule.OnParamChanged(string, string)` | `:3930` | 参数写入的业务钩子（如"添加图像"要回写图片列表） |
| `CModuleParamBase.SetBinaryData` / `GetBinaryData` | `framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/CModuleParamBase.cs:88` / `:61` | ROI 等二进制参数存取（`IntPtr` + 长度） |
| `RoiManager(CModuleParamBase, string roiName, string roiType)` | `.../RoiManager.cs:41` | ROI 管理器；`roiName` 必须是声明里的参数名（`RoiType` / `ExternRoiType`） |
| `RoiManager.SetDrawRoi()` / `SetInheritRoi(...)` / `SetInheritBlind(...)` / `SetMaskImage(...)` | `RoiManager.cs:76/251/289/308` | ROI 默认值、继承、屏蔽区、掩膜 |
| `ImageData.ImageBuffer` / `Width` / `Height` | `framework/SunEyeVision.Data/Apps.Data/ImageData.cs:31/35/37` | 输入图像（`byte[]` MONO8 当前用法） |
| `ToolBoxItemData.customInstanceFullName` | `controls/SunEyeVision.Controls.Data/SevControls.Data/ToolBoxItemData.cs:286` | 工具箱拖出节点时的实例化入口：`ActivatorWrap.CreateInstance(全名, new object[2]{ param, Name })` → **构造函数签名必须是 `(object, string)`** |
| `ToolBoxData` 扫描 | `.../ToolBoxData.cs:100/133` | 遍历 `Modules` 目录读 `ToolItemInfo.xml`；没有该文件工具不进工具箱 |
| `SevModuleDeclaration.GetDefaultParams` | `framework/SunEyeVision.Core/Sev.Core/SevModuleDeclaration.cs:32` | 从 `<Tool>Algorithm.xml` 灌参数默认值 |
| `SevModuleDeclaration`（声明补齐） | 同上 `:81` `GetDeclaredDefaults` | 从 `AlgorithmTab.xml` 及其引用的 `Group.xml` 补 `<DefaultValue>` |
| `SevExecutionEngine` 调执行 | `.../SevExecutionEngine.cs:56`、`:123` | 只调用 `ExecuteModule()`，不认工具自有接口 |
| `SevModule.ModuleDir` | `SevModule.cs:782-808` | 模块目录解析（`SevSolution.ModulePathList` → 扫描找 `<工具名>` 目录） |

## 3 生命周期（按真实调用顺序）

```
工具箱(ToolItemInfo.xml)
  → customInstanceFullName → ActivatorWrap.CreateInstance(fullName, new object[2]{param, name})
  → 构造 (object param, string typeName) → 基类构造 → OnModuleCreated()
       ├─ 新节点：写 ROI 默认（RoiManager.SetDrawRoi / 空屏蔽区）
       └─ 重开：HasBinaryParam 为真则保持原值
参数默认值注入（框架）
  ├─ <Tool>Algorithm.xml：ParamItem/Name + DefaultValue
  └─ <Tool>AlgorithmTab.xml 与 Group.xml：元素带 Name + DefaultValue 的参数补齐
参数页（框架）
  ├─ 数据源：AlgorithmTabRoot（Tabs → Tab → Categorys → Items）
  ├─ 行控件：framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/ 下对应行类
  └─ 工具不参与 UI 构造
执行（SevExecutionEngine）
  → ExecuteModule()
      1. 读输入：Inputs[端口].Children[子项].GetValue(ExecuteCount, 0)
      2. 读参数：Params["名"]
      3. 算法：HALCON 算子链
      4. 输出：PublishOutputValue(Outputs[端口].Children[子项], new object[]{...})
结果显示
  → <Tool>Display.xml：Object/Feature 的 Mapping 指向输出端口名 → 订阅 ValueChanged 渲染
```

## 4 部署路径（两段）

| 段 | 位置 | 事实 |
|---|---|---|
| 声明包 → 输出 | `host/SunEyeVision.Host/SunEyeVision.Host.csproj:194` | `<None Include="..\..\modules\**\*" Link="Modules\%(RecursiveDir)%(Filename)%(Extension)"/>` |
| 工具 dll → 输出 | 工具 csproj 的 `DeployToolPackage` | `artifacts/Release/SunEyeVision.Host/Modules/<分类>/<工具>/`，与声明包同目录 |
| 解决方案登记 | 根 `SunEyeVision.slnx:55-56` | 新工具必须登记，否则 IDE/全量构建不编它 |

## 5 硬边界（违反即返工）

1. 工具程序集**不得**引用 WPF / 宿主 / `SunEyeVision.Controls.*`（`ImageSourceModule` 例外地用了 `System.Windows.Media`，属历史现状，新工具不要照抄）。
2. 工具**不得**自己解析参数页 XML、不得自己建参数控件——参数页归框架 `XmlParser`。
3. 工具**不得**用 `Params` 之外的旁路存参数（`UIParams` 只给界面态，不入方案语义）。
4. 未实现的能力**必须**抛异常（`ExecuteModule` 默认实现即范例），不得返回空结果。
5. 算法参数语义以原厂 `Algorithm.xml` 为准，代码里的手写 fallback 只允许作为**迁移期临时状态**，且必须在差异清单登记。

## 6 自查命令（每次改技能/改工具后跑）

```bash
cd <仓库根>
# 1 旧契约必须为 0：出现说明文档又在讲已删除的架构
grep -rn "ToolDebugControlBase\|ParamValue<\|NativeStandardBasicPage" .codebuddy/skills/视觉工具构建/ \
  | grep -v "禁止\|旧技能\|已不存在\|grep -rn"
# 2 五件套实例（现有两个工具）
ls tools/*/*.csproj modules/*/*/ToolItemInfo.xml
# 3 执行入口唯一通道
grep -rn "ExecuteModule()" framework/SunEyeVision.Core/Sev.Core/
# 4 工具箱实例化签名
grep -n "customInstanceFullName" controls/SunEyeVision.Controls.Data/SevControls.Data/ToolBoxItemData.cs
```
