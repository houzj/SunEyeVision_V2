# SunEyeVision.PositionFix — 原厂 MVDPositionFix.Net 托管骨架迁移

## 蓝本与铁律

- 蓝本：`docs/07-工具逆向/位置修正-原厂伪代码-20261215/MVDPositionFix.Net.decompiled.cs`（651 行）
- 注释：`docs/07-工具逆向/位置修正-原厂伪代码-20261215/MVDPositionFix.Net.XML`
- 铁律：照原厂设计实现，不做等价/同构简化；类名 / 方法名 / 字段名 / 枚举值 / 调用链逐字照原厂。
- 归一化 diff 校验：主文件去掉 using / namespace / 注释后与原厂 468 行代码逐行一致，**仅有以下 2 处有意偏差**：
  1. `m_pPositionFixArith` 字段类型 `MvdAlgorithm` → `IMvdAlgorithm`（注入缝，任务要求）；
  2. 新增 `PositionFixArith` 公开属性（注入缝，任务要求）。

## 迁移清单（5 个类型，逐字）

| 原厂行号 | 类型 | 迁移位置 |
|---|---|---|
| 31-61 | `enum MVD_POSFIX_MODE`（NONE=1 / HORI / VERT / HV / HVA / HVAS） | `MVDPositionFix.Net.cs` |
| 62-91 | `struct MVD_FIDUCIAL_POINT_F`（stPosition/fAngle/fScaleX/fScaleY + 2 构造函数） | `MVDPositionFix.Net.cs` |
| 92-139 | `class CPositionFixBasicParam`（5 属性 + `Init()` 默认 HVA） | `MVDPositionFix.Net.cs` |
| 140-228 | `class CPositionFixResult`（5 种 FIX 输出 + `CorrectedShape` 按 `m_nShapeType` 分发 + `Status`） | `MVDPositionFix.Net.cs` |
| 229-651 | `class CPositionFixTool`（`Run()` switch 分发 + 5 个 Fix + 序列化 + Dispose） | `MVDPositionFix.Net.cs` |

`Run()` 保留原厂 switch 形态：`MvdShapeRectangle→FixBox` / `MvdShapeAnnularSector→FixAnnularSector` /
`MvdShapePointSet→FixPointSet` / `MvdShapePolygon→FixPolygon` / `MvdShapeCircle→FixCircle`，
default 抛 `MvdException(MVD_MODUL_TOOL, MVD_E_SUPPORT, ...)`。

5 个 Fix 方法均保留原厂「填 INPUT → `Marshal.StructureToPtr` → `MVD_Algorithm_Process_NET` →
`Marshal.PtrToStructure` 读 OUTPUT → 写 `m_stResult`」结构；`FixPointSet` 保留逐点循环调用，
`FixPolygon` 保留 `unsafe`/`fixed` 与 `m_stBoxArr` 复用缓冲。

### 算法注入缝（唯一设计偏差）

- `IMvdAlgorithm`（`Dependencies/FixInteropTypes.cs`）声明原厂两方法：
  `MVD_Algorithm_Process_NET(uint, IntPtr, IntPtr)`、`MVD_Algorithm_GetAlgorithmRunTime_NET()`，继承 `IDisposable`。
- `m_pPositionFixArith` 初始化表达式逐字保留 `new MvdAlgorithm(Convert.ToUInt32(MVD_ALG_ALIGN_TOOL_TYPES.MVD_ALG_ALIGN_TOOL_POSITION_FIX))`。
- native 变换队员实现 `IMvdAlgorithm` 后，通过 `CPositionFixTool.PositionFixArith` 注入即可替换默认占位。
- 默认 `MvdAlgorithm.MVD_Algorithm_Process_NET` 抛 `NotImplementedException`——本工程**不实现变换、不静态写死**。

## 依赖类型清单

本工程自包含，不引用其它工程（保证只编自己工程即可通过）。依赖类型全部位于本目录 `Dependencies/`：

| 类型 | 来源 | 说明 |
|---|---|---|
| `MVD_POINT_F` / `MVD_SIZE_I` / `MVD_SHAPE_TYPE` / `MVD_BOX_F` / `MVD_ANNULUS_F` / `MVD_ARC_F` / `MVD_POLYGON_F` / `MVD_ERROR_CODE` / `MVD_MODULE_TYPE` / `MvdException` | 本仓 `framework/SunEyeVision.VisionSdk/MVDCore.Net/VisionDesigner/` 原厂反编译逐字拷贝 | 仅把源命名空间 `SunEyeVision.VisionSdk` 还原为原厂 `VisionDesigner`；字段名/枚举值未改；各文件 using 统一提到 `BaseTypes.cs` 顶部（避免 CS1529） |
| `MVDALIGN_POINT_FIX_INPUT/OUTPUT`、`MVDALIGN_BOX_FIX_INPUT/OUTPUT`、`MVDALIGN_ANNULUS_FIX_INPUT/OUTPUT`、`MVDALIGN_ARC_FIX_INPUT/OUTPUT`、`MVDALIGN_POLYGON_FIX_INPUT/OUTPUT` | 从原厂调用点字段赋值反推（`decompiled.cs:431-452/458-480/491-522/531-559/565-586`） | 字段顺序按赋值顺序推断：`basis_init → basis_run → run_img_size → fixture_mode → 形状`；OUTPUT 为 `out_* + status`；标 `[StructLayout(LayoutKind.Sequential)]` |
| `MVD_ALGORITHM_PROCESS_TYPES` / `MVD_ALGORITHM_TOOL_TYPES` | 从调用点枚举成员名反推 | 成员名逐字一致；**数值为占位**，见停手补证项 |
| `CMvdShape` / `CMvdRectangleF` / `CMvdAnnularSectorF` / `CMvdPolygonF` / `CMvdCircleF` / `CMvdPointSetF` | 从调用点读写成员反推 | `ShapeType/Angle/CenterX/CenterY/Width/Height/Center/InnerRadius/OuterRadius/StartAngle/AngleRange/Radius/VertexNum/GetVertex/AddVertex/PointsNum/PointsList/AddPoint` 均逐字一致 |
| `IMvdAlgorithm` / `MvdAlgorithm` | 迁移任务要求的注入抽象 | 原厂 `MvdAlgorithm` 为具体类；此处保留类名与构造签名，改为实现接口 |

**命名空间**：5 个主类型及 MVDALIGN / 形状类 / 算法接口位于 `VisionDesigner.PositionFix`；
从原厂 SDK 拷贝的基础结构位于父命名空间 `VisionDesigner`（C# 子命名空间可直接解析父命名空间类型）。

**注意**：本文件的 `MVD_FIDUCIAL_POINT_F` 只有 4 个字段、两参构造 scale 默认 `0f`，
与 `MVDCore.Net` 中同名类型（含 `nReserved[6]`、scale 默认 `1f`）**不同**——这是原厂位置修正模块自带版本，照原厂本文件迁移，未合并。

## 编译验证

```bash
dotnet restore framework/SunEyeVision.PositionFix/SunEyeVision.PositionFix.csproj
dotnet build   framework/SunEyeVision.PositionFix/SunEyeVision.PositionFix.csproj --no-restore
```

结果：**0 警告 / 0 错误**（仅本工程，未跑全量）。工程声明 `AllowUnsafeBlocks=true`、`Nullable=disable`、
`ImplicitUsings=disable`、`NoWarn=$(NoWarn);$(SevPortedNoWarn)`；target `net10.0`。

## 停手补证项（接真库前必须核实，勿自行猜改）

1. **MVDALIGN_* 内存布局**：字段顺序、对齐、是否有保留字段均从赋值语句反推，未经原厂头文件/SDK 校验。
   `Marshal.SizeOf` / `PtrToStructure` 必须与 native 结构体完全一致，否则越界或读错值。
2. **算法枚举数值**：`MVD_ALG_ALIGN_PRC_*`（5 个）与 `MVD_ALG_ALIGN_TOOL_POSITION_FIX` 数值为占位（从 1 递增），
   原厂反编译产物只给成员名。需 native 队员用原厂常量表校正。
3. **native 变换实现**：默认 `MvdAlgorithm` 抛 `NotImplementedException`；未注入 `IMvdAlgorithm` 前 `Run()` 会抛异常，
   这是设计内的停手点，不要用本地仿射替代。
4. **CMvdShape 类族完整 API**：仅声明了调用点读写的成员；原厂形状类其余属性/方法不在反编译产物内，
   后续与框架形状体系对接时需另取证补齐。
5. **Polygon 输出缓冲释放**：原厂 `FixPolygon` 分配 `out_polygon.ptrVertexPoints`，`Dispose(bool)` 未释放该缓冲
   （见 `decompiled.cs:518` 与 589-650）。此处照原样保留，未"顺手修"；是否修正须另行取证并走变更。
6. **序列化 CAS 特性**：`[SecurityPermission]` 在 .NET 10 为 no-op（SYSLIB0003 已由 `SevPortedNoWarn` 抑制），
   照原厂保留；如需真正序列化语义（BinaryFormatter 已过时）另议。
7. **程序集特性**（原厂 12-28 行，含 .NET Framework 4.0 TargetFramework/CAS/GUID）未迁移——属构建元数据，
   与 net10.0 冲突，不影响 5 个类型的骨架语义。
8. **未加入 `SunEyeVision.slnx`**：按本次边界约束（只写本目录、不动 slnx），由主代理统一接入解决方案。
9. **同名类型冲突**：本工程类型在 `VisionDesigner.PositionFix` / `VisionDesigner`，本仓其它工程在
   `SunEyeVision.*`。后续同进程引用两个程序集时需在消费侧用别名消歧，勿改本工程类型名（铁律：逐字照原厂）。
