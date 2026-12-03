# 匹配类（Location·匹配）分类卡

> 状态：**样板已打通执行链**（构建通过；实机执行未验证）
> 代表工具：轮廓匹配 `IMVSContourMatchModu` → 本方 `ContourMatch`

## 1 证据与落点

| 项 | 位置 |
|---|---|
| 原厂模块 | `Module(sp)\x64\Location\IMVSContourMatchModu\`（AlgorithmTab 1397 行 / Algorithm 227 行 / Display 164 行） |
| 参数类原件 | `IMVSContourMatchModuCs.dll` → `ContourMatchParam : CModuleParamBase`，构造时建 `ContourMatchRoiManager(this, "RoiType", "Full Box Polygon")` |
| 本方工具 | `tools/SunEyeVision.Tool.ContourMatch/`（csproj + Module + Param + Algorithm，共 305 行） |
| 本方声明包 | `modules/Location/ContourMatch/`（9 个文件） |

## 2 结构特征（照抄，不要改形）

| 维度 | 事实 |
|---|---|
| 页签 | `Tab_Basic Params` / `Tab_Feature Template` / `Tab_Run Params` / `ResultShow`（4 个；比普通图像工具多"特征模板"页） |
| 分组 | `Tab_ROI Area`、`Tab_Run Params`、`Tab_Check Result`、`Tab_Image Display` |
| 输入端口 | `InputImage.InImage`；`InputROI`（可选覆盖） |
| 输出端口 | `OutputImage` 下：`MatchNum`、`MatchStatus`、`MatchBoxCenterX/Y/Width/Height/Angle`、`MatchPointX/Y`、`MatchScale`、`MatchOutline` |
| 参数 | `MinScore`、`MaxMatchNum`、`MaxOverlap`、`AngleStart`、`AngleEnd`（`Algorithm.xml` 另有判定用 Limit 系列） |
| 模型 | 原件 `IsContainsModel=true`，模型上限 16 |
| 结果显示 | `Display.xml`：`Object Type="rect"`（匹配框）、`outlinepoint`（轮廓点），`ArrayMatch="true"` 对应数组结果 |

## 3 实现要点（已落地）

1. `OnModuleCreated()`：新节点写 ROI 默认（`RoiManager.SetDrawRoi()`）+ 空屏蔽区 2 字节头；
   重开方案用 `HasBinaryParam` 判存在后跳过，不覆盖用户 ROI。
2. `ExecuteModule()`：取 `InputImage.InImage` → `ToHImage` → `CreateModel` → `Find` → 逐端口 `PublishOutputValue`。
3. ROI 优先取 `InputROI` 端口，缺省用整幅图。
4. 算法：HALCON `CreateShapeModel` / `FindShapeModel`；模型 `finally` 里 `ClearShapeModel`。
5. 训练窗（模板配置）走 `controls/SunEyeVision.FeatureMatchUI`，引擎接缝 `FeatureMatchModelEngine`
   （原厂用 `Module(sp)\x64\.CommonControl\PatCreateCSharp.dll`，**不得**作为发布依赖）。

## 4 陷阱（都踩过）

| 症状 | 根因 | 查法 |
|---|---|---|
| 参数页整页打不开（`0xE0000001`） | 界面声明里才有、`Algorithm.xml` 没有的参数未建 | `SevModuleDeclaration.cs:80` 的声明补齐；缺就补 `OnModuleCreated` |
| 屏蔽区控件显示"读取失败" | 只写 ROI 没写 `ExternRoiType` 空头 | 必须写 `[0][0]` 2 字节 |
| 反编译面板栈溢出（`0xC00000FD`） | `OnApplyTemplate`/`BeforSaveBaseNode` 被反编译成自调用 | 改 `base.` 调用 |
| 面板空白 | 新程序集缺 `[assembly: ThemeInfo(None, SourceAssembly)]` | 加特性 |
| 结果图不显示 | `Display.xml` 的 `Mapping` 与输出叶子名不一致 | 逐个核对 `Mapping` |

## 5 同类工具与差异项

同类：`IMVSGrayMatchModu`（灰度匹配）、`IMVSHPFeatureMatchModu`、`IMVSFastFeatureMatchModu`、
`IMVSPyramidFeaturepatMatchConfig`（面板）、`IMVSMarkFindModu`、`IMVSContourMatchModu`。

复制样板时只改：匹配算法（灰度/特征点）、参数集合、模板编辑面板、结果端口；
**不改**：四页签结构、`Display.xml` 的映射方式、ROI 双参数（`RoiType`/`ExternRoiType`）约定。

## 6 未完成

- 执行链实机验证（`ImageSource → 轮廓匹配` 连线执行，核对 `MatchNum`/`MatchBoxCenterX`）
- 模型持久化（当前每次执行重建）
- 尺度匹配（`CreateScaledShapeModel`）
- ROI 图像预览（依赖上游图像进入面板）
