# SunEyeVision.PositionFix.Native —— 原厂五种 FIX 算法 native 层迁移

> 迁移对象：`MVDPositionFixCpp.dll` 的 5 种形状变换 wrapper（原厂 54 函数伪代码包）。
> 铁律：照原厂函数体迁移，不改名、不等价简化、不压改设计；无证据标停手补证，不自己设计变换公式。
> 边界：仅写本目录，不改 slnx，不改 P1 的 `framework/SunEyeVision.PositionFix/`。

## 一、函数辨认证据表（54 个函数 → 5 种 FIX）

54 个伪代码中，只有 5 个函数调用 `MVD_Algorithm_Process` 并构造输出形状，即 5 种 FIX 本体；其余为
工厂/销毁、接口 vtable 转发、形状 Create/Destroy thunk、CRT。`CreatePositionFixToolInstance`
（`0x180001000`）是对外工厂。`cmd` 常数与输出形状工厂是辨认的**决定性证据**，并与原厂 .NET
侧 `MVD_ALGORITHM_PROCESS_TYPES` 真值交叉核对（见下）。

| 函数地址 | 函数体行数 | 决定性证据（原厂函数体内） | cmd | 对应 FIX | .NET 命令枚举（交叉核对） |
|---|---|---|---|---|---|
| `0x1800020b0` | 132 | `:96 MVD_Algorithm_Process(...,4,...)`；`:117 CreateRectangleInstance` | 4 | **BOX_FIX** | `MVD_ALG_ALIGN_PRC_BOX_FIX=4` |
| `0x180002870` | 149 | `:111 MVD_Algorithm_Process(...,5,...)`；`:109-110 local_154=0, local_150=0x43b40000(=360f)`；`:135 CreateCircleInstance` | 5 | **ARC_FIX**（整圆） | `MVD_ALG_ALIGN_PRC_ARC_FIX=5` |
| `0x180002470` | 143 | `:104 MVD_Algorithm_Process(...,6,...)`；`:127-129 CreateAnnularSectorInstance` | 6 | **ANNULUS_FIX** | `MVD_ALG_ALIGN_PRC_ANNULUS_FIX=6` |
| `0x180003040` | 196 | `:133 MVD_Algorithm_Process(...,7,...)`；`:163-175 CreatePolygonInstance + AddVertex` | 7 | **POLYGON_FIX** | `MVD_ALG_ALIGN_PRC_POLYGON_FIX=7` |
| `0x180002c70` | 143 | `:108 MVD_Algorithm_Process(...,10,...)`；`:132 PointSet.AddPoint(0xffffffff)` | 10 | **POINT_FIX** | `MVD_ALG_ALIGN_PRC_POINT_FIX=10` |

cmd 真值来源：`.tmp/red-retry/MVD_Algorithm.Net/MVD_Algorithm.Net.decompiled.cs:959-970`
（原厂 DLL 反编译枚举），五个调用点传入常数逐一对应，无歧义。
FIX 类型与输入/输出形状字段语义来源：`MVDPositionFix.Net.decompiled.cs` 的
`FixBox:428-453 / FixAnnularSector:455-481 / FixPolygon:483-526 / FixPointSet:528-560 / FixCircle:562-587`。

## 二、迁移清单（5 种算法 → C# 文件）

| FIX | C# 类 | 原厂地址 | 实现的接口 |
|---|---|---|---|
| BOX | `BoxFixAlgorithm` | `0x1800020b0` | `IMvdPositionFixAlgorithm` |
| ARC | `ArcFixAlgorithm` | `0x180002870` | `IMvdPositionFixAlgorithm` |
| ANNULUS | `AnnulusFixAlgorithm` | `0x180002470` | `IMvdPositionFixAlgorithm` |
| POLYGON | `PolygonFixAlgorithm` | `0x180003040` | `IMvdPositionFixAlgorithm` |
| POINT | `PointFixAlgorithm` | `0x180002c70` | `IMvdPositionFixAlgorithm` |

- `IMvdPositionFixAlgorithm`（`Public/`）：对应原厂 `MVD_Algorithm_Process_NET` / `GetAlgorithmRunTime_NET`，
  五种命令 + 统一调度器 `PositionFixAlgorithmSet` 均实现它，供 P1 一次性注入替换 `MvdAlgorithm` 占位。
- `PositionFixWrapperBase`（`Algorithms/`）：迁移 5 个 wrapper 的公共收尾（Process 调用 + 非 0 抛异常 +
  异常子码 7/3/4），各派生类保留完整 INPUT 装配段与 OUTPUT 造形状段。
- `Interop/NativeStructs.cs`：5 组 INPUT/OUTPUT + 基础结构，按**原厂结构声明顺序**
  （`basis_init → basis_run → shape_init → run_img_size → fixture_mode`）。
- `Kernel/`：变换内核接缝与真实 DLL 转发实现。
- 每个函数/类注释均标注原厂地址（如 `// 原厂 0x180002870`）。

### 与 P1 注入契约的衔接

P1 的 `CPositionFixTool.PositionFixArith` 为 `IMvdAlgorithm` 类型（`MVDPositionFix.Net.cs:298-309`），
其签名与 `IMvdPositionFixAlgorithm` 一致。注入方式（本工程不改 P1 文件）：
`tool.PositionFixArith = new PositionFixAlgorithmSet(new MvdAlgorithmDllKernel());`
注意 P1 的 `IMvdAlgorithm` 与本接口是**两个同签名类型**，注入时需 P1 侧加一层适配或统一接口引用——
此项留待主控协调（见停手补证项）。

## 三、停手补证项（EVIDENCE GAP —— 严禁臆造）

1. **变换数学本体缺失（最高优先级）**：5 个 wrapper 的 `MVD_Algorithm_Process` 调用点之前只有
   INPUT 字段装配，函数体内**没有** atan2/cos/sin/缩放/仿射运算，也**没有**对 `fixture_mode`
   的分支判断（mode 仅作为字段透传进 INPUT）。真正的位姿→形状变换在 `MVD_Algorithm.dll` 内，
   本次证据包**只有 P/Invoke 声明**（`MVD_Algorithm.Net.decompiled.cs:701`），没有可照搬函数体。
   故内核以 `IPositionFixKernel` 抽象：默认 `MvdAlgorithmDllKernel` 转发到真实 DLL；
   **本工程未自行实现任何变换公式**，也未把本仓 `ImageFixtureAlgorithm` 的 HVA/HVAS 仿射
   （`结论.md:47` 口径）冒充原厂位置修正公式。
2. **6 档 fixture_mode 的分支语义**：原厂 wrapper 函数体里对 mode **无判断**，只有透传。
   6 档枚举已按原厂迁移（`MvdPosFixMode` 1..6），但每档具体启用哪些自由度由 DLL 内算法决定，
   无证据 → 停手补证，不设计分支逻辑。
3. **INPUT 结构字段顺序差异**：P1 `FixInteropTypes.cs` 按调用点赋值顺序推断为
   `basis_init, basis_run, run_img_size, fixture_mode, shape_init`；原厂结构声明是
   `basis_init, basis_run, shape_init, run_img_size, fixture_mode`。Sequential 布局下内存偏移不同。
   本工程采用原厂声明顺序；**跨队需统一**，否则 P1 的 Marshal 布局与真库不一致（不改 P1 文件）。
4. **命令枚举真值 vs P1 占位值**：P1 同名枚举为占位值（POINT=1,BOX=2,ANNULUS=3,POLYGON=4,ARC=5），
   与真值（BOX=4,ARC=5,ANNULUS=6,POLYGON=7,POINT=10）冲突；本工程 `MvdProcessType` 用真值。
   P1 侧需同步，否则命令号分派错位。
5. **输出点数组内存所有权**：POLYGON 的 `ptrVertexPoints` / POINT 逐点结果由谁释放、
   是否与 `MvdAlgorithm` 共享堆，无法从函数体确定 → 停手补证。
6. **异常子码语义**：`local_1c=7 / local_3c=4 / local_1c=3` 仅按原厂数值保留（`MvdPositionFixException.RawCode`），
   其对应 `IMVDException` 的文案/错误码映射（`FUN_180001110`）未逐字取证。
7. **其余 49 个函数**：为 vtable 转发 / 形状 Create-Destroy thunk / CRT，不属算法本体，未迁移。

## 四、编译

仅编本工程：`dotnet build framework/SunEyeVision.PositionFix.Native/SunEyeVision.PositionFix.Native.csproj`
结果：0 错误 / 0 警告（自包含，不引用 P1，不触碰 slnx）。
