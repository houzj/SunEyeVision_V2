# ImageSourceModule 原生执行语义证据（本地反编译）

## 为什么有这个目录

图像源「执行时取哪张图 / 勾选集合 / 自动切换」这一层，原厂由原生模块
`ImageSourceModule.dll` 承担。此前仓库里只有界面侧的 `ImageListPanelBase`
（`SelectExecutePic` 等参数命令的调用方），**没有实现侧的任何一个字节**，
所以这部分只能靠推测补写，才出现了「点缩略图跳到别的图」这类偏差。

本目录是对该模块做的完整本地反编译，用于后续逐行对照，不再凭印象实现。

## 来源与身份

| 项 | 值 |
|---|---|
| 原生目标 | `C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64\Collection\ImageSourceModule\ImageSourceModule.dll` |
| 原生 SHA256 | `f88a455061f3ae2d5e2ef157e7b3caafd94a2b95c39b5bba096802e405ebc6c8` |
| 原生架构 | x86_64 PE（PDB 未随包，Ghidra 以 `FUN_*` 命名，少数 RTTI 名保留） |
| 反编译工具 | REA MCP（内部 Ghidra 12.1.4） |
| 托管目标 | 同目录 `ImageSourceModuleCs.dll` |
| 托管反编译工具 | `ilspycmd` 11.2.0.10050（`C:\Users\Administrator\.dotnet\tools\ilspycmd.cmd`） |
| 参数页控件 | `ImageSourceModuleControl.dll`，既有反编译在 `legacy/docs/07-工具逆向/decompiled/ModuleControls/ImageSourceModuleControl/` |

## 产出清单

| 路径 | 内容 | 规模 |
|---|---|---|
| `functions/` + `decompile-index.json` | 原生全量函数伪代码（地址命名，含函数边界与 SHA256） | 1049 个函数中 860 个有函数体，189 个为外部导入；约 9 MB |
| `managed/ImageSourceModuleCs.decompiled.cs` | 托管参数类与模型序列化 | 845 行 |

## 复现 / 续跑（大文件分批与时限）

单次全量耗时与函数数相关。需要更长时限或分批时：

```powershell
# REA 服务端读取的每函数反编译时限（秒），默认较短；大批量时调大
$env:REA_GHIDRA_DECOMPILE_TIMEOUT_SECONDS = "1800"
```

```text
# 分批：先跑一批，remaining > 0 时用 resume:true 继续，目录必须与首次一致
decompile_all(output_directory = "...\ImageSourceModule", layout = "address", limit = 300)
decompile_all(output_directory = "...\ImageSourceModule", layout = "address", limit = 300, resume = true)
```

`decompile-index.json` 记录每个函数的地址、名称、状态与文件 SHA256；
`decompile-journal.jsonl` 是续跑依据，不要删除。

## 已取得的实现级证据

原生函数名来自 RTTI，地址与行号为本次伪代码实测。

### 1. 勾选集合的增删：`CMyAlgorithmManager::SetParam` @ `0x1800145f0`

| 参数命令 | 伪代码位置 | 行为 |
|---|---|---|
| `SelectExecutePic` | `functions/0x1800145f0.c:787` | 把路径加入执行列表（`this+0x24870` 起，元素 0x310 字节），按元素内 `+0x30c` 的值做有序插入（`0x1800161d3` 段） |
| `CancelExecutePic` | `functions/0x1800145f0.c:847` | 从执行列表移除该路径 |
| `DelAllExecutePic` | `functions/0x1800145f0.c:849` | 清空执行列表并把索引 `this+0x24878` 置 `-1` |

结论：**勾选集合是模块自己维护的有序列表 + 一个当前索引**，不是「每次执行按执行次数取模」。

### 2. 执行取图：`CMyAlgorithmManager::Process` @ `0x18000d820`

| 分支 | 伪代码位置 | 行为 |
|---|---|---|
| `ExecuteType == 1` | `functions/0x18000d820.c:1096`、`:1187` | 走非勾选模式；`:1211` 通过 vtable `GetParam("CurrentImagePath")` 直接取当前图，**不复用执行列表、不做自增** |
| `ExecuteType == 2` | `functions/0x18000d820.c:1132`、`:1307` | 走勾选模式；从执行列表 `this+0x24870` 取 `this+0x24878` 索引项（`:1141`、`:1384`） |
| `AutoPlay` | `functions/0x180012770.c:201`（GetParam） | 读取落在 `this+0xa4`；在 `Process` 中以 5 字节比较（`this+0xa4` 与常量表）参与分支判断 |

### 3. 界面侧调用约定（迁移件，逐行一致）

`legacy/docs/07-工具逆向/decompiled/WpfControls/VMControls.WPF/ImageListPanelBase.cs`

- `:1314-1336`：点缩略图 → `flag(AutoPlay) ? list[num-1] : list[num]` 写入 `CurrentImagePath` → `RunCheck` → `Run`
- `:1611-1625`：勾选/取消勾选 → `SelectExecutePic` / `CancelExecutePic`
- `:1640-1655`：勾选集合回读 → `GetAllExecutePic`
- `:1685-1730`：`AutoPlay` 为真时把 `CurrentImagePath` 置为列表末项（刷新列表时）

## 仍未证实、暂不实现的部分

1. `AutoPlay` 与界面「写前一张」的配合点：`Process` 的 `ExecuteType==1` 分支直接读 `CurrentImagePath`，
   未见自增；界面却在 `AutoPlay` 为真时写前一张。二者如何衔接（是否另有线程推进
   `CurrentImagePath` / 由 `ThridImageThreadProcess` 负责）尚未在伪代码中闭环。
2. `ExecuteType` 的取值来源与默认值（`GetParam` 分支返回 `this+0x25ad0`），需与
   `ImageSourceModuleAlgorithm.xml` 声明核对后再落实现。

上述两项在证实前不得改代码；本条即本目录存在的原因。
