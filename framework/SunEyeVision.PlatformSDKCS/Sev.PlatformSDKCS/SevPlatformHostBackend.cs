using System;
using System.Collections.Generic;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// 模块端口（IO）声明的一项。
///
/// 原厂由模块的原生实现从包目录内的 &lt;模块名&gt;.xml 读出，再经平台接口
/// <c>IMVS_GetModuInputIOInfo</c> / <c>IMVS_GetModuOutputIOInfo</c> 返回；
/// 本产品没有原生模块，改由托管对象图解析同一份 XML，模型保持同一语义：
/// 叶子端口（Filter）给出名称与值类型，组合端口（Combination）再带子项。
/// </summary>
public sealed class SevModuleIoPort
{
	/// <summary>端口名（对应 XML 的 Filter/Combination 的 Name）。</summary>
	public string Name { get; set; }

	/// <summary>值类型：叶子端口取 ValueType（image/int/float/string/pointset/byte），组合端口取 Style（IMAGE/ROIBOX/...）。</summary>
	public string TypeName { get; set; }

	/// <summary>是否为组合端口（原厂 nDataType=2；叶子端口为 1）。</summary>
	public bool IsCombination { get; set; }

	/// <summary>原厂 szExtraData 的 "键=值;键=值" 串，按 XML 属性原样写出。</summary>
	public string ExtraData { get; set; }

	/// <summary>组合端口下的子端口；叶子端口为空集合。</summary>
	public List<SevModuleIoPort> Children { get; } = new List<SevModuleIoPort>();
}

/// <summary>
/// 平台查询的托管后端。
///
/// <see cref="NativeMethods"/> 是平台 seam（原厂原生 SDK 的位置），它不认识上层的对象图；
/// 而对象图（SevSolution/SevProcedure/SevModule）在 Core 层，依赖方向不允许 Core 反向被引用。
/// 因此这里提供接口 + 注册点：Core 在启动时注册实现，seam 只做转发。
///
/// 约定：<c>Try*</c> 返回 false 表示后端无法给出真实数据，seam 必须显式报错，不得返回假数据。
/// </summary>
public interface ISevPlatformHostBackend
{
	/// <summary>填充流程下的模块列表（IMVS_MODULE_INFO_LIST）。</summary>
	bool TryFillModuleList(uint processId, IntPtr buffer);

	/// <summary>
	/// 按模块类型填充模块基础信息列表（原厂 <c>IMVS_GetModuleListByType</c>，列表结构 <c>IMVS_MODULE_BASIC_INFO_LIST</c>）。
	/// 返回 false 表示对象图不可用（由 seam 显式报错），模块类型的真实状态为空集合而不是伪造项。
	/// </summary>
	bool TryFillModuleListByType(uint moduleType, IntPtr buffer);

	/// <summary>
	/// 填充全局模块列表（原厂 <c>IMVS_GetAllGlobalModule</c>，列表结构 <c>IMVS_MODULE_INFO_LIST</c>）。
	/// 全局模块按模块类型 3–7 判定（通信/队列/变量/相机/光源，见 <c>ImvsSdkDefine.IMVS_MODULE_TYPE</c>）。
	/// </summary>
	bool TryFillGlobalModuleList(IntPtr buffer);

	/// <summary>
	/// 取容器的关联模块（原厂 <c>IMVS_GetContainerRelateModuleInfo</c>）：
	/// 成功回填 <c>nRelateModuleId</c> / <c>strRelateModuleName</c> 并返回 0；
	/// 没有关联模块时返回 <see cref="ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND"/>（原厂同码）。
	/// </summary>
	int GetContainerRelateModuleInfo(ref ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO info);

	/// <summary>
	/// 为容器创建关联模块（原厂 <c>IMVS_AddContainerRelateModule</c>）；已存在时回填同一个模块。
	/// </summary>
	int AddContainerRelateModule(ref ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO info);

	/// <summary>
	/// 设置变量模块的值上报开关（原厂 <c>IMVS_SetVarReportState</c>，1=上报、0=停止）。
	/// 目标模块不存在返回 <see cref="ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND"/>，
	/// 目标模块不是变量模块返回 <see cref="ImvsSdkDefine.IMVS_EC_MODULE_PARAM_NOT_SUPPORT"/>。
	/// </summary>
	int SetVarReportState(uint moduleId, int state);

	/// <summary>
	/// 设置模块启用状态（原厂 <c>IMVS_EnableModule</c>：0=禁用、1=启用）。
	/// 返回 false 表示对象图里没有该模块。
	/// </summary>
	bool TrySetModuleEnableState(uint moduleId, uint enableFlag);

	/// <summary>
	/// 读模块启用状态（原厂 <c>IMVS_GetModuleState</c>：0=禁用/不可执行、1=正常）。
	/// 返回 false 表示对象图里没有该模块。
	/// </summary>
	bool TryGetModuleEnableState(uint moduleId, out uint enableFlag);

	/// <summary>
	/// 批量填充模块启用状态（原厂 <c>IMVS_GetMultiModuEnableState</c>，结构 <c>IMVS_MODULE_STATE_LIST</c>）。
	/// 调用方已按列表尺寸分配非托管缓冲；任一 ID 在对象图里不存在时返回 false（不虚构状态）。
	/// </summary>
	bool TryFillModuleEnableState(ImvsSdkDefine.IMVS_MODULE_ID_LIST moduleIds, IntPtr buffer);

	/// <summary>
	/// 确认模块显示名变更（原厂 <c>IMVS_SetModuDisplayName</c> 由服务端保存显示名）。
	/// 本产品对象图是唯一状态，显示名由 <c>SevModule.Name</c> 的服务端确认之后就地在客户端写入
	/// （原厂客户端同样在确认后改本地字段并迁移连线索引），这里只做存在性校验。
	/// 返回 false 表示对象图里没有该模块。
	/// </summary>
	bool TryConfirmModuleDisplayName(uint moduleId, string displayName);

	/// <summary>
	/// 设置流程屏蔽位（原厂 <c>IMVS_ShieldProcess</c>：1=屏蔽、0=解除）。
	/// 原厂由服务端保存该位，客户端 <c>VmProcedure.IsForbidden</c> 据此判禁用
	/// （<c>VM.Core.Project/VM.Core/VmProcedure.cs:244/267</c>）。返回 false 表示对象图里没有该流程。
	/// </summary>
	bool TrySetProcedureShield(uint processId, bool shielded);

	/// <summary>
	/// 读流程屏蔽位（原厂 <c>IMVS_GetProcedureShieldGlobalCtrl</c>：非 0 表示该流程受全局屏蔽控制，
	/// 同 <c>VmProcedure.cs:244</c>）。返回 false 表示对象图里没有该流程。
	/// </summary>
	bool TryGetProcedureShield(uint processId, out bool shielded);

	/// <summary>
	/// 读全部流程的屏蔽状态（原厂 <c>IMVS_GetAllProcedureShieldState</c>：1 = 所有流程都被屏蔽，
	/// <c>VmSolution.SyncRun</c> 据此抛 -536870115，见 <c>VM.Core.Project/VM.Core/VmSolution.cs:2890-2896</c>）。
	/// 返回 false 表示方案对象图不可用。
	/// </summary>
	bool TryGetAllProcedureShield(out bool allShielded);

	/// <summary>
	/// 读流程的 NG 停止动作（原厂 <c>IMVS_GetProcRunParam</c>，命令 0x420 标志位 4；
	/// 服务端 <c>CiMVSWorkJob::ControlGetRunParamByProcId</c> 读 <c>[proc+0x2a4]</c>）。
	/// 返回 false 表示对象图里没有该流程。
	/// </summary>
	bool TryGetProcedureStopWhenNg(uint processId, out bool stopWhenNg);

	/// <summary>
	/// 写流程的 NG 停止动作（原厂 <c>IMVS_SetProcRunParam</c>，命令 0x41f 标志位 4；
	/// 服务端 <c>CProcedureMngForSp::SetStopWhenNgState</c>）。返回 false 表示对象图里没有该流程。
	/// </summary>
	bool TrySetProcedureStopWhenNg(uint processId, bool stopWhenNg);

	/// <summary>
	/// 读流程执行等待时间（毫秒，原厂 <c>IMVS_GetProcedureWaitTime</c>，命令 0x420 标志位 8；
	/// 服务端 <c>CProcedureMngForSp::SetRunWaitTime</c> 写 <c>[proc+0x2a8]</c>）。返回 false 表示没有该流程。
	/// </summary>
	bool TryGetProcedureWaitTime(uint processId, out uint milliseconds);

	/// <summary>写流程执行等待时间（毫秒，原厂 <c>IMVS_SetProcedureWaitTime</c>，命令 0x41f 标志位 8）。</summary>
	bool TrySetProcedureWaitTime(uint processId, uint milliseconds);

	/// <summary>
	/// 按 ID 删除流程（原厂 <c>IMVS_DeleteOneProcess</c>，命令 0x402；服务端
	/// <c>CiMVSWorkJob::DeleteOneProcedure</c> 删自己的记录，查不到回 0xe0000316）。
	/// 返回 false 表示对象图里没有该流程。
	/// </summary>
	bool TryDeleteProcedure(uint processId);

	/// <summary>
	/// 确认流程的 IO 表（原厂 <c>IMVS_SetProcedureIO</c>，命令 0x456）。原厂服务端按流程 ID 登记
	/// 输入输出表；本产品的流程对象图已用 <c>Inputs</c>/<c>Outputs</c> 承载同一张表，这里只校验目标存在，
	/// 不另存副本（副本会与对象图成为两份真源）。返回 false 表示对象图里没有该流程。
	/// </summary>
	bool TryConfirmProcedureIo(uint processId);

	/// <summary>
	/// 确认组模块的 IO 表（原厂 <c>IMVS_SetGroupIO</c>，命令 0x416），语义同
	/// <see cref="TryConfirmProcedureIo"/>。返回 false 表示对象图里没有该组。
	/// </summary>
	bool TryConfirmGroupIo(uint groupId);

	/// <summary>
	/// 写模块的一个整型输入端口（原厂 <c>IMVS_SetInputInt</c>，客户端 <c>CModuleParamBase.SetInputInt</c>
	/// 组装 <c>IMVS_INPUT_INT_LIST_INFO</c> 后逐项下发）。
	///
	/// 原厂由服务端保存输入值、执行时交给原生模块；本产品没有服务端，输入端口本身就是唯一的存放处
	/// （工具执行时经 <c>SevIO.GetValue</c> 读端口），所以这里把值写到端口上。端口带执行次数，
	/// 写入时同步成模块当前次数，否则读取侧会按「该值属于上一次执行」丢弃。
	///
	/// 返回 0 表示写入成功；模块不存在返回 <c>IMVS_EC_MODULE_NOT_FOUND</c>；
	/// 端口不存在返回 <c>IMVS_EC_MODULE_PARAM_NOT_SUPPORT</c>（不静默丢弃）。
	/// </summary>
	int SetInputInt(uint moduleId, string name, int[] values);

	/// <summary>写模块的浮点输入端口（原厂 <c>IMVS_SetInputFloat</c>）；错误码同 <see cref="SetInputInt"/>。</summary>
	int SetInputFloat(uint moduleId, string name, float[] values);

	/// <summary>写模块的字符串输入端口（原厂 <c>IMVS_SetInputString</c>）；错误码同 <see cref="SetInputInt"/>。</summary>
	int SetInputString(uint moduleId, string name, string[] values);

	/// <summary>
	/// 写模块的图像输入端口（原厂 <c>IMVS_SetInputImage</c>）。
	///
	/// 原厂图像输入由 4 个端口承载：数据端口加上同前缀的 Width / Height / PixelFormat 三个整型端口
	/// （客户端 <c>CModuleParamBase.SetInputImage</c> 先写这三个整数，再写数据块，
	/// <c>InputImageData.Names</c> 给出四个名字）。因此这里的 <paramref name="data"/> 只含像素块，
	/// 尺寸与像素格式从上一步已写入的同前缀端口读取；读不到就报错，不拼半截图像。
	/// </summary>
	int SetInputImage(uint moduleId, string name, byte[] data);

	/// <summary>
	/// 把源模块的参数复制到目标模块（原厂 <c>IMVS_CopyModuleParam</c> / <c>IMVS_CopyModuleAlgParam</c>，
	/// 调用方 <c>SevModuleSet</c> 复制模块与「复制算法参数」）。
	/// <paramref name="includeUiParams"/> 为 true 对应原厂「复制所有模块参数」（连界面参数一起复制）；
	/// 为 false 对应原厂「复制算法参数」（只复制运行参数与二进制参数）。
	/// 模块标识类界面参数（GUID）任何情况下都不复制——复制过去会让两个模块共用同一身份。
	/// 返回 0，或两个模块任一不存在时返回 <c>IMVS_EC_MODULE_NOT_FOUND</c>。
	/// </summary>
	int CopyModuleParams(uint sourceId, uint targetId, bool includeUiParams);

	/// <summary>
	/// 把模块的算法参数恢复成默认（原厂 <c>IMVS_SetDefaultParamList</c>，参数页「重置算法参数」按钮）：
	/// 清空运行参数表，工具读取时回落到自身默认值；已画的 ROI / 模型等二进制参数与界面参数保留，
	/// 重置参数不应连带删掉用户画的区域。
	/// 返回 0，或模块不存在时返回 <c>IMVS_EC_MODULE_NOT_FOUND</c>。
	/// </summary>
	int ResetModuleParams(uint moduleId);

	/// <summary>
	/// 读对象上的全部界面参数（原厂 <c>IMVS_GetUIParamValueByObject</c> 的数据来源，
	/// 也供 <c>IMVS_FuzzyQueryUIParamValue</c> 按名/前缀筛选）。
	/// 返回 false 表示对象图里没有该对象；对象存在但没有界面参数时返回空表。
	/// </summary>
	bool TryGetAllUIParams(uint moduleId, out IList<KeyValuePair<string, byte[]>> values);

	/// <summary>填充对象的第一层节点树（IMVS_NODE_TREE_INFO）。</summary>
	bool TryFillFirstLayerTree(uint objectId, uint objectType, IntPtr buffer);

	/// <summary>
	/// 取模块的端口声明。<paramref name="ioClass"/> 1 = 输入、2 = 输出（原厂 IMVS_MODULE_IO_INFO_LIST.nIoClass）。
	/// 返回 null 表示对象图里没有该模块；返回空集合表示模块存在但包内没有声明文件（无端口）。
	/// </summary>
	IList<SevModuleIoPort> GetModuleIoPorts(uint moduleId, int ioClass);

	/// <summary>读模块的界面参数；返回 false 表示对象图里没有该模块。</summary>
	bool TryGetUIParam(uint moduleId, string key, out byte[] value);

	/// <summary>写模块的界面参数；返回 false 表示对象图里没有该模块。</summary>
	bool SetUIParam(uint moduleId, string key, byte[] value);

	/// <summary>删除模块的单个界面参数；返回 false 表示对象图里没有该模块。</summary>
	bool DeleteUIParam(uint moduleId, string key);

	/// <summary>清空模块的全部界面参数；返回 false 表示对象图里没有该模块。</summary>
	bool ClearUIParams(uint moduleId);

	/// <summary>读模块运行参数（Params[key]）；返回 false 表示对象图里没有该模块，参数不存在时 value 为 null。</summary>
	bool TryGetParamValue(uint moduleId, string key, out string value);

	/// <summary>写模块运行参数；返回 false 表示对象图里没有该模块。</summary>
	bool SetParamValue(uint moduleId, string key, string value);

	/// <summary>读模块二进制参数；返回 false 表示对象图里没有该模块，参数不存在时 value 为 null。</summary>
	bool TryGetBinaryParam(uint moduleId, string key, out byte[] value);

	/// <summary>写模块二进制参数；返回 false 表示对象图里没有该模块。</summary>
	bool SetBinaryParam(uint moduleId, string key, byte[] value);

	/// <summary>执行整个流程（原厂由服务端调度各模块 Process）；返回 false 表示对象图里没有该流程。</summary>
	bool TryExecuteProcedure(uint processId, out bool isNormal, out uint executeCount);

	/// <summary>执行单个模块；返回 false 表示对象图里没有该模块。</summary>
	bool TryExecuteModule(uint moduleId);

	/// <summary>
	/// 执行方案内每个流程一次（原厂全局脚本 DefaultExecuteProcess 的默认行为：
	/// Applications/GlobalScript/GlobalScript.txt「Single run, each flow execute once」）。
	/// <paramref name="isNormal"/> 为 false 表示有流程按 NG 结束；返回 false 表示对象图里没有方案。
	/// </summary>
	bool TryExecuteSolutionOnce(out bool isNormal);

	/// <summary>开启单个流程的连续运行（原厂 IMVS_PF_ContinousExecute_V30）；返回 false 表示对象图里没有该流程。</summary>
	bool TryStartProcedureContinuous(uint processId);

	/// <summary>
	/// 停止单个流程的连续运行（原厂 IMVS_PF_StopExecute_V30，<paramref name="waitMilliseconds"/> 内等待在跑的一轮结束）。
	/// 返回 false 表示对象图里没有该流程。
	/// </summary>
	bool TryStopProcedureContinuous(uint processId, uint waitMilliseconds);

	/// <summary>设置流程连续运行两次之间的间隔（毫秒，原厂 IMVS_PF_SetContinousExecuteInterval_V30）。</summary>
	bool TrySetProcedureContinuousInterval(uint processId, uint milliseconds);

	/// <summary>读流程连续运行间隔（毫秒，原厂 IMVS_PF_GetProcContinousRunInterval）。</summary>
	bool TryGetProcedureContinuousInterval(uint processId, out uint milliseconds);

	/// <summary>开启方案级连续运行：方案内每个流程连续执行（原厂 IMVS_ContinousRunStart4GlobalScript）。</summary>
	bool TryStartSolutionContinuous();

	/// <summary>停止方案级连续运行（原厂 IMVS_StopExecute4GlobalScript）。</summary>
	bool TryStopSolutionContinuous(uint waitMilliseconds);

	/// <summary>设置方案级连续运行间隔（毫秒）：作用于方案内全部流程，并作为之后新建流程的默认间隔。</summary>
	bool TrySetSolutionContinuousInterval(uint milliseconds);

	/// <summary>
	/// 读方案自动保存开关（原厂由服务端保存，1=开启、0=关闭）。
	/// 返回 false 表示对象图里没有方案。
	/// </summary>
	bool TryGetAutoSaveSolState(out uint state);

	/// <summary>写方案自动保存开关；返回 false 表示对象图里没有方案。</summary>
	bool TrySetAutoSaveSolState(uint state);

	/// <summary>
	/// 读服务端全局配置项（原厂由服务端保存的 name/value 串，如 MVDWarmupGpuEnable）。
	/// 键不存在时 value 为 null，仍返回 true（调用方按默认值处理）。
	/// </summary>
	bool TryGetGlobalConfig(uint moduleId, string name, out string value);

	/// <summary>写服务端全局配置项。</summary>
	bool TrySetGlobalConfig(uint moduleId, string name, string value);

	/// <summary>读「保存图像大文件」开关与路径（原厂由服务端保存）。</summary>
	bool TryGetSaveImageModuBigFile(uint moduleId, out string path, out bool enable);

	/// <summary>写「保存图像大文件」开关与路径。</summary>
	bool TrySetSaveImageModuBigFile(uint moduleId, string path, bool enable);

	/// <summary>读方案修改标记（1=有未保存修改，0=无）。</summary>
	bool TryGetSolModify(out uint state);

	/// <summary>写方案修改标记（1=有未保存修改，0=已保存/已加载后再清零）。</summary>
	bool SetSolModify(uint state);

	/// <summary>导出指定流程（含子模块）到文件；由内核按方案容器格式写出。</summary>
	bool TryExportProcess(uint processId, string path);

	/// <summary>导出指定组模块（含子模块）到文件。</summary>
	bool TryExportGroupModule(uint groupId, string path);

	/// <summary>读流程可重入开关与次数（运行策略页）。</summary>
	bool TryGetProcedureReentrant(out bool enable, out uint num);

	/// <summary>写流程可重入开关与次数。</summary>
	bool TrySetProcedureReentrant(bool enable, uint num);

	/// <summary>读流程运行策略（运行策略页）。</summary>
	bool TryGetProcedureRunPolicy(out ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY policy);

	/// <summary>写流程运行策略。</summary>
	bool TrySetProcedureRunPolicy(ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY policy);

	/// <summary>读模块结果缓存开关与缓存数量（运行策略页）。</summary>
	bool TryGetModuleResultBuffer(out bool enable, out uint num);

	/// <summary>写模块结果缓存开关与缓存数量。</summary>
	bool TrySetModuleResultBuffer(bool enable, uint num);

	/// <summary>保存方案到指定路径（原厂由服务端写私有格式，本产品写 ZIP+JSON 容器）。</summary>
	bool TrySaveSolution(string path, string password);

	/// <summary>从指定路径加载方案并重建对象图；返回 false 表示文件不可识别。</summary>
	bool TryLoadSolution(string path, string password);

	/// <summary>校验方案文件：是否本产品可识别、是否带密码。</summary>
	bool TryValidateSolution(string path, out bool hasPassword, out bool validFormat);

	/// <summary>读对象数量上限（最大流程数、最大模块数），原厂按授权狗给出。</summary>
	bool TryGetObjectLimits(out uint maxProcessNum, out uint maxModuleNum);

	/// <summary>写模块数量上限。</summary>
	bool TrySetMaxModuleNum(uint maxModuleNum);
}

/// <summary>后端注册点。由 Core 在类型初始化时设置。</summary>
public static class SevPlatformHostBackend
{
	private static ISevPlatformHostBackend _current;

	public static ISevPlatformHostBackend Current
	{
		get { return _current; }
		set { _current = value; }
	}
}
