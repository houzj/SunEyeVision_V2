# 03 参数与端口：读写、ROI、二进制

> 当前实现里"参数"不是一个强类型对象，而是**按名字存取的参数表** +
> 可选的 `CModuleParamBase` 参数对象（负责 ROI/二进制）。写工具前先把这三条通道分清。

## 1 三条通道

| 通道 | 入口 | 存什么 | 谁写 |
|---|---|---|---|
| 字符串参数 | `SevModule.Params` → `ModuleParam` 索引器（`ModuleParam.cs:20`） | 数值/枚举/布尔/文本（都以字符串存） | 参数页、`OnParamChanged`、工具代码 |
| 二进制参数 | `CModuleParamBase.SetBinaryData/GetBinaryData`；模块侧 `HasBinaryParam`/`SetBinaryParamDefault` | ROI 形状、掩膜、模型 | 参数类（构造/写默认值） |
| 端口值 | `SevIO.Value` / `GetValue(ExecuteCount, index)` | 执行期数据（图像、数组、标量） | `PublishOutputValue` 写；上游执行写 |

三者不要混：**参数页能改的进参数表；执行期结果走端口；不要用参数表传结果**。

## 2 读参数：先看声明，再写代码

```csharp
// ContourMatchModule.ExecuteModule()
double minScore = ParseDouble("MinScore", 0.5);
```

规矩：

1. 参数名 = `Algorithm.xml` / `AlgorithmTab.xml` 里的 `Name`，**原样照抄**（大小写敏感）。
2. 读出来是字符串，转换一律 `CultureInfo.InvariantCulture`（小数字符串可能来自不同区域设置）。
3. 声明里已有默认值时，代码里再写 fallback 属**迁移期临时状态**：要么删掉 fallback，要么在差异清单登记
   "声明缺该参数"。不能长期两套默认值并存（rule-015：不许静默兜底）。
4. 参数变化有业务含义时覆写 `OnParamChanged(key, value)`（范例：图像源把 `AddImage` 解释成"加入图片列表"）。

## 3 ROI：`RoiManager` 与二进制头

原厂参数类构造时建 ROI 管理器；本方同样在 `<工具>Param` 的构造函数里建：

```csharp
public ContourMatchParam(uint moduleId) : base(moduleId)
{
    RoiManager = new RoiManager(this, "RoiType", "Full Box Polygon");
}
```

| 项 | 约束 |
|---|---|
| `roiName` | 必须是声明里的参数名（`RoiType` 检测区 / `ExternRoiType` 屏蔽区）；写错 = 参数页 ROI 控件读不到 |
| `roiType` 串 | 决定可画形状（`"Full Box Polygon"`、环、多点…）；从原厂 `Cs.dll` 参数类取证 |
| 默认值 | 新节点在 `OnModuleCreated()` 里 `RoiManager.SetDrawRoi()`；重开方案用 `HasBinaryParam` 判断后跳过 |
| 空屏蔽区 | 需要写 2 字节头：`[ROIType][条目数]`，`0,0` = 无 ROI（`ContourMatchParam.EnsureEmptyExternRoi`）；不写会显示"读取失败" |
| 掩膜/继承 | `SetMaskImage` / `SetInheritRoi` / `SetInheritBlind`（`RoiManager.cs:308/251/289`） |

**ROI 数据格式属参数契约**：二进制布局变了，方案文件里的旧 ROI 就读不出来。改格式必须同时处理旧方案（rule-022 schemaVersion）。

### 3.1 执行侧读 ROI（2026-12-03 起可用）

```csharp
// 优先级：输入端口（继承）> 参数页绘制 > 整幅图
RoiType type = param.RoiManager.GetRoiType();                       // IMAGE/BOX/ANNULUS/POLYGON
if (param.RoiManager.TryGetDrawBox((uint)image.Width, (uint)image.Height, out RectBox box))
{
    // box.CenterPoint / BoxWidth / BoxHeight / Angle 已是像素坐标
}
```

- 绘制 ROI 按**归一化坐标**存储（除以了绘制时的图像宽高），读取必须传当前图像宽高还原。
- 扇环/多边形分别用 `TryGetDrawAnnulus` / `TryGetDrawPolygon`；工具不支持该形状时要**明确报错**，不许退回整幅图。
- 输入端口已连接（`RelateIO != null`）时以端口为准（继承 ROI 由上游写入端口）。

## 4 读输入端口

```csharp
ImageData image = Inputs["InputImage"]?.Children["InImage"]?.GetValue(ExecuteCount, 0) as ImageData;
if (image?.ImageBuffer == null)
{
    throw new InvalidOperationException("轮廓匹配未取到输入图像（InputImage.InImage）");
}
```

规矩：

1. `Inputs[端口名]` → `Children[子项名]` 逐层到叶子；端口名与子项名都来自 `<工具>.xml`。
2. 取不到就**抛异常并写清端口路径**，不许返回默认值继续跑（rule-015）。
3. `GetValue(ExecuteCount, index)` 的第一个参数是执行次数，不要传 0 以外的常量；`index` 对应组合端口元素下标。
4. 输入图像**只读**：不得 Dispose、不得改 `ImageBuffer`。

## 5 写输出端口

```csharp
SevIO output = Outputs["OutputImage"];
PublishOutputValue(output.Children["MatchNum"], new object[] { results.Count });
PublishOutputValue(output.Children["MatchBoxCenterX"], results.ConvertAll(p => (object)p.CenterX).ToArray());
```

规矩：

1. 只用 `PublishOutputValue`（`SevModule.cs:3968`）：它负责设 `ExecuteCount`、写 `Value`、触发 `ValueChanged`（显示订阅处）。
2. **端口不存在 = 直接抛错**（框架已实现），所以在拼端口名前先核对 `<工具>.xml`；不要 try/catch 吞掉。
3. 数组结果按原厂语义逐个叶子发布；`Display.xml` 的 `Mapping` 对不上就不会显示。
4. 不发布 = 下游拿不到值 + 结果表空白，不存在"框架自动收集"。

## 6 执行次数与历史

| 项 | 说明 |
|---|---|
| `ExecuteCount` | 每次执行递增；取输入值用它作为版本 |
| `ExecutionHistory` | 框架记录最近 500 条（`SevModule.cs:3885`） |
| `BuildResultSummary()` | 「历史结果」表的模块数据列；默认空串，需要时覆写 |

## 7 参数与端口自查清单

- [ ] 代码里出现的每个参数名都能在 `Algorithm.xml` / `AlgorithmTab.xml` 找到
- [ ] 代码里出现的每个端口名/子项名都能在 `<工具>.xml` 找到
- [ ] `Display.xml` 的每个 `Mapping` 都能在 `<工具>.xml` 输出叶子名里找到
- [ ] ROI 参数名、形状串与参数类一致
- [ ] 没有 try/catch 吞异常、没有返回默认值冒充成功
