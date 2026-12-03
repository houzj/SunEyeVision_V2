# 卡尺查找类分类卡（Location·卡尺/几何查找）

> 状态：**未开始**
> 代表工具：直线查找 `IMVSLineFindModu`（AlgorithmTab 624 行 / Algorithm 102 行 / Display 183 行）

## 1 证据

```
C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64\Location\IMVSLineFindModu\
```

## 2 已核实的结构

| 维度 | 事实 |
|---|---|
| 页签 | `Tab_Basic Params` / `Tab_Run Params` / `ResultShow` |
| 分组 | `Tab_ROI Area` / `Tab_Run Params` / `Tab_Check Result` / `Tab_Image Display` |
| 形态 | 引导几何（ROI 卡尺框）→ 边缘点集 → 拟合直线 → 几何结果 |
| 结果 | 直线参数（起点/终点/角度/中点）+ 判定；`Display.xml` 用 `line` + `point/outlinepoint` |
| 同类规模 | 圆查找 814 行、卡尺 2229 行、四边查找 2757 行（后者属复杂变体，第二批） |

## 3 实现要点（开工时按此顺序）

1. 声明包：卡尺参数（数量、宽、长、边缘极性、阈值）来自 `Algorithm.xml`；ROI 组用
   `ROISelecter`/卡尺专用元素，先确认 `ParamTab` 目录里有对应行类。
2. 参数类：`RoiManager` 建检测区；卡尺几何存参数（半长/全长口径以原厂为准，见下）。
3. 算法：HALCON `gen_measure_rectangle2` + `measure_pos`/`measure_pairs` → 点集 → 拟合
   （`fit_line_contour_xld` 或最小二乘）；边缘极性、阈值直接映射参数。
4. 结果：拟合几何 + 每卡尺点（用于显示"卡尺刻度"）。

## 4 陷阱

| 症状 | 根因 | 查法 |
|---|---|---|
| 结果数量恒为 0 | 卡尺 ROI 方向/极性参数映射反了 | 核对 `Algorithm.xml` 极性与角度定义 |
| 卡尺框显示与参数不一致 | 存半长、显示全长（×2）的口径没统一 | 统一在参数→显示的一处换算 |
| 拟合结果抖动 | 用了全部点而未按原厂剔除 | 原厂筛选规则需从 `Cs.dll` 取证 |

## 5 同类工具

`IMVSLineFindModu`、`IMVSCircleFindModu`、`IMVSEllipseFindModu`、`IMVSCaliperModu`、
`IMVSCaliperEdgeModu`、`IMVSCaliperCornerModu`、`IMVSMultiLineFindModu`、`IMVSLineFindGroupModu`、
`IMVSPairLineModu`、`IMVSParallelCalculateModu`、`IMVSVerticalLineFindModu`、`IMVSMedianLineFindModu`、
`IMVSAngleBisectorFindModu`、`IMVSPeakFindModu`、`IMVSMatrixCircleFindModu`、`IMVSFixtureModu`

## 6 待回填（实施后补）

- [ ] 卡尺参数真实清单（宽度/长度/数量/极性/阈值）与默认值
- [ ] 卡尺口径（半长 vs 全长）在原厂 UI 与算法里的实际用法
- [ ] 直线拟合算子选择与"点集筛选"规则
- [ ] 圆/椭圆变体的差异项（只改拟合与参数，不改页签结构）
