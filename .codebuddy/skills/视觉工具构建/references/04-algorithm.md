# 04 算法实现：HALCON 直用 + 图像生命周期

> 当前实现里算法**不走平台抽象层**：工具 csproj 直接引用 HALCON 托管程序集
> （`libs/halcon/net/halcondotnetxl.dll`，`Private=false`），代码里直接用 `HOperatorSet`。
> 框架里的 `SunEyeVision.CvEngine` 目前没有工具使用，不要为了"分层好看"再包一层。

## 1 图像进入算法

```csharp
public static HObject ToHImage(ImageData image)
{
    GCHandle handle = GCHandle.Alloc(image.ImageBuffer, GCHandleType.Pinned);
    try
    {
        HOperatorSet.GenImage1(out HObject himage, "byte", image.Width, image.Height, handle.AddrOfPinnedObject());
        return himage;
    }
    finally
    {
        handle.Free();
    }
}
```

规矩：

1. **谁创建谁释放**：`ToHImage` 返回的新 `HObject` 由调用方 `Dispose()`（范例：`ExecuteModule` 里 `finally`）。
2. 输入 `ImageData` 不释放、不修改；不要把它塞进 HALCON 后长期持有（`GCHandle` 必须及时 `Free`）。
3. 像素格式目前只按 `MONO8` 处理（`GenImage1("byte", …)`）。遇到彩色/16 位输入，先取证原厂如何处理，
   再决定是转换还是分通道——**不许**把 `byte[]` 直接当 RGB 用。

## 2 算子链写法

- 拓扑变更/生成新对象的算子一律 `HOperatorSet.Xxx(input, out result)`，不要用 `HRegion`/`HImage` 实例方法（rule-014）。
- 每个中间对象都要有明确归属：创建它的方法负责 `Dispose`，或用 `try/finally` 成对释放。
- 参数语义照原厂：例如轮廓匹配的 `MinScore`/`MaxMatchNum`/`MaxOverlap`/`AngleStart..AngleEnd` 直接映射到
  `CreateShapeModel`/`FindShapeModel`；**不要**自己发明"更合理"的映射而不登记差异。

## 3 模型类工具

| 项 | 说明 |
|---|---|
| 原厂标志 | 模块类带 `IsContainsModel=true`，模型有数量上限（轮廓匹配 16） |
| 当前状态 | 轮廓匹配**每次执行重建模型**；模型持久化是未完成项 |
| 落地顺序 | 先打通"输入→建模→匹配→发布"，再做模型存参数（`SetBinaryData`）+ 保存重开验证 |
| 禁止 | 把模型临时文件写到程序目录；模型的归属与释放必须显式（无 `ClearShapeModel` 会泄漏 HALCON 句柄） |

## 4 执行语义

| 项 | 事实 |
|---|---|
| 入口 | `SevExecutionEngine` 只调 `ExecuteModule()`（`SevExecutionEngine.cs:56/123`） |
| 未实现 | 基类默认抛 `NotSupportedException("模块 … 未实现执行入口")`；**保留这个行为**，不要为了"能跑"写空实现 |
| 抛异常 | 由执行引擎记录为该模块失败；错误文案要写清"哪个端口/哪个参数"，便于定位 |
| 连续执行 | 与单次执行共用 `ExecuteModule()`，不要另写一套路径 |
| 线程 | 不要假设在 UI 线程执行；不要碰 WPF 对象 |

## 5 结果对象与发布

- 结果 **不建独立 Results 类**：按 `Display.xml` 的 `Mapping` 直接发布到输出端口叶子。
- 结果数组顺序即端口数组顺序，`ArrayMatch="true"` 的 `Feature` 按下标对应。
- 数值单位（角度用度、长度用像素）先对齐原厂参数语义；声明文件里看不出单位时，从原厂 `Cs.dll`/文档取证并记入差异清单。

## 6 算法自查清单

- [ ] 每个 `HObject` 都有释放路径（含异常路径）
- [ ] 没有把输入图像释放或修改
- [ ] 参数语义能指到原厂 `Algorithm.xml` 参数名
- [ ] 未实现分支仍抛异常，没有静默返回
- [ ] 没有引入原厂原生 dll 作为依赖（`PatCreateCSharp.dll`、`IMVS*Modu.dll` 一律不得发布）

## 7 角度与几何口径（2026-12-07 轮廓匹配实机验证后固化）

| 项 | 口径 | 依据 |
|---|---|---|
| 匹配框 | 「将匹配对象框选起来的最小矩形框」：凸包 + 旋转卡壳，中心取框中心（**≠ 匹配点**），宽取长边 | VM 手册·模块结果·匹配框 |
| 匹配框角度 | 较长边旋转至水平轴，**顺时针为正、逆时针为负** | VM 手册·角度 |
| 检测区域角度 | 相对水平方向，顺时针为正 | VM 手册·检测区域角度 |
| HALCON 角度 | **只用于点集变换**（`vector_angle_to_rigid` + `affine_trans_contour_xld`）；**不交给渲染层** | 实测：透传会出现框转向/大小不符 |
| 图像坐标约定 | y 向下，`atan2(dy,dx)` 即屏幕顺时针角，与 WPF `RotateTransform` 同号 | 渲染侧 `RectShape.cs` |
| 反例 | 用轴向包围盒（`maxX-minX`、`maxY-minY`）当宽高再叠位姿角旋转＝旋转两遍，框偏大且转不对 | 轮廓匹配返工 |

## 8 区域（检测区域 / 屏蔽区）口径

| 项 | 原厂 | 我方等价做法 |
|---|---|---|
| 输入图 | 整幅图，**不裁切** | 整幅图 |
| 检测区域 | `SetROI(IMvdShape*)`，**只取形状列表第一条** | 解析 `RoiType`（矩形/多边形），只用第一条 |
| 屏蔽区 | 合进掩膜图像，随 `SetMaskImage(mask, enable)` 交给算法 | `SevRoiCodec.ParseBlindAreas` 读 `ExternRoiType`，从区域里 `Difference` 去掉 |
| 全屏且无屏蔽 | 不传掩膜 | **不调用** `ReduceDomain`，直接用原图 |
| 等价手段 | 算法自带 mask/ROI 通道 | HALCON 无掩膜通道 → `ReduceDomain(区域 − 屏蔽)` |
| 未绘制屏蔽区 | 参数是空头 `[0][0]` | 长度 `<6` 直接跳过（`ContourMatchParam.EnsureEmptyExternRoi` 写这个头） |

**判定**：区域没传到算法（只在结果里发布）＝ 未实现；区域传了但没挖屏蔽区 ＝ 部分实现，必须在差异清单登记。

## 9 算法语义取证：优先「黑箱探针」，其次反编译（2026-12-09 补充）

**结论**：换成 HALCON 后，算法层是迁移的最大成本；但「原厂判据/角度单位/矩阵语义」多数可以先通过**直接调用原厂 SDK DLL** 探针拿到，不必先把 52MB 的 `MVD_Algorithm.dll` 全量反编译。

已用此法一次取到结论的实例：
- `MVDSinglePointAlignCpp.dll`：`Δθ=θ1−θ2`、单位是**度**、归一化 (−180,180]；
- `MVDPointSetAlignCpp.dll`：Δθ 单位是度、ΔX/ΔY 与 HALCON 同口径、点数 <2 返回 `0x80100004`；
- `MVDMatrixToParamCpp.dll`：`Process("*.iwcal")` 只回填 9 float、**不做分解**（Translate/Scale 是模块层算的）；
- 标定矩阵语义：原厂 VM 实机喂已知点对 → 读结果表 + `.iwcal` 字节，反推行优先 3×3、平移在第 3 列、方向 pixel→world。

**方法**：
1. 先 `dumpbin /exports`（或 REA `inspect_native_exports`）找工厂函数（`Create*ToolInstance`）；
2. 按 vtable 找 `Process/GetResult`（可用 `dumpbin /disasm` + `.rdata` vtable 解析）；
3. 写最小 C++ 探针（参数取 8 字节结构体按 rdx/r8 传），用**已知输入 → 读输出**反推单位/区间/符号/错误码；
4. 探针产物与结论一并落 `artifacts/vm-evidence/<topic>-probe/`，报告写「接口地址 + 实测值」；
5. 只有探针拿不到的**内部判据**（如卡尔曼增益、软阈值权重、气泡聚合）才回到反编译，拿不到就显式拒绝。

**注意**：探针是「调 DLL」，不是联调；不需要 GUI/原厂 VM，符合当前「不做联调」的约束。

### 9.1 参数真源：内核 `AlgorithmRoot` XML（2026-12-09 发现）

`MVDAlgorithmSDK\Runtime\x64\MVD_Algorithm.dll`（13 族共用内核）里能导出每个算法的 `<AlgorithmRoot>` 参数表，
含 `EnumEntry Value`、`DefaultValue/CurValue`、`MinValue/MaxValue`、`Visibility`、`AlgorithmIndex`、`Description`。
它比 `modules/.../<包>Algorithm.xml` 更接近内核：**默认值/范围/枚举语义以它为准**，模块 XML 若不一致即登记差异。

首个实例：`artifacts/vm-evidence/blob-probe/MVD_Algorithm-BlobFind-params.xml`（BlobFind 全参数）。
批量导出脚本与「参数总账/差异表」见 `utilities/algo/Extract-AlgoSchema.ps1` 与 `artifacts/algo-schema/`（T180）。
用法：先抽表 → 与模块 `Algorithm.xml` 逐项比 → 默认值不同处优先排查（最容易造成行为偏差），再进探针补判据。
