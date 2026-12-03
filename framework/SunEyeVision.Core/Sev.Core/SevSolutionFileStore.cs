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
///   内容：solution.json（SchemaVersion + 流程/模块树 + 运行参数 + 二进制参数 + UI 参数）
///
/// 说明：
///   - 连线信息在对象图里就是模块的 UI 参数（SourceIndex / TargetIndex / Position，见
///     SevModuleSet.LoadConnections 的读取方式），随 UIParams 一起存盘，不另设结构。
///   - 只做对象图 <=> JSON 的映射，不复制业务模型；模块重建走 SevModuleSet.AddModuleByInfo
///     同一条工厂链（模块包缺失时回落到 Core 内置类型，与运行时创建行为一致）。
///   - 标定数据、模板图片等二进制大对象暂不写入方案文件（原厂由服务端单独管理），
///     需要时再按同一容器加条目，不改变 JSON 结构。
/// </summary>
internal static class SevSolutionFileStore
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

	internal sealed class SolutionFile
	{
		public int SchemaVersion { get; set; }

		/// <summary>保存时写入的产品版本（形如 <c>V2.0.0</c>），供打开前做版本比对。</summary>
		public string ProductVersion { get; set; }

		public string SavedAt { get; set; }

		public List<ModuleNode> Procedures { get; set; } = new List<ModuleNode>();
	}

	internal sealed class ModuleNode
	{
		public uint Id { get; set; }

		public string Name { get; set; }

		public string ModuleName { get; set; }

		public uint ModuleType { get; set; }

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
			ProductVersion = CurrentProductVersion(),
			SavedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
		};
		foreach (SevModule module in solution.Modules)
		{
			file.Procedures.Add(Capture(module));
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
			ProductVersion = CurrentProductVersion(),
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
		if (file == null || file.SchemaVersion != SchemaVersion)
		{
			return false;
		}
		ClearGraph(solution);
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

	/// <summary>
	/// 把一组模块序列化成与方案文件同格式的字节流（原厂 IMVS_ExportMultiModuleData / GetModuleExportData）。
	/// 与 SaveSubset 共用 Capture，只是不走文件。
	/// </summary>
	public static byte[] SaveSubsetToBytes(IEnumerable<SevModule> modules)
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
