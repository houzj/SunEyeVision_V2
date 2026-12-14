using System;
using System.Collections.Generic;
using System.Reflection;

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

	/// <summary>是否必填（原厂声明里的 <c>IsForce</c>）；必填端口没有来源时模块不就绪。</summary>
	public bool IsForce { get; set; }

	/// <summary>是否优先自动关联（原厂声明里的 <c>IsPrefer</c>）。</summary>
	public bool IsPrefer { get; set; }

	/// <summary>原厂 szExtraData 的 "键=值;键=值" 串，按 XML 属性原样写出。</summary>
	public string ExtraData { get; set; }

	/// <summary>组合端口下的子端口；叶子端口为空集合。</summary>
	public List<SevModuleIoPort> Children { get; } = new List<SevModuleIoPort>();
}

/// <summary>
/// 一条结果订阅关系（原厂 <c>IMVS_SUBSCRIBE_INFO</c> 的托管镜像）。
///
/// 原厂由平台服务端维护该表：客户端连线时经 <c>IMVS_SubscribeResultEx</c> 登记，
/// 加载方案后经 <c>IMVS_GetMultiModuleSubscribe</c> 惰性取回并还原 <c>RelateIO</c>。
/// 托管侧跨进程传参用字符串字段，服务端再转成定长字节结构。
/// </summary>
public sealed class SevResultSubscribe
{
	/// <summary>订阅方模块 ID（输入侧）。</summary>
	public uint SubModuleId { get; set; }

	/// <summary>订阅方输入端口名。</summary>
	public string SubInput { get; set; }

	/// <summary>发布方模块 ID（输出侧）。</summary>
	public uint PubModuleId { get; set; }

	/// <summary>发布方输出端口名。</summary>
	public string PubOutput { get; set; }

	/// <summary>发布方是否常量（原厂 nIsPubConstant）。</summary>
	public uint IsPubConstant { get; set; }

	/// <summary>索引模块 ID（原厂 nIndexModuleID）。</summary>
	public uint IndexModuleId { get; set; }

	/// <summary>索引端口名（原厂 strIndex）。</summary>
	public string Index { get; set; }

	/// <summary>索引是否常量（原厂 nIsIndexConstant）。</summary>
	public uint IsIndexConstant { get; set; }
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

	/// <summary>填充全部模块列表（原厂 <c>IMVS_GetAllModuleList</c>）。</summary>
	bool TryFillAllModuleList(IntPtr buffer);

	/// <summary>按模块类型填充模块列表（原厂 <c>IMVS_GetModuleListByType</c>）。</summary>
	bool TryFillModuleListByType(uint moduleType, IntPtr buffer);

	/// <summary>
	/// 按给定模块 ID 填启用/回调状态列表（<c>IMVS_MODULE_STATE_LIST</c>）：
	/// 原厂 <c>IMVS_GetMultiModuEnableState</c> / <c>IMVS_GetMultiObjectLoadState</c> 共用。
	/// </summary>
	bool TryFillModuleStateList(uint[] moduleIds, IntPtr buffer);

	/// <summary>
	/// 填可执行流程列表（<c>IMVS_PROCESS_INFO_LIST</c>）：原厂 <c>IMVS_GetAllExecutableProcedure</c>。
	/// 「可执行」= 未被屏蔽（<c>IMVS_ShieldProcess</c> 的屏蔽位为 0）。
	/// </summary>
	bool TryFillExecutableProcessList(IntPtr buffer);

	/// <summary>填充全部流程列表（原厂 <c>IMVS_GetAllProcessList</c>）；客户端 <c>SevSolution.LoadProcedures</c> 依赖它。</summary>
	bool TryFillProcessList(IntPtr buffer);

	/// <summary>
	/// 按端口名写入模块输入值（原厂 <c>IMVS_SetInputInt</c> / <c>SetInputFloat</c> / <c>SetInputString</c> 共用）。
	/// 返回 false 表示对象图里没有该模块或该输入端口。
	/// </summary>
	bool SetModuleInputValues(uint moduleId, string name, object[] values);

	/// <summary>
	/// 用给定像素块替换图像端口的像素（原厂 <c>IMVS_SetInputImage</c>）。
	/// 像素块不带宽高与格式，因此沿用端口已有图像的宽高/格式；长度不一致返回 false，不做裁剪或填充。
	/// </summary>
	bool SetModuleInputPixels(uint moduleId, string name, byte[] pixels);

	/// <summary>
	/// 用完整图像数据替换模块的第一个图像输入端口（原厂 <c>IMVS_PF_SetImageData</c> 的二进制分支）。
	/// 与 <see cref="SetModuleInputPixels"/> 的区别：这里带宽高与像素格式，可以换一张尺寸不同的图。
	/// <paramref name="protocolCode"/> 是端口协议码（17301505=Mono8、35127316=RGB），不是 PF 结构的 1/2。
	/// </summary>
	bool SetModuleInputImage(uint moduleId, int width, int height, uint protocolCode, byte[] pixels);

	/// <summary>
	/// 按图像文件替换模块的第一个图像输入端口（原厂 <c>IMVS_PF_SetImageData</c> 的路径分支）。
	/// </summary>
	bool SetModuleInputImageFromFile(uint moduleId, string path);

	/// <summary>
	/// 按全名取模块 ID（原厂 <c>IMVS_PF_GetModuleIDByFullName</c>）。
	/// 全名口径为「流程显示名.模块显示名」（独立组取组名.模块名）。
	/// </summary>
	bool TryGetModuleIdByFullName(string fullName, bool independentGroup, out uint moduleId);

	/// <summary>文件后缀校验开关（原厂 <c>IMVS_PF_SetFileSuffixVerify</c>）；开关随平台状态保留。</summary>
	bool TrySetFileSuffixVerify(bool enable, out bool current);

	/// <summary>
	/// 取流程的直属模块 ID 列表（原厂 <c>IMVS_GetFirstLayerModuleConnect</c> /
	/// <c>IMVS_GetFirstLayerModuleSubscribe</c> 的输入范围）。返回 null 表示没有该流程。
	/// </summary>
	uint[] GetFirstLayerModuleIds(uint processId);

	/// <summary>取方案内全部流程 ID（原厂 <c>IMVS_ExecuteOnce</c> / <c>IMVS_ContinousRunStart</c> 的作用范围）。</summary>
	uint[] GetProcedureIds();

	/// <summary>读流程执行等待时间（毫秒，原厂 <c>IMVS_GetProcedureWaitTime</c>）。</summary>
	bool TryGetProcedureWaitTime(uint processId, out uint waitTime);

	/// <summary>写流程执行等待时间（毫秒，原厂 <c>IMVS_SetProcedureWaitTime</c>）。</summary>
	bool TrySetProcedureWaitTime(uint processId, uint waitTime);

	/// <summary>读流程 NG 停止动作：1 = NG 时停止该流程，0 = 继续（原厂 <c>IMVS_GetProcRunParam</c>）。</summary>
	bool TryGetProcStopOnNg(uint processId, out uint stopAction);

	/// <summary>写流程 NG 停止动作（原厂 <c>IMVS_SetProcRunParam</c>）。</summary>
	bool TrySetProcStopOnNg(uint processId, uint stopAction);

	/// <summary>
	/// 流程是否在运行（删除流程/删除模块的忙碌判定）。
	/// 原厂 <c>CTopoDataMgr::DeleteProcedure</c> 在结果分发未空闲时返回 <c>0xE0000300</c>
	/// （docs/07-工具逆向/native/ModuleFrame/03015_180108fc0_FUN_180108fc0.c:316）。
	/// </summary>
	bool IsProcedureRunning(uint processId);

	/// <summary>
	/// 删除引擎侧节点（含子树、连线与订阅）。原厂服务端动作
	/// <c>CTopoDataMgr::DeleteModule</c> / <c>DeleteProcedure</c> 的等价物；
	/// 节点不存在时幂等返回（原厂 03024_18010ad10_FUN_18010ad10.c:61-69 只记日志）。
	/// </summary>
	void DeleteNode(uint moduleId);

	/// <summary>
	/// 取引擎侧节点名；节点不存在返回 false。
	/// 原厂删除流程前先按 ID 判存在（03015_180108fc0_FUN_180108fc0.c:55-58 返回 <c>0xE0000316</c>）。
	/// </summary>
	bool TryGetNode(uint moduleId, out string nodeName);

	/// <summary>
	/// 取某对象的全部界面参数（原厂 <c>IMVS_GetUIParamValueByObject</c>）。
	/// 返回 null 表示对象图里没有该对象；空列表表示该对象没有界面参数。
	/// </summary>
	IList<KeyValuePair<string, byte[]>> GetUiParams(uint objectId);

	/// <summary>设置模块「失败时保留上次结果」（原厂 <c>IMVS_KeepModuleLastResult</c>）。</summary>
	bool TrySetKeepLastResult(uint moduleId, bool keepLast);

	/// <summary>登记动态参数（原厂 <c>IMVS_AddDynamicParam</c>）。</summary>
	bool TryAddDynamicParam(uint objectId, string name);

	/// <summary>动态参数改名（原厂 <c>IMVS_ModifyDynamicParam</c>）。</summary>
	bool TryModifyDynamicParam(uint objectId, string oldName, string newName);

	/// <summary>删除动态参数登记（原厂 <c>IMVS_DeleteDynamicParam</c>）。</summary>
	bool TryDeleteDynamicParam(uint objectId, string name);

	/// <summary>列出对象的动态参数名（原厂 <c>IMVS_GetAllDynamicParam</c>）。</summary>
	bool TryGetAllDynamicParam(uint objectId, out string[] names);

	/// <summary>登记动态参数来源关系（原厂 <c>IMVS_AddDynamicParamRelation</c>）。</summary>
	bool TryAddDynamicParamRelation(uint destId, string destName, uint sourceId, string sourceName);

	/// <summary>删除动态参数来源关系（原厂 <c>IMVS_DeleteDynamicParamRelation</c>）。</summary>
	bool TryDeleteDynamicParamRelation(uint destId, string destName, uint sourceId, string sourceName);

	/// <summary>查目标参数的来源列表（原厂 <c>IMVS_GetDynamicParamRelationByKey</c>），每项 = 源对象ID + 源参数名。</summary>
	bool TryGetDynamicParamRelations(uint objectId, string name, out IList<KeyValuePair<uint, string>> sources);

	/// <summary>登记组的自定义 IO 声明（原厂 <c>IMVS_SetGroupIO</c>）。</summary>
	bool TrySetGroupIo(uint groupId, string[] inputNames, string[] outputNames);

	/// <summary>登记流程的自定义 IO 声明（原厂 <c>IMVS_SetProcedureIO</c>）。</summary>
	bool TrySetProcedureIo(uint procedureId, string[] inputNames, string[] outputNames);

	/// <summary>修改模块输入端口名（原厂 <c>IMVS_ModifyModuleSubInputName</c>）。</summary>
	bool TryRenameModuleInput(uint moduleId, string oldName, string newName);

	/// <summary>
	/// 复制模块参数（原厂 <c>IMVS_CopyModuleParam</c> / <c>IMVS_CopyModuleAlgParam</c>）。
	/// <paramref name="algorithmOnly"/> = true 只复制运行参数（算法参数），否则连二进制与界面参数一起复制。
	/// </summary>
	bool TryCopyModuleParams(uint sourceId, uint destId, bool algorithmOnly);

	/// <summary>
	/// 恢复模块算法参数（原厂 <c>IMVS_SetDefaultParamList</c>）。
	/// 按模块 Algorithm.xml 默认值逐项写回运行参数并通知模块；
	/// 不清二进制/界面参数表，避免重置 ROI、屏蔽区等状态。
	/// </summary>
	bool TryResetModuleParams(uint moduleId);

	/// <summary>分配新的模块 ID（原厂由服务端统一分配，客户端只接收 nNodeID）。</summary>
	bool NextModuleId(out uint moduleId);

	/// <summary>
	/// 查容器（流程/组）下指定类型的关联模块（原厂 <c>IMVS_GetContainerRelateModuleInfo</c>）。
	/// 关联类型：25 = 局部变量模块、26 = 流程通信模块。找不到返回 false（原厂回「无关联模块」）。
	/// </summary>
	bool TryGetContainerRelateModule(uint containerId, int relateModuleType, out uint relateModuleId, out string relateModuleName);

	/// <summary>
	/// 按模块类型名在指定流程下新建模块（原厂 <c>IMVS_AddOneModuleWithProcId</c>）。
	/// 显示名默认取类型名，与原厂新建节点一致。
	/// </summary>
	bool TryAddModule(uint processId, string moduleName, out uint moduleId);

	/// <summary>
	/// 原厂 <c>IMVS_AddOneModule</c>：按父节点类型/id + 模块名创建对象，id 由服务端分配并返回。
	/// <para>
	/// 客户端从不自己编 id（原厂 <c>VmModule.CreateToModuleSet</c> 走 <c>SyncAddOneModule</c>，
	/// 拿服务端返回的 <c>IMVS_MODULE_INFO</c> 建代理）。<paramref name="parentNodeType"/>：
	/// 1 = 在解决方案根下建流程（<paramref name="parentId"/> 取 10999），20 = 在组下建模块，
	/// 其余按流程内普通模块处理。
	/// </para>
	/// </summary>
	/// <param name="displayName">调用方已本地化的显示名（原厂 VmModule.cs:2337-2338 由 GetLang 生成后随 SyncAddOneModule 传服务端）。</param>
	bool TryCreateModule(uint parentId, uint parentNodeType, string moduleName, string displayName, out uint moduleId, out string createdDisplayName);

	/// <summary>
	/// 服务端命令分支的 <c>IMVS_AddOneModule</c>：与 <see cref="TryCreateModule"/> 创建同一模块，
	/// 并在服务端方案对象图（<c>SevSolution</c>）登记同一 ID。
	/// <para>
	/// 原厂服务端持有完整对象图（模块实例、端口、连接、订阅）并据此执行；客户端对象图只是投影。
	/// 本方 <see cref="TryCreateModule"/> 只建引擎侧模块表，留给客户端自行投影——模式 0/1 成立，
	/// 但模式 2 的服务端没有投影来源，执行时按流程查不到模块（<c>0xE0000001</c>）。
	/// 故远端命令分支改走本入口；本地模式仍走 <see cref="TryCreateModule"/>，避免重复建对象。
	/// </para>
	/// </summary>
	bool TryCreateServerModule(uint parentId, uint parentNodeType, string moduleName, string displayName, out uint moduleId, out string createdDisplayName, out uint moduleType);

	/// <summary>
	/// 服务端命令分支的 <c>IMVS_AddOneModuleWithProcId</c>（1019）：引擎侧建表并在服务端方案对象图登记。
	/// </summary>
	bool TryAddServerModule(uint processId, string moduleName, out uint moduleId);

	/// <summary>
	/// 把一组模块序列化成与方案文件同格式的字节流（原厂 <c>IMVS_ExportMultiModuleData</c> /
	/// <c>IMVS_GetModuleExportData</c>）。返回 false 表示模块不存在或没有可导出内容。
	/// </summary>
	bool TryExportModulesToBytes(uint[] moduleIds, out byte[] payload);

	/// <summary>
	/// 从导出文件导入流程（原厂 <c>IMVS_ImportProcess</c> / <c>IMVS_SyncImportProcess</c> 的服务端侧动作）：
	/// 建流程节点与整棵子树，并置好「导入结果」，由既有客户端链读取 <c>importedProcedure</c> 完成收尾。
	/// </summary>
	bool TryImportProcess(string path, out uint processId, out string processName);

	/// <summary>
	/// 从导出文件导入组（原厂 <c>IMVS_ImportGroupModule</c> / <c>IMVS_SyncImportGroupModule</c>）：
	/// <paramref name="processId"/> 与 <paramref name="groupId"/> 都非 0 时挂到该组下，
	/// 仅 <paramref name="processId"/> 非 0 时挂到该流程下。
	/// </summary>
	bool TryImportGroupModule(uint processId, uint groupId, string path, out uint newGroupId, out string newGroupName);

	/// <summary>
	/// 独立组导入（原厂 <c>IMVS_ImportIndependentGroup</c>）：返回新建组节点的模块信息，由客户端挂到虚拟流程下。
	/// </summary>
	bool TryImportIndependentGroup(uint processId, string path, out uint newGroupId, out string newGroupName);

	/// <summary>
	/// 按导出数据建模块（原厂 <c>IMVS_ImportModuleDataEx</c>）：在 <paramref name="parentId"/> 下用
	/// <paramref name="displayName"/> 建出容器里的节点，返回其模块信息字段。
	/// </summary>
	bool TryImportModuleDataEx(uint parentId, string displayName, byte[] payload,
		out uint moduleId, out string moduleName, out uint moduleType, out uint processId);

	/// <summary>
	/// 清理某模块「按 ID 存的数据」观察者（结果缓存、结果订阅），不删对象图。
	/// 两进程下服务端删节点由 1004 完成，客户端必须按同一口径清本地缓存，
	/// 否则同 ID 复用的新模块会读到已删模块的历史结果。
	/// </summary>
	void ClearModuleObservedData(uint moduleId);

	/// <summary>
	/// 写组 IO 上报模式（原厂 <c>IMVS_SetGroupIOReportMode</c>）。
	/// 原厂结构是每参数一项（参数名 + 模式），整组替换该组既有记录。
	/// </summary>
	bool SetGroupIoReportModes(uint groupId, IReadOnlyList<KeyValuePair<string, uint>> modes);

	/// <summary>读组 IO 上报模式（原厂 <c>IMVS_GetGroupIOReportMode</c>，按参数名逐项；无记录返回 null）。</summary>
	IReadOnlyList<KeyValuePair<string, uint>> GetGroupIoReportModes(uint groupId);

	/// <summary>
	/// 取流程最近一次执行的失败模块列表（原厂 <c>IMVS_GetModuErrorInfoList</c>）。
	/// 每项：模块 ID、错误码、模块名、显示名。
	/// </summary>
	bool TryGetModuleErrors(uint processId,
		out IList<(uint ModuleId, int ErrorCode, string ModuleName, string DisplayName)> errors);

	/// <summary>把模块加入组（原厂 <c>IMVS_AddGroupSonModule</c>）。</summary>
	bool TryAddGroupSonModule(uint groupId, uint[] moduleIds);

	/// <summary>把模块从组里移除（原厂 <c>IMVS_RemoveGroupSonModule</c>）。</summary>
	bool TryRemoveGroupSonModule(uint groupId, uint[] moduleIds);

	/// <summary>删除组模块本身（原厂 <c>IMVS_DeleteGroupModule</c>）。</summary>
	bool TryDeleteGroupModule(uint groupId);

	/// <summary>登记/撤销自定义输出订阅（原厂 <c>IMVS_SetCustomOutputSubscribeInfo</c>，ifDelete 非 0 为撤销）。</summary>
	bool TrySetCustomOutputSubscription(uint processId, int outputType, string inputName,
		uint publishModuleId, string outputName, int ifDelete);

	/// <summary>清空流程的自定义输出订阅（原厂 <c>IMVS_ClearCustomOutputInfo</c>）。</summary>
	bool TryClearCustomOutputs(uint processId);

	/// <summary>
	/// 分页读流程的自定义输出订阅（原厂 <c>IMVS_GetCustomOutputSubscribeInfo</c>）。
	/// <paramref name="index"/> 是条数偏移（客户端按上页 nOutputNum 累加，单页最多 10 项）；
	/// <paramref name="totalNum"/> 是该流程全部订阅条数。
	/// 返回 false 表示对象图里没有该流程。
	/// </summary>
	bool TryGetCustomOutputSubscriptions(uint processId, int index, int requestNum,
		out IList<ImvsSdkDefine.IMVS_CUSTOM_SUBSCRIBE_VALUE> items, out int totalNum);

	/// <summary>
	/// 登记/撤销结果订阅（原厂 <c>IMVS_SubscribeResultEx</c> / <c>IMVS_UnSubscribeResultEx</c>）。
	/// 订阅表由平台服务端维护并在服务端对象图上建立端口关联；客户端不留本地副本。
	/// </summary>
	bool SetResultSubscription(SevResultSubscribe subscription, bool delete);

	/// <summary>
	/// 查询结果订阅（原厂 <c>IMVS_GetMultiModuleSubscribe</c>）：返回与给定模块集合相关（订阅方或发布方）的订阅；
	/// 返回 null 表示服务端不可用。
	/// </summary>
	IList<SevResultSubscribe> GetResultSubscriptions(uint[] moduleIds);

	/// <summary>删除某模块输入端口上的订阅（原厂 <c>IMVS_DeleteIOBeSubscribedByParams</c>）；名字为空表示该模块全部输入端口。</summary>
	bool DeleteIoSubscribedByParams(uint moduleId, string ioName);

	/// <summary>
	/// 登记一条参数绑定（原厂 <c>IMVS_BindGlobalVarParam</c> / <c>IMVS_SetModuleParamBinding</c>）。
	/// <paramref name="globalVar"/> 区分「全局变量绑定」与「模块参数绑定」；
	/// <paramref name="item"/> 是绑定项结构体的原始字节（整结构透传，避免逐字段漏项）。
	/// </summary>
	bool SetParamBinding(bool globalVar, uint moduleId, string paramName, byte[] item);

	/// <summary>删除一条参数绑定（原厂 <c>IMVS_UnBindGlobalVarParam</c> / <c>IMVS_DelModuleParamBinding</c>）。</summary>
	bool DeleteParamBinding(bool globalVar, uint moduleId, string paramName);

	/// <summary>取某模块的全部参数绑定项（每项为结构体原始字节，顺序即插入顺序）；服务端不可用返回 null。</summary>
	IList<byte[]> GetParamBindings(uint moduleId, bool globalVar);

	/// <summary>登记模块连接边（原厂 <c>IMVS_ConnectOneModule</c>）；连接图由平台服务端维护。</summary>
	bool ConnectModules(uint preModuleId, uint nextModuleId);

	/// <summary>撤销模块连接边（原厂 <c>IMVS_DisConnectOneModule</c>）。</summary>
	bool DisconnectModules(uint preModuleId, uint nextModuleId);

	/// <summary>
	/// 查询模块连接边（原厂 <c>IMVS_GetMultiModuleConnect</c>）：返回与给定模块集合相关（前置或后继）的边；
	/// 返回 null 表示服务端不可用。
	/// </summary>
	IList<(uint PreModuleId, uint NextModuleId)> GetModuleConnects(uint[] moduleIds);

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

	/// <summary>
	/// 取模块全部运行参数（名称 + 字符串值），原厂 <c>IMVS_GetParamList</c>：
	/// 服务端参数表就是「由 <c>IMVS_SetParamValue</c> 写入过的键值」，本方对应引擎参数表。
	/// 返回 false 表示对象图里没有该模块。
	/// </summary>
	bool TryGetModuleParams(uint moduleId, out IList<KeyValuePair<string, string>> parameters);

	/// <summary>
	/// 清空模块历史结果（原厂 <c>CModuleRstCache::ClearModuleHistoryResult</c>）；
	/// 原厂对不存在的模块返回 <c>0xE0000007</c>，故这里以模块存在性判定。
	/// </summary>
	bool TryClearModuleResults(uint moduleId);

	/// <summary>
	/// 取模块最近一次上报的运行状态（原厂 <c>IMVS_QueryModuleRunningState</c>）：原厂由服务端返回
	/// 已上报的状态，本方等价物是模块上留存的 <c>IsRunOK</c> 与三段耗时（<c>SetModuleState</c> 写入）。
	/// 结果与 <paramref name="moduleIds"/> <b>逐项一一对应</b>（客户端按下标回填状态）。
	/// </summary>
	bool TryGetModuleRunningStates(uint[] moduleIds, out IList<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO> states);

	/// <summary>
	/// 关闭方案时丢弃引擎侧方案对象图（原厂 <c>IMVS_CloseSolution</c> 让服务端清空方案）。
	/// 本方等价物 = 清空引擎世界节点/连线，并释放结果缓存与图像共享内存槽；
	/// 客户端对象图由 <c>SevSolution</c> 自身重建，不在本方法职责内。
	/// </summary>
	bool TryCloseSolution();

	/// <summary>
	/// 设置某模块的图像结果缓冲槽数（原厂 <c>IMVS_PF_SetImageBufferNodeNum</c>，
	/// 配置项 <c>BufferNodeNum</c> 默认 2）。槽位按执行号取模轮转，决定历史结果能保留几轮图像。
	/// 返回 false 表示模块不存在或槽数无效（0）。
	/// </summary>
	bool TrySetImageBufferNodeCount(uint moduleId, uint nodeCount);

	/// <summary>执行整个流程（原厂由服务端调度各模块 Process）；返回 false 表示对象图里没有该流程。</summary>
	bool TryExecuteProcedure(uint processId, out bool isNormal, out uint executeCount);

	/// <summary>执行单个模块；返回 false 表示对象图里没有该模块。</summary>
	bool TryExecuteModule(uint moduleId);

	/// <summary>
	/// 查询模块结果（原厂 CModuleRstCache::QueryModuleHistoryResult）。
	/// <paramref name="executeCount"/> 为 0 表示不按执行号过滤；<paramref name="index"/> 是条数偏移。
	/// 返回 false 表示对象图里没有该模块。
	/// </summary>
	bool TryQueryModuleResults(uint moduleId, uint executeCount, int index, int requestNum,
		out IList<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data> results, out int totalNum);

	/// <summary>取模块所属流程 ID（重名校验范围）；返回 false 表示对象图里没有该模块。</summary>
	bool TryGetModuleProcessId(uint moduleId, out uint processId);

	/// <summary>
	/// 取方案内全部流程（ID + 显示名），供平台侧在方案加载后重建流程注册表。
	/// 原厂由服务端在加载时自行维护流程管理器；本产品没有服务端，需由对象图回填。
	/// </summary>
	IList<KeyValuePair<uint, string>> GetProcesses();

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

	/// <summary>
	/// 设置模块结果上报开关（原厂 IMVS_SetReportModuleResult_V2 / SetAll / SetNone）。
	/// <paramref name="mode"/> 取 <c>IMVS_REPORT_RESULT_TYPE</c>：1=NONE 全关、2=ALL 全开、3=PART 单模块。
	/// </summary>
	bool SetReportModuleResult(int mode, uint moduleId, bool enable);

	/// <summary>设置上报白名单：只有列表内的模块上报（原厂 IMVS_SetReportModuleResult）。</summary>
	bool SetReportModuleWhitelist(uint[] moduleIds);

	/// <summary>
	/// 查询某模块当前是否上报结果（原厂 <c>IMVS_PF_GetCallBackModuResStatus</c> 的
	/// <c>nCallBackFlag</c> 出参；服务端由 <c>SM_GetModuleState</c> 命令 1039 回答，
	/// <c>05859_1806780b0:130-145</c>）。与 <see cref="SetReportModuleResult"/> 是同一份开关的读写两面。
	/// </summary>
	bool IsReportModuleResultEnabled(uint moduleId);

	/// <summary>
	/// 脚本上报数据（原厂 <c>IMVS_ReportData</c>）：脚本把数据交给平台，
	/// 由平台再走脚本上报回调（<c>OnGlobalScriptReportCallBack</c>）。
	/// </summary>
	bool TryReportGlobalScriptData(ImvsSdkDefine.IMVS_GLOBALSCRIPT_REPORTDATA_INFO info);

	/// <summary>启动脚本引擎（原厂 IMVS_StartGlobalScript）。</summary>
	bool TryStartGlobalScript(IntPtr sdkHandle);

	/// <summary>打开脚本界面（原厂 IMVS_OpenGlobalScriptInteface）。</summary>
	bool TryOpenGlobalScript();

	/// <summary>脚本执行一次（原厂 IMVS_ExecuteOnce4GlobalScript）。</summary>
	bool TryRunGlobalScriptOnce();

	/// <summary>脚本连续执行（原厂 IMVS_ContinousRunStart4GlobalScript）。</summary>
	bool TryStartGlobalScriptContinuous();

	/// <summary>停止脚本（原厂 IMVS_StopExecute4GlobalScript）。</summary>
	bool TryStopGlobalScript();

	/// <summary>下发脚本参数（原厂 IMVS_SetParamValue4GlobalScript）。</summary>
	bool TrySetGlobalScriptParam(string data);

	/// <summary>读取脚本参数（原厂 IMVS_GetParamValue4GlobalScript）。</summary>
	bool TryGetGlobalScriptParam(string request, out string response);

	/// <summary>脚本随方案加载（原厂 LoadSolution 命令）。</summary>
	bool TryLoadGlobalScriptSolution(string filePath);

	/// <summary>脚本随方案保存（原厂 SaveSolution 命令）。</summary>
	bool TrySaveGlobalScriptSolution(out string filePath);

	/// <summary>
	/// 工具模型/模板导入（原厂 <c>IMVS_ImportModuleData</c>）：框架把数据交给模块的 ImportModelData。
	/// 模块未实现该钩子时返回 false（工具层缺口，不伪造成功）。
	/// </summary>
	bool TryImportModuleData(uint moduleId, uint dataType, IList<byte[]> items);

	/// <summary>
	/// 填充全部全局模块（原厂 <c>IMVS_GetAllGlobalModule</c>）：对象图里 <c>IsGlobalModu</c> 为真的模块。
	/// </summary>
	bool TryFillGlobalModuleList(IntPtr buffer);

	/// <summary>保存方案到指定路径（原厂由服务端写私有格式，本产品写 ZIP+JSON 容器）。</summary>
	bool TrySaveSolution(string path, string password);

	/// <summary>从指定路径加载方案并重建对象图；返回 false 表示文件不可识别。</summary>
	bool TryLoadSolution(string path, string password);

	/// <summary>校验方案文件：是否本产品可识别、是否带密码。</summary>
	bool TryValidateSolution(string path, out bool hasPassword, out bool validFormat);

	/// <summary>
	/// 读方案文件记录的产品版本与当前产品版本（原厂 <c>IMVS_GetSolutionVersion</c>）。
	/// 返回 false 表示文件不是本产品可识别的容器。
	/// </summary>
	bool TryGetSolutionVersion(string path, out string targetVersion, out string currentVersion);

	/// <summary>取当前方案路径与密码（原厂 <c>IMVS_GetSolutionPath</c>）。</summary>
	bool TryGetSolutionPath(out string path, out string password);

	/// <summary>保存到当前方案路径（原厂 <c>IMVS_LightSaveSolution</c>）。</summary>
	bool TryLightSaveSolution();

	/// <summary>读流程/组导出文件记录的产品版本（原厂 <c>IMVS_GetPrcVersion</c> / <c>IMVS_GetGroVersion</c>）。</summary>
	bool TryGetFileVersion(string path, out string version);

	/// <summary>读对象数量上限（最大流程数、最大模块数），原厂按授权狗给出。</summary>
	bool TryGetObjectLimits(out uint maxProcessNum, out uint maxModuleNum);

	/// <summary>写模块数量上限。</summary>
	bool TrySetMaxModuleNum(uint maxModuleNum);

	/// <summary>
	/// 收集某个执行号下的模块结果（供服务端回传客户端）。
	/// 返回 null 表示本地没有这轮结果，调用方不推送、不伪造。
	/// </summary>
	SevPlatformResultPayload BuildExecutionResult(uint processId, uint executeCount, bool isNormal);

	/// <summary>
	/// 把服务端回传的模块结果按原厂回灌入口交给本地对象图
	/// （<c>MModuleManager_OnModuleResultCallBack</c>），驱动端口值与显示刷新。
	/// 图像项按共享内存名读取，不复制像素。
	/// </summary>
	void ApplyExecutionResult(SevPlatformResultPayload payload, bool writeCache = true);
}

/// <summary>
/// 引擎装配点。唯一入口，对应原厂 <c>CServerManager::SM_SP_LoadLib</c>：
/// 原生 SDK 初始化时按名装载 <c>&lt;SDK目录&gt;\..\..\Server\PlatformManager.dll</c>，
/// 再用 <c>GetProcAddress</c> 取 <c>PF_M_*</c> 入口；装载失败直接返回错误码，不换路径。
/// 托管侧没有原生边界，按同样语义在本类型首次访问时按名装载引擎程序集，装载不到直接抛，
/// 调用方不会看到「引擎未装配」这种可重试状态。
/// </summary>
public static class SevPlatformHostBackend
{
	private static readonly ISevPlatformHostBackend _engine = LoadEngine();

	/// <summary>已装配的引擎实例；进程内唯一，无外部注入入口。</summary>
	public static ISevPlatformHostBackend Engine => _engine;

	/// <summary>
	/// 本进程是否在托管平台服务端监听（两进程形态的服务端进程）。
	/// 原厂分工：端口结果回灌由客户端做，服务端只把结果回传给客户端；
	/// 服务端若把结果再回灌自己的端口，图像链接口会被 chunk 结构覆盖，下游模块取不到 ImageData。
	/// </summary>
	public static bool HostsPlatformServer => SevPlatformHost.ServerPort != 0;

	/// <summary>
	/// 服务端把流程工作状态推给订阅客户端（原厂工作状态宏 2003，忙碌 1/空闲 0 同一通道，
	/// <c>06061_1806c2eb0</c>）。本进程没有监听时为空操作。
	/// </summary>
	public static void NotifyWorkStatus(ImvsSdkDefine.IMVS_MODULE_WORK_STAUS status)
	{
		SevPlatformHost.BroadcastWorkStatus(status);
	}

	private static ISevPlatformHostBackend LoadEngine()
	{
		Assembly assembly = Assembly.Load("SunEyeVision.Core");
		Type implementation = assembly.GetType("SunEyeVision.Core.SevCorePlatformBackend", throwOnError: true);
		return (ISevPlatformHostBackend)Activator.CreateInstance(implementation);
	}

	/// <summary>
	/// 通知「方案加载结束」。原厂这条是服务端上报（IMVS_SOLUTION_LOAD_END_INFO）经平台消息回调
	/// 到达客户端的；远端模式下由宿主把推送转成这一次调用，进程内模式由后端自己上报。
	/// 客户端 SolutionManager.SyncLoadSolution 就等它解除等待。
	/// </summary>
	/// <summary>
	/// 把服务端上报的一条平台消息交给客户端既有回调链（服务端 → 客户端观察通道）。
	/// 载荷是原厂结构体的原始字节，由 CSevObjectBase 按 infoType 反序列化。
	/// </summary>
	public static void RaisePlatformInfo(uint infoType, byte[] payload)
	{
		SevPlatformHost.RaisePlatformInfo(infoType, payload);
	}

	public static void NotifySolutionLoadEnd(string path, uint status)
	{
		SevPlatformHost.ReportSolutionLoadEnd(path, status);
	}

	/// <summary>上报「方案保存结束」（原厂 infoType 17）；进程内模式保存后必须调用，否则客户端会一直等。</summary>
	public static void NotifySolutionSaveEnd(string path, uint status)
	{
		SevPlatformHost.ReportSolutionSaveEnd(path, status);
	}
}
