# 测量类分类卡（Measurement，11 个模块）

> 状态：**未开始**
> 代表工具：线-线测量 `IMVSL2LMeasureModu`（AlgorithmTab 1812 行 / Algorithm 173 行 / Display 145 行）

## 1 证据

```
C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64\Measurement\IMVSL2LMeasureModu\
```

## 2 已核实的结构（与图像处理类不同，必须照抄）

| 维度 | 事实 |
|---|---|
| 页签 | `Tab_Basic Params` / `Tab_Run Params` / `ResultShow` |
| 分组 | `DataSource`、`Tab_Line 1 Input`、`Tab_Line 2 Input`、`Tab_ROI Area`、`Tab_Run Params`、`Tab_Check Result`、`Tab_Image Display` |
| 形态 | 两个元素（线/圆/点）各自输入 → 各自测量/拟合 → 元素间几何量 → 公差判定 |
| 结果 | 几何量（距离/角度/平行/交点）+ 判定列表 |

## 3 实现要点（开工时按此顺序）

1. **两套元素输入**是测量类的标志：`Tab_Line 1 Input` / `Tab_Line 2 Input` 分别对应两个元素来源
   （参数订阅 / 绘制），不要合并成一个页签。
2. 每个元素独立测量：线用 `gen_measure_rectangle2` + `measure_pos`，圆用 `measure_pairs` + `fit_circle_contour_xld`。
3. 几何量优先 HALCON 现成算子（`distance_ss`/`distance_sl`/`angle_ll`/`intersection_ll`），
   自研几何必须命中例外条款（无算子 / 纯显示 / 性能热点）并登记。
4. 判定：公差上下限 + 启用开关，逐项判定结果进结果数组；缺值不得静默判 OK（rule-015）。
5. 点类元素（点-线/点-圆/点-点）**只做参数订阅**，不提供绘制入口（原厂如此）。

## 4 陷阱

| 症状 | 根因 | 查法 |
|---|---|---|
| 两个元素输入互相覆盖 | 两组输入共用同一个参数名 | 核对 `Algorithm.xml` 的 `Line1*` / `Line2*` 前缀 |
| 判定恒 OK | 判定项未启用时也被当成通过 | 启用项无值时抛错或判 NG |
| 角度差 180°/符号反 | 几何量算子参数顺序/方向约定不同 | 用同一组点对照原厂结果 |

## 5 同类工具

`IMVSL2LMeasureModu`、`IMVSL2CMeasureModu`、`IMVSC2CMeasureModu`、`IMVSP2LMeasureModu`、`IMVSP2CMeasureModu`、
`IMVSP2PMeasureModu`、`IMVSEdgeWidthFindModu`、`IMVSIntensityMeasureModu`、`IMVSHistToolModu`、
`IMVSPixelCountModu`、`IMVSPixelCountModuVA`

## 6 待回填（实施后补）

- [ ] 两个元素输入的参数命名与默认值
- [ ] `Tab_Check Result` 的判定项清单与公差默认值
- [ ] 六种组合（L2L/L2C/C2C/P2L/P2C/P2P）的差异表（只改测量与几何量，不改页签骨架）
- [ ] 计数类（PixelCount）为什么归入本类、是否走独立简化骨架
