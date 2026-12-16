# 取证-K1-共享内存命名 key（`+0x104 = param_2`）最终语义

- 取证对象：`C:\Program Files\VisionMaster4.4.0\Applications\ModuleProxy\x64\ModuleFrame.dll`（SHA256 `7e3d66eb…58ccb`，同 R2）
- 反编译语料：`C:\Users\Administrator\AppData\Local\Temp\r2-mf-full-b1\functions\`，本文行号均为 `0x<地址>.c:<行>`（Ghidra 12.1.4 伪码，非原始源码）
- 阶段：**只取证，不改代码**。凡未取到逐字指令者标「停手补证」，禁止推测。

---

## 结论速览（先给答案）

1. **`param_2` 的最终语义 = 模块 ID（普通路径）/ 虚拟模块 ID（自定义输出路径），绝不是执行号、不是 chunk 索引、不是固定项索引。**
2. **图像名第 5 段（`+0x104`）与执行号（头 `+0x50`）是两个不同的值**：前者是模块 ID（写进名字），后者是执行号（只写头部 `+0x50`，由另一条调用链 `WriteSharedMemCount`→`WriteExecuteCountInSharedMemory` 注入）。二者在同一条取证链里**同时出现且分别落位**（见 §2 `0x1800de9b0:46,49,51`），足以钉死不等同。
3. 客户端按**上游传入的完整名字字符串**精确匹配定位（`0x1800ef1c0:213-218` 逐字节比较），不靠"知道当前执行号"拼名字；执行号从头部 `+0x50` 读取做轮次校验。
4. **对本仓 `BuildName(moduleId,itemIndex,chunkIndex,executeCount)`：executeCount 段按原厂应删除/改写**——它不是 key，key 是模块 ID（`moduleId` 已承载）。删除方向成立（见 §4）；删除后完整 5 段字段一一映射仍标「待补证」。

---

## ① `param_2` 来源完整调用链（带 file:line）

### 1.1 终点：`+0x104 = param_2` 的赋值点

- `0x1800cb5b0.c:14` `void FUN_1800cb5b0(longlong param_1, int param_2)`
- `0x1800cb5b0.c:63` `local_res10[0] = param_2;`
- `0x1800cb5b0.c:81` `*(int *)(local_108 + 0x104) = local_res10[0];`
  → 新建的模块结果对象（`FUN_1800f4900` 构造，见 `0x1800cb5b0.c:75`）的 `+0x104` 被写为 `param_2`。
- 构造初值佐证：`0x1800f4900.c:89` `*(undefined4*)((longlong)param_1 + 0x104) = 0xffffffff;`（哨兵 -1）；同处 `:88` `*(undefined4*)(param_1+0x20)=DAT_1802a6688`（BufferNodeNum）。

另有虚表 thunk 复制同一本体：`0x1800cb2c0.c:2` `thunk_FUN_1800cb5b0`，`:62` `aiStackX_10[0]=param_2`、`:80` `*(int *)(lStack_108+0x104)=aiStackX_10[0]`——证明该赋值是虚方法，外部经 vtable 传入的 `param_2` 同样落到 `+0x104`。

### 1.2 直接调用方（4 处，全量 grep `FUN_1800cb5b0`）

| 调用方 | 传参语句（逐字） | `param_2` 的直接来源 |
|---|---|---|
| `0x1800b4da0.c` | `:39 local_res10[0]=param_2;` `:40 FUN_1800cb5b0();` | 自身 `param_2`（虚方法，无静态调用者，见 §5） |
| `0x1800cb2e0.c` | `:53 local_res10[0]=param_2;` `:54 FUN_1800cb5b0();` | 自身 `param_2`（被 `0x1800b4fd0:40`、`0x1800b5190:40` 原样透传） |
| `0x1800cb2c0.c` | thunk 本体（非普通调用） | vtable 入口 `param_2` |
| `0x1800de9b0.c` | `:51 FUN_1800cb5b0(uVar7,puVar6[1]);` | **`puVar6[1] = FUN_18007c7f0()` = 虚拟模块 ID**（唯一可静态钉死语义的路径） |

透传节点（均只做 `local_res10[0]=param_2` 后原样下传，无任何算术变换）：
- `0x1800b4fd0.c:39-40`、`0x1800b5190.c:39-40` → `FUN_1800cb2e0()`。
- 三处以 `param_2` 作为 map<int,…> 的键（`:51 if (*(int*)(puVar13+4) < param_2)` 等），语义一致：**模块 ID 键**。

### 1.3 决定性证据链（`0x1800de9b0` → `0x1800dd010`）

`0x1800de9b0.c:39-51`（`FUN_1800de9b0(param_1)`，param_1 = `CProcedure`）：
```
:40  puVar6 = operator_new(0x10);              // 16 字节记录
:45  uVar7 = *(undefined8 *)(param_1 + 0x198); // 模块对象指针
:46  *puVar6 = *(undefined4 *)(param_1 + 0x50);// ← 执行号 写入记录 [0]
:47  *(undefined8 *)(puVar6 + 2) = uVar7;      // 模块指针 写入记录 [8]
:48  uVar4 = FUN_18007c7f0();                 // ← 虚拟模块 ID
:49  puVar6[1] = uVar4;                        // 虚拟模块 ID 写入记录 [4]
:50  uVar7 = FUN_18008e7e0(uVar7);
:51  FUN_1800cb5b0(uVar7, puVar6[1]);          // ← param_2 = 记录[4] = 虚拟模块 ID
```
**执行号在 `puVar6[0]`（`:46`），传给 cb5b0 的 `param_2` 是 `puVar6[1]`（`:49,:51`），二者是同一记录中不同槽位、不同函数产出——逐一证伪「param_2 = 执行号」。**

虚拟模块 ID 的产出函数：`0x18007c7f0.c`
- `:31-33` 锁 `DAT_1802b21b0`；`:37` 起值 `local_res8._0_4_ = 75000`（=0x12510）；`:110` 每次 `+1`；`:112` 上界 `< 0x13881`（=80001）扫描集合 `DAT_1802b21b8` 找未用 ID；
- `:128-129` 日志逐字：`"Can not find any available id for virtual module"` / `"CCustomOutputHandler::GenerateVirtualModuleId"`。
→ 返回值是**虚拟模块 ID**（分段 75000–80000），语义确凿为"模块标识"，与执行计数无关。

上层：`0x1800dd010.c:47` `local_98 = FUN_1800de9b0(param_1);`（日志 `0x1800dd010.c:174-175` 标识 `CProcedure::StartRun`）。

### 1.4 完整链（一行版）

```
CProcedure::StartRun (0x1800dd010:47)
 → FUN_1800de9b0 (0x1800de9b0:48 FUN_18007c7f0 生成虚拟模块ID → :49 puVar6[1] → :51)
 → FUN_1800cb5b0(uVar7, puVar6[1]) (0x1800cb5b0:63 → :81)
 → obj+0x104 = 虚拟模块ID
另：普通模块经 0x1800b4da0 / 0x1800cb2e0(←0x1800b4fd0/0x1800b5190) / thunk 0x1800cb2c0
    以 moduleId 作为 map 键原样透传 → 同一个 obj+0x104 = moduleId
```

---

## ② key（`+0x104`）与执行号（`+0x50`）的关系

### 2.1 名字构造处读 `+0x104`（`CSingleModuleRst::SaveImageAsSharedMemory` = `FUN_1800f96c0`）

- `0x1800f96c0.c:92` `local_108 = param_1;`（模块结果对象）
- `0x1800f96c0.c:241` `local_168 = CONCAT44(local_168._4_4_, *(undefined4 *)(local_108 + 0x104));`
- `0x1800f96c0.c:243` `_snprintf_s(local_88,0x40,0xffffffffffffffff,"{%d-%d-%d-%s-%d}");`
- `0x1800f96c0.c:248` `FUN_1800f9180(local_88,param_5,&local_138);` → 用该名字 `CreateFileMappingA`（名字→映射，见 R2 §2.4）。

**更正 R2 的一处表述**：R2 §2.2/§5 称"`_snprintf_s` 可变参数被省略、字段映射待补证"。但在本 DLL 的伪码里，5 个可变参数在 `0x1800f96c0.c:237-242` **有逐字准备语句**，并非完全省略：
```
:237  DVar10 = GetCurrentProcessId();                        // 进程 PID → 某 %d
:238  local_148 = SUB84(local_128,0);                        // local_128 = puVar19[9]（map 节点的图像槽计数字段，:183 与 *(int*)(local_108+0x100) 比较）
:239  local_158 = CONCAT44(local_158._4_4_,DVar10);          // PID 落入一个 vararg 槽
:240  local_160 = local_160 & 0xffffffff00000000;
:241  local_168 = CONCAT44(local_168._4_4_,*(undefined4*)(local_108+0x104)); // +0x104 落入最后一个 vararg 槽
:242  local_150 = pppppppuVar20;                             // 字符串指针（由 :94 FUN_180006300(&local_d0,param_3,…) 从 param_3 构造）
:243  _snprintf_s(...,"{%d-%d-%d-%s-%d}");
```
- 已可逐字确认的 3 个实参：**PID**（`:237/:239`）、**模块 ID `+0x104`**（`:241`，准备在最高偏移的最后一个 vararg 槽，与"第 5 段 = `+0x104`"的前提一致）、**字符串 `%s`**（`:242`，来自 `param_3` 名字串）。另一个 int 为图像槽计数 `local_128`（`:238`）。
- **全文检索确认：`FUN_1800f96c0` 内没有任何 `+ 0x50` 读取**——执行号未参与图像命名。

### 2.2 执行号独立写入头 `+0x50`（`WriteExecuteCountInSharedMemory` = `FUN_1800cee00`）

- `0x1800cee00.c:13` `void FUN_1800cee00(undefined8 param_1, LPCSTR param_2, int param_3)`，日志名 `:39` `"nExecuteCount=%d"` → `param_3` 即执行号。
- `0x1800cee00.c:88-90` 日志 `"Write execute count, shared memory name %s, %d->%d"`；`:94` `*(int*)((longlong)lpBaseAddress + 0x50) = param_3;`（头 `+0x50` = 执行号）。
- 上游 `CModuleRstCache::WriteSharedMemCount` = `FUN_1800cead0`：
  - `:55 FUN_1800cee00(param_1, plVar11, param_3);`（`plVar11` = 映射名，从 map `param_1+0x98` 按模块 ID 取出，`:46-54`）
  - `:134-136` 日志 `"Procedure %d write execute count %d, image size %d"` → `local_res10[0]`(模块/过程) + `param_3`(执行号)。
- 执行号源头：`0x1800dd010.c:79/:85`、`0x1800de510.c:92/:97` 均用 `*(int *)(param_1 + 0x50)`（CProcedure 字段），日志 `:97` `"executeCount=%d"` 直接对应。

### 2.3 钉死「不等同」的三条独立证据

1. **同链并存**：`0x1800de9b0` 中 `+0x50`（执行号，`:46`）与虚拟模块 ID（`:48-49`）同时存在，前者放记录 `[0]`、后者放 `[4]`，只有 `[4]` 传给 cb5b0（`:51`）→ `+0x104`。执行号连传都没传给命名链。
2. **写入位置不同**：`+0x104` 写到**名字字符串**（`0x1800f96c0:241-243`）；执行号写到**共享内存头 `+0x50`**（`0x1800cee00:94`）。二者物理落点不同。
3. **生命周期不同**：`+0x104` 在模块结果对象构造时置 -1（`0x1800f4900:89`）后固定为模块 ID，作为 map 键长期稳定；执行号随每轮递增（`0x1800de510` 每轮上报）。把递增执行号当稳定 map 键与取证到的 map 用法（`0x1800b4da0:51` 等按 `param_2` 查树）矛盾。

→ **定论：图像名第 5 段（`+0x104`）= 模块 ID / 虚拟模块 ID；执行号 = 头 `+0x50`。二者不等同，不能互相替代。**

---

## ③ 客户端定位机制（按名读取侧）

1. **客户端封装**：`CImageSharedMemInfo::CImageSharedMemInfo` = `FUN_1800f02f0`（`0x1800f02f0.c:15` `FUN_1800f02f0(LPCSTR param_1, LPCSTR param_2, longlong param_3)`）
   - `:53 *(longlong*)(param_1+0x28) = param_3 + 0x80;`（数据偏移 0x80）
   - `:54 lpName = param_2;` `:58 pvVar2 = OpenFileMappingA(0xf001f,0,lpName);`
   - `:77 MapViewOfFile(..., *(SIZE_T*)(param_1+0x28));`
   → 客户端**按传入的完整名字字符串** `OpenFileMapping`，自身不构造名字。

2. **按名字精确匹配复用**：`CSafePointerResultCache::SetImage` = `FUN_1800ef1c0`
   - `:79 local_f8 = param_7;`（上游传入的名字串）
   - `:190 pcVar7 = local_f8;`；`:207-218` 逐字节比较 `local_f8` 与各缓存条目 `local_128` 的名字（`:213 lVar21 = local_f8 - pcVar13;` + do-while 比较循环）；命中则复用、未命中才 `:258 FUN_1800f02f0(pcVar13, local_a0, uVar4)` 新建。
   → **定位靠名字字符串相等，不靠"推导当前执行号"。**

3. **执行号的角色**：客户端从映射头 `+0x50` 读执行号做轮次校验（本仓已移植：`MemoryHelper.cs:295-330 SevGetMemDataPtr` 读 `array[80]`，见 R2 §2.1；遗留文档 `结果缓存子系统原厂取证-20261203.html:104` `Object.GetDataSendFinishState(proID, executeCount)` 等到齐）。即：**名字定位 + 头部执行号验轮次**，执行号不进名字。

4. **避免读旧图**：名字稳定（含模块 ID），槽内容被后一轮同名映射覆盖/容量不足时 Realloc（`0x1800f96c0:273-283` `"Realloc shared memory, %llu -> %llu"`）；旧图通过与头部执行号不符被识别。R2 §2.3 已证 BufferNodeNum 控保留数量、无"执行号 mod BufferNodeNum"取模（本队复核：伪码中未见该取模指令，维持"停手补证/证伪"，不可据此自造规则）。

> **停手补证**：客户端名字串 `param_7`（`0x1800ef1c0:79`）的上游跨进程来源（由模块结果包携带）在本 DLL 内未完整追到；完整 5 段字段与实参的 1:1 序号映射（Ghidra 未逐一标注 vararg 槽序）需在汇编层或动态抓一次映射名确认。二者不影响 §2「key≠执行号」的定论。

---

## ④ 对 `BuildName` 的明确结论

对照本仓 `framework/SunEyeVision.ModuleFrame/Results/SevResultSharedMemory.cs:65-68`
`SevResultImg_{moduleId}_{itemIndex}_{chunkIndex}_{executeCount}`：

- **executeCount 段：应删除/改写，不保留。** 理由：原厂图像名 key 段 `+0x104` = 模块 ID（`0x1800cb5b0:81` ← `0x1800de9b0:51` ← 虚拟模块 ID `0x18007c7f0`；普通路径 = moduleId 透传），**不是执行号**（执行号只在头 `+0x50`，`0x1800cee00:94`）。模块 ID 已由 `moduleId` 段承载，再拼 executeCount 属语义错位。
- **不是改成"chunk 索引/固定项索引"**：取证显示 `+0x104` 是模块级 ID，非 chunk、非固定项；`itemIndex/chunkIndex` 两段是否对应原厂另两个 int（`0x1800f96c0:238` 的图像槽计数、`:237` PID）**待补证**，不可直接等价。
- **保留执行号的正确位置**：头部 `+0x50`（本仓 `SevResultSharedMemory.cs:194` 已写 `BitConverter.GetBytes(executeCount).CopyTo(header,80)`，与原厂一致，**这部分不要动**）；客户端靠头部执行号校验轮次。
- 落地建议（不在本次改动内）：删除名字里的 executeCount 段；按模块 ID 稳定复用同名映射；全局前缀、BufferNodeNum 范围（原厂 1–5）等按 R2 §4 另案对齐。

---

## ⑤ 停手补证清单（无逐字证据，禁止推测）

| 项 | 状态 | 下一步 |
|---|---|---|
| `{%d-%d-%d-%s-%d}` 5 段与 5 个实参的**序号级 1:1 映射**（哪段是 PID、哪段是 +0x104、哪段是图像槽计数） | 部分取证（已见 `:237-242` 准备语句，未标槽序） | 汇编层查 `_snprintf_s` 调用前的栈实参排布，或动态抓一次映射名字符串 |
| 普通模块路径 `0x1800b4da0` / `0x1800cb2e0` / thunk `0x1800cb2c0` 的 `param_2` 上层来源 | 停手补证（无静态调用者，虚方法/vtable 派发） | 追 vtable 安装点或经调试断在 cb5b0 取 `param_2`；现有 map 键用法强暗示为 moduleId，但无逐字赋值证据 |
| 客户端名字串 `param_7`（`0x1800ef1c0:79`）的跨进程上游来源 | 停手补证 | 追模块结果包携带 name 字段的序列化点（属结果传输范畴，另案） |
| "当前槽 = 执行号 mod BufferNodeNum"取模算式 | 证伪/停手补证 | 伪码未见该指令；不得自造（与 R2 §2.3、§5 一致） |
| 客户端头部执行号校验的逐字比较指令 | 部分取证（本仓 MemoryHelper 已移植，原厂客户端侧比较点未逐字取到） | 追 `CImageSharedMemInfo` 读方或 `GetDataSendFinishState` 的头部 `+0x50` 比较 |

---

### 附：证据可复现命令

```bash
FUNCTIONS="C:/Users/Administrator/AppData/Local/Temp/r2-mf-full-b1/functions"
# param_2 赋值点
grep -n "0x104" "$FUNCTIONS/0x1800cb5b0.c"          # :81
# 调用方
grep -rln "FUN_1800cb5b0" "$FUNCTIONS"/*.c           # b4da0/cb2e0/de9b0/cb2c0/cb5b0
# 决定性并存证据
sed -n '44,51p' "$FUNCTIONS/0x1800de9b0.c"           # :46 执行号 / :48-49 虚拟模块ID / :51 param_2
# 虚拟模块ID产出
sed -n '37p;110p;112p;128,129p' "$FUNCTIONS/0x18007c7f0.c"
# 名字构造（+0x104 入名）
sed -n '237,243p' "$FUNCTIONS/0x1800f96c0.c"
# 执行号写头
sed -n '88,94p' "$FUNCTIONS/0x1800cee00.c"           # :94
# 客户端按名定位
sed -n '213,218p;258p' "$FUNCTIONS/0x1800ef1c0.c"
```
