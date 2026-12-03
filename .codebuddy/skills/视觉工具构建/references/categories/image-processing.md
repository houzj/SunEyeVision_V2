# 图像处理类分类卡（ImageProcessing，22 个模块）

> 状态：**代表工具已落地**（构建 + L2 静态通过；实机未验）
> 代表工具：二值化 `IMVSBinaryModu` → 本方 `ImageBinarization`（显示名：图像二值化）

## 1 证据与落点

| 项 | 位置 |
|---|---|
| 原厂模块 | `Module(sp)\x64\ImageProcessing\IMVSBinaryModu\`（AlgorithmTab 678 行 / Algorithm 63 行 / Display 137 行） |
| 反编译参数类 | `docs/07-工具逆向/decompiled/Managed/Binary/Cs/IMVSBinaryModuCs/`（`ImageBinaryParam` / `ImageBinaryRoiManager` / `ImageBinaryResult`） |
| 本方工具 | `tools/SunEyeVision.Tool.ImageBinarization/`（csproj + Module + Param + Algorithm） |
| 本方声明包 | `modules/ImageProcessing/ImageBinarization/`（6 声明 + 3 图标） |
| 差异清单 | `docs/collaboration/acceptance/二值化Binary工具迁移差异清单-20261203-133356.md` |

## 2 已核实的结构（二值化实测）

| 维度 | 事实 |
|---|---|
| 页签 | `Tab_Basic Params` / `Tab_Run Params` / `ResultShow`（3 个） |
| 分组 | 基本页：`ImageSourceGroup` + `Tab_ROI Area`（`OutputMaskImageGroup`、`InputMaskImageGroup`、`RoiSelectGroup`、`ROISelecter RoiType`、`InheritWayGroup2`、`ExternROITypeGroup`、`AssistGroup`）；运行页：`Tab_Run Params`；结果页：`Tab_Image Display` |
| 端口 | **输入 30 叶子**：`InputImage`(4)、`InputMask`(4)、`InputROI`(5，含嵌套 `ROI CenterPoint`)、`InputROIAnnulus`(6)、`Fixture*`(10)、`InputBlindPolygonString`；**输出 46 叶子**：`ModuRunTime/ModuStatus`、`OutputImage`(4)、`OutputMask`(4)、`ROI`(5)、`ROIsBox`(5，数组)、`ROIAnnulus`(6)、`ROIAnnuluss`(6，数组)、`BlindPolygon`(3+2)、`Output Position Correction Info`(10) |
| 参数 | 15 项：`NonROIPrcType`、`BinaryType`、`CompareType`、`Low/HighThreshold`、`ThresholdOffset`、`KernelWidth/Height`、`GaussKernelSize`、`GaussSigma`、`SauvolaAdjustCoef/Range/SegType/WinWidth/WinHeight` |
| 枚举 | `BinaryType`：Hard=1 / Mean=2 / Gaussian=3 / OTSU=4 / Sauvola=8；`CompareType`：`>=` / `<=` / `==` / `!=`；`NonROIPrcType`：Zero / Src；`SauvolaSegType`：Dark / Bright |
| ROI 管理器 | `new RoiManager(param, "RoiType", "Full Box SectorRing Polygon Sector")`（四种形状，与反编译一致） |
| 结果显示 | `Display.xml`：`InputImage`、`OutputImage`、`OutputMask`（image）、`ROI`（rect）、`ExternROI`（polygon）、`Fixtured/Unfixtured Point`、`Data Record`、`Annular`（annularsector） |

## 3 实现要点（本类复制时照此）

1. **声明包整包抄**：`<模块>.xml` / `Algorithm.xml` / `AlgorithmTab.xml` / `Display.xml` + `ToolItemInfo.xml`（补 `customInstanceFullName`）+ `Librarys.Config`（内容=工具 dll 名）+ 三图标。
2. **参数类**：ROI 形状串必须与反编译一致；`EnsureEmptyExternRoi` 写 `[0][0]` 两字节头。
   执行侧取 ROI：输入端口优先 → `TryGetDrawBox`（参数页绘制）→ 整幅图；绘制的扇环/多边形明确报错。
3. **算法**：五种二值化分别映射 HALCON：
   - 硬阈值 → `threshold` + 比较类型（`difference` 取反）
   - 均值 → `mean_image` + `sub_image`(+128) + `threshold`
   - 高斯 → `gauss_filter` + `threshold`
   - OTSU → `binary_threshold("max_separability", dark/light)`
   - Sauvola → `local_threshold("adapted", mask_size, dyn_range)`
   - ROI 外处理：Zero = 黑底 + `paint_region(region,255)`；Src = 复制原图 + 区域内 255 + `difference(domain,region)` 涂 0
4. **结果**：`OutImage/OutMask` 转回 `ImageData`（`GetImagePointer1` + `Marshal.Copy`，`DetailedPixelFormat=17301505`）；ROI 结果与 `ROIs*` 单元素数组一并发布。
5. **未迁移输入**（扇环/屏蔽多边形/夹具）连接即抛 `NotSupportedException`，不静默忽略。

## 4 陷阱（本类实测）

| 症状 | 根因 | 一次性查法 |
|---|---|---|
| 参数页分组空白/整页失败 | `AlgorithmTab` 的 `LinkName` 在 `Modules/Group.xml` 缺失 | `grep -c "Name=\"<分组>\"" modules/Group.xml`；见 `08 A9` |
| 新建工程首次 `--no-restore` 构建报 `NETSDK1004` | 新工程没有 `project.assets.json` | 首次构建不带 `--no-restore`；见 `08 B13` |

## 5 同类工具（22）

`IMVSAffineTransformModu`、`IMVSBinaryModu`、`IMVSFrameMeanModu`、`IMVSGeometricTransformModu`、
`IMVSImageCombineProcessModu`、`IMVSImageCorrectCalibModu`、`IMVSImageCorrectManualModu`、`IMVSImageEnhanceModu`、
`IMVSImageFilterModu`、`IMVSImageFixtureModu`、`IMVSImageMathModu`、`IMVSImageMorphModu`、`IMVSImageNormlizeModu`、
`IMVSImageResizeModu`、`IMVSImageSharpnessModu`、`IMVSImgStitchCalibModu`、`IMVSInverseAffineTransformModu`、
`IMVSMultiImageFusionModu`、`IMVSPolarUnwarpModu`、`IMVSRegionCopyModu`、`IMVSShadeCorrectModu`

## 6 复制差异项（下一个同类工具只改这些）

| 项 | 二值化取值 | 同类工具要改的 |
|---|---|---|
| 参数集合 | 15 项阈值/核/枚举 | 换成该工具 `Algorithm.xml` 的参数 |
| 算法 | 五种二值化 | 换成该工具的算子链 |
| ROI 组 | 4 形状（Box/SectorRing/Polygon/Sector） | 按反编译 ROI 类型串 |
| 结果对象 | image/rect/polygon/point/datarecord/annularsector | 按 `Display.xml` |
| 端口 | 30 进 / 46 出 | 按 `<模块>.xml` |

## 7 成熟度（二值化首轮）

- `newPitfalls` = 3（ROI 读取缺口、Group.xml 链接缺失、新工程 restore）
- `l0Hits` = 2（`ExternRoiType` 字节头、`customInstanceFullName` 构造函数签名）
- `reworkCount` = 0
- 未实机项：L3 全部（按约定由用户统一验证）
