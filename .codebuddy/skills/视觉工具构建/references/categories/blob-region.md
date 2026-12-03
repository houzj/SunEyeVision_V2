# 区域/Blob 类分类卡（Location·区域）

> 状态：**未开始**
> 代表工具：Blob 分析 `IMVSBlobFindModu`（AlgorithmTab 2733 行 / Algorithm 435 行 / Display 146 行）

## 1 证据

```
C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64\Location\IMVSBlobFindModu\
```

## 2 已核实的结构

| 维度 | 事实 |
|---|---|
| 页签 | `Tab_Basic Params` / `Tab_Run Params` / `ResultShow` |
| 分组 | `Tab_ROI Area` / `Tab_Run Params` / `Tab_Check Result` / `Tab_Image Display` |
| 形态 | 图像进 → 区域分割 → 连通域 → 特征筛选 → 结果数组（区域 + 特征值） |
| 规模 | 同类里最大，参数与结果项最多；是"区域类"的完整特征集 |

## 3 实现要点（开工时按此顺序）

1. 声明包整包抄：先让参数页能把 ROI/阈值/特征筛选三组显示出来，再写算法。
2. 参数类：`RoiManager`（检测区 + 屏蔽区）；阈值/面积/圆度等筛选参数全部走 `Params`。
3. 算法：阈值分割 → `Connection` → 按特征筛选 → 结果数组；区域对象的释放必须逐个闭合。
4. 结果：区域数组 + 特征数组（面积/中心/外接框/圆度等），`Display.xml` 用 `region` 与 `rect` 对象。
5. 同类里已有 legacy 实现可对照（参数集与筛选规则），但**语义以原厂声明为准**，不照抄旧代码的默认值。

## 4 陷阱（预计，实施时验证）

| 症状 | 根因 | 查法 |
|---|---|---|
| 结果数量和原厂差很多 | 连通域/筛选顺序不同（先筛后连 vs 先连后筛） | 按 `Algorithm.xml` 参数顺序与原厂步骤核对 |
| 区域显示重叠/不刷新 | 每次执行没清上一轮 overlay | 结果发布前清空本轮区域 |
| 参数页卡顿 | 结果项过多、每次全量刷新 | 分页/懒加载（框架能力，先确认已有） |

## 5 同类工具

`IMVSBlobFindModu`、`IMVSBlobFindLabelsModu`、`IMVSQuadrangleFindModu`、`IMVSRectFindModu`、
`IMVSEllipseFindModu`、`IMVSMarkFindModu`（标记/区域定位）。

## 6 待回填（实施后补）

- [ ] Blob 的完整参数清单与默认值（`Algorithm.xml` 导出表）
- [ ] 特征筛选的真实算子与判定顺序
- [ ] 结果数组的端口叶子命名规则
- [ ] 与缺陷检测类的边界（后者是"组 + 多元素"，不要合并）
