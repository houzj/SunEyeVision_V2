# 分割组合类分类卡（SplitCombination，8 个模块）

> 状态：**未开始**
> 代表工具：图像分割 `IMVSDivideImageModu`（AlgorithmTab 115 行 / Algorithm 19 行）
> 第二样板：盒子合并 `IMVSBoxMergeModu`（690 / 34）——多输入、复杂参数，骨架稳定后再迁

## 1 证据

```
C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64\SplitCombination\IMVSDivideImageModu\
C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64\SplitCombination\IMVSBoxMergeModu\
```

## 2 已核实的结构

| 工具 | 页签 | 分组 | 特点 |
|---|---|---|---|
| 图像分割 | `Tab_Basic Params` / `Tab_Run Params`（**2 个**，无 `ResultShow`） | `Tab_ROI Area` / `Tab_Run Params` | **一进多出**：按行列/尺寸把一幅图拆成多幅 |
| 盒子合并 | `Tab_Basic Params` / `Tab_Run Params` / `ResultShow` | 含 ROI 与结果组 | **多进一出** |

## 3 实现要点

1. 本类的价值是**端口形态**，不是算法复杂度：
   - 分割：一个输入 → 多个输出图像端口（或集合端口），要验证多端口发布与下游连线；
   - 合并：多输入端口 → 一个输出，要验证多输入取值与缺输入报错。
2. 分割的实现核心是坐标切分（`crop_domain`/`reduce_domain` + 输出 `ImageData`），参数是切分行列/尺寸。
3. 多输出必须逐个 `PublishOutputValue`；输出数量与声明端口数量必须一致，缺一个就报错，不许少发。
4. `Display.xml` 对多输出要分别声明 `Object`，`Mapping` 指向各自的输出叶子名。

## 4 陷阱

| 症状 | 根因 | 查法 |
|---|---|---|
| 下游只收到第一幅图 | 只发布了一个端口 | 核对 `<工具>.xml` 输出端口数量 |
| 多输入工具少一路就崩 | 没有显式校验缺输入 | 取不到时抛异常并写清端口路径 |
| 参数页没有结果页 | 原厂本就没有 `ResultShow` | 照原厂 2 页签，不要"补一个" |

## 5 同类工具

`IMVSDivideImageModu`、`IMVSBoxMergeModu`、`IMVSBoxFilterModule`、`IMVSBoxOverlapCalculationModu`、
`IMVS2dArrayCorrectModu`、`IMVSMultiLabelFilterModu`

## 6 待回填（实施后补）

- [ ] 分割的端口命名与数量规则（是否固定数量）
- [ ] 多输入缺省时的原厂行为（报错 / 跳过）
- [ ] 盒子合并的参数与结果结构
- [ ] 与图像处理类"图像组合"（`IMVSImageCombineProcessModu`）的边界
