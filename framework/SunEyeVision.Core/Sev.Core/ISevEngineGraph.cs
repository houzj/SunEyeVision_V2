using System.Collections.Generic;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Core;

/// <summary>
/// 引擎侧访问对象图的唯一契约。
/// </summary>
/// <remarks>
/// 原厂分工：引擎（原生 <c>PlatformManager</c>）持有并直接操作自己的对象图，对象模型（<c>VM.Core</c>）
/// 在客户端进程只作代理；两侧不共享字段，各自通过平台接口通信。
/// 本产品引擎是托管的，引擎实现（<c>SevCorePlatformBackend</c>）要搬迁到服务端程序集后，
/// 与对象模型不再同程序集。本接口把「引擎实际需要的那部分访问」收敛成显式契约，
/// 使引擎实现不依赖对象模型的内部字段，也不扩大对象的公开面。
/// <para>
/// 显式实现口径：`SevSolution` 以显式接口实现方式提供，原有公开成员保持不变。
/// </para>
/// </remarks>
public interface ISevEngineGraph
{
	/// <summary>按 id 取模块（流程、组、工具节点统一在此图内）。不存在返回 <see langword="null"/>。</summary>
	SevModule FindModule(uint moduleId);

	/// <summary>枚举图中全部模块（含流程与组）。</summary>
	IReadOnlyList<SevModule> EnumerateModules();

	/// <summary>图中模块总数（含流程与组）。</summary>
	int ModuleCount { get; }

	/// <summary>有序根流程集合（仅第一层流程，不含组与工具节点）。</summary>
	IEnumerable<SevModule> RootModules { get; }

	/// <summary>当前方案文件路径（未保存时为空字符串）。</summary>
	string SolutionPath { get; }

	/// <summary>方案是否有未保存修改。</summary>
	bool IsModified { get; }

	/// <summary>标记方案已修改（原厂由编辑操作触发）。</summary>
	void MarkModified();

	/// <summary>清除修改标记（原厂在加载/保存完成后调用）。</summary>
	void ClearModified();

	/// <summary>分配一个新的模块 id（单一分配来源，加载旧方案后不与既有 id 冲突）。</summary>
	uint AllocateModuleId();

	/// <summary>通知「流程导入完成」（原厂由服务端回推 <c>IMVS_IMPORT_PROCEDURE_END_INFO</c>）。</summary>
	void NotifyProcedureImported(SevProcedure procedure, int errorCode);

	/// <summary>通知「组导入完成」（原厂由服务端回推 <c>IMVS_IMPORT_GROUP_END_INFO</c>）。</summary>
	void NotifyGroupImported(SevModule group, int errorCode);

	/// <summary>模块数量上限（原厂由平台配置下发）。</summary>
	int MaxModuleCount { get; }

	/// <summary>自动保存方案开关状态。</summary>
	uint AutoSaveSolState { get; set; }

	/// <summary>流程可重入开关。</summary>
	bool ProcedureReentrantEnable { get; set; }

	/// <summary>流程可重入并发数。</summary>
	uint ProcedureReentrantNum { get; set; }

	/// <summary>模块结果缓存开关。</summary>
	bool ModuleResultBufferEnable { get; set; }

	/// <summary>模块结果缓存数量。</summary>
	uint ModuleResultBufferNum { get; set; }

	/// <summary>流程运行策略。</summary>
	ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY ProcedureRunPolicy { get; set; }
}
