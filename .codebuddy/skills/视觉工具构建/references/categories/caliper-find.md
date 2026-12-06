# 卡尺查找类分类卡（Location·卡尺/几何查找）

> 状态：**进行中**（直线查找已出构建+静态验证，待实机；其余同类未开始）
> 代表工具：直线查找 `IMVSLineFindModu`（AlgorithmTab 624 行 / Algorithm 102 行 / Display 183 行）
> 直线查找证据与差异清单：`docs/collaboration/acceptance/直线查找-原厂取证与开工预检-20261206-112100.html`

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

跨类已知坑见 `08-pitfalls.md`。本节只记**本类实测**的新坑，未实施前为空。

## 5 同类工具

`IMVSLineFindModu`、`IMVSCircleFindModu`、`IMVSEllipseFindModu`、`IMVSCaliperModu`、
`IMVSCaliperEdgeModu`、`IMVSCaliperCornerModu`、`IMVSMultiLineFindModu`、`IMVSLineFindGroupModu`、
`IMVSPairLineModu`、`IMVSParallelCalculateModu`、`IMVSVerticalLineFindModu`、`IMVSMedianLineFindModu`、
`IMVSAngleBisectorFindModu`、`IMVSPeakFindModu`、`IMVSMatrixCircleFindModu`、`IMVSFixtureModu`

## 6 待回填（实施后补）

- [x] 卡尺参数真实清单（宽度/长度/数量/极性/阈值）与默认值：`RayNum`、`RegionWidth`(Projection Width)、`KernelSize`、`EdgeStrength`、`EdgePolarity`、`FindMode`，见证据文档 §3
- [x] 卡尺口径：ROI `RoiLineCaliper` 归一化起点/终点 + `fWidth/fHeight`；卡尺框按 `i/(N+1)` 等分；`phi = -(angle+90°)`（实测 HALCON measure 方向）
- [x] 直线拟合算子选择：`fit_line_contour_xld`，`algebraic/geometric/huber/tukey`；剔除按垂距 `RejectDist` + 条数 `RejectNum`，最多 3 轮
- [ ] 圆/椭圆变体的差异项（只改拟合与参数，不改页签结构）

## 7 直线查找实施要点（2026-12-06，可复用到同类）

1. **ROI 只有直线卡尺**：`RoiType` 二进制首字节 5；首字节 1（整幅图）要报“请先绘制”，不能当整图跑。
2. **默认 ROI 写入**：`RoiManager.SetDrawRoi()` 只在允许 IMAGE 时写整幅图，参数对象要带 `"Full"`；原厂构造串只有 `"LineCaliper"`（`LineFindParam.cs:517`）。
3. **读取 ROI 没有框架 API**：本分支与 main 的 `RoiManager` 只有写入入口，工具侧解析 `RoiType` 二进制（`ImageBinarization`/`ContourMatch` 同做法）。
4. **测量方向口径**：`gen_measure_rectangle2` 的 `phi` 取 `-(角度+90°)`、`length1`=搜索长度一半、`length2`=横向半宽，否则非水平线会镜像。
5. **语言键**：工具 `name` 必须等于 `<name>Cs.dll` 前缀（`ToolBoxItemData.cs:285`），显示名另补三语键，不能靠原厂 `IMVS*Modu` 键项。
6. **未迁移输入**：Fixture*、屏蔽区连接即抛异常；`ExternRoiType` 默认 `[0][0]` 视为空。
