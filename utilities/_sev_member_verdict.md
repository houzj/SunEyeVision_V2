# SevModule / SevSolution 多出成员逐个判定（只读取证）

普查脚本：`utilities/_sev_member_census.py`，机读结果：`utilities/_sev_member_diff.json`。
精确差集（归一化 Vm→Sev 含名字中段与签名类型、剔除改名假多出后）：**引擎层多出 24（非队友汇总的 23）**，方案层多出 20；两侧缺失均为 0。
判定基准：注释自述不算证据；判定必须带原厂证据行号。

## 一、引擎层 SevModule 24 项

| 成员 | 种类 | 判定 | 原厂承担者 / 证据 |
|---|---|---|---|
| KeepLastResult | 属性 | 必要补位 | VmModule.KeepModuleLastResult(bool) VmModule.cs:4374 → ModuleManager.cs:1766 → 原生 IMVS_KeepModuleLastResult NativeMethods.cs:350 |
| ReportedResultOk | 属性 | 必要补位 | IMVS_REPORT_MODULE_STATUS_INFO.nModuleStatus ImvsSdkDefine.cs:2853；客户端 SetModuleState VmModule.cs:2958 |
| ExecuteModule | 方法 | 必要补位 | 原生模块 Process 导出：原生逆向/ImageSourceModule/README.md:63（CMyAlgorithmManager::Process @0x18000d820）；README.md:82 CurrentImagePath 参与 Process 分支 |
| ExportCustomData | 方法 | 必要补位* | UserData.cs:26 byte[] this[string key]；*注释"V440VarData 段名"无原厂证据（自述，全库 grep 无 V440） |
| ImportCustomData | 方法 | 必要补位 | 同上（UserData.cs:26，成对读写） |
| GetCustomData | 方法 | 必要补位 | UserData.cs:26 |
| OnModuleCreated | 方法 | 必要补位 | 工具参数对象构造建立默认值：BranchParam.cs:11（: CModuleParamBase）、:59（ctor(uint moduleID)） |
| OnParamChanged | 方法 | 必要补位 | 原生消费命令参数：原生逆向/GlobalVariableModule/functions/0x18001f8c0.c:1755（"AddVar" 命令比较） |
| OnBinaryParamChanged | 方法 | 必要补位 | 同上 0x18001f8c0.c:1755 |
| OnParamsRestored | 方法 | 必要补位 | 模块内变量表重建：原生逆向/GlobalVariableModule/functions/0x180048200.c:25（IMVS_VARIABLE 表元素） |
| IsTransientParam | 方法 | 必要补位* | 0x18001f8c0.c:1755（命令被原生消费）；*"不落盘"侧无行号证据，属部分自述 |
| HasBinaryParam | 方法 | 必要补位 | BranchParam.cs:59（参数对象建默认值） |
| SetBinaryParamDefault | 方法 | 必要补位 | 同上 BranchParam.cs:59 |
| TryGetParam | 方法 | 必要补位 | UserData.cs:26 |
| TryGetBinaryParam | 方法 | 必要补位 | UserData.cs:26 |
| SetParamValue | 方法 | 必要补位 | UserData.cs:26（写）；修改标记 → VmSolution.IsSolModifyInfo VmSolution.cs:2570 / IMVS_GetSolModifyInfo NativeMethods.cs:410 |
| SetBinaryParamValue | 方法 | 必要补位 | 同上 |
| SetRuntimeParamValue | 方法 | 必要补位 | 运行态参数由原生执行中更新（CurrentImagePath）：原生逆向/ImageSourceModule/README.md:82-84 |
| SetRuntimeBinaryParamValue | 方法 | 必要补位* | 随 SetRuntimeParamValue 同语义（README.md:82）；二进制侧无独立原厂行号 |
| RemoveParam | 方法 | 必要补位 | VmModule.cs:99（UserData[KeyName]=null 即删除该 key） |
| PublishOutputValue | 方法 | 必要补位 | 原生 VM_M_SetString 原生逆向/ModuleFrame/03275_180131100_VM_M_SetString.c:4；字段按需建 ModuleFrame/02743_1800f9c80_FUN_1800f9c80.c |
| PublishStringOutputValue | 方法 | 必要补位 | 同上（VM_M_SetString 链） |
| ImportModelData | 方法 | 必要补位 | ModuleManager.cs:1127 IMVS_ImportModuleDataEx / NativeMethods.cs:365 |
| ValidateImageInputIntegrity | 方法 | 必要补位 | 工具反编译/ToolPackages/Measurement-C2CMeasure/native/1800080c0_FUN_1800080c0.c:154（return -0x1ffffcec = 0xE0000314） |

## 二、方案层 SevSolution 20 项

| 成员 | 种类 | 判定 | 原厂承担者 / 证据 |
|---|---|---|---|
| IsModified | 属性 | 必要补位 | VmSolution.IsSolModifyInfo VmSolution.cs:2570、IVmSolution.IsSolutionModified :599、IMVS_GetSolModifyInfo NativeMethods.cs:410 |
| MarkModified | 方法 | 必要补位* | 读侧 :2570/:410；*原厂置位方为服务端原生，无行号（部分自述） |
| ClearModified | 方法 | 必要补位 | 同上（保存/加载清零，读侧 :2570） |
| CreateModule(uint,IMVS_MODULE_INFO) | 方法 | 必要补位 | ModuleManager.cs:162 IMVS_AddOneModule / NativeMethods.cs:104 |
| CreateModuleByType | 方法 | 必要补位 | VmModuleSet.CreateModuleToolRe VmModuleSet.cs:749（按目录名 LoadModuleDLL） |
| DeleteModule | 方法 | 必要补位 | 原生 CTopoDataMgr::DeleteModule：原生逆向/ModuleFrame/03024_18010ad10_FUN_18010ad10.c:65 |
| EnsureGlobalModule | 方法 | 必要补位 | VmModuleSet.cs:1538-1547（AddContainerRelateModule 服务端派 ID + CreateModuleToolRe） |
| EnsureGlobalVariableModule | 方法 | 必要补位 | 同上（:1547 CreateModuleToolRe("GlobalVariableModule")） |
| GetModule(uint) | 方法 | 必要补位 | VmModuleSet.GetModuleByID VmModuleSet.cs:907 |
| ImportModules | 方法 | 必要补位 | ModuleManager.cs:1127 IMVS_ImportModuleDataEx / NativeMethods.cs:368 |
| IsProcedureRunning | 方法 | 必要补位 | 原生忙碌错误 0xE0000300：analysis/framework-independent-review/round14-20261022/native/1800dd030.c:15,49 |
| NextProcedureId | 方法 | 必要补位* | 流程段上界 VmSolution.cs:3827（nProcessID==10999）；ID 由服务端分配 NativeMethods.cs:104；*"最小空闲"策略无行号证据（部分自述） |
| NextGroupId | 方法 | **证据不足** | 组 ID 区间 21000–21999 与分配策略无原厂行号；仅 VmSolution.cs:4597 nGroupNewId 间接证明组 ID 服务端分配 |
| NextNameIn | 方法 | **证据不足** | 服务端命名序号生成逻辑在反编译源中未找到行号证据 |
| AutoSaveSolState | 属性 | 必要补位 | SolutionManager.Get/SetAutoSaveSolState SolutionManager.cs:701/:718、NativeMethods.cs:443/:446 |
| ProcedureReentrantEnable | 属性 | 必要补位 | ProcedureRunData.cs:81 IsProcesMulti → :198 → IMVS_SetProcedureReentrant NativeMethods.cs:611 |
| ProcedureReentrantNum | 属性 | 必要补位 | ProcedureRunData.cs:98 ProcessMutiNum → NativeMethods.cs:611 |
| ProcedureRunPolicy | 属性 | 必要补位 | ProcedureRunData.cs:151 ProcRunPolicy → IMVS_Set/GetProcedureRunPolicy NativeMethods.cs:227/:230 |
| ModuleResultBufferEnable | 属性 | 必要补位 | ProcedureRunData.cs:199/:218 → VmSolution.SetModuleResultBuffer VmSolution.cs:2801、GetModuleResultBuffer :2819、NativeMethods.cs:605/:608 |
| ModuleResultBufferNum | 属性 | 必要补位 | 同上 |

## 统计
- 引擎层 24：必要补位 24 / 应删 0 / 应标注 0 / 证据不足 0（带 * 的 5 项含部分自述成分：ExportCustomData 段名、IsTransientParam 不落盘侧、SetRuntimeBinaryParamValue、NextProcedureId 最小空闲——已逐项标明）
- 方案层 20：必要补位 18 / 证据不足 2（NextGroupId、NextNameIn）
- **应删清单：空**（44 项中无一项为"纯自研应删"）

## 假多出剔除（改名同语义，不计入）
GetSevIO*Value 全家族（≈18 个，对应 GetVmIO*Value）、GetIOByName/GetOutputIOByName/GetImageByteData/GetPixelImageByteData/AnalysisIOInfo/CreateToModuleSet/GetFrontToCurParamItems/Paste/PasteFinish/RemoveIo/GetSevIORangeImageValue×2、ImportFile/LoadGroup/GetAllProcedureObjects 等，均在归一化后与原厂签名精确匹配。

## 遗留补证建议
1. NextGroupId / NextNameIn：需在原生逆向（PlatformManager/ModuleProxy）补服务端 ID 段与命名生成的行号证据，或降级为自研标注。
2. "V440VarData" 段名：全证据库（含原生伪代码、文档证据）grep 无命中，若保留该实现需换证据或改名。
3. "最小空闲 ID / 删后复用"策略（实机取证 6.9–6.13）：证据库内未定位到该实机记录，属自述。
