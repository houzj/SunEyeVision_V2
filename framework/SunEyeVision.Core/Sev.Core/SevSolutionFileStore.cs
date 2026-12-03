using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.Json;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Core;

/// <summary>
/// 方案文件（*.Sev）读写。
///
/// 原厂方案由原生服务端以私有二进制格式写入/读出（IMVS_SaveSolution / IMVS_LoadSolution），
/// 本产品没有服务端，改用自有可读格式承载同一份对象图语义：
///
///   容器：ZIP（扩展名 *.Sev）
///   内容：solution.json（SchemaVersion + 流程/模块树 + 全局模块分区 + 运行参数 + 二进制参数 + UI 参数）
///
/// 说明：
///   - 连线信息在对象图里就是模块的 UI 参数（SourceIndex / TargetIndex / Position，见
///     SevModuleSet.LoadConnections 的读取方式），随 UIParams 一起存盘，不另设结构。
///   - 只做对象图 <=> JSON 的映射，不复制业务模型；模块重建走 SevModuleSet.AddModuleByInfo
///     同一条工厂链（模块包缺失时回落到 Core 内置类型，与运行时创建行为一致）。
///   - SchemaVersion 2：新增 GlobalModules 分区（全局变量等 IsGlobalModu 模块不再混在流程列表里，
///     否则读回时会被当成流程重建）。1 版文件没有该分区，按「无全局模块」读入，仍可打开。
///   - SchemaVersion 3：模块节点新增 IsForbidden（模块禁用位随方案保存；原厂由服务端保存该状态）。
///     1/2 版文件没有该字段，按「未禁用」读入，仍可打开。
///   - SchemaVersion 4：流程节点新增 StopWhenNg / WaitTime（原厂服务端按流程保存的 NG 停止动作与
///     执行等待时间，见 <c>IMVS_SetProcRunParam</c> 标志位 4/8）。1–3 版文件没有这两个字段，
///     按「不停止 / 0 毫秒」读入，仍可打开。
///   - 标定数据、模板图片等二进制大对象暂不写入方案文件（原厂由服务端单独管理），
///     需要时再按同一容器加条目，不改变 JSON 结构。
/// </summary>
internal static class SevSolutionFileStore
{
	public const int SchemaVersion = 4;

	/// <summary>仍可读入的最低格式版本（v1 无 GlobalModules 分区、v2 无模块禁用位、v3 无流程运行参数）。</summary>
	public const int MinSupportedSchemaVersion = 1;

	private const string EntryName = "solution.json";

	private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
	{
		WriteIndented = true,
		Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	internal sealed class SolutionFile
	{
		public int SchemaVersion { get; set; }

		public string SavedAt { get; set; }

		/// <summary>全局模块（方案级变量/通讯等，<see cref="SevModule.IsGlobalModu"/>）。</summary>
		public List<ModuleNode> GlobalModules { get; set; } = new List<ModuleNode>();

		public List<ModuleNode> Procedures { get; set; } = new List<ModuleNode>();
	}

	internal sealed class ModuleNode
	{
		public uint Id { get; set; }

		public string Name { get; set; }

		public string ModuleName { get; set; }

		public uint ModuleType { get; set; }

		/// <summary>模块禁用位（原厂由服务端保存；右键「禁用」写入，见 SevModule.IsForbidden）。</summary>
		public bool IsForbidden { get; set; }

		/// <summary>
		/// 流程 NG 停止动作（仅流程节点有值；原厂服务端存 <c>[proc+0x2a4]</c>，
		/// 见 SevProcedure._IsProcessRunStop）。
		/// </summary>
		public bool StopWhenNg { get; set; }

		/// <summary>
		/// 流程执行等待时间，毫秒（仅流程节点有值；原厂服务端存 <c>[proc+0x2a8]</c>，
		/// 见 SevProcedure.processWaitTime）。
		/// </summary>
		public uint WaitTime { get; set; }

		public Dictionary<string, string> Params { get; set; } = new Dictionary<string, string>();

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
			SavedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
		};
		foreach (SevModule module in solution.Modules)
		{
			if (module.IsGlobalModu)
			{
				file.GlobalModules.Add(Capture(module));
			}
			else
			{
				file.Procedures.Add(Capture(module));
			}
		}
		WriteFile(file, path);
	}

	private static void WriteFile(SolutionFile file, string path)
	{
		string json = JsonSerializer.Serialize(file, JsonOptions);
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
		using (FileStream stream = File.Create(temp))
		{
			using ZipArchive archive = new ZipArchive(stream, ZipArchiveMode.Create);
			ZipArchiveEntry entry = archive.CreateEntry(EntryName, CompressionLevel.Optimal);
			using StreamWriter writer = new StreamWriter(entry.Open(), new UTF8Encoding(false));
			writer.Write(json);
		}
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		File.Move(temp, path);
	}

	/// <summary>
	/// 子集导出：只捕获给定模块（含其子模块）写出同一容器格式。
	/// 原件由服务端按流程/组切包；本产品没有服务端，用同一 solution.json 容器承载子集，
	/// 导出文件可被本产品读回（不保证与原厂包互通）。
	/// </summary>
	public static void SaveSubset(IEnumerable<SevModule> modules, string path)
	{
		SolutionFile file = new SolutionFile
		{
			SchemaVersion = SchemaVersion,
			SavedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
		};
		foreach (SevModule module in modules)
		{
			file.Procedures.Add(Capture(module));
		}
		WriteFile(file, path);
	}

	/// <summary>读方案文件并重建对象图。文件不是本产品格式时返回 false，不修改现有对象图。</summary>
	public static bool Load(SevSolution solution, string path)
	{
		SolutionFile file = ReadFile(path);
		if (file == null || file.SchemaVersion < MinSupportedSchemaVersion || file.SchemaVersion > SchemaVersion)
		{
			return false;
		}
		ClearGraph(solution);
		// 全局模块先建：其它模块的输入端口要能从全局变量端口恢复订阅（SevModule.cs:4540）。
		RestoreGlobalModules(solution, file.GlobalModules);
		foreach (ModuleNode node in file.Procedures)
		{
			ImvsSdkDefine.IMVS_PROCESS_INFO info = new ImvsSdkDefine.IMVS_PROCESS_INFO
			{
				nProcID = node.Id,
				strProcName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(node.Name ?? string.Empty, 64),
				nModuleType = node.ModuleType,
				strProcGUID = new byte[256],
				nInitErrorCode = 0,
				nReserved = new uint[4]
			};
			SevModule procedure = solution.AddModuleByInfo(info);
			if (procedure == null)
			{
				continue;
			}
			procedure.StrModuleName = node.ModuleName;
			RestoreModule(procedure, node);
		}
		return true;
	}

	/// <summary>只校验容器与版本（IMVS_CheckSolution 用）。</summary>
	public static bool Validate(string path)
	{
		return ReadFile(path) != null;
	}

	private static SolutionFile ReadFile(string path)
	{
		try
		{
			if (string.IsNullOrEmpty(path) || !File.Exists(path))
			{
				return null;
			}
			using FileStream stream = File.OpenRead(path);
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

	/// <summary>
	/// 重建全局模块分区（全局变量等）。
	/// 原厂由服务端全局模块清单回填（SevSolution.LoadGlobleModules:2147 → CreatModuleByInfo + PreAddModuleTo + Modules.Add），
	/// 这里用同一条重建链，只是数据来自方案文件。
	/// </summary>
	private static void RestoreGlobalModules(SevSolution solution, List<ModuleNode> nodes)
	{
		if (nodes == null)
		{
			return;
		}
		foreach (ModuleNode node in nodes)
		{
			ImvsSdkDefine.IMVS_MODULE_INFO info = new ImvsSdkDefine.IMVS_MODULE_INFO
			{
				nNodeID = node.Id,
				strDisplayName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(node.Name ?? string.Empty, 256),
				strModuleName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(node.ModuleName ?? string.Empty, 64),
				nModuleType = node.ModuleType,
				strModuleGUID = new byte[256],
				nReserved = new uint[4]
			};
			SevModule module = SevModuleSet.CreatModuleByInfo(info);
			module.PreAddModuleTo(solution);
			solution.Modules.Add(module);
			RestoreModule(module, node);
			// 参数恢复后按变量表重建输出端口（原厂 GlobalVariableModuleTool.InitGlobalIo 的调用时机）。
			module.InitGlobalIo();
		}
	}

	private static ModuleNode Capture(SevModule module)
	{
		ModuleNode node = new ModuleNode
		{
			Id = module.ID,
			Name = module.Name,
			ModuleName = module.StrModuleName,
			ModuleType = ((SunEyeVision.Controls.Interface.ISevModule)module).ModuleType,
			// 直接读字段：IsForbidden 的 getter 首次访问会回查平台（SevModule.cs:633-655），保存时不需要那一次查询。
			IsForbidden = module.isForbidden
		};
		if (module is SevProcedure procedure)
		{
			// 同样直接读字段：IsProcessRunStop 的 getter 会再问一次平台，等待时间也是平台侧状态。
			node.StopWhenNg = procedure._IsProcessRunStop;
			node.WaitTime = procedure.processWaitTime;
		}
		foreach (KeyValuePair<string, string> pair in module.ParamValues)
		{
			node.Params[pair.Key] = pair.Value;
		}
		foreach (KeyValuePair<string, byte[]> pair2 in module.ParamBinary)
		{
			node.BinaryParams[pair2.Key] = Convert.ToBase64String(pair2.Value ?? Array.Empty<byte>());
		}
		foreach (KeyValuePair<string, byte[]> pair3 in module.UIParams)
		{
			node.UiParams[pair3.Key] = Convert.ToBase64String(pair3.Value ?? Array.Empty<byte>());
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

	private static void RestoreModule(SevModule module, ModuleNode node)
	{
		// 直接写字段：走 IsForbidden 的 setter 会再下发一次平台调用并登记撤销历史，
		// 而这里只是把已保存的状态装回去（v1/v2 文件没有该字段，按未禁用读入）。
		module.isForbidden = node.IsForbidden;
		if (module is SevProcedure restoredProcedure)
		{
			// 同理直接写字段，避免恢复阶段再回发一次平台调用（v1–v3 文件没有这两个字段）。
			restoredProcedure._IsProcessRunStop = node.StopWhenNg;
			restoredProcedure.processWaitTime = node.WaitTime;
		}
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
		if (!(module is SevModuleSet set))
		{
			return;
		}
		foreach (ModuleNode childNode in node.Children)
		{
			ImvsSdkDefine.IMVS_MODULE_INFO info = new ImvsSdkDefine.IMVS_MODULE_INFO
			{
				nNodeID = childNode.Id,
				strDisplayName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(childNode.Name ?? string.Empty, 256),
				strModuleName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(childNode.ModuleName ?? string.Empty, 64),
				nModuleType = childNode.ModuleType,
				nProcessID = node.Id,
				strModuleGUID = new byte[256],
				nReserved = new uint[4]
			};
			SevModule child = set.AddModuleByInfo(info);
			if (child != null)
			{
				// 原厂 LoadModules 新建子模块后立即 PreAddModuleTo（SevModuleSet.cs:431-436），
				// 关联模块查找按 Parent 归属（SevCorePlatformBackend.ChildrenOf），漏设会让重开方案后的
				// 局部变量模块认不出来而重新分配 ID，已保存的变量表随之丢失。
				if (child.Parent == null)
				{
					child.PreAddModuleTo(set);
				}
				RestoreModule(child, childNode);
			}
		}
	}

	private static void ClearGraph(SevSolution solution)
	{
		solution.Modules.Clear();
		solution.AllModules.Clear();
	}
}
