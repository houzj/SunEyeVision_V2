---
name: 方案测试
description: >
  方案测试技能。用于在方案实施完成后，对实施结果进行全面验证。
  代码合规审查 + 构建验证 + 验收场景测试 + 防御机制逐项验证 + 生成测试报告。
  自带验证覆盖注册表：自动扫描代码库建立工具覆盖表，增量复用验证结果，
  标记过期/未覆盖的工具，避免过时测试用例干扰。
  发现问题时回退到方案设计或方案实施环节。
  严格验证方案中声明的"治本"和"防御机制"是否真实落地，防止"打补丁"被冒充为"治本"。

  Trigger keywords: 开始测试/开始验证/开始验收/测试方案/跑测试/运行测试
  测试/验证/验收/测试报告/回滚测试/回归测试/全面测试
  覆盖扫描/覆盖仪表盘/验证覆盖/增量验证/验证复用

  DO NOT trigger on: 日常编码的小修改/方案设计阶段的调研/方案实施阶段的代码修改
---

# 方案测试 — 全链路验证闭环

> ✅ **测试项目架构已就绪**
> - `tests/` 目录与 `src/`、`tools/` 平级
> - src 层按职责拆分为 3 个测试项目：SunEyeVision.Core.Tests、SunEyeVision.Plugin.SDK.Tests、SunEyeVision.CvEngine.Tests
> - tools 层每个工具独立测试项目：SunEyeVision.Tool.XXX.Tests
> - 验证以 `dotnet test` 为核心，配合代码审查 + 手动验收

## 测试项目架构

```
tests/
├── SunEyeVision.Core.Tests/              # src/Core/ 的测试
│   ├── SunEyeVision.Core.Tests.csproj
│   ├── Models/                           # 数据模型测试
│   ├── Services/                         # 服务层测试
│   └── Serialization/                    # 序列化往返测试
│
├── SunEyeVision.Plugin.SDK.Tests/        # src/Plugin.SDK/ 的测试
│   ├── SunEyeVision.Plugin.SDK.Tests.csproj
│   ├── Execution/                        # 执行引擎测试
│   └── Parameters/                       # 参数系统测试
│
├── SunEyeVision.CvEngine.Tests/          # src/CvEngine/ 的测试
│   ├── SunEyeVision.CvEngine.Tests.csproj
│   ├── Operators/                        # 算子测试（CvOp）
│   └── CvRegion/                         # 区域数据模型测试
│
├── SunEyeVision.Tool.Script.Tests/       # Script 工具的测试
│   ├── SunEyeVision.Tool.Script.Tests.csproj
│   ├── ScriptEngine/                     # 脚本引擎测试
│   └── Models/                           # 参数序列化测试
│
├── SunEyeVision.Tool.BlobAnalysis.Tests/ # Blob 工具测试
├── SunEyeVision.Tool.Threshold.Tests/    # 阈值工具测试
├── ... (其余工具类同)
│
└── Directory.Build.props                 # 可选：测试项目共享配置（xUnit/NSubstitute 版本集中管理）
```

### csproj 模板

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net9.0-windows</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
    <IsTestProject>true</IsTestProject>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.*" />
    <PackageReference Include="xunit" Version="2.*" />
    <PackageReference Include="xunit.runner.visualstudio" Version="3.*">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers</IncludeAssets>
    </PackageReference>
    <PackageReference Include="coverlet.collector" Version="6.*">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers</IncludeAssets>
    </PackageReference>
    <PackageReference Include="NSubstitute" Version="5.*" />
  </ItemGroup>
  <ItemGroup>
    <ProjectReference Include="..\..\{相对路径}\Target.csproj" />
  </ItemGroup>
</Project>
```

---

## 闭环定位

```
方案设计 ──→ 方案实施 ──→ 方案测试 ──┐
                          ↑          │ (问题反馈)
                          └──────────┘

关联技能：
  构建验证 (MSBuild 配置 + 插件部署验证)
  CV引擎封装 (视觉算子封装验证)

Phase 0:   就绪检查 + 治本验证清单
Phase 0.1: 验证覆盖扫描 (Discovery)          ← 代码自发现 + git 历史比对
Phase 0.3: 自动验证清单生成 (Auto-Checklist)  ← 基于源码结构自动推导验证项
Phase 0.5: 防御机制清单核对
Phase 0.7: 测试项目就绪检查                    ← 确认测试项目存在，缺失则创建
Phase 1:   构建验证 (Build)
Phase 2:   dotnet test 执行                    ← 核心变更：替代手动代码审查
Phase 2.5: 代码合规审查 (Code Review)          ← 补充规则审查（rule-002/014/015 等）
Phase 3:   防御机制逐项验证
Phase 3.5: 手动验收引导 (Manual Verify)
Phase 4:   增量回归测试 (Incremental Regression) ← 依据覆盖表 + 变更类型定深度
Phase 5:   报告输出 (Report)
Phase 6:   验证结果记忆 (Persistence)          ← 持久化到 .codebuddy/memory/
Phase 6.5: 验证覆盖仪表盘 (Coverage Dashboard) ← 过期标记 + 衰减报告
```

## 就绪等级

| 等级 | 模式 | 说明 |
|:----:|------|------|
| **L1** | Report | 报告模式：分析改动影响范围，输出验证计划 |
| **L2** | Auto | 自动模式：执行验证 + 输出报告（默认） |
| **L3** | Full | 全量：L2 + 手动验收引导（手动跑图验证） |

---

## 渲染结构断言（WPF 参数页 / 结果页必用）

**背景**：`Assert.NotNull(view)` / `ReadyTask.IsCompleted` / `HasInvalidInput == false` 这三类断言在以下场景**全部为绿**：

- 整组控件缺失（`ROI区域` 全丢）
- 控件类型退化（下拉变只读文本框）
- 分组标题重复（同一 `Category` 渲染 3 次）
- 模板键拼错（`"IntegerRadio"` vs 实际 `"RadioSelecter"`）
- 切页崩溃（懒构建的页从未被构造）

**结论**：参数页/结果页的结构问题必须遍历**真实视觉树**，`Assert` 的对象是「界面上有什么」，不是「有没有抛异常」。

### 三条纪律

1. **必须 `Measure` + `Arrange` + `UpdateLayout`**：测试宿主不在窗口里，不布局则 `VisualTreeHelper.GetChildrenCount` 恒 0，`TabControl` 找不到（实测 `Assert.NotNull(tabs)` 直接失败）。
2. **必须走工具自己的入口**（`XxxParameterEditor`），不能直接 `new DeclaredSettingsView(draft, options)`：工具编辑器负责注入 `TextDisplays` / `GraphicDisplays` / `IntegerRadios`。绕过它会出现「`display.text.x` 没被标记为文本坐标 → `DecimalPlaces=null` 被拒」这类**假失败**（曾据此误判为产品缺陷）。
3. **fixture 必须与宿主等价**：`InputSection` 传 **Page**、用 `InputContentFactory`（不是 `InputContent`）、`InputPlacements: NativeInputPlacementMap.FromSchemas(inputSchema, settingsSchema)`、`ToolOwnedInputFields: inputSchema.Presentation?.ToolOwnedInputFields`、`CompositionMode: FlatNative`。否则测不到 `TakeField` 把输入行移出输入视图这类真实行为（`ContainsField` 会恒 false）。

### 交互行为断言（结构全绿 ≠ 能用）

结构断言只证明「画出来了」，不证明「点得动」。真实踩过：划片拆分页签/行/模板键全绿，但「绘制↔继承」点不动、「位置修正」一点就红框——宿主写入链抛 `Sequence contains more than one matching element`（`CandidateInputValidation` 跨三份 Schema 用 `Single` 解析端口，而执行契约故意带参数可选副本），异常被转成行级 `EditError`。

规则：**每个可操作项至少一次真实操作断言**

| 控件 | 必须断言什么 |
|---|---|
| 单选组（`RadioSelecter`） | 点第二项后 `Setting` 值变了、依赖行出现/消失、`Error` 为空 |
| 开关（`Boolean`） | 置 True/False 后值变了、联动行可见性变化、无红框 |
| 数值/范围 | 写入后 `ReadNumericModels` 不回 `Failed` |
| 下拉/弹层 | 展开后容器有项，选中后设置落库 |
| 页签 | 逐个切页不抛异常，且页集合 == 原厂 `AlgorithmTab.xml` 的 `<Tab>`（整段注释的不出现） |

推荐入口：`tests/SunEyeVision.UI.Tests/Session/ParameterPageProbe`（真实节点会话 → 打开调试窗口 → 枚举页签/行 → `TrySet` 一次编辑）；参考用例 `DivideImageParameterInteractionTests`。

### 断言设计陷阱（会误报，必须先排除）

| 断言 | 误报原因 | 正确做法 |
|---|---|---|
| 「全局同名 `TextBlock` 唯一」判分组重复 | ①行标签与分组标题同名（`ColorExtract` 的 `图像输入`）②两个子分组各有同名单选项（`BlobLabels` 的 `绘制`/`继承`，原厂同样如此） | 只用**不与行标签同名的分组标题**做锚点（如 `ROI区域`）；更稳的做法是断数据层 `NativeParameterPage.Rows` 的 `GroupName` |
| 「页签数 == 4」套所有工具 | 部分工具确实是 3 页 | 按工具的实际 `DeclaredPageKeys` 给期望值 |
| 「所有工具共用同一 fixture 构造」 | 工具走不同声明通道（manifest / XML / 表驱动） | 逐工具确认通道后再写 fixture |

### 辅助类与参考实现

- `tests/SunEyeVision.Tools.Inspection.Tests/Fixtures/WpfVisualTree.cs`：`Realize` / `Descendants` / `Texts` / `Tabs` / `TabHeaders` / `CountText`
- `ContourMatchPresentationViewTests.Parameter_view_structure_matches_original_categories`：页签序列 + 分组存在 + **分组标题唯一** + 控件类型 + 切页不崩
- `ParameterPageStructureTests`：`Theory` 驱动多工具，断言图像源是 `ComboBox`、页签非空

### 一条配套要求

fixture 里不要手写 `new FieldPresentation(...)` 而不给 `DisplayType`：`DeclaredFieldTemplateRegistry.ResolveTemplateKey:73-81` 明确「声明缺键属于声明错误，不推导」，会直接抛。测试 fixture 必须按 `FieldEditorKind` + 端口类型补 `DeclaredFieldTemplateKey.*`。

## Phase 0: 初始化 + 治本验证清单

1. **读取方案报告** — 获取验收标准清单 + 防御机制清单 + bug 模式分析
2. **读取实施完成报告** — 获取修改清单 + 实施方声明的"治本验证表"
3. **确定验证范围**：
   - 方案报告中明确修改了哪些文件 → 重点审查
   - 方案报告中未修改但可能受影响的文件 → 回归验证
   - 注意 `dev/` 构建产物目录被 .gitignore 屏蔽，必须用 PowerShell 读取（rule-017）
4. **确认验证级别**：询问用户 L1/L2/L3

### 0.1 治本验证清单（强制）

逐项核对方案中"bug 模式分析"是否真的被实施方修复：

```markdown
### 治本验证清单

| # | 方案中识别的 bug 模式 | 实施方修复点 | 验证方法 | 状态 |
|---|----------------------|-------------|---------|:----:|
| 1 | {真因 X} | {实施修改的代码位置} | {如何验证真因消失} | ✅/❌ |
| 2 | {同类潜伏点 A} | {实施是否也修了} | {搜整个代码库确认} | ✅/❌ |
| 3 | {同类潜伏点 B} | {实施是否也修了} | {搜整个代码库确认} | ✅/❌ |

**关键检查**：
- 实施方只修了"当前 bug 点"但没修"同类潜伏点" → ❌ 治本失败
- 实施方声称"治本"但实际是打补丁 → ❌ 治本失败
```

### 0.2 防御机制清单核对（强制）

```markdown
### 防御机制清单核对

| # | 方案要求的防御机制 | 实施方声明 | 实际落地证据 | 状态 |
|---|------------------|----------|------------|:----:|
| 1 | {契约测试} | {实施说做了} | {代码位置 + 关键逻辑} | ✅/❌ |
| 2 | {端到端冒烟} | {实施说做了} | {手动步骤} | ✅/❌ |
| 3 | {Fail-Forward} | {实施说做了} | {失败兜底代码位置} | ✅/❌ |
| 4 | {失败可见性} | {实施说做了} | {log/UI 显示代码} | ✅/❌ |

**关键检查**：
- 实施方"声称"做了，但找不到对应代码 → ❌
- 实施方"声称"做了，但只是注释/doc，没有真实逻辑 → ❌
```

### 初始化输出

```markdown
## 验证计划

### 范围
| 维度 | 范围 |
|------|------|
| 直接修改文件 | src/Module/Xxx.cs, tools/ToolName/Xxx.cs |
| 关联影响文件 | src/Related/Yyy.cs |
| 无影响模块 | src/Unrelated/* (未改动) |

### 验收标准（来自方案报告）
| # | 验收标准 | 验证方法 |
|---|---------|---------|
| 1 | {用户场景描述} | dotnet test + 手动 |
| 2 | {用户场景描述} | 代码审查 |
| 3 | {数据/参数正确性} | dotnet test |

### 防御机制验证（来自方案报告）
| # | 防御机制 | 验证方法 |
|---|---------|---------|
| 1 | 契约测试 | dotnet test 含契约测试用例 |
| 2 | 端到端冒烟 | 手动：加载工具 → 配参数 → 跑图 |
| 3 | Fail-Forward | 注入无效图像/参数，看是否报错而非崩溃 |

### 验证等级
- 构建验证: ✅ dotnet build
- dotnet test: ✅ (N 个测试项目，N 个用例)
- 代码合规审查: ✅ rule-014/015/002/001/003 逐项检查
- 验收验证: ✅ (N 个验收场景，手动验证)
- 回归验证: ✅ (增量，基于覆盖表 + Phase 4 决策树)
- 防御机制: ✅ (逐项验证)
- 治本验证: ✅ (bug 模式清单)
- 覆盖扫描: ✅ (Phase 0.1 — N 个工具)

### 增量验证清单（自动生成）
参见 Phase 0.3 输出。

### 跳过声明（如适用）
基于 Phase 4 增量决策树，以下验证项跳过：
| 跳过项 | 原因 |
|--------|------|
```

---

## Phase 0.1: 验证覆盖扫描 (Discovery)

> **目的**：方案测试启动时自动扫描代码库，建立"工具验证覆盖表"。
> 将验证从"方案手动指定"升级为"代码自发现"——自动检测哪些工具有变化、哪些已过期、哪些从未覆盖。

### 0.1.1 扫描项目工具列表

```powershell
# 列出所有工具目录（从 tools/ 目录）
$toolDirs = Get-ChildItem -Path "d:\MyWork\SunEyeVision_V2-script\tools" -Directory
$toolDirs | ForEach-Object { $_.Name }
```

输出工具覆盖表头：

```markdown
## 工具验证覆盖表

| # | 工具目录 | 工具类 | Parameters 类 | 最后修改日期 | 最后验证日期 | 状态 |
|---|---------|--------|-------------|------------|------------|:----:|
| 1 | SunEyeVision.Tool.BlobAnalysis | BlobAnalysisTool | BlobAnalysisParameters | — | — | 🚩 待扫描 |
| ... | ... | ... | ... | ... | ... | ... |
```

### 0.1.2 git log 获取最后修改日期

```powershell
# 获取每个工具的 git 最后修改日期
git log -1 --format="%ai" -- "tools/SunEyeVision.Tool.XXX/"
git log -1 --format="%ai" -- "tools/SunEyeVision.Tool.XXX/Models/"
```

### 0.1.3 读取验证记忆（如果存在）

如果 `.codebuddy/memory/verification-coverage.json` 存在，读取它获得每个工具的"最后验证日期"：

```powershell
$memPath = "d:\MyWork\SunEyeVision_V2-script\.codebuddy\memory\verification-coverage.json"
if (Test-Path $memPath) {
    [System.IO.File]::ReadAllText($memPath, [System.Text.UTF8Encoding]::new($false))
}
```

### 0.1.4 输出覆盖表

比对后输出完整覆盖表，三种状态：

| 状态 | 条件 | 含义 |
|:----:|------|------|
| ✅ 已覆盖_最新 | 最后验证 >= 最后修改 | 验证是最新的 |
| ⚠️ 已覆盖_过期 | 最后验证 < 最后修改 | 代码已变，需要重新验证 |
| 🚩 从未验证 | 无验证记录 | 该工具从未被验证覆盖 |
| 🟡 衰减 | 最后验证 > 90 天前，代码未改 | 回归强度：低（抽查即可） |

```markdown
## 验证覆盖表（Phase 0.1 输出）

| 工具 | 最后修改 | 最后验证 | 状态 |
|------|---------|---------|:----:|
| BlobAnalysis | 2026-07-10 | 2026-06-01 | ⚠️ 过期（代码已变更） |
| Threshold | 2026-07-12 | 2026-07-12 | ✅ 最新 |
| ImageLoad | 2026-05-20 | — | 🚩 从未验证 |
| ... | ... | ... | ... |

**过期工具数**: N / **最新工具数**: M / **未覆盖数**: K
```

### 0.1.5 扫描当前方案涉及的工具

额外扫描当前方案报告中的修改文件属于哪个工具，确保该工具在覆盖表中高亮。

---

## Phase 0.3: 自动验证清单生成 (Auto-Checklist)

> **目的**：基于工具源码结构**自动推导**验证清单，而非仅依赖方案报告手动编写。
> 源码结构变化（新增属性、修改接口、变更 csproj）自动反映在验证清单中，永远不会"过时"。

### 0.3.1 工具契约验证（自动）

```powershell
# 搜索 IToolPlugin<,> 实现，提取泛型参数
search_content "IToolPlugin<" --path "tools/$ToolName/"
```

预期输出：
```
tools/SunEyeVision.Tool.XXX/Plugin.cs:25: public class XXXTool : IToolPlugin<XXXParameters, XXXResults>
```

自动推导的验证项：
```markdown
### [契约] XXXTool : IToolPlugin<XXXParameters, XXXResults>
- ✅ 泛型参数类型匹配（编译期无错配）
- ✅ Execute/Plugin/Run 方法签名存在
- ✅ IToolPlugin 接口全部成员已实现
```

### 0.3.2 参数类验证（自动）

```powershell
# 搜索 Parameters 类的属性
search_content "class XXXParameters" --path "src/" --context-after 30
```

自动推导的验证项：
```markdown
### [参数] XXXParameters (N 个属性)
- ✅ 每个属性有 GetType() 可序列化
- ✅ 约束属性（Min/Max 等）在默认值范围内
- ✅ 参数序列化往返（JSON → 对象 → JSON）一致
- ✅ ParametersTypeName 标记正确
```

### 0.3.3 参数序列化往返验证（自动）

读取 Parameters 类的属性，自动生成 JSON 序列化/反序列化验证：

```markdown
### [序列化] XXXParameters 往返一致性
- 确认 [JsonPolymorphic] + [JsonDerivedType] 标记存在
- 确认 PascalCase 命名（rule-010）
- 确认序列化后参数值与原始值一致
```

### 0.3.4 构建配置验证（自动）

```powershell
# 读取 csproj 检查关键配置
read_file "tools/$ToolName/$ToolName.csproj"
```

自动推导的验证项（rule-016）：
```markdown
### [构建] csproj 配置验证
- ✅ IsToolPlugin = true
- ✅ OutDir 由 Directory.Build.targets 统一控制
- ✅ Reference Private = false（框架 DLL 不复制）
- ✅ 无 Condition="Exists(...)" 防御壳
```

### 0.3.5 规则审查验证（自动）

基于修改文件的扩展名和内容类型，自动选择需要检查的规则：

| 文件扩展名 | 自动激活的规则检查 |
|-----------|------------------|
| `.cs` — Halcon 算子 | rule-014（禁止实例方法调用） |
| `.cs` — 类型映射 | rule-015（禁止兜底回退） |
| `.cs` — 任意 | rule-002（命名规范）+ rule-008（纯净代码） |
| `.xaml` | rule-001（绑定语法）+ rule-002（命名规范） |
| `.csproj` | rule-016（MSBuild 配置规范） |
| 修改参数类 | rule-010（System.Text.Json 序列化） |

```markdown
### [规则] 自动审查清单
| 规则 | 激活条件 | 涉及文件 | 状态 |
|------|---------|---------|:----:|
| rule-014 | 修改文件含 Halcon 算子 | tools/XXX.cs | ✅/❌ |
| rule-015 | 修改文件含类型映射 | src/XXX.cs | ✅/❌ |
| ... | ... | ... | ... |
```

### 0.3.6 整合输出

所有自动生成的验证项汇总为"增量验证清单"：

```markdown
## 增量验证清单（自动生成）

### 方案报告的验收标准（来自方案）
| # | 验收项 | 验证方法 |
|---|--------|---------|
| 1 | {方案场景} | 手动验证 |

### 自动生成的验证项（基于源码结构）
| # | 验证项 | 代码来源 | 自动/手动 | 可跳过条件 |
|---|--------|---------|:--------:|:---------:|
| 1 | [契约] XXXTool 接口完整 | tools/XXX/Plugin.cs | 自动 | 契约哈希未变时跳过 |
| 2 | [参数] XXXParameters N 个属性 | src/XXXParameters.cs | 自动 | 参数哈希未变时跳过 |
| 3 | [序列化] 往返一致性 | src/XXXParameters.cs | 自动 | 参数哈希未变时跳过 |
| 4 | [构建] csproj 配置 | $ToolName.csproj | 自动 | 文件未改时跳过 |
| 5 | [规则] rule-014 违规 | tools/XXX.cs | 自动 | 同文件未改时跳过 |
```

---

## Phase 0.5: 防御机制清单核对

参见 Phase 0 的 §0.2 防御机制清单核对。此处输出到验证计划中：

```
使用 Phase 0.2 生成的防御机制清单，嵌入验证计划。
```

---

## Phase 0.7: 测试项目就绪检查

> **核心变更**：确认测试项目存在，缺失则自动创建。

### 0.7.1 检查测试项目是否存在

针对本次改动涉及的模块，检查对应测试项目是否存在：

```powershell
# 检查 src 层测试项目
$srcTestProjects = @(
    "SunEyeVision.Core.Tests",
    "SunEyeVision.Plugin.SDK.Tests",
    "SunEyeVision.CvEngine.Tests"
)
foreach ($proj in $srcTestProjects) {
    $path = "d:\MyWork\SunEyeVision_V2-script\tests\$proj\$proj.csproj"
    if (Test-Path $path) {
        Write-Host "✅ $proj 存在"
    } else {
        Write-Host "🚩 $proj 缺失"
    }
}

# 检查工具层测试项目（按需）
$toolName = "SunEyeVision.Tool.XXX"
$toolTestPath = "d:\MyWork\SunEyeVision_V2-script\tests\$toolName.Tests\$toolName.Tests.csproj"
if (Test-Path $toolTestPath) {
    Write-Host "✅ $toolName.Tests 存在"
} else {
    Write-Host "🚩 $toolName.Tests 缺失"
}
```

### 0.7.2 缺失时自动创建测试项目

如果测试项目缺失，自动创建：

```powershell
# 创建测试项目目录
$testDir = "d:\MyWork\SunEyeVision_V2-script\tests\$projName"
New-Item -ItemType Directory -Path $testDir -Force

# 创建 csproj（按模板）
$csproj = @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net9.0-windows</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
    <IsTestProject>true</IsTestProject>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.*" />
    <PackageReference Include="xunit" Version="2.*" />
    <PackageReference Include="xunit.runner.visualstudio" Version="3.*">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers</IncludeAssets>
    </PackageReference>
    <PackageReference Include="coverlet.collector" Version="6.*">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers</IncludeAssets>
    </PackageReference>
    <PackageReference Include="NSubstitute" Version="5.*" />
  </ItemGroup>
  <ItemGroup>
    <ProjectReference Include="..\..\{相对路径}\TargetProject.csproj" />
  </ItemGroup>
</Project>
"@
$csproj | Out-File -FilePath "$testDir\$projName.csproj" -Encoding UTF8
```

### 0.7.3 创建基础测试桩（Placeholder Test）

为新创建的测试项目添加一个 placeholder 测试类，确保 `dotnet test` 至少有一个测试可运行：

```csharp
using Xunit;

namespace SunEyeVision.Tool.XXX.Tests;

/// <summary>
/// 占位测试 — 测试项目创建后的基础验证。
/// 当写入真实测试用例后，请删除本文件。
/// </summary>
public class PlaceholderTests
{
    [Fact]
    public void Test_Project_Can_Build_And_Run()
    {
        Assert.True(true, "测试项目创建成功，可编译运行。");
    }
}
```

### 0.7.4 验证创建结果

```powershell
dotnet build "tests\$projName\$projName.csproj" -v:minimal -nologo
# 构建成功后运行 placeholder 测试
dotnet test "tests\$projName\$projName.csproj" -v:minimal --no-build -nologo
```

### 0.7.5 输出

```markdown
### 测试项目就绪检查结果
| 测试项目 | 状态 | 说明 |
|---------|:----:|------|
| SunEyeVision.Core.Tests | ✅ | 已存在 |
| SunEyeVision.Tool.XXX.Tests | 🚩 缺失 → 已创建 | 自动创建 csproj + placeholder 测试 |
```

---

## Phase 1: 构建验证 (Build)

> ⚠️ 注意：`dev/Debug/` 构建产物目录被 .gitignore 屏蔽（rule-017），验证插件部署必须用 PowerShell。

```powershell
# 编译单个工具 csproj（推荐起点）
dotnet build "tools/SunEyeVision.Tool.XXX/SunEyeVision.Tool.XXX.csproj" `
  --configuration Debug -v:minimal -nologo

# 编译解决方案（集成阶段）
dotnet build SunEyeVision.slnx --configuration Debug -v:minimal -nologo
```

### 工具插件部署验证（强制 — rule-016 §5.2）

编译成功后，必须验证工具输出目录是否干净：

```powershell
# 查看工具插件输出目录
$ToolName = "SunEyeVision.Tool.XXX"
$PluginPath = "d:\MyWork\SunEyeVision_V2-script\dev\Debug\plugins\$ToolName"
Get-ChildItem -Path $PluginPath -File | Select-Object Name

# 检查无 NuGet 污染（应只包含 <ToolName>.dll/.pdb + 显式复制的资源）
Get-ChildItem -Path $PluginPath -File | Where-Object {
  $_.Name -notmatch "^$ToolName\.(dll|pdb)$"
}

# 检查无语言子目录
Get-ChildItem -Path $PluginPath -Directory | Where-Object {
  $_.Name -in @("cs","de","es","fr","it","ja","ko","pl","pt-BR","ru","tr","zh-Hans","zh-Hant")
}

# 检查无 wpftmp / runtimes / .deps.json
Get-ChildItem -Path $PluginPath -Filter "*.deps.json" -File
Get-ChildItem -Path $PluginPath -Directory -Filter "*_wpftmp"
Get-ChildItem -Path $PluginPath -Directory -Filter "runtimes"
```

### 构建失败处理

```
构建失败 → 分析错误 → 分类：
  ├── MSBuild 配置错误 (MSB4xxx/MSB5xxx) → 通知 构建验证 或方案实施修复
  ├── 业务代码错误 (CS0xxx) → 通知方案实施修复
  └── 未知错误 → 输出错误详情，暂停验证
```

---

## Phase 2: dotnet test 执行

> **核心变更**：用真实的 `dotnet test` 替代旧版的手动代码审查模式。
> 所有测试项目必须通过 `dotnet test` 验证，不能手动"目视通过"。

### 2.1 确定测试范围（基于 Phase 4 增量决策树）

根据 Phase 0.1 覆盖表 + Phase 0.3 自动验证清单，确定哪些测试项目需要运行：

| 改动类型 | 运行范围 |
|---------|--------|
| 修改 src/Core/ | SunEyeVision.Core.Tests + 1 层调用方测试 |
| 修改 Plugin.SDK/ | 全量 src 层测试 + 所有工具测试 |
| 修改单个工具 | 该工具的测试项目 + 1 层调用方 |
| 修改 csproj/Directory.Build.targets | 受影响工具的全量构建 |
| 新增工具 | 该工具的测试项目 |

### 2.2 执行 dotnet test

```powershell
# 运行单个测试项目
dotnet test "tests/SunEyeVision.Core.Tests/SunEyeVision.Core.Tests.csproj" `
  --configuration Debug -v:minimal -nologo

# 运行多个测试项目
$testProjects = @(
    "tests/SunEyeVision.Core.Tests/SunEyeVision.Core.Tests.csproj",
    "tests/SunEyeVision.Tool.XXX.Tests/SunEyeVision.Tool.XXX.Tests.csproj"
)
foreach ($proj in $testProjects) {
    dotnet test $proj --configuration Debug -v:minimal -nologo
}

# 运行所有测试项目（全量回归）
dotnet test SunEyeVision.slnx --configuration Debug -v:minimal -nologo
```

### 2.3 带覆盖率收集

```powershell
# 带覆盖率运行
dotnet test "tests/SunEyeVision.Core.Tests/SunEyeVision.Core.Tests.csproj" `
  --configuration Debug -v:minimal -nologo `
  /p:CollectCoverage=true `
  /p:CoverletOutputFormat=opencover

# 覆盖率文件输出位置：tests/SunEyeVision.Core.Tests/coverage.opencover.xml
```

### 2.4 测试结果必须包含的关键信息

| 信息 | 来源 | 用途 |
|------|------|------|
| 测试总数 | dotnet test 输出 | 确认所有用例已运行 |
| 通过数 | dotnet test 输出 | 基本通过率 |
| 失败数 | dotnet test 输出 | 识别回归 |
| 跳过数 | dotnet test 输出 | 识别因条件跳过的用例 |
| 执行时间 | dotnet test 输出 | 性能基线 |
| 覆盖率 | coverlet 输出 | 确认新代码被覆盖 |

### 2.5 失败处理

```powershell
# 测试失败时，必须获取失败详情
$testProject = "tests/SunEyeVision.Core.Tests/SunEyeVision.Core.Tests.csproj"
$result = dotnet test $testProject --configuration Debug -v:normal -nologo 2>&1
if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ 测试失败，退出码: $LASTEXITCODE"
    # 提取失败测试名称
    $result | Select-String "Failed "
}
```

### 2.6 防虚假测试红线（强制）

| 红线 | 检查方法 | 违规后果 |
|------|---------|---------|
| 禁止在验证报告中编造测试结果 | 必须提供 dotnet test 的命令行输出 | 报告无效，必须重新执行 |
| 禁止跳过 dotnet test 直接写报告 | 有测试项目时必须运行 | 报告无效，必须补测 |
| 禁止仅报告"全部通过"而不给出原始输出 | 必须附带原始 dotnet test 输出摘要 | 报告无效，必须补原始数据 |
| 禁止用"之前跑过了"跳过 Phase 2 | 必须重新执行 | 报告无效，必须重新执行 |
| 禁止手动伪造测试输出 | 检查 dotnet test 退出码是否为 0 | 报告无效，标记为虚假报告 |

### 2.7 输出格式

```markdown
## dotnet test 结果

### 测试项目: SunEyeVision.Core.Tests

```输出
# dotnet test 原始输出（截取关键部分）
Test run for d:\MyWork\SunEyeVision_V2-script\tests\SunEyeVision.Core.Tests\bin\Debug\net9.0-windows\SunEyeVision.Core.Tests.dll (.NETCoreApp,Version=v9.0)
Microsoft (R) Test Execution Command Line Tool Version 17.12.0 (x64)
Copyright (c) Microsoft Corporation.  All rights reserved.

Starting test execution, please wait...
A total of 1 test files matched the specified pattern.
  Passed: 12, Failed: 0, Skipped: 0, Total: 12, Duration: 0.5s
```

| 指标 | 值 |
|:----|:----:|
| 通过 | 12 |
| 失败 | 0 |
| 跳过 | 0 |
| 总计 | 12 |
| 执行时间 | 0.5s |
| 退出码 | 0 (✅ 成功) |

### 测试项目: SunEyeVision.Tool.XXX.Tests

```输出
{同上格式}
```
```

---

## Phase 2.5: 代码合规审查 (Code Review)

> **定位**：补充规则审查（rule-002/014/015 等），`dotnet test` 不覆盖的编码规范检查。
> 仅在 dotnet test 通过后执行。如果 dotnet test 失败，先修复再审查。

### 审查清单

```markdown
## 代码合规审查结果

| # | 规则 | 检查项 | 涉及文件 | 状态 |
|---|------|--------|---------|:----:|
| 1 | rule-014 | Halcon 算子用 HOperatorSet 静态方法，禁止实例方法调用 | tools/XXX.cs | ✅/❌ |
| 2 | rule-015 | 无兜底回退，未映射类型直接报错（MessageBox/throw） | src/XXX.cs | ✅/❌ |
| 3 | rule-002 | 命名规范：PascalCase类名、_camelCase字段、Is/Has/Can布尔 | 全部修改文件 | ✅/❌ |
| 4 | rule-001 | 属性通知用 SetProperty，继承 ObservableObject | src/XXX.cs | ✅/❌ |
| 5 | rule-003 | 日志用 LogInfo/LogError，禁止 Console.WriteLine | src/XXX.cs | ✅/❌ |
| 6 | rule-008 | 无 [Obsolete]/条件编译/注释代码/兼容层 | 全部修改文件 | ✅/❌ |
| 7 | rule-010 | System.Text.Json 序列化，用 [JsonPolymorphic] | src/XXX.cs | ✅/❌ |
| 8 | rule-016 | csproj OutDir 由 Directory.Build.targets 统一控制 | *.csproj | ✅/❌ |
| 9 | rule-008 纯净 | 修改文件无"注释残留"：XML doc 引用已删除/已改名的方法、属性、参数；被注释掉的旧代码块 >3 行；与代码不匹配的语义描述 | 全部修改文件 | ✅/❌ |
```

> 审查方法：`search_content` 搜索违规 pattern，必要时 `read_file` 确认。

### 失败处理策略

| 违规类型 | 处理方式 |
|---------|--------|
| rule-014 违反（实例方法调用 Halcon 算子） | 回退到方案实施，报告违规代码位置 |
| rule-015 违反（静默回退/兜底） | 回退到方案实施，必须直接报错 |
| rule-002/001/003 违反 | 回退到方案实施，修复命名/通知/日志 |
| rule-008 违反（含旧代码/注释） | 回退到方案实施，清理残留 |
| rule-008 纯净（注释残留/死代码/XML doc 不匹配） | 回退到方案实施，对涉及文件执行 Phase 2 Step E Purify |

---

## Phase 3: 手动验收准备 (Manual Verify Prep)

> **视觉检测工具的特性决定了其验证必须以手动跑图为主**。Halcon 算子处理结果、区域合并效果、参数面板联动等很难用自动化测试覆盖。

### UI 同构双链路验收（逆向对标项强制）

> 本项目是逆向同构。**只验证"能打开、不报错"不算 UI 对齐**——历史返工正是把功能可用当成外观对齐。
> 凡方案里标注"UI/交互/状态对标原厂"的验收项，必须按双链路验收：

1. **取本方实机快照**：agent-desktop 打开本方 Release 程序 + 含该节点的方案，逐页签/逐弹窗抓 `snapshot --window-id` + `screenshot`。
2. **对照原厂证据**：与方案 Phase 0.7 的原厂静态证据（`文件:行号`）和原厂实机快照（`docs/evidence/<工具>-ui-<日期>/`）逐项比对。
3. **逐项三分类**：页签集合与顺序、分组标题、控件顺序、按钮文案、状态栏、底栏命令、弹窗尺寸——每项标"已一致/未实现/不一致"。
4. **判定门禁**：缺本方实机快照 → 该 UI 验收项标 `unverified`，不得写"已对齐"；不一致项 → 回方案实施，不得在测试报告里降级通过。

### 准备步骤

1. **确定测试环境路径**：
   - 主程序：`dev/Debug/SunEyeVision.UI.exe`（.gitignore 屏蔽，确认存在用 PowerShell）
   - 测试图像路径：确认测试图在哪个目录
   - 工具插件输出：`dev/Debug/plugins/<ToolName>/`

2. **编写手动测试步骤**：

```markdown
### 手动测试引导：{改动的工具名称}

#### MT-01: 工具加载与参数配置
- 操作：启动主程序 → 添加 "{ToolName}" 工具 → 打开参数面板
- 预期：工具正常加载，参数面板显示正确的参数绑定
- 验证点：参数类型、取值范围、默认值是否符合预期

#### MT-02: 正常跑图验证
- 操作：加载一张标准测试图 → 配置正常参数 → 运行
- 预期：处理结果符合视觉检测逻辑
- 验证点：区域结果、图像结果、数据输出

#### MT-03: 异常输入处理（Fail-Forward 验证）
- 操作：加载无效图像（空白/全黑/格式错误）→ 运行
- 预期：系统报错提示而非崩溃
- 验证点：失败可见性（日志 + UI 提示）

#### MT-04: 参数边界验证
- 操作：设置参数的边界值（最小值/最大值）→ 运行
- 预期：不因边界参数导致异常
- 验证点：参数校验逻辑是否正确
```

### 不可自动验证的典型场景

- 视觉检测结果的正误（需要人工判断）
- Halcon 区域/图像处理的拓扑变更效果
- 参数面板 UI 联动（数据绑定是否正确）
- XAML 布局 / 样式视觉效果
- 插件部署目录的完整性（`dev/` 被 .gitignore 屏蔽）

---

## Phase 3.5: 防御机制逐项验证

> **目的**：方案中声明的防御机制必须**真实落地**且**真实有效**，防止实施方把"加 log"冒充"Fail-Forward"。

### 3.5.1 契约测试验证

```markdown
### 防御机制 #1: 契约测试

| 验证项 | 验证方法 | 通过标准 | 状态 |
|--------|---------|---------|:----:|
| 编译期契约 | dotnet test 编译通过 | 缺契约 = 编译失败 | ✅/❌ |
| 启动期契约 | 工具加载时参数反序列化校验 / 类型检查 | 参数不匹配 = 报错提示 | ✅/❌ |
| 运行期契约 | ToolPlugin 接口一致性检查 | 接口不匹配 = 加载失败 | ✅/❌ |
| 测试用例 | 检查测试项目中是否存在契约测试用例 | 至少 1 个测试用例验证契约 | ✅/❌ |
```

### 3.5.2 端到端冒烟验证

```markdown
### 防御机制 #2: 端到端冒烟

| 验证项 | 验证方法 | 通过标准 | 状态 |
|--------|---------|---------|:----:|
| 手动步骤存在 | Phase 3 输出手动测试步骤 | 步骤清晰可执行 | ✅/❌ |
| 覆盖"加载工具 → 配置参数 → 跑图" | 走完一遍正常流程 | 用户能正常使用 | ✅/❌ |
| 失败路径冒烟 | 输入无效参数/无效图像 | 用户看到报错而非崩溃 | ✅/❌ |
| 插件部署完整 | 使用 PowerShell 验证 plugins/<ToolName>/ 目录 | 主程序集 + 资源齐全 | ✅/❌ |
```

### 3.5.3 Fail-Forward 验证

```markdown
### 防御机制 #3: Fail-Forward

| 验证项 | 验证方法 | 通过标准 | 状态 |
|--------|---------|---------|:----:|
| 失败检测点 | 模拟 Halcon 算子异常 / 图像加载失败 | 异常被捕获并处理 | ✅/❌ |
| 降级路径 | 失败后是否继续运行（不卡UI） | 主流程不阻塞 | ✅/❌ |
| 失败可见性 | 日志（LogError）+ UI 提示 | 用户/管理员能看到失败信息 | ✅/❌ |
| 不静默吞错 | 搜索代码确认无空 catch { } | 都有显式处理 | ✅/❌ |
```

### 3.5.4 失败兜底验证（依方案而定）

```markdown
### 防御机制 #4: 失败兜底

| 验证项 | 验证方法 | 通过标准 | 状态 |
|--------|---------|---------|:----:|
| 异常路径有降级 | 模拟图像加载失败、算子异常 | 用户不卡死、能看到提示 | ✅/❌ |
| 兜底文案可读 | 检查错误提示文案 | 不只是错误码 | ✅/❌ |
| 不违反 rule-015 | 确认是"可见降级"而非"静默回退" | 用户可见 + 日志记录 | ✅/❌ |
```

### 防"打补丁冒充治本"红线检查

```
□ 实施方声明"加了契约测试" → 是否找到对应的 ContractTests 文件 + 用例有效
□ 实施方声明"加了 Fail-Forward" → 是否在 catch 块有真实降级逻辑（不是空 catch）
□ 实施方声明"修了同类潜伏点" → 是否搜过整个代码库确认其他 pattern 也修了
□ 实施方声明"治本" → 是否真的找到根因并修复，而非加 try/catch
```

任一项不合规 → ❌ 治本失败，回退到方案实施

---

## Phase 4: 验收场景测试 (Acceptance Test)

从方案报告的「验收标准」章节提取每个验收项，转换为可执行的测试步骤。

### 验收测试格式

```markdown
## 验收场景测试

### AC-01: {验收项名称}
| 步骤 | 操作 | 预期结果 | 实际结果 | 状态 |
|------|------|---------|---------|:----:|
| 1 | {操作描述} | {预期} | {实际} | ⬜ |
```

### 执行方式

```
对每个验收项:
  1. 如果有对应的测试用例 → dotnet test 验证
  2. 如果是代码逻辑验证 → 代码审查确认实现正确
  3. 如果是 UI/参数绑定验证 → 输出手动测试步骤（参照 Phase 3 模板）
  4. 如果是 Halcon 视觉处理验证 → 手动跑图确认结果
  5. 如果是数据持久化 → 检查序列化/反序列化是否符合 rule-010
  6. 混合型 → dotnet test + 代码审查 + 手动验证
```

### 验收项 ↔ 防御机制交叉验证

每个 AC 必须标注它覆盖哪个防御机制：

```markdown
| AC | 验收项 | 对应防御机制 | 验证结果 |
|----|--------|------------|---------|
| AC-01 | 工具参数序列化往返正确 | 契约测试 | ✅ |
| AC-02 | 无效图像输入不崩溃 | 端到端冒烟 + Fail-Forward | ✅ |
| AC-03 | 参数面板绑定正确显示 | 端到端冒烟 | ✅ |
```

---

## Phase 5: 增量回归测试 (Incremental Regression)

> **目的**：不再无差别全量回归。依据验证覆盖表（Phase 0.1）+ 代码变更类型，**只跑必要的验证**。

### 5.1 变更类型获取

从方案报告 + git diff 获取本次变更类型：

```powershell
# 获取变更文件列表
git diff --name-only HEAD
```

### 5.2 增量决策树

依据覆盖表状态 + 变更类型，决定验证深度：

```mermaid
flowchart TD
    A[覆盖表状态] --> B{工具状态?}
    B -->|✅ 最新且代码未改| C[跳过跳过: 输出'已验证✅']
    B -->|🚩 从未验证| D[全量: dotnet test + 构建+契约+参数+手动跑图]
    B -->|⚠️ 过期| E{变更类型?}
    E -->|Parameters 类| F[全量: dotnet test + 参数往返+契约+手动跑图]
    E -->|Run 方法| G[偏量: dotnet test + 契约+手动跑图]
    E -->|csproj| H[构建验证+插件部署验证]
    E -->|XAML/UI| I[仅构建+目视确认]
    B -->|🟡 衰减(>90天)| J[衰减验证: dotnet test + 规则审查,无需手动跑图]
```

### 5.3 回归范围判定

| 改动类型 | 回归范围 | 验证深度决策 |
|---------|--------|------------|
| 新增文件（无依赖） | 无回归 | 仅覆盖表状态判断 |
| 修改 Model/Parameters | 引用该 Model 的 Tool + ViewModel + View | 全量 |
| 修改 Service/CvEngine | 依赖该 Service 的 Tool + ViewModel | 全量 |
| 修改 ViewModel | 对应的 View + 关联的其他 ViewModel | 偏量 |
| 修改 XAML | 该页面 + 导航系统引用 | 仅构建 + 目视 |
| 修改 csproj / Directory.Build.targets | 所有使用该配置的工具 | 构建 + 部署验证 |
| **修改公共 API/接口 (Plugin.SDK)** | **所有工具全部重新构建验证** | **全量（覆盖表全部降级为⚠️）** |
| **修改 core/ 库 (CvEngine/ModuleBase)** | **所有使用该库的工具 + 主程序** | **全量** |

### 5.4 跳过声明

每次手动验证的跳过必须显式声明原因：

```markdown
### 跳过声明
| 跳过项 | 原因 | 依据 |
|--------|------|------|
| BlobAnalysis 参数往返验证 | 参数哈希未变（上次已验证） | verification-coverage.json:parametersHash |
| Threshold 手动跑图 | 仅 XAML 布局修改，不涉逻辑 | Phase 5.2 决策树: XAML → 仅构建 |
```

### 5.5 插件依赖链回归

```markdown
| 改动位置 | 回归范围 | 验证方式 |
|---------|--------|---------|
| Plugin.SDK | 所有工具重新编译 + 逐个手动跑图 | 全量 |
| CvEngine | 使用 CvEngine 的工具 + 主程序 | 重新编译 + 手动跑图 |
| 单个工具 csproj | 该工具编译 + plugins/ 输出验证 | 编译 + PowerShell 检查 |
| Directory.Build.targets | 所有工具编译 + plugins/ 输出验证 | 全量构建 + 污染检查 |
| src/ 核心库 | 主程序 + 所有工具 | 全量构建 |
```

### 5.6 同类 pattern 回归

```
对方案中识别的"同类潜伏点"：
  1. 实施方声明"也修了" → 搜索代码库确认
  2. 实施方声明"没修" → 升级到方案设计重新评估
  3. 实施方没声明 → search_content 搜同类 pattern，找漏网的
```

---

## Phase 6: 报告输出 (Report)

### 报告模板 — 功能场景优先

每个验收项的报告必须从**用户功能视角、用大白话**描述（rule-019 说人话），格式为：

```markdown
#### AC-01: {验收项名称}
**功能场景：**
- 改前：用户看到什么/遇到什么问题
- 改后：用户看到什么/问题是否解决
- 验证结果：✅ 符合预期 / ❌ 不符合 / ⏸ 需手动验证

**对应防御机制**: {契约测试 / 端到端冒烟 / Fail-Forward}

**技术细节（附录）：**
{具体代码/配置改动}
```

### 报告模板（完整版）

```markdown
# 方案测试报告

> 方案: {方案标题}
> 日期: {当前日期}
> 测试等级: L{1/2/3}

---

## 1. 执行摘要

| 项目 | 结果 |
|------|:----:|
| **治本验证** | ✅ N/N 通过 / ❌ 未通过 |
| **防御机制** | ✅ N/N 落地 / ❌ 未落地 |
| **dotnet test** | ✅ N/N 测试通过 (N 个测试项目) / ❌ 失败 |
| 构建验证 | ✅ 通过 / ❌ 失败 |
| 代码合规审查 | ✅ N/N 通过 / ❌ 违规 |
| 验收验证 | ✅ N/N 通过 |
| 回归验证 | ✅ N/N 通过 |
| **整体结论** | ✅ **通过** / ❌ **未通过** |

---

## 2. 功能场景总结（核心）

| # | 场景 | 改前 | 改后 | 状态 | 覆盖防御机制 |
|---|------|------|------|:----:|------------|
| 1 | {完整功能描述} | {用户遇到的痛点} | {用户能正常使用} | ✅ | 端到端冒烟 |
| 2 | ... | ... | ... | ✅ | 契约测试 |
| 3 | ... | ... | ... | ❌ | Fail-Forward |

---

## 3. 治本验证详情

| 方案中识别的 bug 模式 | 实际修复 | 验证结果 |
|---------------------|---------|:-------:|
| {真因 X} | {位置 + diff} | ✅ |
| {同类潜伏点 A} | {位置 + diff} | ✅ |
| {同类潜伏点 B} | {位置 + diff} | ❌ 漏修 |

**结论**:
- ✅ 治本达标：所有 bug 模式 + 同类潜伏点都修复
- ❌ 治本失败：存在漏修的同类模式，需要回退

---

## 4. 防御机制验证详情

| # | 防御机制 | 验证项 | 通过标准 | 实际 | 状态 |
|---|---------|--------|---------|------|:----:|
| 1 | 契约测试 | dotnet test | 缺契约 = 编译失败 | dotnet test 通过 | ✅ |
| 1 | 契约测试 | 启动期 | 参数不匹配 = 报错提示 | 代码审查通过 | ✅ |
| 2 | 端到端冒烟 | 完整流程 | 工具加载→配置→跑图正常 | 手动验证 | ✅ |
| 3 | Fail-Forward | 注入无效图像 | 报错提示而非崩溃 | 手动验证 | ✅ |
| 4 | 失败可见性 | log/UI | 失败可观测 | 找到 LogError 代码 | ✅ |

---

## 5. dotnet test 结果

### 测试项目执行汇总

| 测试项目 | 通过 | 失败 | 跳过 | 总计 | 状态 |
|---------|:---:|:---:|:---:|:---:|:---:|
| SunEyeVision.Core.Tests | 12 | 0 | 0 | 12 | ✅ |
| SunEyeVision.Tool.XXX.Tests | 5 | 0 | 0 | 5 | ✅ |

### 原始输出摘要

```
{dotnet test 原始输出，截取关键行}
```

---

## 6. 构建验证详情

```
{构建输出摘要}
```

### 插件部署验证详情（rule-016）

```
plugins/<ToolName>/ 目录内容：
- <ToolName>.dll ✓
- <ToolName>.pdb ✓
- 无 NuGet 污染 ✓
- 无语言子目录 ✓
- 无 wpftmp / runtimes 残留 ✓
```

## 7. 代码合规审查详情

### 违规项
| 规则 | 违规项 | 位置 | 修复建议 |
|------|--------|------|---------|

## 8. 验收验证详情

| 验收项 | 状态 | 覆盖防御机制 | 功能场景说明 |
|--------|:----:|------------|------------|
| AC-01: {描述} | ✅ | 契约测试 | 改前: ... → 改后: ... |
| AC-02: {描述} | ✅ | 端到端冒烟 | 改前: ... → 改后: ... |

## 9. 回归验证详情

| 回归范围 | 验证方式 | 失败明细 | 根因 |
|---------|---------|---------|------|

## 10. 结论与建议

### 通过
✅ 所有验证项 + 治本验证 + 防御机制全部通过，方案实施符合设计要求。

### 未通过 — 回退建议
❌ 以下验证项/防御机制/治本验证未通过，建议回退到：

| # | 失败项 | 类别 | 建议 |
|---|--------|------|------|
| 1 | {AC-XX} | 实施偏差 | 回退到方案实施 |
| 2 | {防御机制 Y} | 实施偏差 | 回退到方案实施 |
| 3 | {治本验证 Z} | 设计缺陷 | 回退到方案设计 |
| 4 | {同类潜伏点} | 治本失败 | 回退到方案设计 |

## 11. 跳过声明

| 跳过项 | 原因 | 数据来源 |
|--------|------|---------|
| {工具/校验项} | {哈希未变 / 代码未改 / 衰减跳过} | verification-coverage.json |

## 12. 验证覆盖仪表盘

> 由 Phase 7 自动生成，追加到报告末尾。

| 总计 | ✅ 最新 | ⚠️ 过期 | 🚩 未覆盖 | 🟡 衰减 |
|:----:|:------:|:-------:|:---------:|:-------:|
| N | N | N | N | N |

```

## 闭环节点：决策与回退

Phase 6 报告输出后，**必须根据结果调用 `use_skill` 进入下一环节**。

### 决策树

```
Phase 6 报告输出 → 整体结论判断：

               ┌── ✅ 全部通过 ──→ 写入 verification-coverage.json
               │                       ↓
               │                    ✅ 方案完成（输出"方案完成通知"）
               │
整体结论 ──────┼── ❌ 治本验证未通过（漏修同类模式）
               │        → use_skill("方案设计")
               │        → 携带"治本失败详情"（未修复的同类模式列表）
               │
               ├── ❌ 防御机制未落地（声称做但没做）
               │        → use_skill("方案实施")
               │        → 携带"防御机制缺失详情"（未实现的防御机制 + 代码位置）
               │
               ├── ❌ 部分失败（核心功能）
               │        → use_skill("方案实施")
               │        → 携带"核心功能失败详情"（失败验收项 + 代码位置 + 复现步骤）
               │
               ├── ❌ 部分失败（轻微）
               │        → 记录问题，方案完成（直接输出完成报告）
               │        → 不调用 use_skill（可选：在报告中建议下次修复）
               │
               └── ❌ 严重失败（方案设计问题）
                        → use_skill("方案设计")
                        → 携带"设计缺陷详情"（方案错误根因 + 验证证据）
```

### 反馈信息格式

回退时传递的信息必须结构化，便于接收方快速定位问题：

```markdown
## 回退反馈

### 问题概述
- 回退到: 方案设计 / 方案实施
- 问题类型: 治本失败 / 防御机制缺失 / 核心功能失败 / 设计缺陷
- 严重程度: 严重 / 中等 / 轻微

### 失败详情
| 验收项/防御机制 | 预期 | 实际 | 代码位置 | 复现步骤 |
|----------------|------|------|---------|---------|
| AC-XX | ... | ... | file.cs:行号 | 1. ... 2. ... |

### 诊断证据
- {dotnet test 错误输出 / 代码审查发现的违规详情}
- {相关文件 diff / 截图等}

### 建议
- {对回退目标的建议修复方向}
```

### 关键指令（硬性约束）

- ✅ **必须**根据整体结论调用 `use_skill("方案设计")` 或 `use_skill("方案实施")` 回退
- ✅ 回退时必须携带结构化的"回退反馈"信息
- ✅ 全部通过时输出"方案完成"通知，不再调用任何 skill
- ❌ **禁止**发现问题后不回退（让问题搁置）
- ❌ **禁止** 方案测试阶段自己修改代码
- ❌ **禁止** 回退时只口头说"回退"而不调用 `use_skill`

---

## Phase 6.5: 验证结果记忆 (Persistence)

> **目的**：将验证结果持久化，下次运行时增量复用，避免重复验证。
> 解决"每次方案测试从零开始"的问题，让验证体系随项目变大有积累而不是变重。

### 6.5.1 持久化文件位置

```powershell
$memPath = "d:\MyWork\SunEyeVision_V2-script\.codebuddy\memory\verification-coverage.json"
```

### 6.5.2 数据结构

```json
{
  "version": 1,
  "lastUpdated": "2026-07-13",
  "schemeSummary": "最后验证的方案描述",
  "tools": {
    "SunEyeVision.BlobAnalysis": {
      "lastVerificationDate": "2026-07-12",
      "lastVerificationType": "full",
      "lastModificationDate": "2026-07-10",
      "parametersHash": "sha256-of-Parameters-class-definition",
      "contractHash": "sha256-of-IToolPlugin-interface-signature",
      "result": "pass",
      "passedChecks": ["构建✅", "规则审查✅", "dotnet test✅", "手动跑图✅"],
      "reportFile": "方案测试报告-2026-07-12.md"
    },
    "SunEyeVision.Threshold": {
      "lastVerificationDate": "2026-07-12",
      "lastVerificationType": "partial",
      "lastModificationDate": "2026-07-12",
      "result": "pass",
      "passedChecks": ["构建✅", "规则审查✅", "dotnet test✅"],
      "skippedChecks": ["手动跑图✅ 跳过（上次已验证，代码未改）"]
    }
  }
}
```

### 6.5.3 哈希生成方法

```markdown
**contractHash** 生成方法：
```powershell
# 提取 IToolPlugin 实现行的泛型签名
search_content "IToolPlugin<" --path "tools/$ToolName/Plugin.cs"
# parametersHash 同理：提取 class Parameters 定义行
search_content "class .*Parameters" --path "src/Plugin.SDK/Execution/Parameters/"
```

实际实现中，提取类定义行文本后计算 SHA256 即可。
```

### 6.5.4 写入时机

每次 Phase 6 报告输出后立即写入：
- 所有 ✅ 的检查项记录到 `passedChecks`
- 所有显式跳过的项记录到 `skippedChecks`
- `lastVerificationType`: 全量/偏量/衰减（来自 Phase 5 决策）
- 仅记录"最终确认通过的方案测试报告"

### 6.5.5 幂等性

- `verification-coverage.json` 若已存在，**覆盖写入**（保持单一真相源）
- 不保留历史版本（git 已提供版本历史，遵循 rule-008）
- 若验证失败（整体结论为 ❌），**不写入**记忆文件

---

## Phase 7: 验证覆盖仪表盘 (Coverage Dashboard)

> **目的**：每次方案测试报告末尾输出覆盖仪表盘，让用户一目了然知道哪些工具已覆盖、哪些过期、哪些从未验证。

### 7.1 仪表盘格式

```markdown
## 验证覆盖仪表盘 (Verification Coverage Dashboard)

### 工具覆盖矩阵

| 工具 | 最后验证 | 最后修改 | 状态 | 通过项 | 跳过项 |
|------|---------|---------|:----:|--------|--------|
| BlobAnalysis | 2026-07-12 | 2026-07-10 | ✅ 最新 | 构建/规则/dotnet test/手动 | — |
| Threshold | 2026-07-12 | 2026-06-15 | ✅ 最新 | 构建/规则/dotnet test | 手动(代码未改) |
| ImageLoad | — | 2026-05-20 | 🚩 未覆盖 | — | — |
| Caliper | 2026-04-01 | 2026-04-01 | 🟡 衰减(103天) | 构建/规则 | 手动(已衰减) |
| ... | ... | ... | ... | ... | ... |

### 状态统计

| 状态 | 数量 | 占比 |
|:----:|:----:|:----:|
| ✅ 已验证最新 | N | N% |
| ⚠️ 已过期 | M | M% |
| 🚩 从未验证 | K | K% |
| 🟡 衰减(>90天) | L | L% |

### 建议

- **过期工具过多** → 建议安排全量回归测试
- **未覆盖工具** → 建议补充验证方案
- **衰减工具 > 50%** → 项目需要周期性全量回归
```

### 7.2 附加到 Phase 6 报告末尾

每次 Phase 6 报告输出后，将仪表盘追加到报告末尾：

```markdown
---

## 附录 A: 验证覆盖仪表盘

{上述仪表盘内容}
```

### 7.3 空覆盖时的处理

如果是首次运行（验证记忆不存在），仪表盘显示：

```markdown
## 验证覆盖仪表盘

> 首次运行，尚未建立验证覆盖记录。
> 本次验证将作为 baseline 写入 verification-coverage.json。
```

---

## 核心原则

1. **方案驱动** — 验收标准来自方案报告，不自行编造
2. **同构双链路** — UI 对齐项必须原厂证据 + 本方 agent-desktop 实机快照对照，能打开≠对齐
3. **治本验证** — 方案中的 bug 模式分析必须真的修复（防打补丁冒充治本）
3. **防御机制验证** — 方案中的防御机制必须真实落地（防文档冒充实现）
4. **分层验证** — dotnet test → 构建 → 合规审查 → 验收 → 回归，逐层递进
5. **失败回退** — 发现严重问题必须回退，不隐瞒
6. **可重复** — 测试报告作为知识沉淀，下次回归可复用
7. **不修改代码** — 测试技能只验证，不修改
8. **覆盖扫描** — 每次测试启动时自动建立验证覆盖表，标记过期/未覆盖工具
9. **增量复用** — 验证结果持久化，哈希未变时自动跳过，不重复验证
10. **测试项目自发现** — 缺失的测试项目自动创建，不阻塞验证流程
11. **dotnet test 真实执行** — 所有测试必须通过 dotnet test 真实运行，禁止手工编造

## 禁止行为

- **禁止** 在验证过程中修改方案代码
- **禁止** 隐瞒验证失败
- **禁止** 跳过构建验证直接进入 dotnet test
- **禁止** 跳过 dotnet test 直接写报告
- **禁止** 手动编造 dotnet test 输出
- **禁止** 向用户承诺测试结果而不展示原始 dotnet test 输出
- **禁止** 跳过治本验证清单（防打补丁冒充治本）
- **禁止** 跳过防御机制逐项验证（防文档冒充实现）
- **禁止** 用"实施方说做了"作为防御机制验证通过的标准，必须看到真实代码
- **禁止** 跳过 Phase 0.1 覆盖扫描直接进入 Phase 1 构建验证
- **禁止** 对已验证且哈希未变的工具重复跑参数/契约验证（但 dotnet test 仍需执行）
- **禁止** 在验证失败时写入 verification-coverage.json（保持记忆文件仅记录通过）
- **禁止** 手动编造验证覆盖表（必须来自代码扫描 + git log 真实数据）

## 参考

- skill:方案设计 — 方案报告的验收标准来源
- skill:方案实施 — 实施完成后移交测试
- **rule-001: 属性更改通知统一规范** — SetProperty/ObservableObject
- **rule-002: 命名规范** — PascalCase/_camelCase
- **rule-008: 开发与代码纯净原则** — 零兼容/报错优先/YAGNI/KISS
- **rule-010: 方案系统实现规范** — System.Text.Json / [JsonPolymorphic]
- **rule-014: Halcon HOperatorSet 调用规范** — 禁止实例方法调用
- **rule-015: 禁止兜底回退原则** — 未映射类型直接报错
- **rule-016: MSBuild 项目配置规范** — OutDir/插件部署/污染拦截
- **rule-017: .gitignore 屏蔽目录的文件读取规范** — dev/ 用 PowerShell
- skill:构建验证 — MSBuild 构建验证辅助
- skill:CV引擎封装 — 视觉算子封装验证辅助
- **verification-coverage.json** — `.codebuddy/memory/verification-coverage.json` 验证记忆文件
- skill:文档保存 — 测试报告落地保存（rule-006 目录/命名/索引，必须调用）
