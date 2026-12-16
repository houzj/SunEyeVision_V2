# 取证-R2-ModuleFrame 共享内存协议（原厂函数体取证）

- 取证对象：`C:\Program Files\VisionMaster4.4.0\Applications\ModuleProxy\x64\ModuleFrame.dll`
  - SHA256：`7e3d66eb7bfec86c2b3ce937ecc2dc8c34f6a9f1da2b25b06cfc8dc0c7b58ccb`（2,933,248 B）
  - 关联 PDB（Ghidra 报告引用，未采纳为证据）：`ModuleFrame.pdb` GUID `087431c2-a357-4798-a6b9-a192cf5cb3c0` age 2
- 方法：REA CLI 6.8.0 + Ghidra 12.1.4 `decompile-all`，全量落盘 11,334 个函数伪码到临时目录 `C:\Users\Administrator\AppData\Local\Temp\r2-mf-full-b1\functions\`，`decompile-index.json` + `decompile-journal.jsonl` 完整，退出码 0（无 cleanup_incomplete）。
- 证据口径：伪码为 Ghidra 反编译输出，非原始源码；下文每条结论均给出**函数地址 + 逐字字符串常量 / 逐字指令**伪码原文摘录。`FUN_` 地址为 Ghidra 命名，带导出名的函数为 PE 导出符号。
- 阶段：**只取证，不改代码**。凡未取到函数体者明确标「停手补证」。

---

## 0. 关键更正：本仓注释引用的 `CShmFileMapping` / `CreateMapFile` / `WriteMapView` 在原厂 DLL 中不存在

逐字字符串检索 ModuleFrame.dll：

| 检索词 | 命中 |
|---|---|
| `CShmFileMapping` | **0** |
| `CreateMapFile` | **0** |
| `WriteMapView` | **0** |
| `ReadMapView` | **0** |

SevResultSharedMemory.cs:11-12 注释所称「服务端 `CShmFileMapping::CreateMapFile` / `WriteMapView`」在当前原厂 DLL 中**无对应符号**。原厂真实承担共享内存的类是：

- `CControlDelegate`：`WriteCacheToSharedMem`、`ReleaseSharedMemory`、`ExportModuleDataToSharedMem`、`ImportModuleDataFromSharedMem`、`SetImageBufferNodeNum`（均见字符串表）
- `CModuleRstCache`：`WriteSharedMemCount`、`WriteExecuteCountInSharedMemory`、`GetSharedMemHeaderSafeBaseAddr`
- `CSingleModuleRst`：`SaveImageAsSharedMemory`、`CreateThenMapShm`、`SetPointset`
- `CImageSharedMemInfo`：构造/析构（客户端侧 Open+Map 封装，字符串 `CImageSharedMemInfo::CImageSharedMemInfo`）

**结论**：重写对标对象应改为上述真实类名与函数体，不得再以 `CShmFileMapping::CreateMapFile/WriteMapView` 为依据。原厂没有这种命名。引用文献 `legacy/docs/collaboration/acceptance/结果缓存子系统原厂取证-20261203.html` §3.3/§8.2 的 `FUN_1800cee00`/`FUN_1800cf160` 与本次 DLL 地址完全吻合。

---

## 1. 共享内存类导出函数体证据表（17 项台账 + 2 项台账漏列）

台账 `ModuleFrame缺口台账-分类-20261215.tsv` 第 51-67 行列 17 项；PE 导出清单另含 `VM_M_SetBufferNodeNum`、`VM_M_SetImageBufferNodeNum` 两项（台账漏列）。全部 19 项函数体均已落盘取证。

| # | 导出名 | 地址（Ghidra） | 函数体 | 取证要点（逐字证据） |
|---|---|---|---|---|
| 1 | `VM_M_AllocateAlgMemory` | 0x1801334c0 | available | 日志 `VM_M_AllocateAlgMemory(hModule=0x%x, nSize=%u, nAlignment=%d)`；校验后调内部分配 |
| 2 | `VM_M_AllocateAlgMemory64` | 0x180133620 | available | 日志 `nSize=%llu`（64 位尺寸） |
| 3 | `VM_M_AllocateMemoryInPool` | 0x180135c90 | available | 日志 `VM_M_AllocateMemoryInPool(hModule=0x%x, nSize=%u, nAlignment=%d)`，内存池分配 |
| 4 | `VM_M_BatchReleaseProcedureDataSharedMemory` | 0x1801469a0 | available | 调 `FUN_1800587e0`（=`CControlDelegate::ReleaseSharedMemory`）；逐个流程释放 |
| 5 | `VM_M_EnableSharedMemGlobalPrefix` | 0x1801427d0 | available | `DAT_1802a66c0 = param_1`；日志 `Shared memory global preifx is %s`（`enabled`/`not enabled`，原文拼写 preifx） |
| 6 | `VM_M_ExportModuleDataToSharedMem` | 0x180144560 | available | `FUN_180065b80(&DAT_1802b22d0,param_1,param_2,param_3)`；日志 `(mem=%s, id=%s, size=%d)` |
| 7 | `VM_M_GetBufferNodeNum` | 0x180147170 | available | `*param_1 = DAT_1802a6688;` —— 读全局配置值 |
| 8 | `VM_M_ImportModuleDataFromSharedMem` | 0x180144750 | available | `FUN_180066d80(...)`；日志 `(dataLen=%d, id=%s, size=%d)` |
| 9 | `VM_M_RelaseSharedMemory` | 0x180144960 | available | `FUN_180067e30(&DAT_1802b22d0,param_1)`（原文拼写 Relase）；按内存名释放 |
| 10 | `VM_M_ReleaseAlgMemory` | 0x180133780 | available | 校验 `hModule/pData`，日志 `pData=0x%x` |
| 11 | `VM_M_ReleaseGroupDataSharedMemory` | 0x180133b70 | available | 调 `FUN_1800587e0` 释放组数据缓存共享内存 |
| 12 | `VM_M_ReleaseGroupDataSharedMemorySp` | 0x180133c80 | available | 同上（Sp 变体）；清空全局容器后调 `FUN_1800587e0` |
| 13 | `VM_M_ReleaseMemoryInPool` | 0x180135dd0 | available | 校验 `hModule/pData`，释放池内存 |
| 14 | `VM_M_ReleaseProcedureDataSharedMemory` | 0x180133e00 | available | 调 `FUN_1800587e0` 释放流程数据缓存 |
| 15 | `VM_M_ReleaseProcedureDataSharedMemorySp` | 0x180133f10 | available | 同上（Sp 变体） |
| 16 | `VM_M_ReleaseSolSharedMemory` | 0x1801338e0 | available | 清缓存后调 `FUN_1800587e0`；日志 `VM_M_ReleaseSolSharedMemory()` |
| 17 | `VM_M_ReleaseSolSharedMemorySp` | 0x1801339f0 | available | 逐字：`operator_delete__(DAT_1802b2398)`、`memset(&DAT_1802b2388,0,0x108)`、`FUN_18006e690(&DAT_1802b2338, ...)`、`_DAT_1802b2340=0`、`FUN_1800587e0()` |
| 18（台账漏列） | `VM_M_SetBufferNodeNum` | 0x180147090 | available | 逐字：`DAT_1802a6688 = param_1;` —— 写全局缓冲节点数 |
| 19（台账漏列） | `VM_M_SetImageBufferNodeNum` | 0x180147610 | available | 逐字日志 `VM_M_SetImageBufferNodeNum(nodeId=%d, num=%d)` → 转 `FUN_18006cc70` |

`CControlDelegate::ReleaseSharedMemory` = `FUN_1800587e0`（0x1800587e0）函数体逐字：对槽结构 `param_2`：`if (*(LPCVOID*)(param_2+10)!=0) UnmapViewOfFile(...)`；`if (*(HANDLE*)(param_2+8)!=0) CloseHandle(...)`；`*param_2=0`。日志 `Unmap view of file failed, sys error=%d` / `Close file mapping failed, sys error=%d`。即**释放 = 先 UnmapView 再 CloseHandle 再清零槽**。

---

## 2. 原厂共享内存协议完整还原

### 2.1 头部布局（128 字节）—— 写方与读方逐字互证

**写方 A：`CSingleModuleRst::SaveImageAsSharedMemory` = `FUN_1800f96c0`（0x1800f96c0）**，逐字指令：

```c
memcpy((void *)(puVar18[6] + 0x80),(void *)*local_f8,param_5);  // 数据体写在映射基址 +0x80
psVar5 = (size_t *)puVar18[6];
*psVar5 = param_5;                                   // [0..7]   数据长度
*(undefined1 *)(psVar5 + 1) = 0;                     // [8]      状态字节=0（可读）
*(undefined2 *)((longlong)psVar5 + 0xe) = 0x80;      // [14..15] 数据起始偏移 = 0x80 = 128
*plVar2 = puVar18[6] + 0x80;                          // 返回的写指针 = 基址 + 0x80
if ((ulonglong)puVar18[5] < param_5 + 0x80) { ... "Realloc shared memory, %llu -> %llu" ... }
```

**写方 B：`CModuleRstCache::WriteExecuteCountInSharedMemory` = `FUN_1800cee00`（0x1800cee00）**，逐字指令：

```c
hFileMappingObject = OpenFileMappingA(0xf001f,0,param_2);
pvVar5 = (LPVOID)FUN_1800cf160(param_1);             // GetSharedMemHeaderSafeBaseAddr
lpBaseAddress = MapViewOfFileEx(hFileMappingObject,0xf001f,0,0,0x80,pvVar5);  // 映射 0x80 字节
...FUN_180015b40(...,"[%s@%d] Write execute count, shared memory name %s, %d->%d",
                 "CModuleRstCache::WriteExecuteCountInSharedMemory",...,param_2,
                 *(undefined4 *)((longlong)lpBaseAddress + 0x50),uVar9);
*(int *)((longlong)lpBaseAddress + 0x50) = param_3;  // [80..83]=+0x50 写执行号
UnmapViewOfFile(lpBaseAddress); CloseHandle(hFileMappingObject);
```

**读方（本仓已从原厂移植）：`framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/MemoryHelper.cs:295-330` `SevGetMemDataPtr`** 逐字：

```csharp
long num = 128L; byte[] array = new byte[num];
intPtr2 = MapViewOfFile(intPtr, 4L, 0, 0, new IntPtr(num));
if (array[8] != 0) {...return IntPtr.Zero;}           // [8] 状态
long   num2 = BitConverter.ToInt64(array, 0);          // [0..7] 长度
short  num3 = BitConverter.ToInt16(array, 14);         // [14..15] 偏移
uint   num4 = BitConverter.ToUInt32(array, 80);        // [80..83] 执行号
intPtr2 = MapViewOfFile(intPtr, 4L, 0, 0, new IntPtr(num2 + num3));
executeCount = num4; memDataLen = num2;
return intPtr2 + num3;
```

| 偏移 | 字段 | 写方证据 | 读方证据 |
|---|---|---|---|
| 0x00–0x07 | 数据长度（8 字节） | `SaveImageAsSharedMemory *psVar5 = param_5` | `ToInt64(array,0)` |
| 0x08 | 状态（0=可读） | `*(psVar5+1)=0` | `if(array[8]!=0) fail` |
| 0x0E–0x0F | 数据起始偏移 int16 = **0x80 (128)** | `*(undefined2*)(base+0xe)=0x80` | `ToInt16(array,14)` |
| 0x50–0x53 | **执行号 int32** | `*(int*)(base+0x50)=param_3` | `ToUInt32(array,80)` |
| 0x80– | 数据体 | `memcpy(base+0x80, ...)` | `return base + num3` |

**定论**：头部确为 128 字节；执行号写在 **+0x50（十进制 80）**，不是"仅尾部追加"；数据偏移写在 **+0x0E（十进制 14）**，值=0x80。用户问题中的「128 字节？执行号偏移 0x50？数据偏移 0x0e？」——**三项全部证实**。注意 SevResultSharedMemory.cs:29 注释写的「[80..83] 执行号 uint32」正确对应 0x50。

`CModuleRstCache::GetSharedMemHeaderSafeBaseAddr` = `FUN_1800cf160`（0x1800cf160）逐字：`VirtualAlloc(NULL, *(uint*)(param_1+0xa8), 0x3000/*COMMIT|RESERVE*/, 4/*RW*/)` → `VirtualFree(lpAddress,0,0x8000/*RELEASE*/)` → 返回该地址，供 `MapViewOfFileEx(...,0x80,pvVar5)` 定址。**头部映射到"预占再释放"的固定地址，实现跨进程零拷贝**（日志 `Virtual alloc fail, page size = %d, err = %d`）。

### 2.2 命名规则

| 用途 | 原厂格式串（逐字） | 证据函数 | 全局前缀开关 |
|---|---|---|---|
| 点集（pointset） | `pointset-%d-%s-%d-%llu-%llu` 与 `Global\pointset-%d-%s-%d-%llu-%llu` | `CSingleModuleRst::SetPointset` = `FUN_1800f5210`（0x1800f5210） | `DAT_1802a66c0 == '\0'` 走不带 Global，否则带 `Global\` |
| 图像（image） | `{%d-%d-%d-%s-%d}` | `CSingleModuleRst::SaveImageAsSharedMemory` = `FUN_1800f96c0`（0x1800f96c0）第 243 行 `_snprintf_s(local_88,0x40,0xffffffffffffffff,"{%d-%d-%d-%s-%d}")` | 同上（见下） |
| 模块结果指针 | `ModuRstPointer_%p` / `ModuRstPackPointer_%p` | 字符串常量（见 §0 提取） | — |
| 流程数据 | `procedure-%d-data` | 字符串常量 | — |
| 方案数据缓存（写缓存） | 名称取自 `param_3+0x38`（Solution 对象携带 name），`FUN_1800dabb0` 生成 | `CControlDelegate::WriteCacheToSharedMem` = `FUN_180051de0`（0x180051de0） | — |

**关键对照**：原厂点集名 `pointset-%d-%s-%d-%llu-%llu` 中的 5 个字段为 `%d / %s / %d / %llu / %llu`（进程号 + 字符串 + 整数 + 两个 64 位），**不含"模块执行号"这一独立命名字段**；图像名 `{%d-%d-%d-%s-%d}`，含 3 个 int + 1 字符串 + 1 int。命名通过**槽位号/标识 + 前缀**定位当轮，而非把执行号编进名字。执行号只写在头部 `+0x50`。`_snprintf_s` 的可变参数在 Ghidra 伪码中被省略（只保留格式串），**字段到实参的逐一映射仍需补证**（见 §5）。

### 2.3 缓冲节点数（BufferNodeNum / 轮转槽）

1. **全局配置值 `DAT_1802a6688`**：
   - `VM_M_SetBufferNodeNum`（0x180147090）：`DAT_1802a6688 = param_1;`
   - `VM_M_GetBufferNodeNum`（0x180147170）：`*param_1 = DAT_1802a6688;`
   - 构造 `FUN_1800f4900`（0x1800f4900）：`*(undefined4*)(param_1+0x20) = DAT_1802a6688;` —— 新模块对象创建时从全局值初始化本模块的节点数；`*(int*)(param_1+0x104) = 0xffffffff`（图像槽当前索引哨兵）。
   - 配置来源：`ModuleProxyConfiguration.ini` 原文 `BufferNodeNum = 2`（注释 `# Number of image cache nodes,default = 1,range[1,5]`，逐字）。即**默认 2、范围 1–5**，不是本仓的 12。

2. **按模块覆盖 `VM_M_SetImageBufferNodeNum`**（0x180147610 → `FUN_18006cc70` 0x18006cc70）逐字：
   ```c
   _itoa(param_3,local_58,10);
   plVar4 = (longlong *)FUN_1800b6d40(&DAT_1802b3ad0,param_2);       // 按 nodeId 找模块
   if (plVar4 == 0) { ..."Can't find Module[%d]"...; return 0xe0000007; }
   iVar2 = (**(code **)(*plVar4 + 0x18))(plVar4,"BuffNodeNum",local_58,0x40);  // 写模块参数 "BuffNodeNum"
   ```
   **逐字 ini/param 键名 = `BuffNodeNum`**（不是 `BufferNodeNum`，也不是 `ImageBufferNodeNum`；后两者只出现在函数名/日志）。按模块把节点数写进该模块的 `BuffNodeNum` 参数（十进制字符串）。

3. **节点数读取与上限钳制**：`FUN_1800f0090`（0x1800f0090）逐字：`if (param_3 <= DAT_1802a6688) piVar7 = &DAT_1802a6688; iVar6 = *piVar7;` —— 请求的节点数与全局 `DAT_1802a6688` 取较小者，写入每个映射条目 `*(int*)(plVar10+3)=iVar6`。`FUN_1800f0200`（0x1800f0200）逐字：`uVar7 = DAT_1802a6688; ...; uVar7 = *(uint*)((longlong)local_res8+0x14);` —— 取条目保存的节点数。

4. **全局前缀 `DAT_1802a66c0`**：`VM_M_EnableSharedMemGlobalPrefix`（0x1801427d0）写该布尔；`CSingleModuleRst::SetPointset`（0x1800f5210）按它选择是否加 `Global\` 前缀。**双进程隔离靠 `Global\` 命名空间前缀开关，不靠在名字里拼执行号**。

> **停手补证**：`_snprintf_s("{%d-%d-%d-%s-%d}")` / `pointset-%d-%s-%d-%llu-%llu` 的**可变参数实参**、以及"当前槽 = 执行号 mod BufferNodeNum"的具体取模指令，Ghidra 伪码未还原实参列表（格式串保留、实参被省略）。上述 2.2/2.3 已证名字格式与节点数来源，但**「按执行号取模定位当轮槽位」这一算式本身尚未取到逐字指令 → 停手补证**，不可据此自造取模规则。

### 2.4 创建/写入/释放三段（原厂原语）

- **创建映射（CreateMapFile 等价）**：`CSingleModuleRst::CreateThenMapShm` 内联体 `FUN_1800f9180`（0x1800f9180）逐字：
  ```c
  lVar10 = (long long)(size*1.1) + 0x80;             // 容量 = 尺寸*1.1 + 128 头
  pvVar11 = CreateFileMappingA((HANDLE)-1, NULL, 4/*PAGE_READWRITE*/,
                               (DWORD)(lVar10>>32),(DWORD)lVar10, param_1/*name*/);
  *(HANDLE*)(*param_3+0x20) = pvVar11;
  ```
  日志 `Create file mapping failed, name=%s, sys error=%d`。注意容量按 **1.1 倍冗余 + 0x80 头**。
- **方案缓存写入（WriteMapView 等价）**：`CControlDelegate::WriteCacheToSharedMem`（0x180051de0）：`dwNumberOfBytesToMap = lVar15 + 0x10`，`lpName = param_3+0x38`，日志 `CreateFileMapping failed, name=%s, size=%d` / `MapViewOfFile failed` / `Write totally %lld bytes data to shared memory[%s]` / `Solution data size too big, exceed limit`（上限码 `0xe000001a`）。
- **客户端打开/映射**：`CImageSharedMemInfo::CImageSharedMemInfo` = `FUN_1800f02f0`（0x1800f02f0）逐字：`*(longlong*)(param_1+0x28)=param_3+0x80`（数据偏移 0x80）；`pvVar2 = OpenFileMappingA(0xf001f,0,lpName)`；`MapViewOfFile(handle,0xf001f,0,0,*(SIZE_T*)(param_1+0x28))`；日志 `Open shared memory %s, size = %d, err = %d` / `SHM_OpenMapping fail`。
- **释放（ReleaseSharedMemory）**：见 §1 `FUN_1800587e0` —— UnmapView + CloseHandle + 清零槽。

---

## 3. 本仓 `SevResultSharedMemory` 与原厂逐项差异

对照文件：`framework/SunEyeVision.ModuleFrame/Results/SevResultSharedMemory.cs`（下称"本仓"，行号以该文件为准）。

| # | 维度 | 原厂（证据） | 本仓实现 | 差异性质 |
|---|---|---|---|---|
| 1 | 缓冲节点数 | 默认 **2**（ini `BufferNodeNum=2`，范围 1–5），全局 `DAT_1802a6688`，按模块 `BuffNodeNum` 覆盖（§2.3） | `BufferNodeCount = 12`（:41），并称"默认加深到 12"（:21） | **设计分叉**：数值 12 超出原厂范围 1–5，无原厂依据 |
| 2 | 命名规则 | 图像 `{%d-%d-%d-%s-%d}`；点集 `pointset-%d-%s-%d-%llu-%llu`（§2.2），**不含执行号字段** | `SevResultImg_{moduleId}_{itemIndex}_{chunkIndex}_{executeCount}`（:65-68），**名字携带完整执行号** | **设计分叉**：原厂按槽/标识命名，本仓按执行号独立命名 |
| 3 | 定位当轮 | 执行号写头部 +0x50；名字按槽（+ `Global\` 前缀开关）（§2.1/2.3） | 每轮独立映射互不覆盖，`TrimModuleLocked` 按 `ExecuteCount` 排序保留最近 N 份（:164-185） | **设计分叉**：原厂 2 槽覆盖复用，本仓 N 份历史堆积 |
| 4 | 头部长度 | 0x80=128（`MapViewOfFileEx(...,0x80,...)`） | `HeaderLength=128`（:35） | 一致 ✔ |
| 5 | 数据偏移 | +0xE 写 0x80，数据在 +0x80 | `header[14..15]=128`（:193）、数据在 +128（:105/:141/:196） | 一致 ✔ |
| 6 | 执行号偏移 | +0x50 = 十进制 80（`*(int*)(base+0x50)=count`） | `BitConverter.GetBytes(executeCount).CopyTo(header,80)`（:194） | 一致 ✔ |
| 7 | 长度/状态 | +0 长度、+8 状态=0 | `GetBytes((long)data.Length)` 到 0（:191）、`header[8]=0`（:192） | 一致 ✔ |
| 8 | 映射容量 | `size*1.1 + 0x80`（`FUN_1800f9180`） | `total = 128 + data.Length`（:112），无 1.1 冗余 | 差异（容量策略未对标） |
| 9 | 复用语义 | 按名复用同名映射、容量不足 Realloc（`Realloc shared memory, %llu -> %llu`） | 同名且容量够则复用（:102-108），容量不足重建（:110）——**这一点方向一致** | 部分一致，但复用单位（槽 vs 执行号名）不同 |
| 10 | 全局前缀 | `Global\` 前缀开关 `DAT_1802a66c0`（§2.2/2.3） | **无全局前缀机制**，名字固定 `SevResultImg_` | 缺失原厂能力 |
| 11 | 类名/函数对标 | `CControlDelegate` / `CModuleRstCache` / `CSingleModuleRst`（§0） | 注释写 `CShmFileMapping::CreateMapFile/WriteMapView`（:11-12）——原厂不存在 | 引用错误，需更正 |
| 12 | 设置入口 | `VM_M_SetBufferNodeNum`（全局）+ `VM_M_SetImageBufferNodeNum`（按模块，写 `BuffNodeNum` 参数） | `SetBufferNodeCount(moduleId,count)` 字典（:44/:71-77），非模块参数 | 存储位置不同（字典 vs 模块参数 `BuffNodeNum`） |

**核心结论**：本仓"头部 128 字节 / 数据偏移 14 / 执行号偏移 80 / 长度 0 / 状态 8"逐字节与原厂写读双方吻合（差异 4-7），这部分**不是**分叉、无需改。**真正的分叉是 #1（12 vs 2）、#2（执行号命名 vs 槽命名）、#3（历史堆积 vs 覆盖复用）、#10（无 Global 前缀）、#8（容量策略）**。任务背景描述准确。

---

## 4. 按原厂形态重写的逐项建议（禁止等价重写）

> 以下为"若要按原厂形态迁移"的方向建议，**本次不改代码**。铁律：无函数体证据不自己设计；§2.3 标注停手补证的取模算式未拿到前，不得落实现。

1. **节点数默认值**：把 `BufferNodeCount` 从 12 改为**可配置项，默认 2、范围钳制 1–5**（ini `BufferNodeNum` 原文 + `FUN_1800f0090` 的"请求值与全局取较小者"逐字）。删除"默认加深到 12"的设计理由（:21/:39）——原厂无此设计。
2. **命名规则**：图像缓冲名改按原厂 `{%d-%d-%d-%s-%d}` 形态（字段实参待 §5 补证后确定），**去掉名字里的 `executeCount` 段**（:65-68）。执行号只写头部 +0x50（现已正确），客户端按头部执行号校验轮次，而非按名字区分。
3. **轮转/覆盖**：`TrimModuleLocked`（:164-185）的"按执行号保留最近 N 份"改为**固定 N=2（可配）槽位覆盖复用**——同名槽被下一轮覆盖，`UnmapViewOfFile`+`CloseHandle` 仅在容量不足或模块/方案清理时发生（对齐 `FUN_1800587e0`、`Realloc shared memory`）。槽位 = 执行号对节点数取模的算式**待补证**。
4. **全局前缀**：新增对标 `VM_M_EnableSharedMemGlobalPrefix` 的开关，命名时按开关加/不加 `Global\` 前缀（原厂 `DAT_1802a66c0` + 点集名逐字证据）。双进程隔离走命名空间前缀，不走执行号命名。
5. **按模块节点数存储**：`ModuleNodeCounts` 字典改为对标 `VM_M_SetImageBufferNodeNum` → 写模块参数 `BuffNodeNum`（十进制字符串，`FUN_18006cc70` 逐字），找不到模块返回 `0xe0000007`。
6. **容量策略**：映射尺寸改按 `size*1.1 + 0x80`（`FUN_1800f9180` 逐字），替代当前 `128 + data.Length`。
7. **头部布局**：保持不变（已逐字节吻合），仅把类注释里的 `CShmFileMapping::CreateMapFile/WriteMapView` 更正为 `CSingleModuleRst::SaveImageAsSharedMemory`/`CModuleRstCache::WriteExecuteCountInSharedMemory`（§0）。
8. **导出对标**：服务端如需暴露开关，补齐 `VM_M_SetBufferNodeNum`/`VM_M_GetBufferNodeNum`（全局值 `DAT_1802a6688`）、`VM_M_SetImageBufferNodeNum`（按模块）、`VM_M_EnableSharedMemGlobalPrefix`（前缀开关）四个入口的等价功能，地址/函数体见 §1。

---

## 5. 停手补证清单（未取到函数体/未取到逐字指令，禁止推测）

| 项 | 状态 | 说明 / 下一步 |
|---|---|---|
| `_snprintf_s("{%d-%d-%d-%s-%d}")` 的 5 个实参映射（图像名） | **停手补证** | 伪码保留格式串但省略可变参数；需在 Ghidra 反汇编层追 `local_88` 写入前的寄存器/栈实参，或动态抓一次映射名 |
| `pointset-%d-%s-%d-%llu-%llu` 的实参映射 | **停手补证** | 同上 |
| "当前槽 = 执行号 mod BufferNodeNum"取模算式 | **停手补证** | 只证实了名字格式、节点数来源、前缀开关；取模指令未逐字取到。不得自造取模规则 |
| `CControlDelegate::ExportModuleDataToSharedMem` / `ImportModuleDataFromSharedMem` 的底层 `FUN_180065b80`/`FUN_180066d80` 内部 | 部分取证 | 导出包装体已取到（§1），内部模块数据→共享内存的序列化细节未展开（属"方案/数据导出"范畴，可另案） |
| `VM_M_AllocateMemoryInPool` / `ReleaseMemoryInPool` 的内存池实现 | 部分取证 | 导出包装体与日志已取到，池分配算法（`FUN_180135c90` 内部委托）未展开 |
| `VM_M_ExportModuleDataToSharedMem` 的 `DAT_1802b22d0` 容器结构 | 停手补证 | 容器内部布局未取证 |

---

### 附：证据可复现命令

```bash
REA="C:/Users/Administrator/.workbuddy/binaries/node/versions/24.22.2/rea"
DLL="C:/Program Files/VisionMaster4.4.0/Applications/ModuleProxy/x64/ModuleFrame.dll"
"$REA" decompile-all "$DLL" --output <不存在的新目录> --provider ghidra --format json
# 索引：decompile-index.json（functions[].name/address/status/body）
# 函数体：<输出目录>/functions/0x<地址>.c
```

关键函数地址速查：`0x1800cee00` WriteExecuteCountInSharedMemory、`0x1800cf160` GetSharedMemHeaderSafeBaseAddr、`0x1800f96c0` SaveImageAsSharedMemory、`0x1800f9180` CreateThenMapShm、`0x1800f02f0` CImageSharedMemInfo 构造、`0x1800587e0` CControlDelegate::ReleaseSharedMemory、`0x180051de0` WriteCacheToSharedMem、`0x18006cc70` SetImageBufferNodeNum、`0x1800f5210` SetPointset、`0x1800f4900` 模块对象构造、`0x1800f0090`/`0x1800f0200` 节点数读写、`0x180147090`/`0x180147170`/`0x180147610`/`0x1801427d0` 四个 VM_M_ 开关。
