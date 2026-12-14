# PlatformSDKCS 强归一后剩余真实差异补证定性报告

任务来源：主对话委派「PlatformSDKCS 6 项真实差异补证归零」。
证据基线：`E:/逆向证据库/analysis/decompiled/VM.PlatformSDKCS.Audit/VM.PlatformSDKCS`（157 个反编译 .cs，平铺）；主线 `.workbuddy/audit_platformsdk_diff_report.md`（§2 唯一事实源配套判定）+ `docs/05-框架架构/2026/12/11/框架全层迁移举证清单矩阵-20261211-154200.html`（§2 表格 line 44「19→强归一后 6 真实」、§5 R7/R8/R9）。
本仓：`framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS`。
边界遵守：未改 tools/**、controls/**、Core/Sev.Core/**、host/**；未改任何产品代码（R7/R8/R9 修复为工作树既有改动，本报告只做补证）；证据产物仅写 `.tmp/`。

## 1. 口径与核对过程

1. 原始审计 `.workbuddy/audit_platformsdk_full.json`：151 同名文件，132 零差异，19 个 real_diff>0。
2. 用 `.workbuddy/strong_norm.py` 的强归一规则（折叠 C 前缀类型/VmException/SharedMemoryItem/品牌串）对 19 个文件重跑逐行 diff，脚本结果落 `.tmp/pf_strong_diff.json`、`.tmp/pf_strong_real.json`、`.tmp/pf_strong_real2.json`。
3. 脚本口径会把 P/Invoke→seam、新增方法等「结构性新增」统计算差异行数，故不作最终判定；逐项定性以 diff_report.md 的权威分组 + 原厂逐行核对为准（证据先行，每项写 file:line）。
4. 逐项到统一库核原厂源文件，做归一化逐行比对；对 R7/R8/R9 直接引用矩阵 §5 已裁决结论，不重复造证据。

## 2. 6 项逐项定性表

| # | 文件 | 强归一后剩余差异 | 原厂证据（file:line） | 本仓位置（file:line） | 结论 |
|---|---|---|---|---|---|
| 1 | InputItem.cs | 删除 `INPUT_TYPE_IMAGE3D` 与 `SetInputValue(RangeImageBaseData)` | 原厂 `VM.PlatformSDKCS.Audit/VM.PlatformSDKCS/InputItem.cs:32`（枚举）、`:448-485`（方法 14 个输入槽逐行） | `framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/InputItem.cs:33`、`451`（均已补回，git diff 43 行新增与原厂逐行一致） | **红→已修复（R7✅，引用裁决）** |
| 2 | CollectionManager.cs | 带复选框导出对话框显式 `NotImplementedException` | 原厂 `.../CollectionManager.cs:177-239`（依赖 starshipxac.Shell：`FileSaveDialog`/`FileDialogCheckBox`，且全仓无调用方，见 diff_report.md:50） | `framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/CollectionManager.cs:181-185`（保留签名+显式异常+裁决注释，无自造简化对话框） | **红→已裁决降级为绿\*（R8✅，产品形态不需要）** |
| 3 | ImvsSdkDefine.cs / MVD_ERROR_CODE.cs | 常量 `MVALG_STS_ERR_MVBOCR_PARAM_SSev_C_VALUE`（SVM 被批量改名破坏） | 原厂 `.../ImvsSdkDefine.cs:8355` 为 `MVALG_STS_ERR_MVBOCR_PARAM_SVM_C_VALUE = 269500461`，注释「SVM分类算法惩罚因子」 | `framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/ImvsSdkDefine.cs:8438-8439`、`framework/SunEyeVision.VisionSdk/MVDCore.Net/VisionDesigner/MVD_ERROR_CODE.cs:1126-1127`（均已改回 SVM，数值不变） | **红→已修复（R9✅，引用裁决）** |
| 4 | ImvsSdkDefine.cs（黄项） | 新增 `DataLength` / `SetSharedMemoryReference` / `IMVS_VARIABLE` 系列结构 | 原厂 `.../ModuleManager.cs:575-595`（`LargeObject`：`nUseRealData==2` 时 `MemoryAddress=strValue`/`MemoryPtr=pData`/`Size=nLen`）；`Apps.XmlParser.CapabilityAudit/Apps.XmlParser.Variable/VariableManager.cs:108`（`IMVS_VARIABLE_VALUE`）、`:124`（`IMVS_VARIABLE`）、`:1024-1033`（`GetAllVar` 按 `IMVS_VARIABLE[]` 连续字节解析） | `framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/ImvsSdkDefine.cs:989`（DataLength=>Size）、`:1125`（SetSharedMemoryReference，注释直引原厂 ModuleManager.cs:588-593）、`:1368`（IMVS_VARIABLE_PARAM_VALUE）、`:1917`（IMVS_VARIABLE_VALUE）、`:1940`（IMVS_VARIABLE） | **黄→绿\*（跨代/共享内存形态适配，原厂依据齐全）** |
| 5 | NativeMethods.cs | P/Invoke `DllImport` 声明整段改为托管 seam，opcode 差 2073 行（脚本最大项） | 原厂 `.../NativeMethods.cs:7-16`（`[DllImport(".\\iMVS-6000PlatformSDK.dll")]` 原生入口） | `framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/NativeMethods.cs:11-20`（FtpClient + seam 注释「原 DllImport…收敛为托管 seam」）、`:43-89` 等（逐条标注 C++ 函数号） | **绿\*（C++→C# 语义迁移，diff_report.md:31 已举证）** |
| 6 | 其余跨代绿\*组（ModuleManager/SolutionManager/GlobalModuleManager/RoiManager/RoiType/ServerSDKAPI/AssemblyResolveHelper） | 模式门控 / GetSolutionPath 加密码出参 / ByValArray 初始化 / 新增默认 ROI / 新枚举 / 进度入口 / 注册表→程序集目录 | 原厂 `.../SolutionManager.cs:731,738`（4 参 GetSolutionPath）；`.../GlobalModuleManager.cs`（`structure = default`）；`.../AssemblyResolveHelper.cs`（`GetRegistrykeyPath` 读 `AssemblyFoldersEx\VisionMaster`）；`.../ServerSDKAPI.cs`（无进度入口） | 本仓 `.../SolutionManager.cs:731,741`（7 参 out password）；`.../GlobalModuleManager.cs:13-17`（`new astModuleInfo[n]/nReserved[4]` + ByValArray 注释）；`.../RoiManager.cs:96-97,99`（linefind-fresh.sol 实机取证）；`.../RoiType.cs:18-19`（MATRIXCIRCLE=11/MULTIPLE=0x80，依 SevRoiCodec.cs:20-28）；`.../ServerSDKAPI.cs:291,301,311`（新增进度入口）；`.../AssemblyResolveHelper.cs`（`GetAssemblyDirectory` 取代注册表） | **绿\*（跨代适配/合理新增，逐项注释固化，diff_report.md:32-39 已举证）** |

## 3. 完整 19 文件分组（无遗漏核对）

依 diff_report.md §② 判定，强归一后 19 个差异文件收敛为：
- **绿（8，纯改名噪声）**：ProcessManager.cs、ParamItem.cs、CModuleParamBase.cs、ModuleResultManager.cs、ImageBaseData.cs、CModuleBase.cs、MatchOutline.cs、MvdSdkResultCommon.cs —— 仅类型/异常/常量改名（CVmObjectBase→CSevObjectBase、VmException→SevCoreException、SharedMemoryItemVM→Sev、COMM_DATA_SOURCE_VMSDK→SDK），逐行一致。
- **绿\*（跨代适配，含上表 #4/#5/#6）**：NativeMethods、ServerSDKAPI、ModuleManager、SolutionManager、GlobalModuleManager、RoiManager、RoiType、AssemblyResolveHelper + Transport/SevPlatformHost 新增文件。
- **黄→绿\***：ImvsSdkDefine.cs（上表 #4）。
- **红（3，均已处理）**：InputItem（R7 已修）、CollectionManager（R8 已裁决绿\*）、SSev→SVM（R9 已修）。

**结论：6 项真实差异全部定性归零——3 项红已修复/裁决，3 项悬空差异（黄+2 绿\*）证据补齐转绿\*。无新增真红，无未解释真实差异。**

## 4. 编译验证

`dotnet build framework/SunEyeVision.PlatformSDKCS/SunEyeVision.PlatformSDKCS.csproj -c Release --no-restore`
结果：**已成功生成，0 个警告，0 个错误**（用时 4.83s）。工作树既有 R7/R8/R9 修复均可编译。

## 5. 应入 R 台账清单

- **无需新增台账项**：3 项真红已在矩阵 §5 登记（R7/R8/R9）且已修复/裁决；其余均为绿/绿\*，不构成红项。
- **建议状态维护（交主对话定夺）**：R8 的修复方向原记为「按原厂补实现，或标注产品形态不需要并裁决」，现代码已选后者（显式抛异常 + 注释，依原厂依赖 starshipxac.Shell 且无调用方），建议将 R8 台账备注更新为「已裁决：产品形态不需要，绿\*降级」，避免后续重复开工。
- MVD_ERROR_CODE.cs 位于 `framework/SunEyeVision.VisionSdk/**`（团队边界外的既有改动），本报告仅引用其 `1126-1127` 行证据，未修改该文件。

## 6. 产物与边界声明

- 本报告：`.tmp/platformsdk_6diff_report.md`
- 分析脚本与中间 JSON：`.tmp/pf_strong_diff.py`/`.json`、`.tmp/pf_strong_real.py`/`.json`、`.tmp/pf_strong_real2.py`/`.json`
- 未修改任何产品代码；未碰 tools/**、controls/**、Core/Sev.Core/**、host/**；未跑全量 slnx build；未 git commit。
