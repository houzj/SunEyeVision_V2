# 分类经验卡索引（代表工具带走同类）

> 选型原则：**每类选一个"结构特征覆盖最全、规模可控"的工具做样板**，先把它的
> 声明包 + 参数类 + 算法 + 结果链打通；同类工具按样板复制声明与骨架，只改差异项。
>
> 证据规模 = 原厂 `<模块>AlgorithmTab.xml` 行数 / `Algorithm.xml` 行数（2026-12-03 实测）。

## 1 分类与代表工具

| # | 分类（原厂目录） | 模块数 | 代表工具 | 证据规模 | 卡 | 状态 |
|---|---|---|---|---|---|---|
| 1 | ImageProcessing 图像处理 | 22 | 二值化 `IMVSBinaryModu` | 678 / 63 | [image-processing](image-processing.md) | 已落地（构建 + L2，实机未验） |
| 2 | Location·区域/Blob | — | Blob 分析 `IMVSBlobFindModu` | 2733 / 435 | [blob-region](blob-region.md) | 未开始 |
| 3 | Location·卡尺查找 | — | 直线查找 `IMVSLineFindModu` | 624 / 102 | [caliper-find](caliper-find.md) | 未开始 |
| 4 | Location·匹配 | — | 轮廓匹配 `IMVSContourMatchModu` | 1397 / 227 | [match](match.md) | **已打通执行链**（模型持久化未做） |
| 5 | Measurement 测量 | 11 | 线-线 `IMVSL2LMeasureModu` | 1812 / 173 | [measurement](measurement.md) | 未开始 |
| 6 | ColorProcessing 颜色 | 6 | 颜色抽取 `IMVSColorExtractModu` | 196 / 19 | [color](color.md) | 未开始 |
| 7 | SplitCombination 分割组合 | 8 | 图像分割 `IMVSDivideImageModu`（多输出） | 115 / 19 | [split-combine](split-combine.md) | 未开始 |
| 8 | DefectDetection 缺陷检测 | 14 | 线边缘检测组 `IMVSEdgeInspGroupModu` | 1655 / 3 | — | 暂缓（依赖组与多元素） |
| 9 | Calculation 计算 | 13 | 单点映射 `SinglePointMapAlignModu` | 867 / 11 | — | 暂缓 |
| 10 | Recognition 识别 | 12 | OCR `IMVSOcrModu` | 770 / 155 | — | 暂缓（依赖模型资源） |
| 11 | Calibration 标定 | 12 | — | — | — | 暂缓 |
| 12 | Logic / Collection / Global | 23 / 8 / 17 | — | — | — | 非本技能对象（无图像算法） |

## 2 为什么这样选

1. **结构覆盖优先**：代表工具必须同时具备「ROI 检测区/屏蔽区」「多类型参数」「结果映射」三类特征，
   这样复制出的骨架能覆盖同类多数工具。二值化（ROI + 阈值 + 形态学 + 图像/区域输出）满足；
   图像分割（多输出端口）能覆盖"一进多出"，是分割组合类里唯一能验证多输出链的。
2. **规模可控**：排除同类里最大的（如 `IMVSQuadrangleFindModu` 2757 行）作为首个样板，
   它们留到骨架稳定后作为"复杂变体"第二个迁移。
3. **已有基础**：轮廓匹配已完成参数页四页签、训练窗、HALCON 建模/匹配，直接冻结为匹配类样板。

## 3 同类工具清单（按原厂目录穷举）

```
ImageProcessing(22): AffineTransform Binary FrameMean GeometricTransform ImageCombineProcess ImageCorrectCalib
  ImageCorrectManual ImageEnhance ImageFilter ImageFixture ImageMath ImageMorph ImageNormlize ImageResize
  ImageSharpness ImgStitchCalib InverseAffineTransform MultiImageFusion PolarUnwarp RegionCopy ShadeCorrect
Location(31): AngleBisectorFind BlobFind BlobFindLabels Caliper CaliperCorner CaliperEdge CircleFind ContourMatch
  EllipseFind FastFeatureMatch Fixture GluePathConduct GrayMatch GrayMatchVA HPFeatureMatch LineFind LineFindGroup
  MarkFind MatrixCircleFind MedianLineFind MultiLineFind PairLine ParallelCalculate PeakFind QuadrangleFind RectFind
  StringLocation TargetTrack VerticalLineFind
Measurement(11): C2CMeasure EdgeWidthFind HistTool IntensityMeasure L2CMeasure L2LMeasure P2CMeasure P2LMeasure
  P2PMeasure PixelCount PixelCountVA
ColorProcessing(6): ColorExtract ColorImageGeneration ColorMeasure ColorRecognition ColorSegment ColorTransform
SplitCombination(8): 2dArrayCorrect BoxFilter BoxMerge BoxOverlapCalculation DivideImage MultiLabelFilter
```

## 4 迁移顺序（建议）

1. 二值化（图像处理类样板，最小闭环，验证五件套）
2. 直线查找（卡尺类样板）
3. 线-线测量（测量类样板，双元素）
4. Blob 分析（区域类样板，最大特征集）
5. 颜色抽取 + 图像分割（快速验证同类复制效率）
6. 其余同类按样板批量复制

每完成一个，按 `09-evolution.md` 回填该分类卡与共享参考。
