# 颜色类分类卡（ColorProcessing，6 个模块）

> 状态：**未开始**
> 代表工具：颜色抽取 `IMVSColorExtractModu`（AlgorithmTab 196 行 / Algorithm 19 行 / Display 87 行）

## 1 证据

```
C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64\ColorProcessing\IMVSColorExtractModu\
```

## 2 已核实的结构

| 维度 | 事实 |
|---|---|
| 页签 | `Tab_Basic Params` / `Tab_Run Params` / `ResultShow` |
| 分组 | `Tab_ROI Area` / `Tab_Check Result` / `Tab_Image Display`（**没有** `Tab_Run Params`） |
| 形态 | 彩色图像进（颜色空间）→ 颜色范围筛选 → 区域/掩膜 + 统计 |
| 规模 | 同类里最小（196 行），适合作为颜色类首个样板 |

## 3 实现要点

1. **彩色输入**：确认 `ImageData` 的像素格式与原厂（RGB/BGR/HSV）；`MONO8` 处理方式不适用于本类，
   先取证再定转换路径（HALCON `decompose3` + `trans_from_rgb` 等）。
2. 颜色空间与阈值是参数主干（`Algorithm.xml` 19 项），参数名照抄。
3. 结果：掩膜/区域 + 面积/数量统计；`Display.xml` 用 `image`/`region`。
4. 同类中 `ColorMeasure`（825 行）更复杂，属第二批；先把抽取打通。

## 4 陷阱

| 症状 | 根因 | 查法 |
|---|---|---|
| 颜色结果全空 | 通道顺序（RGB vs BGR）搞反 | 用单色测试图验证三个通道 |
| 参数页缺颜色选择控件 | `AlgorithmTab` 的颜色元素在 `ParamTab` 没有行类 | 先查行类是否存在，缺则补框架 |
| 结果与视觉不符 | 颜色空间转换范围（0-255 vs 0-1）不一致 | 核对原厂参数默认值与取值范围 |

## 5 同类工具

`IMVSColorExtractModu`、`IMVSColorSegmentModu`、`IMVSColorMeasureModu`、`IMVSColorRecognitionModu`、
`IMVSColorTransformModu`、`IMVSColorImageGenerationModu`

## 6 待回填（实施后补）

- [ ] 原厂颜色空间枚举与默认值
- [ ] 彩色图像在 `ImageData` 里的实际承载方式（本仓当前只验证过 MONO8）
- [ ] 颜色选择控件的行类是否齐备
- [ ] 颜色测量类的差异项（阈值 + 判定）
