using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Log;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Core;

/// <summary>
/// 方案文件（*.Sev）读写。
///
/// 物理格式与原厂 <c>.sol</c> 一致（<see cref="SevSolutionPackageCodec"/>）：ZIP 容器内
/// <c>SolutionFile/VmServer.xml</c>（模块表/连线/订阅/流程）、<c>SolutionFile/MoudleFrame</c>（参数块）、
/// <c>SolutionFile/UiParamData/_{id}+{类型}+{名}</c>（界面状态）、<c>SolutionFile/GlobalScript_0</c>、
/// <c>SolutionFile/ModuleAttachments/*</c>（附件），只换扩展名。
/// 本类只负责对象图 ↔ <see cref="SolutionFile"/> 的映射；物理读写全部委托
/// <see cref="SevSolutionPackageCodec"/>。
///
/// <para>
/// <b>已知遗留（B8 ③ 待清）</b>：子集导出/导入（<see cref="SaveSubsetToBytes"/>／
/// <see cref="DeserializeFromBytes"/>）仍写成旧的 <c>solution.json</c> 单条目容器，
/// 与整方案保存不是同一物理格式。替换前须先确认参数绑定（<c>ParamBindings</c>）在包格式里的承载位置，
/// 否则复制/粘贴会丢全局变量绑定。
/// </para>
///
/// 说明：
///   - 连线信息在对象图里就是模块的 UI 参数（SourceIndex / TargetIndex / Position，见
///     SevModuleSet.LoadConnections 的读取方式），随 UIParams 一起存盘，不另设结构。
///   - 只做对象图 <=> JSON 的映射，不复制业务模型；模块重建走 SevModuleSet.AddModuleByInfo
///     同一条工厂链（模块包缺失时回落到 Core 内置类型，与运行时创建行为一致）。
///   - 标定数据、模板图片等二进制大对象暂不写入方案文件（原厂由服务端单独管理），
///     需要时再按同一容器加条目，不改变 JSON 结构。
/// </summary>
public static class SevSolutionFileStore
{
	public const int SchemaVersion = 1;

	/// <summary>
	/// 早期方案文件没有产品版本字段时的声明版本。
	/// 取值依据：打开方案的两处判据都把 <c>4.0.0</c> 当作"可接受的最低版本"
	/// （<c>host/SunEyeVision.Host/Project/ProjectManager.cs:597</c>、<c>controls/.../ToolControl.xaml.cs:822</c>），
	/// 因此旧文件声明为该版本既不误报"过旧"，也不假装是当前版本。
	/// </summary>
	public const string LegacyProductVersion = "V4.0.0";

	private const string EntryName = "solution.json";

	private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
	{
		WriteIndented = true,
		Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	public sealed class SolutionFile
	{
		public int SchemaVersion { get; set; }

		/// <summary>保存时写入的产品版本（形如 <c>V2.0.0</c>），供打开前做版本比对。</summary>
		public string ProductVersion { get; set; }

		public string SavedAt { get; set; }

		/// <summary>方案名（原厂 <c>SolutionInfo/Solution@SolutionName</c>）。</summary>
		public string SolutionName { get; set; }

		/// <summary>
		/// 打开原厂方案时缓存的 <c>MoudleFrame</c> 原始字节。保存时原样写回、只按槽位覆盖参数值，
		/// 不重建布局——保证除了改动的参数，文件与原厂逐字节一致。
		/// </summary>
		public byte[] ModuleFrameTemplate { get; set; }

		/// <summary>
		/// 其余 ZIP 条目（<c>UiParamData</c>、<c>GlobalScript_0</c>、<c>ModuleAttachments</c> 等）的原始字节，
		/// 保存时原样写回，避免丢失原厂界面状态、脚本与附件。
		/// </summary>
		public Dictionary<string, byte[]> ExtraEntries { get; set; } = new Dictionary<string, byte[]>();

		/// <summary>
		/// 打开原厂方案时保留的 <c>VmServer.xml</c> 原始文档。保存时就地更新
		/// <c>ModuleBase</c> / <c>ModuleCommonConnect</c> / <c>ModuleSubscribe</c> / <c>ProceduresInfo</c>，
		/// 未建模的节点（<c>MainInterfaceInfo</c> 等）原样保留。
		/// </summary>
		public System.Xml.Linq.XDocument SolutionXmlTemplate { get; set; }

		public List<ModuleNode> Procedures { get; set; } = new List<ModuleNode>();

		/// <summary>
		/// 方案级模块（不挂在任何流程下，如全局变量模块 ID 13000）。
		/// 原厂把它们写在 <c>ModulesInfo/ModuleBase</c> 里与普通模块并列
		/// （<c>vm-full.sol</c> 实测：<c>Index="13000" Name="GlobalVariableModule" Type="5"</c>），
		/// 不进 <c>ProcedureBase</c>。
		/// </summary>
		public List<ModuleNode> GlobalModules { get; set; } = new List<ModuleNode>();

		/// <summary>模块间的端口连接。此前只存树、不存连接，方案保存后连线全部丢失。</summary>
		public List<ConnectionNode> Connections { get; set; } = new List<ConnectionNode>();

		/// <summary>
		/// 端口订阅表（原厂 <c>VmServer.xml/ModulesInfo/ModuleSubscribe/Subscribe@Relation</c>）。
		/// 原厂这份表是客户端 <c>RelateIO</c> 的唯一来源（<c>SevModule.LoadModuleRelateIO</c> 经
		/// <c>IMVS_GetMultiModuleSubscribe</c> 取回），与连接表各司其职：连接表只喂前后序模块，
		/// 订阅表才决定端口关联。此前只把订阅里的端口名回填到连线上、丢掉其余行，
		/// 装载后订阅表为空，端口关联永久为空。
		/// </summary>
		public List<SubscriptionNode> Subscriptions { get; set; } = new List<SubscriptionNode>();

		/// <summary>
		/// 全局脚本数据（原厂方案条目 <c>SolutionFile/GlobalScript_0</c> 的 JSON 原文）。
		/// 原厂格式：<c>{Version,ScriptPassword,ScriptContent,ScriptRefences}</c>；没有脚本时为空。
		/// </summary>
		public string ScriptData { get; set; }

		/// <summary>
		/// 流程运行策略（原厂随方案保存）。按 <c>IMVS_PROCEDURE_RUN_POLICY</c> 的原始字节存，
		/// 避免自定义结构没覆盖到的字段在往返中丢失。
		/// </summary>
		public string RunPolicy { get; set; }

		/// <summary>模块结果缓存开关（原厂随方案保存）。</summary>
		public bool ResultBufferEnable { get; set; }

		/// <summary>模块结果缓存数量（原厂随方案保存）。</summary>
		public uint ResultBufferNum { get; set; }

		/// <summary>参数绑定（全局变量绑定 + 模块参数绑定，原厂随方案保存）。</summary>
		public List<ParamBindingNode> ParamBindings { get; set; } = new List<ParamBindingNode>();
	}

	/// <summary>一条端口连接：源模块输出端口 → 目标模块输入端口。</summary>
	public sealed class ConnectionNode
	{
		public uint SrcModuleId { get; set; }

		public string SrcPort { get; set; }

		public uint DstModuleId { get; set; }

		public string DstPort { get; set; }
	}

	/// <summary>
	/// 一条端口订阅（原厂 <c>Subscribe@Relation</c> 的八段：
	/// 订阅方模块 . 订阅方端口 . 发布方模块 . 发布方端口 . 索引模块 . 索引是否常量 . 索引端口 . 保留位）。
	/// 一条图像连线在原厂文件里是四行（Image / Width / Height / PixelFormat），
	/// 本类型逐行保留，不做合并。
	/// </summary>
	public sealed class SubscriptionNode
	{
		public uint SubModuleId { get; set; }

		public string SubInput { get; set; }

		public uint PubModuleId { get; set; }

		public string PubOutput { get; set; }

		public uint IndexModuleId { get; set; }

		public uint IsIndexConstant { get; set; }

		public string Index { get; set; }

		/// <summary>原厂关系串原文；写回时优先按原文输出，保证未建模的部分不丢。</summary>
		public string Raw { get; set; }
	}

	/// <summary>一条参数绑定：绑定项结构体原始字节 + 归属键（全局变量绑定 / 模块参数绑定）。</summary>
	public sealed class ParamBindingNode
	{
		public bool GlobalVar { get; set; }

		public uint ModuleId { get; set; }

		public string ParamName { get; set; }

		public string Data { get; set; }
	}

	public sealed class ModuleNode
	{
		public uint Id { get; set; }

		public string Name { get; set; }

		public string ModuleName { get; set; }

		public uint ModuleType { get; set; }

		/// <summary>模块唯一标识（原厂 <c>Module@Guid</c>）。保存时沿用，保证往返不换 ID。</summary>
		public string Guid { get; set; }

		/// <summary>流程屏蔽全局控制（原厂 <c>ShieldGlobalCtrl</c>，流程对象 +0xe8）。</summary>
		public int ShieldGlobalCtrl { get; set; }

		/// <summary>流程连续执行间隔毫秒（原厂 <c>ContinueExecuteTimGap</c>）。</summary>
		public int ContinueExecuteTimeGap { get; set; } = 100;

		/// <summary>出错是否停止流程（原厂 <c>StopWhenNG</c>）。</summary>
		public bool StopWhenNg { get; set; }

		/// <summary>流程运行超时（原厂 <c>RunTimeout</c>）。</summary>
		public int RunTimeout { get; set; }

		public Dictionary<string, string> Params { get; set; } = new Dictionary<string, string>();

		/// <summary>
		/// 全局变量表（原厂 13000 块自定义数据段的 <c>V440VarData</c> 段，属性式 XML 原文）。
		/// 原厂格式见 vm-full.sol 实测：<c>&lt;Root Version="V440"&gt;&lt;VarItem Index Name Type
		/// CommEnable Combination Remark GroupInfo Guid&gt;&lt;Value/&gt;&lt;/VarItem&gt;&lt;GroupInfo/&gt;&lt;/Root&gt;</c>。
		/// 只有全局变量模块节点会带这一项。
		/// </summary>
		public string VarDataXml { get; set; }

		public Dictionary<string, string> BinaryParams { get; set; } = new Dictionary<string, string>();

		public Dictionary<string, string> UiParams { get; set; } = new Dictionary<string, string>();

		public List<ModuleNode> Children { get; set; } = new List<ModuleNode>();
	}

	/// <summary>写方案文件。失败直接抛出，由 SevSolution.Export 的既有错误处理呈现给用户。</summary>
	public static void Save(SevSolution solution, string path)
	{
		SolutionFile file = new SolutionFile
		{
			SchemaVersion = SchemaVersion,
			ProductVersion = CurrentProductVersion(),
			SavedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
		};
		foreach (SevModule module in solution.Modules)
		{
			if (module is SevProcedure)
			{
				file.Procedures.Add(Capture(module));
				continue;
			}
			// 方案级模块（全局变量 13000）：原厂写在 ModuleBase 里与普通模块并列
			// （vm-full.sol 实测），不进 ProcedureBase，也不当流程处理。
			if (module.ID == SevSolution.GlobalVariableModuleId)
			{
				file.GlobalModules.Add(Capture(module));
			}
		}
		// 完整保存同样要带上连接：方案里的连线此前只存在内存里，保存后全部丢失。
		file.Connections = CaptureConnections(solution.Modules);
		// 运行策略与结果缓存设置随方案保存（原厂由服务端序列化，这里按同一语义补上）。
		// 脚本随方案保存：取脚本宿主当前脚本 JSON（单进程返回文本），没启动或没脚本时为空。
		try
		{
			if (SunEyeVision.GlobalScript.SevGlobalScriptHost.SaveSolution(out string scriptText) == 0
				&& !string.IsNullOrWhiteSpace(scriptText))
			{
				file.ScriptData = scriptText;
			}
		}
		catch (Exception ex)
		{
			SunEyeVision.Log.LogHelper.Error("方案保存：读取全局脚本失败 " + ex.Message);
		}
		file.RunPolicy = ToBase64(solution.ProcedureRunPolicy);
		file.ResultBufferEnable = solution.ModuleResultBufferEnable;
		file.ResultBufferNum = solution.ModuleResultBufferNum;
		// 参数绑定表随方案保存（原厂由服务端序列化）。
		foreach (SevCorePlatformBackend.ParamBindingEntry entry in SevCorePlatformBackend.SnapshotParamBindings())
		{
			file.ParamBindings.Add(new ParamBindingNode
			{
				GlobalVar = entry.GlobalVar,
				ModuleId = entry.ModuleId,
				ParamName = entry.ParamName,
				Data = entry.Item == null ? null : Convert.ToBase64String(entry.Item)
			});
		}
		WriteFile(file, path);
	}

	/// <summary>结构体 → base64（用于整结构随方案保存，避免逐字段漏项）。</summary>
	private static string ToBase64<T>(T value) where T : struct
	{
		int size = Marshal.SizeOf<T>();
		IntPtr buffer = Marshal.AllocHGlobal(size);
		try
		{
			Marshal.StructureToPtr(value, buffer, false);
			byte[] bytes = new byte[size];
			Marshal.Copy(buffer, bytes, 0, size);
			return Convert.ToBase64String(bytes);
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}

	/// <summary>base64 → 结构体；内容为空或长度不符时返回 default（由调用方保持默认值）。</summary>
	private static T FromBase64<T>(string text) where T : struct
	{
		if (string.IsNullOrEmpty(text))
		{
			return default;
		}
		byte[] bytes = Convert.FromBase64String(text);
		if (bytes.Length != Marshal.SizeOf<T>())
		{
			return default;
		}
		IntPtr buffer = Marshal.AllocHGlobal(bytes.Length);
		try
		{
			Marshal.Copy(bytes, 0, buffer, bytes.Length);
			return Marshal.PtrToStructure<T>(buffer);
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}

	private static void WriteFile(SolutionFile file, string path)
	{
		string directory = Path.GetDirectoryName(path);
		if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
		{
			Directory.CreateDirectory(directory);
		}
		// 先写同名临时文件再替换，避免保存中断留下半截方案。
		string temp = path + ".tmp";
		if (File.Exists(temp))
		{
			File.Delete(temp);
		}
		// 物理格式与原厂 .sol 一致（ZIP + VmServer.xml + MoudleFrame），只换扩展名。
		SevSolutionPackageCodec.Write(file, temp);
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		File.Move(temp, path);
	}

	/// <summary>
	/// 子集导出：只捕获给定模块（含其子模块）写出同一容器格式。
	/// 原件由服务端按流程/组切包；本产品没有服务端，用同一容器承载子集，
	/// 导出文件可被本产品读回。
	/// <para>
	/// <b>遗留</b>：<see cref="SaveSubsetToBytes"/> 目前仍写旧的 <c>solution.json</c> 单条目容器（见类注释），
	/// 与整方案包（<see cref="SevSolutionPackageCodec"/>）不是同一物理格式，待 B8 ③ 统一。
	/// 文件路径导出已走原厂包格式。
	/// </para>
	/// </summary>
	public static void SaveSubset(IEnumerable<SevModule> modules, string path)
	{
		SolutionFile file = CaptureSubset(modules);
		WriteFile(file, path);
	}

	/// <summary>
	/// 子集内容：与整方案保存同一套语义，只是范围限定在给定模块树。
	/// 原厂导出流程/组走的是同一套保存调度器（<c>VM_M_ExportProcedureData</c> → 方案保存链
	/// <c>docs/07-工具逆向/native/ModuleFrame/01112_180049430:700-760</c>：模块数据、运行策略、
	/// 全局变量绑定、流程数据、模块参数绑定一起写），因此子集必须同时带上连接、订阅与参数绑定；
	/// 少了其中任何一张，导入回来的流程就是「节点在、但连不起来、取不到值」的半截对象。
	/// </summary>
	private static SolutionFile CaptureSubset(IEnumerable<SevModule> modules)
	{
		SolutionFile file = new SolutionFile
		{
			SchemaVersion = SchemaVersion,
			ProductVersion = CurrentProductVersion(),
			SavedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
		};
		foreach (SevModule module in modules)
		{
			file.Procedures.Add(Capture(module));
		}
		file.Connections = CaptureConnections(modules);
		file.Subscriptions = CaptureSubscriptions(modules);
		HashSet<uint> scope = new HashSet<uint>(ExpandModules(modules).Select(x => x.ID));
		foreach (SevCorePlatformBackend.ParamBindingEntry entry in SevCorePlatformBackend.SnapshotParamBindings())
		{
			if (!scope.Contains(entry.ModuleId))
			{
				continue;
			}
			file.ParamBindings.Add(new ParamBindingNode
			{
				GlobalVar = entry.GlobalVar,
				ModuleId = entry.ModuleId,
				ParamName = entry.ParamName,
				Data = entry.Item == null ? null : Convert.ToBase64String(entry.Item)
			});
		}
		return file;
	}

	/// <summary>
	/// 采集子集范围内的订阅行：订阅方在范围内即保留（发布方可能落在范围外，例如常量/触发串来源），
	/// 与原厂「按流程容器整体打包、外部来源行原样保留」一致。
	/// </summary>
	private static List<SubscriptionNode> CaptureSubscriptions(IEnumerable<SevModule> modules)
	{
		List<SubscriptionNode> list = new List<SubscriptionNode>();
		HashSet<uint> scope = new HashSet<uint>(ExpandModules(modules).Select(x => x.ID));
		foreach (SevResultSubscribe subscription in SevCorePlatformBackend.SnapshotSubscriptions())
		{
			if (subscription == null || !scope.Contains(subscription.SubModuleId))
			{
				continue;
			}
			list.Add(new SubscriptionNode
			{
				SubModuleId = subscription.SubModuleId,
				SubInput = subscription.SubInput,
				PubModuleId = subscription.PubModuleId,
				PubOutput = subscription.PubOutput,
				IndexModuleId = subscription.IndexModuleId,
				Index = subscription.Index,
				IsIndexConstant = subscription.IsIndexConstant
			});
		}
		return list;
	}

	/// <summary>读方案文件并重建对象图。文件不是本产品格式时返回 false，不修改现有对象图。</summary>
	public static bool Load(SevSolution solution, string path)
	{
		// 动态参数登记随方案重建（原厂在服务端对象模型里，换方案即换表）：
		// 必须在读文件前清空，ReadFile 里再按 DynamicParamInfo 重建。
		SevDynamicParamStore.Clear();
		SolutionFile file = ReadFile(path);
		if (file == null || file.SchemaVersion != SchemaVersion)
		{
			// 读取失败的原因已在 ReadFile 记录；版本不符单独记一条，
			// 否则界面只显示「打不开」，没有任何可查线索。
			if (file != null)
			{
				LogHelper.Error($"方案格式版本不符：{path}，文件 {file.SchemaVersion}，本产品 {SchemaVersion}");
			}
			return false;
		}
		ClearGraph(solution);
		// 标记本次加载由文件直接建好客户端对象图；加载结束回调据此跳过 ResetLazyBuilder，
		// 避免 Modules 懒加载按引擎树把同一批模块再建一遍。
		SevSolution.GraphRestoredFromFile = true;
		// 引擎侧模块表同样随方案重建：原厂换方案时服务端清空自己的模块表再按文件重建，
		// 客户端投影再从这里取描述。
		SevEngineWorld.Instance.Reset();
		// 模块表由本文件还原：先标记根集合为已加载，避免还原途中 Modules 懒加载回调引擎造成递归。
		solution.MarkModulesKnownEmpty();
		// 订阅表与连接边同属服务端状态：换方案时一并清空，随后由本文件一次性重建。
		// 原厂装载（ModuleFrame）在同一批里还原模块表、连接表、订阅表，不存在“只还原其中一张”的中间状态。
		SevCorePlatformBackend.ResetResultSubscriptions();
		// 按原厂分工：这里只建“服务端”那一半（模块表/端口/参数/界面状态/连线/订阅）。
		// 客户端对象图由 VmModuleSet.get_Modules → LoadModules 从同一张表建投影，
		// 见 legacy/docs/07-工具逆向/decompiled/Managed/VM.Core.Project/VM.Core/VmModuleSet.cs。
		// 之前在这里顺手建客户端节点，等于同一批模块建两遍，画布与 solution.Modules 会分裂成两份。
		foreach (ModuleNode node in file.Procedures)
		{
			RestoreEngineModule(node, 10999u, "ProcedureModule", isProcedure: true);
		}
		// 方案级模块（全局变量 13000）：原厂由服务端在装载 ModuleBase 时建（vm-full.sol 实测该节点
		// 与普通模块并列），客户端节点随后由 LoadModules → LoadGlobleModules 从
		// IMVS_GetAllGlobalModule 取回。这里只还原服务端侧（模块 + 端口 + 帧块参数）。
		foreach (ModuleNode node in file.GlobalModules ?? new List<ModuleNode>())
		{
			if (node.Id == 0u)
			{
				continue;
			}
			RestoreEngineModule(node, 0u, "GlobalVariableModule");
			// 服务端补建模块对象（客户端由 LoadGlobleModules 建投影，方法内部按是否存在远端连接区分）。
			solution.AttachGlobalModuleObjectForServer(node.Id, "GlobalVariableModule",
				node.ModuleType == 0u ? 5u : node.ModuleType);
		}

		// 图像源：原厂方案只存附件与文件名列表，装载时物化并投影成 ImageNumber / ImagePath{i}。
		// 必须紧跟模块表还原，客户端投影随后从同一张表取参数，否则界面读不到图片列表。
		MaterializeImageSourceAttachments(file);
		// 连接表：前后序模块（客户端 NextModules/PreModules 的唯一来源）。
		foreach (ConnectionNode connection in file.Connections)
		{
			SevEngineWorld.Instance.Connect(connection.SrcModuleId, connection.DstModuleId);
		}
		// 订阅表：端口关联（客户端 RelateIO 的唯一来源）。与连接表同批写入，缺一即为半张表。
		List<SevResultSubscribe> subscriptions = new List<SevResultSubscribe>();
		foreach (SubscriptionNode node in BuildSubscriptions(file))
		{
			subscriptions.Add(new SevResultSubscribe
			{
				SubModuleId = node.SubModuleId,
				SubInput = node.SubInput,
				PubModuleId = node.PubModuleId,
				PubOutput = node.PubOutput,
				IndexModuleId = node.IndexModuleId,
				Index = node.Index,
				IsIndexConstant = node.IsIndexConstant
			});
		}
		SevCorePlatformBackend.RestoreSubscriptions(subscriptions);
		// 运行策略与结果缓存设置随方案还原（老文件没有这两段时保持对象默认值）。
		if (!string.IsNullOrEmpty(file.RunPolicy))
		{
			solution.ProcedureRunPolicy = FromBase64<ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY>(file.RunPolicy);
		}
		solution.ModuleResultBufferEnable = file.ResultBufferEnable;
		if (file.ResultBufferNum != 0u)
		{
			solution.ModuleResultBufferNum = file.ResultBufferNum;
		}
		// 绑定表随方案还原（老文件没有这一段时清空，保持与服务端口径一致）。
		List<SevCorePlatformBackend.ParamBindingEntry> bindings =
			new List<SevCorePlatformBackend.ParamBindingEntry>();
		foreach (ParamBindingNode node in file.ParamBindings ?? new List<ParamBindingNode>())
		{
			bindings.Add(new SevCorePlatformBackend.ParamBindingEntry
			{
				GlobalVar = node.GlobalVar,
				ModuleId = node.ModuleId,
				ParamName = node.ParamName,
				Item = string.IsNullOrEmpty(node.Data) ? null : Convert.FromBase64String(node.Data)
			});
		}
		SevCorePlatformBackend.RestoreParamBindings(bindings);
		// 脚本随方案还原（原厂 LoadSolution 命令）；没有脚本条目时保持引擎当前状态。
		if (!string.IsNullOrWhiteSpace(file.ScriptData))
		{
			SunEyeVision.GlobalScript.SevGlobalScriptHost.LoadSolution(file.ScriptData);
		}

		// 客户端投影不在加载里建：原厂是界面第一次访问 Modules 时由 LoadModules 从树建
		// （VmModuleSet.get_Modules）。这里只失效缓存，让那次访问真正去建。
		solution.ResetLazyBuilder();
		// 全局变量模块：原厂由服务端随方案创建；本产品在对象图建好后补齐，保证全局变量表可挂载。
		solution.EnsureGlobalVariableModule();
		return true;
	}

	/// <summary>
	/// 读方案文件记录的产品版本（原厂 <c>IMVS_GetSolutionVersion</c> 的数据来源）。
	/// 返回 false 表示文件不是本产品格式（无法读取容器），调用方应给"文件不存在/格式不识别"。
	/// </summary>
	public static bool TryReadProductVersion(string path, out string targetVersion, out string currentVersion)
	{
		targetVersion = null;
		currentVersion = CurrentProductVersion();
		SolutionFile file = ReadFile(path);
		if (file == null)
		{
			return false;
		}
		targetVersion = string.IsNullOrEmpty(file.ProductVersion) ? LegacyProductVersion : file.ProductVersion;
		return true;
	}

	/// <summary>当前产品版本串（形如 <c>V2.0.0.0</c>），统一从版本真源读取，不在此处硬编码。</summary>
	private static string CurrentProductVersion()
	{
		return "V" + SunEyeVision.Utility.AppVersionInfo.DisplayVersion;
	}

	/// <summary>采集连接：遍历输出端口的叶子 IO，取已关联的对端端口。</summary>
	private static List<ConnectionNode> CaptureConnections(IEnumerable<SevModule> modules)
	{
		List<ConnectionNode> list = new List<ConnectionNode>();
		int scanned = 0;
		int leafCount = 0;
		// 传进来的是根流程（或子集根），连接在流程下的模块上，必须递归展开。
		foreach (SevModule module in ExpandModules(modules))
		{
			if (module?.Inputs == null)
			{
				continue;
			}
			scanned++;
			// 连接落在输入端：Connect 用 input.InitRelateIO(output) 建立，input.RelateIO 指向源端口。
			foreach (SevIO input in module.Inputs.GetAllLeafIO())
			{
				leafCount++;
				SevIO source = input?.RelateIO;
				if (source?.Root == null)
				{
					continue;
				}
				SunEyeVision.Log.LogHelper.Info($"[连接采集] {source.Root.ID}[{source.Name}] -> {module.ID}[{input.Name}]");
				list.Add(new ConnectionNode
				{
					SrcModuleId = source.Root.ID,
					SrcPort = source.Name,
					DstModuleId = module.ID,
					DstPort = input.Name
				});
			}
		}
		SunEyeVision.Log.LogHelper.Info($"[连接采集] 模块={scanned} 输入叶子={leafCount} 命中={list.Count}");
		return list;
	}

	/// <summary>递归展开模块树（含组内子模块），用于覆盖全部连接的端点。</summary>
	private static IEnumerable<SevModule> ExpandModules(IEnumerable<SevModule> modules)
	{
		if (modules == null)
		{
			yield break;
		}
		foreach (SevModule module in modules)
		{
			if (module == null)
			{
				continue;
			}
			yield return module;
			if (module is SevModuleSet set && set.Modules != null)
			{
				foreach (SevModule child in ExpandModules(set.Modules))
				{
					yield return child;
				}
			}
		}
	}

	/// <summary>
	/// 取方案文件的订阅表：连接表覆盖到的模块对按原厂规则展开（一条图像连线 = 主通道 + 宽/高/像素格式），
	/// 未被任何连线覆盖的订阅行（触发串、常量等不在模块图里的来源）逐行保留。
	/// 这样既不会像之前那样把已展开的端口名再展开一遍（InImageWidthWidth），也不会丢掉原厂的额外订阅。
	/// </summary>
	internal static List<SubscriptionNode> BuildSubscriptions(SolutionFile file)
	{
		List<SubscriptionNode> list = new List<SubscriptionNode>();
		HashSet<string> keys = new HashSet<string>(StringComparer.Ordinal);
		List<ConnectionNode> connections = file.Connections ?? new List<ConnectionNode>();
		HashSet<string> edgePairs = new HashSet<string>(StringComparer.Ordinal);
		foreach (ConnectionNode connection in connections)
		{
			edgePairs.Add(EdgeKey(connection.SrcModuleId, connection.DstModuleId));
		}
		// 原厂额外的订阅行（不属于任何连线）原样保留。
		foreach (SubscriptionNode node in file.Subscriptions ?? new List<SubscriptionNode>())
		{
			if (node != null && !edgePairs.Contains(EdgeKey(node.PubModuleId, node.SubModuleId)))
			{
				Add(node.SubModuleId, node.SubInput, node.PubModuleId, node.PubOutput, node.Raw);
			}
		}
		foreach (ConnectionNode connection in connections)
		{
			string srcPort = connection.SrcPort ?? "Image";
			Add(connection.DstModuleId, connection.DstPort, connection.SrcModuleId, srcPort, null);
			if (IsAuxiliaryPort(connection.DstPort))
			{
				continue;
			}
			if ((connection.DstPort ?? string.Empty).IndexOf("Image", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				Add(connection.DstModuleId, connection.DstPort + "Width", connection.SrcModuleId, "Width", null);
				Add(connection.DstModuleId, connection.DstPort + "Height", connection.SrcModuleId, "Height", null);
				Add(connection.DstModuleId, connection.DstPort + "PixelFormat", connection.SrcModuleId, "PixelFormat", null);
			}
		}
		return list;

		void Add(uint subModuleId, string subInput, uint pubModuleId, string pubOutput, string raw)
		{
			if (string.IsNullOrEmpty(subInput) || string.IsNullOrEmpty(pubOutput))
			{
				return;
			}
			string key = subModuleId + "|" + subInput + "|" + pubModuleId + "|" + pubOutput;
			if (!keys.Add(key))
			{
				return;
			}
			list.Add(new SubscriptionNode
			{
				SubModuleId = subModuleId,
				SubInput = subInput,
				PubModuleId = pubModuleId,
				PubOutput = pubOutput,
				IndexModuleId = pubModuleId,
				Index = "All",
				Raw = raw
			});
		}
	}

	/// <summary>图像通道的辅助端口名（宽/高/像素格式）；这些端口不再派生新一轮辅助订阅。</summary>
	private static bool IsAuxiliaryPort(string portName)
	{
		return !string.IsNullOrEmpty(portName)
			&& (portName.EndsWith("Width", StringComparison.Ordinal)
				|| portName.EndsWith("Height", StringComparison.Ordinal)
				|| portName.EndsWith("PixelFormat", StringComparison.Ordinal));
	}

	private static string EdgeKey(uint srcModuleId, uint dstModuleId)
	{
		return srcModuleId.ToString() + ">" + dstModuleId;
	}

	/// <summary>
	/// 把一组模块序列化成与方案文件同格式的字节流（原厂 IMVS_ExportMultiModuleData / GetModuleExportData）。
	/// 与 SaveSubset 共用 Capture，只是不走文件。
	/// </summary>
	public static byte[] SaveSubsetToBytes(IEnumerable<SevModule> modules)
	{
		SolutionFile file = CaptureSubset(modules);
		using MemoryStream stream = new MemoryStream();
		using (ZipArchive archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
		{
			ZipArchiveEntry entry = archive.CreateEntry(EntryName, CompressionLevel.Optimal);
			using StreamWriter writer = new StreamWriter(entry.Open(), new UTF8Encoding(false));
			writer.Write(JsonSerializer.Serialize(file, JsonOptions));
		}
		return stream.ToArray();
	}

	/// <summary>从字节流解析容器（与 ReadFile 同一格式）；不可识别返回 null。</summary>
	public static SolutionFile DeserializeFromBytes(byte[] payload)
	{
		if (payload == null || payload.Length == 0)
		{
			return null;
		}
		try
		{
			using MemoryStream stream = new MemoryStream(payload, writable: false);
			if (payload.Length < 2 || payload[0] != (byte)'P' || payload[1] != (byte)'K')
			{
				return JsonSerializer.Deserialize<SolutionFile>(Encoding.UTF8.GetString(payload), JsonOptions);
			}
			using ZipArchive archive = new ZipArchive(stream, ZipArchiveMode.Read);
			ZipArchiveEntry entry = archive.GetEntry(EntryName);
			if (entry == null)
			{
				return null;
			}
			using StreamReader reader = new StreamReader(entry.Open(), Encoding.UTF8);
			return JsonSerializer.Deserialize<SolutionFile>(reader.ReadToEnd(), JsonOptions);
		}
		catch (Exception)
		{
			return null;
		}
	}

	/// <summary>取容器里的顶层节点列表（导入时按顺序恢复）。</summary>
	public static IList<ModuleNode> NodesOf(SolutionFile file)
	{
		return file?.Procedures ?? (IList<ModuleNode>)new List<ModuleNode>();
	}

	/// <summary>只校验容器与版本（IMVS_CheckSolution 用）。</summary>
	public static bool Validate(string path)
	{
		return ReadFile(path) != null;
	}

	private static SolutionFile ReadFile(string path)
	{
		if (string.IsNullOrEmpty(path) || !File.Exists(path))
		{
			LogHelper.Error($"方案文件不存在：{path}");
			return null;
		}
		try
		{
			// 物理格式与原厂 .sol 一致（ZIP + VmServer.xml + MoudleFrame），只换扩展名。
			return SevSolutionPackageCodec.Read(path);
		}
		catch (InvalidDataException ex)
		{
			// 格式不符时把具体条目与原因记下来：此前整体吞掉异常，界面只看到「打不开」。
			LogHelper.Error($"方案文件格式不符：{path}：{ex.Message}");
			return null;
		}
		catch (Exception ex)
		{
			LogHelper.Error($"方案文件读取失败：{path}：{ex.GetType().Name}: {ex.Message}");
			return null;
		}
	}

	private static ModuleNode Capture(SevModule module)
	{
		ModuleNode node = new ModuleNode
		{
			Id = module.ID,
			Name = module.Name,
			ModuleName = module.StrModuleName,
			ModuleType = ((SunEyeVision.Controls.Interface.ISevModule)module).ModuleType
		};
		foreach (KeyValuePair<string, string> pair in module.ParamValues)
		{
			if (module.IsTransientParamCore(pair.Key))
			{
				continue;
			}
			node.Params[pair.Key] = pair.Value;
		}
		foreach (KeyValuePair<string, byte[]> pair2 in module.ParamBinary)
		{
			if (module.IsTransientParamCore(pair2.Key))
			{
				continue;
			}
			node.BinaryParams[pair2.Key] = Convert.ToBase64String(pair2.Value ?? Array.Empty<byte>());
		}
		foreach (KeyValuePair<string, byte[]> pair3 in module.UIParams)
		{
			node.UiParams[pair3.Key] = Convert.ToBase64String(pair3.Value ?? Array.Empty<byte>());
		}
		// 模块自有结构（原厂块内自定义数据段）：全局变量表走 V440VarData（属性式 XML）。
		node.VarDataXml = module.ExportCustomData();
		if (module.ID == SevSolution.GlobalVariableModuleId && string.IsNullOrEmpty(node.VarDataXml))
		{
			SunEyeVision.Log.LogHelper.Error($"[方案保存] 全局变量模块未导出变量表：类型={module.GetType().FullName}");
		}
		if (module is SevModuleSet set)
		{
			foreach (SevModule child in set.Modules)
			{
				node.Children.Add(Capture(child));
			}
		}
		return node;
	}

	/// <summary>
	/// 参数值解码。原厂界面参数文本条目里两种表示并存：二进制型写 base64，字符串型直接写明文
	/// （证据：原厂方案 <c>3333.sev</c> 的 <c>UiParamData/_2+0+ImageSource</c> 中
	/// <c>SourceIndex</c> 的值就是明文「轮廓匹配1」，而 <c>GUID</c>/<c>Position</c> 是 base64）。
	/// 所以不能一律按 base64 解：能解则用解出的字节，否则按 UTF-8 原文存。
	/// 已知限制：恰好是 4 倍数且全为 base64 字符的明文会被当成 base64（原厂靠参数类型区分，
	/// 我方没有该类型表，只能按内容判断）。
	/// </summary>
	internal static byte[] DecodeParamBytes(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return Array.Empty<byte>();
		}
		try
		{
			return Convert.FromBase64String(value);
		}
		catch (FormatException)
		{
			return Encoding.UTF8.GetBytes(value);
		}
	}

	/// <summary>
	/// 把一个模块节点写进引擎侧模块表（原厂服务端在装载方案时做的事）：
	/// 建模块、装端口声明、写运行参数/二进制参数/界面状态，并递归子节点。
	/// </summary>
	private static void RestoreEngineModule(ModuleNode node, uint parentId, string procedureModuleName, bool isProcedure = false)
	{
		string moduleName = node.ModuleType == ProcedureModuleType ? procedureModuleName : ModuleNameOf(node);
		// 原厂：流程是 ModuleType=1 的节点（SevSolutionFileStore 旧代码同样固定写 1）；
		// XML 里流程节点没有 Type 字段，直接用 node.ModuleType 会得到 0，
		// 导致流程注册表统计为 0（RebuildProcessRegistry 数量=0，界面无流程可选）。
		uint moduleType = isProcedure ? 1u : node.ModuleType;
		SevEngineModule engine = SevEngineWorld.Instance.Add(node.Id, node.Name ?? string.Empty,
			moduleName, parentId, moduleType);
		if (engine == null)
		{
			SunEyeVision.Log.LogHelper.Error($"[引擎还原] 建模块失败 id={node.Id} name={node.Name}");
			return;
		}
		string moduleDir = null;
		SevSolution.ModulePathList?.TryGetValue(ModuleNameOf(node), out moduleDir);
		SevEngineWorld.FillPorts(engine, moduleDir);
		foreach (KeyValuePair<string, string> pair in node.Params)
		{
			engine.Parameters[pair.Key] = pair.Value;
		}
		foreach (KeyValuePair<string, string> pair in node.BinaryParams)
		{
			engine.BinaryParameters[pair.Key] = DecodeParamBytes(pair.Value);
		}
		foreach (KeyValuePair<string, string> pair in node.UiParams)
		{
			engine.UiParameters[pair.Key] = DecodeParamBytes(pair.Value);
		}
		// 自定义数据段（全局变量表的 V440VarData）：随模块一起交给引擎侧，
		// 客户端节点建好后由 SevGlobalVariableModule.EnsureLoaded 从 UI 参数取回并解析。
		if (!string.IsNullOrEmpty(node.VarDataXml))
		{
			engine.UiParameters[SevSolutionPackageCodec.VarDataSectionName] =
				System.Text.Encoding.UTF8.GetBytes(node.VarDataXml);
		}
		foreach (ModuleNode child in node.Children)
		{
			RestoreEngineModule(child, node.Id, procedureModuleName);
		}
	}

	/// <summary>
	/// 还原图像源的本地图片列表。
	///
	/// 原厂方案里图片本体在 <c>SolutionFile/ModuleAttachments</c>，模块参数只存文件名列表
	/// （<c>ImageNameList</c> / <c>SelectedImageList</c>）；装载时由平台把附件物化成运行时文件，
	/// 再把列表投影成客户端参数 <c>ImageNumber</c> + <c>ImagePath{i}</c>
	/// （原厂界面 ImageListPanelBase:448/467 读的就是这一组）。
	///
	/// 证据：ImageSourceModule/0x180018560（读两个列表参数、按附件目录解析、文件缺失记日志跳过）、
	/// ImageSourceModule/0x1800171a0（保存时逐张入包后写两个列表）；原厂样本 ext-test.sol 的
	/// <c>ModuleAttachments/0106000-*.bmp</c> 与 <c>CurrentImagePath</c> 中的 <c>&lt;RootPath&gt;</c> 占位。
	/// </summary>
	private static void MaterializeImageSourceAttachments(SolutionFile file)
	{
		string tempDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Applications", "ImageTemp", "SevImageSrcTemp");
		int handled = 0;
		foreach (ModuleNode node in AllNodes(file))
		{
			if (!string.Equals(node.ModuleName, SevSolutionPackageCodec.ImageSourceModuleName, StringComparison.Ordinal))
			{
				continue;
			}
			IDictionary<string, string> parameters = SevEngineWorld.Instance.Params(node.Id);
			if (parameters == null || parameters.Count == 0)
			{
				continue;
			}
			List<string> names = SplitNames(parameters.TryGetValue("ImageNameList", out string rawNames) ? rawNames : null);
			if (names.Count == 0)
			{
				// 旧格式文件：ImageNumber / ImagePath{i} 已随参数块还原，无需物化。
				continue;
			}
			handled++;
			if (!Directory.Exists(tempDir))
			{
				Directory.CreateDirectory(tempDir);
			}
			List<string> paths = new List<string>();
			foreach (string name in names)
			{
				byte[] payload = FindAttachment(file, name);
				if (payload == null)
				{
					SunEyeVision.Log.LogHelper.Error($"[图像源还原] 附件缺失：模块={node.Id},附件={name}");
					continue;
				}
				string target = Path.Combine(tempDir, name);
				FileInfo info = new FileInfo(target);
				if (!info.Exists || info.Length != payload.Length)
				{
					File.WriteAllBytes(target, payload);
				}
				paths.Add(target);
			}
			parameters["ImageNumber"] = paths.Count.ToString(CultureInfo.InvariantCulture);
			for (int i = 0; i < paths.Count; i++)
			{
				parameters["ImagePath" + i] = paths[i];
			}
			for (int i = paths.Count; parameters.ContainsKey("ImagePath" + i); i++)
			{
				parameters.Remove("ImagePath" + i);
			}
			// 当前图：文件里以 <RootPath> 占位保存（原厂装入时同一步替换）；还原后不存在则退回列表首张。
			string current = parameters.TryGetValue("CurrentImagePath", out string stored)
				? SevSolutionPackageCodec.ResolveRootPath(stored)
				: string.Empty;
			if (paths.Count > 0 && (string.IsNullOrEmpty(current) || !File.Exists(current)))
			{
				current = paths[0];
				SunEyeVision.Log.LogHelper.Info($"[图像源还原] 模块={node.Id} 当前图缺失，退回列表首张:{Path.GetFileName(current)}");
			}
			if (!string.IsNullOrEmpty(current))
			{
				parameters["CurrentImagePath"] = current;
			}
			List<string> selected = SplitNames(
				parameters.TryGetValue("SelectedImageList", out string rawSelected) ? rawSelected : null);
			if (selected.Count > 0)
			{
				List<string> selectedPaths = new List<string>();
				foreach (string name in selected)
				{
					int index = names.FindIndex(n => string.Equals(n, name, StringComparison.OrdinalIgnoreCase));
					if (index >= 0 && index < paths.Count)
					{
						selectedPaths.Add(paths[index]);
					}
				}
				parameters["GetAllExecutePic"] = string.Join("|", selectedPaths);
			}
			SunEyeVision.Log.LogHelper.Info($"[图像源还原] 模块={node.Id},附件={paths.Count}张,当前={Path.GetFileName(current)}");
		}
		if (handled > 0)
		{
			SunEyeVision.Log.LogHelper.Info($"[图像源还原] 共处理 {handled} 个图像源模块，临时目录={tempDir}");
		}
	}

	private static byte[] FindAttachment(SolutionFile file, string name)
	{
		string key = SevSolutionPackageCodec.AttachmentPrefix + name;
		foreach (KeyValuePair<string, byte[]> pair in file.ExtraEntries)
		{
			if (string.Equals(pair.Key.Replace('\\', '/'), key, StringComparison.OrdinalIgnoreCase))
			{
				return pair.Value;
			}
		}
		return null;
	}

	private static List<string> SplitNames(string value)
	{
		List<string> result = new List<string>();
		if (string.IsNullOrEmpty(value))
		{
			return result;
		}
		foreach (string item in value.Split(SevSolutionPackageCodec.ListSeparator, StringSplitOptions.RemoveEmptyEntries))
		{
			string name = item.Trim();
			if (name.Length > 0)
			{
				result.Add(name);
			}
		}
		return result;
	}

	private static IEnumerable<ModuleNode> AllNodes(IEnumerable<ModuleNode> roots)
	{
		foreach (ModuleNode node in roots)
		{
			yield return node;
			foreach (ModuleNode child in AllNodes(node.Children))
			{
				yield return child;
			}
		}
	}

	/// <summary>流程树 + 方案级模块（全局变量 13000 等）的全部节点。</summary>
	internal static IEnumerable<ModuleNode> AllNodes(SolutionFile file)
	{
		return AllNodes(file.Procedures).Concat(file.GlobalModules ?? Enumerable.Empty<ModuleNode>());
	}

	private static void RestoreModule(SevModule module, ModuleNode node, List<SevModule> created, Dictionary<uint, uint> idMap)
	{
		foreach (KeyValuePair<string, string> pair in node.Params)
		{
			module.ParamValues[pair.Key] = pair.Value;
		}
		foreach (KeyValuePair<string, string> pair2 in node.BinaryParams)
		{
			module.ParamBinary[pair2.Key] = Convert.FromBase64String(pair2.Value);
		}
		foreach (KeyValuePair<string, string> pair3 in node.UiParams)
		{
			module.UIParams[pair3.Key] = Convert.FromBase64String(pair3.Value);
		}
		// 参数是方案文件里的投影，模块内部状态（如全局变量表）需据此重建。
		module.NotifyParamsRestored();
		if (module is not SevModuleSet set)
		{
			return;
		}
		// 子集合同样由文件还原，先标记已加载，避免挂子节点时触发引擎回调形成递归。
		set.MarkModulesKnownEmpty();
		foreach (ModuleNode childNode in node.Children)
		{
			// 导入是往现有方案里加一段，ID 必须重新分配（原厂由服务端分配，不复用文件里的 ID），
			// 否则新节点会与现有模块撞号，连接与订阅也会指回别人的模块。
			uint childId = childNode.ModuleType == GroupModuleType ? SevSolution.NextGroupId() : SevSolution.NextModuleId();
			AttachChild(set, childNode, childId, created, idMap);
		}
	}

	/// <summary>
	/// 导入：把导出容器里的顶层节点恢复到指定父节点下（原厂 <c>IMVS_ImportProcess</c> /
	/// <c>IMVS_ImportGroupModule</c> / <c>IMVS_ImportModuleDataEx</c> 的服务端侧动作）。
	/// <paramref name="parent"/> 为 null 时顶层流程挂到方案根，否则挂到该父节点下。
	/// 所有节点重新分配 ID（原厂由服务端分配，不复用文件里的 ID），并调用模块的
	/// <see cref="SevModule.ImportProcess"/> 钩子（原厂 <c>VmSolution.ModifyImportGroup</c> 同款后处理）。
	/// </summary>
	/// <returns>至少恢复出一个节点返回 true；容器不可读或版本不符返回 false。</returns>
	public static bool ImportInto(SevModule parent, byte[] payload, out SevModule imported)
	{
		imported = null;
		SolutionFile file = DeserializeFromBytes(payload);
		if (file == null || file.SchemaVersion != SchemaVersion)
		{
			return false;
		}
		SevSolution solution = SevSolution.Instance;
		if (solution == null || file.Procedures == null)
		{
			return false;
		}
		List<SevModule> created = new List<SevModule>();
		// 文件里的 ID 与新建对象的 ID 必然不同（原厂由服务端重新分配），
		// 连接/订阅/参数绑定都要按这张映射改写成新 ID，否则会指向不存在或别人的模块。
		Dictionary<uint, uint> idMap = new Dictionary<uint, uint>();
		foreach (ModuleNode node in file.Procedures)
		{
			SevModule module = ImportNode(solution, parent, node, created, idMap);
			if (module != null && imported == null)
			{
				imported = module;
			}
		}
		if (created.Count == 0)
		{
			return false;
		}
		RestoreSubsetReferences(file, idMap);
		// 原厂导入后对被标记为「需特殊处理」的模块调用 ImportProcess()（VmSolution.ModifyImportGroup）。
		foreach (SevModule module in created)
		{
			if (module.IsImportProcess)
			{
				module.ImportProcess();
			}
		}
		return true;
	}

	/// <summary>
	/// 导入后恢复子集里的连接、订阅与参数绑定（按新 ID 映射）。
	/// 原厂导出流程/组走方案保存链（ModuleFrame/01112:700-760 同时写模块数据、连接、订阅、绑定），
	/// 导入侧对称恢复；此前只恢复节点树，导入回来的流程「节点在、连线与端口关联全空」。
	/// </summary>
	private static void RestoreSubsetReferences(SolutionFile file, Dictionary<uint, uint> idMap)
	{
		// 连接表：前后序模块。端点不在本次导入范围内（发布方在外部）时跳过该边。
		foreach (ConnectionNode connection in file.Connections ?? new List<ConnectionNode>())
		{
			if (idMap.TryGetValue(connection.SrcModuleId, out uint src)
				&& idMap.TryGetValue(connection.DstModuleId, out uint dst))
			{
				SevEngineWorld.Instance.Connect(src, dst);
			}
		}
		// 订阅表：端口关联。文件里有就按文件（含外部来源行），没有则由连接表按原厂规则展开。
		List<SevResultSubscribe> subscriptions = new List<SevResultSubscribe>();
		foreach (SubscriptionNode node in BuildSubscriptions(file))
		{
			uint subModuleId = idMap.TryGetValue(node.SubModuleId, out uint sub) ? sub : 0u;
			if (subModuleId == 0u)
			{
				continue;
			}
			uint pubModuleId = idMap.TryGetValue(node.PubModuleId, out uint pub) ? pub : node.PubModuleId;
			uint indexModuleId = idMap.TryGetValue(node.IndexModuleId, out uint index) ? index : node.IndexModuleId;
			subscriptions.Add(new SevResultSubscribe
			{
				SubModuleId = subModuleId,
				SubInput = node.SubInput,
				PubModuleId = pubModuleId,
				PubOutput = node.PubOutput,
				IndexModuleId = indexModuleId,
				Index = node.Index,
				IsIndexConstant = node.IsIndexConstant
			});
		}
		SevCorePlatformBackend.AddSubscriptions(subscriptions);
		// 参数绑定：全局变量绑定与模块参数绑定。只有模块在本次导入范围内才有意义。
		foreach (ParamBindingNode node in file.ParamBindings ?? new List<ParamBindingNode>())
		{
			if (!idMap.TryGetValue(node.ModuleId, out uint moduleId)
				|| string.IsNullOrEmpty(node.ParamName)
				|| string.IsNullOrEmpty(node.Data))
			{
				continue;
			}
			SevPlatformHostBackend.Engine.SetParamBinding(
				node.GlobalVar, moduleId, node.ParamName, Convert.FromBase64String(node.Data));
		}
	}

	/// <summary>从文件导入（原厂导入入口的参数是文件路径）。文件不可读返回 false，由调用方给错误码。</summary>
	public static bool ImportFromFile(SevModule parent, string path, out SevModule imported)
	{
		imported = null;
		if (string.IsNullOrEmpty(path) || !File.Exists(path))
		{
			return false;
		}
		byte[] payload;
		try
		{
			payload = File.ReadAllBytes(path);
		}
		catch (IOException ex)
		{
			SunEyeVision.Log.LogHelper.Error("导入文件读取失败:" + path + " " + ex.Message);
			return false;
		}
		catch (UnauthorizedAccessException ex)
		{
			SunEyeVision.Log.LogHelper.Error("导入文件无访问权限:" + path + " " + ex.Message);
			return false;
		}
		return ImportInto(parent, payload, out imported);
	}

	/// <summary>恢复一个顶层节点：流程作为新流程挂到方案根，其它类型挂到父节点下。</summary>
	private static SevModule ImportNode(SevSolution solution, SevModule parent, ModuleNode node, List<SevModule> created, Dictionary<uint, uint> idMap)
	{
		if (node == null)
		{
			return null;
		}
		if (node.ModuleType == ProcedureModuleType && parent == null)
		{
			ImvsSdkDefine.IMVS_PROCESS_INFO info = new ImvsSdkDefine.IMVS_PROCESS_INFO
			{
				nProcID = SevSolution.NextProcedureId(),
				strProcName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(node.Name ?? string.Empty, 64),
				nModuleType = ProcedureModuleType,
				strProcGUID = new byte[256],
				nInitErrorCode = 0,
				nReserved = new uint[4]
			};
			SevModule procedure = solution.AddModuleByInfo(info);
			if (procedure == null)
			{
				return null;
			}
			if (!string.IsNullOrEmpty(node.ModuleName))
			{
				procedure.StrModuleName = node.ModuleName;
			}
			created.Add(procedure);
			idMap[node.Id] = procedure.ID;
			RestoreModule(procedure, node, created, idMap);
			return procedure;
		}
		SevModuleSet target = parent as SevModuleSet ?? solution;
		// 导入只重新分配 ID（原厂实测 6.12：复制得到新 id）；名称沿用文件里的值，
		// 避免冲掉用户显式改名（实测证据不足以证明原厂会重算名称）。
		uint newId = node.ModuleType == GroupModuleType ? SevSolution.NextGroupId() : SevSolution.NextModuleId();
		return AttachChild(target, node, newId, created, idMap);
	}

	private const uint ProcedureModuleType = 1u;

	private const uint GroupModuleType = 20u;

	/// <summary>
	/// 在父集合下建一个节点并递归恢复子树。
	/// 组节点必须用 <see cref="IMVSGroup"/> 承载，否则子模块会丢失（组是容器，不能退化成普通模块）。
	/// </summary>
	private static SevModule AttachChild(SevModuleSet set, ModuleNode node, uint id, List<SevModule> created = null, Dictionary<uint, uint> idMap = null)
	{
		ImvsSdkDefine.IMVS_MODULE_INFO info = new ImvsSdkDefine.IMVS_MODULE_INFO
		{
			nNodeID = id,
			strDisplayName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(node.Name ?? string.Empty, 256),
			strModuleName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(ModuleNameOf(node), 64),
			nModuleType = node.ModuleType,
			nProcessID = ((SevModule)set).ID,
			strModuleGUID = new byte[256],
			nReserved = new uint[4]
		};
		SevEngineModule engineModule = SevEngineWorld.Instance.Add(id, node.Name ?? string.Empty,
			ModuleNameOf(node), ((SevModule)set).ID, node.ModuleType);
		SevEngineWorld.FillPorts(engineModule, SevSolution.ModulePathList != null
			&& SevSolution.ModulePathList.TryGetValue(ModuleNameOf(node), out string moduleDir) ? moduleDir : null);
		SevModule child;
		if (node.ModuleType == GroupModuleType)
		{
			child = new IMVSGroup(info);
			child.PreAddModuleTo(set);
			((IChildren)set).Children.Add(child);
		}
		else
		{
			child = set.AddModuleByInfo(info);
			// AddModuleByInfo 只把节点放进集合，不设 Parent。组分支上面已显式 PreAddModuleTo，
			// 工具分支同样必须设，否则导入出来的节点 Parent 为空：改名（SevModule.Name setter
			// → PreModules → LoadNextAndPreModules）会在 (Parent as SevModuleSet) 上抛 NRE。
			child?.PreAddModuleTo(set);
		}
		if (child == null)
		{
			SunEyeVision.Log.LogHelper.Error($"[挂接失败] {node.Name} moduleName={ModuleNameOf(node)} parent={((SevModule)set).ID}");
			return null;
		}
		created?.Add(child);
		if (idMap != null)
		{
			idMap[node.Id] = child.ID;
		}
		RestoreModule(child, node, created, idMap);
		return child;
	}

	private static string ModuleNameOf(ModuleNode node)
	{
		if (!string.IsNullOrEmpty(node.ModuleName))
		{
			return node.ModuleName;
		}
		if (node.ModuleType == GroupModuleType)
		{
			return "IMVSGroup";
		}
		return node.ModuleType == ProcedureModuleType ? "ProcedureModule" : string.Empty;
	}

	private static void ClearGraph(SevSolution solution)
	{
		solution.Modules.Clear();
		solution.AllModules.Clear();
	}
}
