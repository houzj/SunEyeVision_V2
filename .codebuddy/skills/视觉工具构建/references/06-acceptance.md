# 06 验收：四级，构建是本分支的闭口条件

> 用户约定（2026-12-03）：多分支并行时，**每个分支完成构建即可**，AI **不自行启动程序**。
> 所以本技能把验收拆成四级：L0 开工前预检、L1 构建（本分支闭口条件）、L2 静态自证、L3 用户统一安排的实机。

## L0 开工前预检（写代码之前，必须过）

目的：把"上次踩过的坑"在动手前挡掉，而不是做完再返工。

| # | 检查 | 依据 |
|---|---|---|
| 1 | 扫 `08-pitfalls.md` A 段（证据与声明），逐条确认本工具不会踩 | `08-pitfalls.md` |
| 2 | 已在 `07-framework-capabilities.md` 找到本工具要用的每项能力；缺的先补框架 | `07-framework-capabilities.md` |
| 3 | 原厂声明包六件齐全、`ModuleName`/目录名/文件前缀一致 | `02-declaration.md` |
| 4 | 参数名、端口名、`Display.Mapping` 已从原厂文件抄出（不是凭记忆） | `01-evidence.md` |
| 5 | 工具构造函数签名 `(object, string)`，`customInstanceFullName` 指向它 | `00-tool-anatomy.md` §2 |
| 6 | 不引原厂二进制、不引 WPF/宿主、不复制框架已有实现 | `07-framework-capabilities.md` §4 |
| 7 | 未实现部分准备抛异常（不是空实现） | 铁律 5 |

L0 任一未过，不开工。L0 的结论不写"已检查"，写"哪几条适用、怎么确认的"。

## L1 构建验收（必须，分支闭口条件）

```bash
dotnet build tools/SunEyeVision.Tool.<工具>/SunEyeVision.Tool.<工具>.csproj -c Release --no-restore
```

- 0 错误；新增警告已判断。
- 若本批改了 `modules/**` 或工具对外类型名/端口名 → 追加构建宿主一次。
- 产物落在 `artifacts/Release/SunEyeVision.Host/Modules/<分类>/<工具>/`。

## L2 静态一致性验收（必须，不需要启动程序）

用脚本/命令核对三处声明与代码是否对得上：

| # | 检查 | 方法 | 失败含义 |
|---|---|---|---|
| 1 | 参数名 | 代码里 `Params["X"]` 的每个 X 在 `Algorithm.xml` 或 `AlgorithmTab.xml` 存在 | 参数页改的值算法读不到 |
| 2 | 端口名 | 代码里 `Inputs["P"]`/`Outputs["P"]`/`Children["C"]` 在 `<工具>.xml` 存在 | 取值/发布抛错或空 |
| 3 | 显示映射 | `Display.xml` 的单值 `Mapping` 是输出叶子名（排除输入端口映射如 `InImage`，排除 `Tips` 的逗号列表） | 结果图不显示 |
| 4 | 实例化 | `ToolItemInfo.customInstanceFullName` 指向真实类型且构造函数为 `(object, string)` | 拖拽节点创建失败 |
| 5 | 声明齐全 | 六个文件 + 3 个图标存在 | 工具不出现/参数页空 |
| 6 | 污染 | 包目录只有工具 dll + 声明与图标 | 加载冲突 |

参考命令：

```powershell
$t = "modules\<分类>\<工具>"
$tool = "<工具>"
# 1 端口声明
[xml]$m = Get-Content "$t\$tool.xml"
# 2 参数默认值
[xml]$a = Get-Content "$t\${tool}Algorithm.xml"
# 3 显示映射
[xml]$d = Get-Content "$t\${tool}Display.xml"
$d.SelectNodes('//Feature[@Mapping]') | ForEach-Object { $_.Mapping }
```

## L3 运行验收（用户统一安排，不由 AI 自行启动）

由用户或统一验收窗口执行，AI 只提供验收清单：

- 工具箱出现该工具（分类、名称、图标正确）
- 拖入画布生成节点，端口与 `<工具>.xml` 一致
- 参数页页签/分组/控件与原厂对照一致
- 单次执行：输入图像 → 结果端口有值 → 图像叠加与结果表有内容
- 连续执行与停止
- 保存 → 关闭 → 重开：参数、ROI、结果结构保持
- 异常输入（未连线/无图像）报错文案清晰

**记录口径**：L1/L2 通过记"构建与静态验证通过"；L3 未做就记"未实机验证"，不得混写。

## 差异清单（每个工具必填，交付时随工具提交）

| 维度 | 原厂 | 本方 | 处理 |
|---|---|---|---|
| 参数 | 名称/默认值 | 同 / 缺 / 多 | 逐项 |
| 端口 | 输入/输出集合 | 同 / 缺 / 多 | 逐项 |
| 算法 | 算子与语义 | 同 / 近似 / 未实现 | 未实现必须 `unconfirmed` |
| UI | 页签/分组/控件 | 同 / 缺 / 多 | 逐项 |
| 结果 | 呈现对象与映射 | 同 / 缺 | 逐项 |

未登记差异 = 视为"已对齐"的声明，只有证据齐备时才允许这样写。
