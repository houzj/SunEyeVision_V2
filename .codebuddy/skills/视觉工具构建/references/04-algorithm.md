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
