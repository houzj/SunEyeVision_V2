# 图像处理类分类卡（ImageProcessing，22 个模块）

> 状态：**未开始**
> 代表工具：二值化 `IMVSBinaryModu`（AlgorithmTab 678 行 / Algorithm 63 行）

## 1 证据

```
C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64\ImageProcessing\IMVSBinaryModu\
```

## 2 已核实的结构

| 维度 | 事实 |
|---|---|
| 页签 | `Tab_Basic Params` / `Tab_Run Params` / `ResultShow`（3 个） |
| 分组 | `Tab_ROI Area` / `Tab_Run Params` / `Tab_Image Display`（无 `Tab_Check Result`） |
| 端口形态 | 单图像进（`InputImage.InImage`），输出图像 + 统计/区域（**待按 `<模块>.xml` 核实具体叶子名**） |
| 参数形态 | 阈值区间（`*Bettween` 类元素）、枚举（`Enumeration` + `EnumEntrys`）、整数/浮点、布尔开关 |

## 3 实现要点（开工时按此顺序）

1. 先抄声明包：`<模块>.xml` / `Algorithm.xml` / `AlgorithmTab.xml` / `Display.xml` / `ToolItemInfo.xml`，
   全部改名为 `<工具>`，`ModuleName` 同步。
2. 参数类：有 ROI（检测区/屏蔽区）就照 `ContourMatchParam` 建 `RoiManager`；无 ROI 的（如 Resize）不建。
3. 算法：HALCON 阈值/形态学算子按 `Algorithm.xml` 参数名映射；`*Bettween` 对应上下限。
4. 结果：图像输出 + 区域输出；`Display.xml` 用 `image` 与 `region` 两类 `Object`。

## 4 陷阱

| 症状 | 根因 | 查法 |
|---|---|---|
| 参数页没有"检测区"组 | 声明里有 `ROISelecter` 但参数页没对应分组链接 | 查 `AlgorithmTab.xml` 的 `GroupLinkItem` 与 `Modules/Group.xml` |
| 阈值改了算法不生效 | 参数名与 `Algorithm.xml` 不一致，或代码另写默认值 | 核对 `Params["名"]` |
| 输出与下游类型不匹配 | 端口叶子类型未按 `<模块>.xml` | 核对端口声明 |

## 5 同类工具（22）

`IMVSAffineTransformModu`、`IMVSBinaryModu`、`IMVSFrameMeanModu`、`IMVSGeometricTransformModu`、
`IMVSImageCombineProcessModu`、`IMVSImageCorrectCalibModu`、`IMVSImageCorrectManualModu`、`IMVSImageEnhanceModu`、
`IMVSImageFilterModu`、`IMVSImageFixtureModu`、`IMVSImageMathModu`、`IMVSImageMorphModu`、`IMVSImageNormlizeModu`、
`IMVSImageResizeModu`、`IMVSImageSharpnessModu`、`IMVSImgStitchCalibModu`、`IMVSInverseAffineTransformModu`、
`IMVSMultiImageFusionModu`、`IMVSPolarUnwarpModu`、`IMVSRegionCopyModu`、`IMVSShadeCorrectModu`

## 6 待回填（实施后补）

- [ ] 二值化实际端口叶子名与结果对象
- [ ] 阈值区间参数的真实默认值与单位
- [ ] 与滤波/形态学的复用边界（哪些算子直接复用 Halcon）
- [ ] 本类中"无 ROI"工具的最小声明清单
