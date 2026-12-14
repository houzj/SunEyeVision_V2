using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace SunEyeVision.Core;

/// <summary>
/// 方案包的物理格式（<c>.Sev</c>）：与原厂 <c>.sol</c> 完全一致，只换扩展名。
///
/// 实测结构（样本：原厂 CircleFind.sol 与 V4.4.0 新建方案）：
/// <list type="bullet">
/// <item>容器是标准 ZIP。</item>
/// <item><c>SolutionFile/VmServer.xml</c>：模块表、连线、订阅、流程表（明文 XML）。</item>
/// <item><c>SolutionFile/MoudleFrame</c>：参数块。头部第一个 DWORD 是格式版本——
/// <c>5</c> 为 UTF-16 名字 + <c>&lt;ParamRoot&gt;</c> XML；<c>7</c> 为 ASCII 名字 + 定长槽位表。</item>
/// <item><c>SolutionFile/UiParamData/_{模块ID}+{类型}+{模块名}</c>：界面状态。</item>
/// <item><c>SolutionFile/GlobalScript_0</c>、<c>SolutionFile/ModuleAttachments/*</c>：脚本与附件。</item>
/// <item><c>SolutionFile/ModuleBindings</c>：参数绑定表。<b>本方暂用条目承载</b>，原厂把绑定写在
/// <c>MoudleFrame</c> 模块块的键值段里（键 <c>GlobalVarBinding</c>／<c>ModuleParamBinding</c>），
/// 其值内部布局尚未取证完，取证后再迁过去。</item>
/// </list>
///
/// 本类只负责物理读写；内存模型仍用 <c>SevSolutionFileStore</c> 的 <c>SolutionFile</c>。
/// </summary>
public static class SevSolutionPackageCodec
{
	/// <summary>方案目录在 ZIP 内的前缀（原厂用反斜杠，ZIP 规范是正斜杠）。</summary>
	internal const string Root = "SolutionFile";

	internal const string XmlEntry = Root + "/VmServer.xml";

	internal const string FrameEntry = Root + "/MoudleFrame";

	internal const string UiParamPrefix = Root + "/UiParamData/";

	internal const string ScriptEntry = Root + "/GlobalScript_0";

	/// <summary>参数绑定表条目。原厂无此条目（绑定在 MoudleFrame 的键值段），此为过渡承载。</summary>
	internal const string BindingsEntry = Root + "/ModuleBindings";

	/// <summary>绑定表条目内的格式标记，随格式变更递增，读到未知标记直接报错。</summary>
	internal const string BindingsHeader = "SunEyeVision.Bindings.1";

	/// <summary>原厂界面参数块的文件头（<c>probe-A.sol</c> 四个条目均为 <c>66 55 33 22</c>）。</summary>
	private static readonly byte[] UiParamMagic = { 0x66, 0x55, 0x33, 0x22 };

	internal const string AttachmentPrefix = Root + "/ModuleAttachments/";

	/// <summary>图像源模块的注册名（原厂 Collection/ImageSourceModule）。</summary>
	// 【对照原厂】原厂 SDK 常量 MODU_NAME_IMAGESOURCEMODULE = "ImageSourceModule"
	// （ImvsSdkDefine.cs:14777），模块 XML ModuleName 亦为 ImageSourceModule。
	// 此前 "ImageSource" 是模块改名前旧值，导致 IsImageSource 匹配不到图像源节点。
	internal const string ImageSourceModuleName = "ImageSourceModule";

	/// <summary>原厂图像列表的分隔符（<c>ImageNameList</c> / <c>SelectedImageList</c> 用 '|' 连接）。</summary>
	internal const string ListSeparator = "|";

	/// <summary>
	/// 原厂把安装根写成占位串，装载时替换成真实根目录
	/// （ImageSourceModule/0x180018560 里对 <c>&lt;RootPath&gt;</c> 的替换）。
	/// </summary>
	internal const string RootPathToken = "<RootPath>";

	/// <summary>
	/// 图像源图片的运行时物化目录（相对程序根）。原厂为 <c>Applications\ImageTemp\VM10600ImgSrcTemp</c>；
	/// 本产品按中立命名取 <c>SevImageSrcTemp</c>，目录位置与职责相同。
	/// </summary>
	internal const string ImageTempRelative = "Applications\\ImageTemp\\SevImageSrcTemp";

	/// <summary>产品扩展名。物理格式与原厂一致，仅扩展名区分。</summary>
	public const string Extension = ".Sev";

	/// <summary>参数槽位宽度（格式 7 实测：相邻参数名偏移差恒为 1284）。</summary>
	internal const int FrameSlotSize = 1284;

	/// <summary>第一个参数槽的起点（实测：name 在 528，值在 788；槽长 1284）。</summary>
	internal const int FrameSlotBase = 528;

	/// <summary>模块头（<c>"{id}-{模块名}.mdata"</c> + 填充）占用的字节数，实测 520。</summary>
	internal const int ModuleHeaderSize = 520;

	/// <summary>槽内参数值的起始偏移（格式 7 实测：名字在 +0，值在 +266 附近）。</summary>
	internal const int FrameValueOffset = 260;


	/// <summary>
	/// 找 MoudleFrame 里的模块块。两种布局并存：
	/// 原厂布局——块名 ASCII、块头 520 字节（实测 probe-A.sol 两个模块块）；
	/// 本方旧布局——块名 UTF-16LE、名字在偏移 8 起、参数区在块名起点 +264。
	/// 块名形态见 ModuleFrame/01120_18004e300：<c>"%d-%d-%s.mdata"</c>、<c>"%d-%s.mdata"</c>，
	/// 组/循环另有 <c>"%d-Group-%d.mdata"</c>、<c>"%d-Loop-%d.mdata"</c>。
	///
	/// 原厂块头最后 8 字节是两个大端 DWORD（<c>CControlDelegate::WriteModuleData</c>，01130_18004f320:169-171
	/// 先写 `htonl(1&lt;flag)` 再写 `htonl(参数个数)`）：前一个随参数区与自定义数据段一同增长
	/// （推断：等于「参数区字节数 + 自定义数据段字节数 + 4」，probe-A 两个块分别 0x7896 / 0x222f0 均吻合），
	/// 后一个就是参数个数 —— 实测 ImageSourceModule 23、IMVSBlobFindModu 108，
	/// 且 108 × 1284 正好落在自定义数据段起点 170586（该处 `00 00 00 01` = 段内块数 1）。
	/// 本方旧布局没有这两个字段，<see cref="ModuleBlock.ParamCount"/> 记 -1，按块尾扫描。
	/// </summary>
	private readonly struct ModuleBlock
	{
		public ModuleBlock(int nameOffset, int regionStart, uint moduleId, bool wide, int paramCount)
		{
			NameOffset = nameOffset;
			RegionStart = regionStart;
			ModuleId = moduleId;
			Wide = wide;
			ParamCount = paramCount;
		}

		public int NameOffset { get; }

		public int RegionStart { get; }

		public uint ModuleId { get; }

		public bool Wide { get; }

		/// <summary>原厂块头记录的参数槽个数；本方旧布局为 -1（未知，按块尾扫描）。</summary>
		public int ParamCount { get; }
	}

	/// <summary>
	/// 从块名取节点自身 ID。原厂块名三种（<c>01120_18004e300:26/34/42</c>）：
	/// <c>"%s"</c>（类型 6 直接用原串）、<c>"%d-%d-%s.mdata"</c>（类型 &lt; 5）、
	/// <c>"%d-%s.mdata"</c>（类型 ≥ 5）。
	/// 两段式的前一段是**父节点/流程 ID**，后一段才是节点自身 ID——
	/// <c>01113_18004aff0:317-318</c> 传入的实参正是 <c>*(uint*)(node+0x28)</c>（procedureId）与
	/// <c>*(uint*)(node+0x2c)</c>（loopId，字段落点见 <c>03040_18010fda0:55-63</c>）。
	/// 因此两段式取第二个数字段；单段式取第一段。
	/// </summary>
	private static bool TryParseBlockModuleId(string name, out uint moduleId)
	{
		moduleId = 0u;
		string stem = name.EndsWith(".mdata", StringComparison.OrdinalIgnoreCase)
			? name.Substring(0, name.Length - ".mdata".Length)
			: name;
		string[] parts = stem.Split('-');
		if (parts.Length >= 2 && uint.TryParse(parts[1], out uint childId))
		{
			moduleId = childId;
			return true;
		}
		return parts.Length > 0 && uint.TryParse(parts[0], out moduleId);
	}

	private static List<ModuleBlock> FindModuleBlocks(byte[] data)
	{
		List<ModuleBlock> blocks = new List<ModuleBlock>();
		bool wide = data.Length > 9 && data[8] >= (byte)'0' && data[8] <= (byte)'9' && data[9] == 0;
		if (wide)
		{
			foreach ((int NameOffset, uint ModuleId) name in FindWideBlockNames(data))
			{
				blocks.Add(new ModuleBlock(name.NameOffset, name.NameOffset + 264, name.ModuleId, true, -1));
			}
			return blocks;
		}
		string ascii = Encoding.ASCII.GetString(data);
		foreach (System.Text.RegularExpressions.Match match in System.Text.RegularExpressions.Regex.Matches(ascii, @"\d+(?:-\d+)?-[A-Za-z0-9_]+\.mdata"))
		{
			if (!TryParseBlockModuleId(match.Value, out uint id))
			{
				continue;
			}
			int regionStart = match.Index + ModuleHeaderSize;
			int count = ReadParamCount(data, regionStart);
			blocks.Add(new ModuleBlock(match.Index, regionStart, id, false, count));
		}
		return blocks;
	}

	/// <summary>
	/// 宽名（UTF-16LE）块的块名位置。
	///
	/// 不能把整段缓冲区按 UTF-16 解码后跑正则：块的自定义数据段长度可能是奇数，
	/// 后面的块名就落在奇数字节上，整段解码从偶数起点开始会全体错位、漏掉这些块
	/// （<c>ext-test.sev</c>：第二个块 <c>1-IMVSCircleFindModu.mdata</c> 在 32704，
	/// 整段解码只认出第一个块，保存时约 45KB 数据被判为「没有块」而丢弃）。
	/// 这里直接在字节流里找 <c>".mdata"</c> 的 UTF-16 编码，再按 2 字节步长向前回溯块名。
	/// </summary>
	private static List<(int NameOffset, uint ModuleId)> FindWideBlockNames(byte[] data)
	{
		List<(int, uint)> result = new List<(int, uint)>();
		byte[] marker = Encoding.Unicode.GetBytes(".mdata");
		int from = 0;
		while (true)
		{
			int dot = IndexOfBytes(data, marker, from);
			if (dot < 0)
			{
				break;
			}
			from = dot + 1;
			int start = dot - 2;
			while (start >= 0 && data[start] != 0 && IsBlockNameChar((char)data[start]))
			{
				start -= 2;
			}
			start += 2;
			if (dot <= start)
			{
				continue;
			}
			string name = Encoding.Unicode.GetString(data, start, dot - start);
			if (!System.Text.RegularExpressions.Regex.IsMatch(
				name, @"^\d+(?:-\d+)?-(?:Group-|Loop-)?[A-Za-z0-9_]+$"))
			{
				continue;
			}
			if (TryParseBlockModuleId(name, out uint id))
			{
				result.Add((start, id));
			}
		}
		return result;
	}

	private static bool IsBlockNameChar(char value)
	{
		return (value >= '0' && value <= '9') || (value >= 'A' && value <= 'Z')
			|| (value >= 'a' && value <= 'z') || value == '_' || value == '-';
	}

	/// <summary>字节流里找子串，返回起点；找不到返回 -1。</summary>
	private static int IndexOfBytes(byte[] data, byte[] marker, int from)
	{
		int limit = data.Length - marker.Length;
		for (int i = Math.Max(0, from); i <= limit; i++)
		{
			int j = 0;
			while (j < marker.Length && data[i + j] == marker[j])
			{
				j++;
			}
			if (j == marker.Length)
			{
				return i;
			}
		}
		return -1;
	}

	/// <summary>读原厂块头记录的参数个数；读不到（越界、为 0、超出后续可容纳槽位）时返回 -1。</summary>
	private static int ReadParamCount(byte[] data, int regionStart)
	{
		if (regionStart < 4 || regionStart > data.Length)
		{
			return -1;
		}
		uint count = ReadUInt32(data, regionStart - 4);
		if (count == 0u || count > int.MaxValue)
		{
			return -1;
		}
		long end = regionStart + (long)count * FrameSlotSize;
		if (end >= data.Length)
		{
			return -1;
		}
		// 计数之后一格不该再是合法参数名：合法就说明这个 DWORD 不是计数（结构不同），交给按块尾扫描。
		if (LookLikeParamName(data, (int)end))
		{
			return -1;
		}
		return (int)count;
	}

	/// <summary>
	/// 无参数计数的块（宽名旧布局）按槽位网格数出真正的参数个数：
	/// 网格上第一个不像参数名的位置就是参数区终点，其后是模块键值段。
	/// <c>ext-test.sev</c> 的 ImageSource 块有 22 个参数，272 + 22×1284 = 28520，
	/// 正是键值段头 <c>00 00 00 01 | 00 00 00 06</c>；不设上限会一路读进键值段，
	/// 把图片名、XML 载荷当成参数读出来，保存时再按文本回写就把它们改坏。
	/// </summary>
	private static int FindParamSlotCount(byte[] data, int regionStart, int maxSlots)
	{
		int count = 0;
		while (count < maxSlots)
		{
			int offset = regionStart + count * FrameSlotSize;
			if (offset + FrameSlotSize > data.Length || !LookLikeParamName(data, offset))
			{
				break;
			}
			count++;
		}
		return count;
	}

	/// <summary>
	/// 槽值是否为「纯 UTF-8 文本」：值区第一个 NUL 之前是合法 UTF-8，之后必须全零。
	/// 占满 1024 字节（无终止符）或终止符后仍有数据，说明这一格承载二进制/多段数据，
	/// 按文本重写会丢字节（ext-test.sev 实测一次保存被抹掉 1521 字节），调用方应原样保留。
	/// </summary>
	private static bool IsPlainTextSlot(byte[] data, int offset)
	{
		int valueStart = offset + FrameValueOffset;
		int valueLength = FrameSlotSize - FrameValueOffset;
		if (valueStart < 0 || valueStart + valueLength > data.Length)
		{
			return false;
		}
		int end = -1;
		for (int i = 0; i < valueLength; i++)
		{
			if (data[valueStart + i] == 0)
			{
				end = i;
				break;
			}
		}
		if (end < 0)
		{
			return false;
		}
		for (int i = end + 1; i < valueLength; i++)
		{
			if (data[valueStart + i] != 0)
			{
				return false;
			}
		}
		try
		{
			StrictUtf8.GetString(data, valueStart, end);
		}
		catch (DecoderFallbackException)
		{
			return false;
		}
		return true;
	}

	/// <summary>严格 UTF-8 解码器（非法序列抛异常，用于判定槽值是否可安全按文本处理）。</summary>
	private static readonly UTF8Encoding StrictUtf8 = new UTF8Encoding(false, true);

	/// <summary>该偏移处是否像一个参数名（ASCII 标识符，长度不超过槽内名字段）。</summary>
	private static bool LookLikeParamName(byte[] data, int offset)
	{
		if (offset < 0 || offset >= data.Length || data[offset] == 0)
		{
			return false;
		}
		int end = offset;
		int limit = Math.Min(offset + FrameValueOffset - 1, data.Length);
		while (end < limit && data[end] != 0)
		{
			byte b = data[end];
			bool valid = (b >= (byte)'0' && b <= (byte)'9') || (b >= (byte)'A' && b <= (byte)'Z')
				|| (b >= (byte)'a' && b <= (byte)'z') || b == (byte)'_' || b == (byte)'['
				|| b == (byte)']' || b == (byte)'-' || b == (byte)'.';
			if (!valid)
			{
				return false;
			}
			end++;
		}
		return end > offset;
	}

	/// <summary>
	/// 图像源的界面命令参数（点按钮时写一次、由模块立即消费）。原厂方案包内不含这些名字
	/// （ext-test.sol 实测 0 处），它们是客户端即时动作，写盘只会把最后一次的绝对路径带进方案。
	/// </summary>
	private static readonly HashSet<string> TransientImageParams = new HashSet<string>(StringComparer.Ordinal)
	{
		"AddImage",
		"AddRpDir",
		"DeleteImage",
		"ClearImage",
		"SelectExecutePic",
		"CancelExecutePic"
	};

	/// <summary>判断节点是否为图像源模块（原厂按模块名分派图片附件，见 ImageSourceModule/0x1800171a0）。</summary>
	private static bool IsImageSource(SevSolutionFileStore.ModuleNode node)
	{
		return string.Equals(node.ModuleName, ImageSourceModuleName, StringComparison.Ordinal);
	}

	/// <summary>
	/// 客户端投影参数：<c>ImageNumber</c> / <c>ImagePath{i}</c> / <c>GetAllExecutePic</c>。
	/// 原厂方案里没有这些参数（ext-test.sol 实测只有 <c>ImageNameList</c> / <c>SelectedImageList</c>），
	/// 它们是装载后由附件重建的界面取值，写盘时必须排除，避免把绝对路径带进方案包。
	/// </summary>
	private static bool IsClientProjectedImageParam(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		if (name == "ImageNumber" || name == "GetAllExecutePic")
		{
			return true;
		}
		if (!name.StartsWith("ImagePath", StringComparison.Ordinal) || name.Length == "ImagePath".Length)
		{
			return false;
		}
		for (int i = "ImagePath".Length; i < name.Length; i++)
		{
			if (name[i] < '0' || name[i] > '9')
			{
				return false;
			}
		}
		return true;
	}

	/// <summary>
	/// 图像源图片入包，并把它在模块参数里的表示改回原厂形态。
	///
	/// 证据一（原厂存盘样本 ext-test.sol）：图片本体在
	/// <c>SolutionFile/ModuleAttachments/0106000-20220225180507.bmp</c>，模块参数里只有
	/// <c>ImageNameList</c> 与 <c>SelectedImageList</c>，没有 <c>ImageNumber</c> / <c>ImagePath{i}</c>。
	/// 证据二（原生）：<c>CMyAlgorithmManager::SaveModuleData</c>（ImageSourceModule/0x1800171a0:168-224）
	/// 逐张调 <c>SaveImageFileToSol</c> 把图片写进附件，再用 '|' 把名字连成两个列表参数。
	/// 返回「附件文件名 → 字节」；<paramref name="owners"/> 是本次重建附件的模块 id，
	/// 写包时据此丢弃这些模块的旧附件，避免同一张图在包里越存越多。
	/// </summary>
	private static Dictionary<string, byte[]> CollectImageAttachments(
		SevSolutionFileStore.SolutionFile file, out HashSet<uint> owners)
	{
		Dictionary<string, byte[]> attachments = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
		owners = new HashSet<uint>();
		foreach (SevSolutionFileStore.ModuleNode node in AllNodes(file))
		{
			if (!IsImageSource(node))
			{
				continue;
			}
			owners.Add(node.Id);
			List<string> names = new List<string>();
			Dictionary<string, string> pathToName = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			HashSet<string> used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

			int count = 0;
			if (int.TryParse(ParamOf(node, "ImageNumber"), NumberStyles.Integer, CultureInfo.InvariantCulture, out int declared)
				&& declared > 0)
			{
				count = declared;
			}
			if (count == 0)
			{
				// ImageNumber 缺失（老文件或装载后未投影）时按连续索引兜底，避免已有路径被整体丢掉。
				while (node.Params.ContainsKey("ImagePath" + count))
				{
					count++;
				}
			}
			for (int i = 0; i < count; i++)
			{
				string path = ParamOf(node, "ImagePath" + i);
				if (string.IsNullOrWhiteSpace(path))
				{
					continue;
				}
				string name = AttachmentNameOf(node.Id, path, used);
				byte[] payload = ReadImageBytes(file, name, path);
				if (payload == null)
				{
					SunEyeVision.Log.LogHelper.Error($"图像源图片无法入包：模块={node.Id},路径={path}");
					continue;
				}
				attachments[name] = payload;
				names.Add(name);
				pathToName[path] = name;
			}
			if (names.Count == 0)
			{
				// 本次没有可读的本地路径：保留包里已有的附件与名字列表，不因读不到外部文件而清空。
				foreach (string name in SplitList(ParamOf(node, "ImageNameList")))
				{
					byte[] payload = ReadImageBytes(file, name, null);
					if (payload == null)
					{
						SunEyeVision.Log.LogHelper.Error($"图像源附件缺失：模块={node.Id},附件={name}");
						continue;
					}
					attachments[name] = payload;
					names.Add(name);
				}
			}

			node.Params["ImageNameList"] = string.Join(ListSeparator, names);
			List<string> selectedNames = MapSelectedNames(node, pathToName).ToList();
			if (selectedNames.Count == 0)
			{
				// 运行时没有 GetAllExecutePic（装载后未重新勾选）时，保留文件里已有的勾选子集，
				// 只剔除已不在列表中的名字。SelectedImageList 本身就是原厂的持久字段。
				foreach (string name in SplitList(ParamOf(node, "SelectedImageList")))
				{
					if (names.Any(n => string.Equals(n, name, StringComparison.OrdinalIgnoreCase)))
					{
						selectedNames.Add(name);
					}
				}
			}
			node.Params["SelectedImageList"] = string.Join(ListSeparator, selectedNames);
			string current = ParamOf(node, "CurrentImagePath");
			if (!string.IsNullOrEmpty(current) && pathToName.TryGetValue(current, out string currentName))
			{
				node.Params["CurrentImagePath"] = RootPathToken + "\\" + ImageTempRelative + "\\" + currentName;
			}
			foreach (string key in node.Params.Keys.ToList())
			{
				if (IsClientProjectedImageParam(key) || TransientImageParams.Contains(key))
				{
					node.Params.Remove(key);
				}
			}
		}
		return attachments;
	}

	/// <summary>勾选执行的图片（<c>GetAllExecutePic</c> 是绝对路径）转成附件文件名列表。</summary>
	private static IEnumerable<string> MapSelectedNames(
		SevSolutionFileStore.ModuleNode node, Dictionary<string, string> pathToName)
	{
		foreach (string path in SplitList(ParamOf(node, "GetAllExecutePic")))
		{
			if (pathToName.TryGetValue(path, out string name))
			{
				yield return name;
			}
		}
	}

	private static string ParamOf(SevSolutionFileStore.ModuleNode node, string key)
	{
		return node.Params.TryGetValue(key, out string value) ? value : string.Empty;
	}

	private static IEnumerable<string> SplitList(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return Enumerable.Empty<string>();
		}
		return value.Split(ListSeparator, StringSplitOptions.RemoveEmptyEntries)
			.Select(item => item.Trim())
			.Where(item => item.Length > 0);
	}

	/// <summary>
	/// 附件名沿用原厂「模块 id 作前缀」的形态（样本：<c>0106000-20220225180507.bmp</c>）。
	/// 已在物化目录里的文件名本身带前缀，直接复用，避免二次加前缀。
	/// </summary>
	private static string AttachmentNameOf(uint moduleId, string path, HashSet<string> used)
	{
		string fileName = Path.GetFileName(path);
		if (string.IsNullOrEmpty(fileName))
		{
			fileName = "Image" + used.Count.ToString(CultureInfo.InvariantCulture) + ".bmp";
		}
		string prefix = moduleId.ToString(CultureInfo.InvariantCulture) + "-";
		string name = fileName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ? fileName : prefix + fileName;
		if (used.Contains(name))
		{
			string stem = Path.GetFileNameWithoutExtension(name);
			string extension = Path.GetExtension(name);
			name = stem + "-" + used.Count.ToString(CultureInfo.InvariantCulture) + extension;
		}
		return name;
	}

	/// <summary>某条目是否是本次重建附件的那批模块留下的旧附件。</summary>
	private static bool IsAttachmentOf(string entryName, HashSet<uint> owners)
	{
		string name = entryName.Replace('\\', '/');
		if (!name.StartsWith(AttachmentPrefix, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		string fileName = name.Substring(AttachmentPrefix.Length);
		int dash = fileName.IndexOf('-');
		if (dash <= 0)
		{
			return false;
		}
		return uint.TryParse(fileName.Substring(0, dash), NumberStyles.Integer, CultureInfo.InvariantCulture, out uint id)
			&& owners.Contains(id);
	}

	private static byte[] ReadImageBytes(SevSolutionFileStore.SolutionFile file, string name, string path)	{
		if (!string.IsNullOrEmpty(path) && File.Exists(path))
		{
			return File.ReadAllBytes(path);
		}
		string key = AttachmentPrefix + name;
		if (file.ExtraEntries != null)
		{
			foreach (KeyValuePair<string, byte[]> pair in file.ExtraEntries)
			{
				if (string.Equals(pair.Key.Replace('\\', '/'), key, StringComparison.OrdinalIgnoreCase))
				{
					return pair.Value;
				}
			}
		}
		return null;
	}

	/// <summary>把 <c>&lt;RootPath&gt;</c> 占位串还原成程序根目录（原厂装入时的同一步替换）。</summary>
	internal static string ResolveRootPath(string value)
	{
		if (string.IsNullOrEmpty(value) || value.IndexOf(RootPathToken, StringComparison.Ordinal) < 0)
		{			return value;
		}
		string root = AppDomain.CurrentDomain.BaseDirectory
			.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
		return value.Replace(RootPathToken, root).Replace('/', Path.DirectorySeparatorChar);
	}

	#region 写

	/// <summary>把内存模型写成方案包。已有同名文件的条目会被覆盖，未涉及的条目原样保留。</summary>
	public static void Write(SevSolutionFileStore.SolutionFile file, string path)
	{
		XDocument document = BuildXml(file);
		// 图像源图片随方案走：先把图片读进内存并改写模块参数（原厂 SaveModuleData 的同一批动作），
		// 再生成参数块，保证块里写的是文件名列表而不是本机绝对路径。
		Dictionary<string, byte[]> attachments = CollectImageAttachments(file, out HashSet<uint> attachmentOwners);
	// 有原厂模板且模板覆盖当前全部模块时按槽位覆盖（长度与布局不变）；
	// 删除/新增过模块时按块重建，保留存活模块的自定义数据段与帧尾全局段；
	// 没有模板或模板里找不到任何模块块，才按原厂格式全新生成。
	byte[] frame;
	if (file.ModuleFrameTemplate == null || FindModuleBlocks(file.ModuleFrameTemplate).Count == 0)
	{
		frame = BuildModuleFrame(file);
	}
	else
	{
		frame = TemplateCoversAllModules(file.ModuleFrameTemplate, file)
			? PatchModuleFrame(file.ModuleFrameTemplate, file)
			: RebuildModuleFrame(file.ModuleFrameTemplate, file);
	}
		using FileStream output = new FileStream(path, FileMode.Create, FileAccess.Write);
		using ZipArchive archive = new ZipArchive(output, ZipArchiveMode.Create);
		WriteEntry(archive, XmlEntry, stream =>
		{
			// 原厂 XML：UTF-8 大写声明 + 4 空格缩进 + 无 BOM 之外的多余内容。
			byte[] declaration = Encoding.UTF8.GetBytes("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\" ?>\n");
			stream.Write(declaration, 0, declaration.Length);
			System.Xml.XmlWriterSettings settings = new System.Xml.XmlWriterSettings
			{
				Indent = true,
				IndentChars = "    ",
				OmitXmlDeclaration = true,
				Encoding = new UTF8Encoding(false),
				// 原厂用 LF 换行。
				NewLineChars = "\n",
				NewLineHandling = System.Xml.NewLineHandling.Replace
			};
			using System.Xml.XmlWriter writer = System.Xml.XmlWriter.Create(stream, settings);
			document.Root.Save(writer);
			writer.Flush();
			// 原厂文件末尾有换行。
			byte[] tail = Encoding.UTF8.GetBytes("\n");
			stream.Write(tail, 0, tail.Length);
		});
		WriteEntry(archive, FrameEntry, stream => stream.Write(frame, 0, frame.Length));
		HashSet<string> written = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { XmlEntry, FrameEntry };
		// 全局脚本：原厂为 SolutionFile/GlobalScript_0，内容就是脚本 JSON 原文。
		if (!string.IsNullOrWhiteSpace(file.ScriptData))
		{
			byte[] scriptBytes = Encoding.UTF8.GetBytes(file.ScriptData);
			WriteEntry(archive, ScriptEntry, stream => stream.Write(scriptBytes, 0, scriptBytes.Length));
			written.Add(ScriptEntry);
		}
		// 参数绑定表：模块参数 ← 全局变量／模块输出的绑定关系。原厂由服务端序列化进模块键值段，
		// 本方暂以独立条目承载（见类注释）；没有绑定时不写条目。
		if (file.ParamBindings != null && file.ParamBindings.Count > 0)
		{
			byte[] bindingsBytes = BuildBindingsData(file.ParamBindings);
			WriteEntry(archive, BindingsEntry, stream => stream.Write(bindingsBytes, 0, bindingsBytes.Length));
			written.Add(BindingsEntry);
		}

		foreach (SevSolutionFileStore.ModuleNode module in AllNodes(file))
		{
			if (module.UiParams == null || module.UiParams.Count == 0)
			{
				continue;
			}
			string entry = UiParamPrefix + UiParamEntryName(module);
			WriteEntry(archive, entry, stream =>
			{
				byte[] payload = BuildUiParamData(module);
				stream.Write(payload, 0, payload.Length);
			});
			written.Add(entry.Replace('\\', '/'));
		}
		// 其余条目（脚本、附件、界面参数）原样写回，保证除改动外与原厂包一致。
		if (file.ExtraEntries != null)
		{
			foreach (KeyValuePair<string, byte[]> extra in file.ExtraEntries)
			{
				if (written.Contains(extra.Key))
				{
					continue;
				}
				// 绑定条目一律按当前绑定表重生成：模型里没有绑定时不写条目，
				// 旧的同名条目（解绑后残留）不能再原样写回，否则重开会把已删的绑定读回来。
				if (string.Equals(extra.Key.Replace('\\', '/'), BindingsEntry, StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				// 本次已重建附件的图像源模块，其旧附件不再原样写回（否则同一张图越存越多）。
				if (IsAttachmentOf(extra.Key, attachmentOwners))
				{
					continue;
				}
				byte[] payload = extra.Value;
				WriteEntry(archive, extra.Key, stream => stream.Write(payload, 0, payload.Length));
			}
		}
		// 图像源附件：<c>SolutionFile/ModuleAttachments/{模块id}-{文件名}</c>。
		foreach (KeyValuePair<string, byte[]> attachment in attachments)
		{
			string entry = AttachmentPrefix + attachment.Key;
			if (written.Contains(entry))
			{
				continue;
			}
			byte[] payload = attachment.Value;
			WriteEntry(archive, entry, stream => stream.Write(payload, 0, payload.Length));
		}
	}

	private static void WriteEntry(ZipArchive archive, string name, Action<Stream> writer)
	{
		ZipArchiveEntry entry = archive.CreateEntry(name, CompressionLevel.Optimal);
		using Stream stream = entry.Open();
		writer(stream);
	}

	/// <summary>生成 <c>VmServer.xml</c>。字段名与取值均照原厂样本，不新增自定义字段。</summary>
	private static XDocument BuildXml(SevSolutionFileStore.SolutionFile file)
	{
		// 有原始文档时就地更新，未建模的节点（MainInterfaceInfo 等）原样保留。
		if (file.SolutionXmlTemplate?.Root != null)
		{
			return UpdateXml(file.SolutionXmlTemplate, file);
		}
		IEnumerable<SevSolutionFileStore.ModuleNode> modules = AllNodes(file).ToList();
		// 节点顺序与新建方案的原厂 VmServer.xml 一致（ext-test.sol 实测）：
		// SoftVersion / SaveInfo / SolutionInfo / MainInterfaceInfo / ModulesInfo /
		// ProceduresInfo / GlobalSriptInfo / SaveImageGlobalParam。
		// 后三段是原厂方案必写、但本方未建模的状态声明，缺失会让原厂工具读不到界面与脚本。
		XElement root = new XElement("Root",
			new XElement("SoftVersion",
				new XElement("Version", new XAttribute("CurrentVersion", "V4.4.0"))),
			new XElement("SaveInfo",
				new XElement("SaveInfo",
					new XAttribute("Time", string.IsNullOrEmpty(file.SavedAt)
						? DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
						: file.SavedAt),
					new XAttribute("Name", "SunEyeVision.exe"))),
			new XElement("SolutionInfo",
				new XElement("Solution", new XAttribute("SolutionName", file.SolutionName ?? "Solution"))),
			new XElement("MainInterfaceInfo",
				new XElement("MainInterface", new XAttribute("FileName", "MainInterface"))),
			BuildModules(modules, file),
			BuildProcedures(file),
			new XElement("GlobalSriptInfo",
				new XElement("Module",
					new XAttribute("Index", "0"),
					new XAttribute("Name", "GlobalScript"),
					new XAttribute("DisplayName", "GlobalScript"),
					new XAttribute("ModuleFile", ScriptEntry.Substring(Root.Length + 1)))),
			// 原厂节点顺序（test.sol 实测）：… / GlobalSriptInfo / GroupSonInfo / SaveImageGlobalParam。
			// 无组时原厂不写该节点，BuildGroupSonInfo 返回 null 由 LINQ to XML 忽略。
			BuildGroupSonInfo(file),
			// 原厂位置（vm-comm2.sol 实测）：DynamicParamInfo 在 ContainerRelateModules/SaveImageGlobalParam 之前。
			BuildDynamicParamInfo(),
			new XElement("SaveImageGlobalParam",
				new XElement("Param", new XAttribute("Enable", "0"), new XAttribute("Path", string.Empty))));

		return new XDocument(new XDeclaration("1.0", "UTF-8", "yes"), root);
	}

	/// <summary>在原厂 XML 上就地替换四个已建模节点，其余节点原样保留。</summary>
	private static XDocument UpdateXml(XDocument template, SevSolutionFileStore.SolutionFile file)
	{
		XElement root = template.Root;
		List<SevSolutionFileStore.ModuleNode> modules = AllNodes(file).ToList();

		XElement modulesInfo = BuildModules(modules, file);
		XElement oldModulesInfo = root.Element("ModulesInfo");
		if (oldModulesInfo != null)
		{
			oldModulesInfo.ReplaceWith(modulesInfo);
		}
		else
		{
			root.Add(modulesInfo);
		}

		XElement proceduresInfo = BuildProcedures(file);
		XElement oldProceduresInfo = root.Element("ProceduresInfo");
		if (oldProceduresInfo != null)
		{
			oldProceduresInfo.ReplaceWith(proceduresInfo);
		}
		else
		{
			root.Add(proceduresInfo);
		}

		// 动态参数登记：原厂写在 Root/DynamicParamInfo（vm-comm2.sol 实测），
		// 记录「对象 → 动态参数名 → 来源模块参数」。重开时据此重新登记，参数行才能恢复。
		XElement dynamicParamInfo = BuildDynamicParamInfo();
		XElement oldDynamicParamInfo = root.Element("DynamicParamInfo");
		if (dynamicParamInfo != null)
		{
			if (oldDynamicParamInfo != null)
			{
				oldDynamicParamInfo.ReplaceWith(dynamicParamInfo);
			}
			else
			{
				XElement anchorElement = (XElement)root.Element("ContainerRelateModules") ?? root.Element("SaveImageGlobalParam");
				if (anchorElement != null)
				{
					anchorElement.AddBeforeSelf(dynamicParamInfo);
				}
				else
				{
					root.Add(dynamicParamInfo);
				}
			}
		}
		else
		{
			oldDynamicParamInfo?.Remove();
		}

		// 组子模块成员关系：有组时按原厂位置替换/插入（GlobalSriptInfo 之后、SaveImageGlobalParam 之前），
		// 组全部删除时移除该节点，避免残留指向已不存在模块的记录。
		XElement groupSonInfo = BuildGroupSonInfo(file);
		XElement oldGroupSonInfo = root.Element("GroupSonInfo");
		if (groupSonInfo != null)
		{
			if (oldGroupSonInfo != null)
			{
				oldGroupSonInfo.ReplaceWith(groupSonInfo);
			}
			else
			{
				XElement anchor = root.Element("SaveImageGlobalParam");
				if (anchor != null)
				{
					anchor.AddBeforeSelf(groupSonInfo);
				}
				else
				{
					root.Add(groupSonInfo);
				}
			}
		}
		else
		{
			oldGroupSonInfo?.Remove();
		}

		// 原厂声明是 UTF-8 大写且不带 BOM 差异，写回时保持一致。
		template.Declaration = new XDeclaration("1.0", "UTF-8", "yes");
		return template;
	}

	private static XElement BuildModules(IEnumerable<SevSolutionFileStore.ModuleNode> modules,
		SevSolutionFileStore.SolutionFile file)
	{
		XElement baseElement = new XElement("ModuleBase");
		// 原厂按模块 ID 升序写 ModuleBase / ModuleCommonConnect / ModuleSubscribe
		// （test.sol 实测：0..16、13000、21000、21001 严格升序）。
		List<SevSolutionFileStore.ModuleNode> ordered = modules.OrderBy(m => m.Id).ToList();
		// 原厂 ModuleBase 只列模块，流程单独放 ProcedureBase。
		HashSet<uint> procedureIds = new HashSet<uint>(file.Procedures.Select(p => p.Id));
		foreach (SevSolutionFileStore.ModuleNode module in ordered)
		{
			if (procedureIds.Contains(module.Id))
			{
				continue;
			}
			baseElement.Add(new XElement("Module",
				new XAttribute("Index", module.Id),
				new XAttribute("Name", module.ModuleName ?? module.Name ?? string.Empty),
				new XAttribute("Type", module.ModuleType),
				new XAttribute("IsSlave", 0),
				new XAttribute("ServerAddr", string.Empty),
				new XAttribute("ModuleFile", string.Empty),
				new XAttribute("DisplayName", module.Name ?? string.Empty),
				new XAttribute("EnableModule", 1),
				new XAttribute("EnableCallBack", 1),
				new XAttribute("Guid", module.Guid ?? NewGuid())));
		}

		// 连线：原厂用 FollowingModules 表示后继；订阅单独放在 ModuleSubscribe。
		// 原厂一条模块对写一条 Following / Front，重复项直接丢弃（端口对由订阅表承载）。
		Dictionary<uint, List<uint>> following = new Dictionary<uint, List<uint>>();
		foreach (SevSolutionFileStore.ConnectionNode connection in file.Connections)
		{
			if (!following.TryGetValue(connection.SrcModuleId, out List<uint> list))
			{
				list = new List<uint>();
				following[connection.SrcModuleId] = list;
			}
			if (!list.Contains(connection.DstModuleId))
			{
				list.Add(connection.DstModuleId);
			}
		}

		XElement connectElement = new XElement("ModuleCommonConnect");
		XElement subscribeElement = new XElement("ModuleSubscribe");
		// 订阅表：文件带原厂订阅行就逐行照抄，没有则按连接表展开（同一份规则在装载侧复用）。
		List<SevSolutionFileStore.SubscriptionNode> subscriptions = SevSolutionFileStore.BuildSubscriptions(file);
		foreach (SevSolutionFileStore.ModuleNode module in ordered)
		{
			if (procedureIds.Contains(module.Id))
			{
				continue;
			}
			XElement moduleElement = new XElement("Module", new XAttribute("Index", module.Id));
			// 原厂每个模块同时声明前驱与后继。
			XElement frontElement = new XElement("FrontModules");
			HashSet<uint> fronts = new HashSet<uint>();
			foreach (SevSolutionFileStore.ConnectionNode connection in file.Connections)
			{
				if (connection.DstModuleId == module.Id && fronts.Add(connection.SrcModuleId))
				{
					frontElement.Add(new XElement("Front", new XAttribute("Index", connection.SrcModuleId)));
				}
			}
			moduleElement.Add(frontElement);
			XElement followingElement = new XElement("FollowingModules");
			if (following.TryGetValue(module.Id, out List<uint> targets))
			{
				foreach (uint target in targets)
				{
					followingElement.Add(new XElement("Following", new XAttribute("Index", target)));
				}
			}
			moduleElement.Add(followingElement);
			connectElement.Add(moduleElement);

			foreach (SevSolutionFileStore.SubscriptionNode subscription in subscriptions)
			{
				if (subscription.SubModuleId != module.Id)
				{
					continue;
				}
				AddSubscribe(subscribeElement, subscription);
			}
		}

		return new XElement("ModulesInfo", baseElement, connectElement, subscribeElement);
	}

	private static void AddSubscribe(XElement parent, SevSolutionFileStore.SubscriptionNode subscription)
	{
		string relation = string.IsNullOrEmpty(subscription.Raw)
			? string.Format(CultureInfo.InvariantCulture, "{0} . {1} . {2} . {3} . {4} . {5} . {6} . 1",
				subscription.SubModuleId,
				subscription.SubInput ?? string.Empty,
				subscription.PubModuleId,
				subscription.PubOutput ?? string.Empty,
				subscription.IndexModuleId,
				subscription.IsIndexConstant,
				string.IsNullOrEmpty(subscription.Index) ? "All" : subscription.Index)
			: subscription.Raw;
		parent.Add(new XElement("Subscribe", new XAttribute("Relation", relation)));
	}

	/// <summary>
	/// 组/容器子模块的成员关系：原厂写在 <c>Root/GroupSonInfo</c>，与流程 <c>Inside</c> 的扁平列表并存。
	/// 实测样本 <c>test.sol</c>（原厂保存，流程 10000/10001，组 21000/21001）：
	/// <c>&lt;GroupSonInfo&gt;&lt;Group Index="21000"&gt;&lt;Son Index="8"/&gt;…&lt;/Group&gt;</c>，
	/// 而 <c>ProcedureInsideModules</c> 把组子模块按深度优先展开成扁平清单
	/// （流程 10001：2,3,21000,8,9,21001,10,11,4,5,…）。
	/// 本方模型把子模块挂在其容器的 <c>Children</c> 上，因此由这里还原成原厂结构；
	/// 没有含子模块的容器时不写该节点（原厂无组时也没有这个段）。
	/// </summary>
	private static XElement BuildGroupSonInfo(SevSolutionFileStore.SolutionFile file)
	{
		XElement root = new XElement("GroupSonInfo");
		foreach (SevSolutionFileStore.ModuleNode procedure in file.Procedures)
		{
			foreach (SevSolutionFileStore.ModuleNode child in procedure.Children)
			{
				Collect(child);
			}
		}
		return root.HasElements ? root : null;

		void Collect(SevSolutionFileStore.ModuleNode node)
		{
			if (node.Children.Count > 0)
			{
				XElement group = new XElement("Group", new XAttribute("Index", node.Id));
				foreach (SevSolutionFileStore.ModuleNode son in node.Children)
				{
					group.Add(new XElement("Son", new XAttribute("Index", son.Id)));
				}
				root.Add(group);
				foreach (SevSolutionFileStore.ModuleNode son in node.Children)
				{
					Collect(son);
				}
			}
		}
	}

	private static XElement BuildProcedures(SevSolutionFileStore.SolutionFile file)
	{
		XElement baseElement = new XElement("ProcedureBase");
		XElement insideElement = new XElement("ProcedureInsideModules");
		foreach (SevSolutionFileStore.ModuleNode procedure in file.Procedures)
		{
			baseElement.Add(new XElement("Procedure",
				new XAttribute("Index", procedure.Id),
				new XAttribute("DisplayName", procedure.Name ?? "Flow"),
				// 原厂由流程对象的 +0xe8 落盘（03012_180108d30），不是固定值。
				new XAttribute("ShieldGlobalCtrl", procedure.ShieldGlobalCtrl),
				new XAttribute("ContinueExecuteTimGap", procedure.ContinueExecuteTimeGap),
				new XAttribute("Guid", procedure.Guid ?? NewGuid()),
				new XAttribute("StopWhenNG", procedure.StopWhenNg ? 1 : 0),
				new XAttribute("RunTimeout", procedure.RunTimeout)));

			XElement children = new XElement("Procedure", new XAttribute("Index", procedure.Id));
			foreach (SevSolutionFileStore.ModuleNode child in procedure.Children)
			{
				AddInside(children, child);
			}
			insideElement.Add(children);
		}

		return new XElement("ProceduresInfo", baseElement, insideElement,
			new XElement("ConnectInfo"), new XElement("SubscribeInfo"));

		// 原厂 Inside 是流程内全部模块的扁平清单：容器（组/循环）的子模块紧跟容器之后深度优先展开，
		// 嵌套关系由 GroupSonInfo 单独表达（test.sol 实测，见 BuildGroupSonInfo）。
		static void AddInside(XElement parent, SevSolutionFileStore.ModuleNode node)
		{
			parent.Add(new XElement("Inside", new XAttribute("Index", node.Id)));
			foreach (SevSolutionFileStore.ModuleNode son in node.Children)
			{
				AddInside(parent, son);
			}
		}
	}

	/// <summary>
	/// 在原厂模板上原地覆盖参数值：布局与长度均不变，只改"值"字段的字节。
	/// 这样保存出来的文件除了改动的参数，与原厂逐字节一致。
	/// </summary>
	private static byte[] PatchModuleFrame(byte[] template, SevSolutionFileStore.SolutionFile file)
	{
		byte[] buffer = (byte[])template.Clone();
		List<SevSolutionFileStore.ModuleNode> modules = AllNodes(file).ToList();
		List<ModuleBlock> regions = FindModuleBlocks(buffer);

		// 每个模块的参数区里，模板没有的槽位要在保存时补进去：
		// 原厂由服务端按模块参数表整体写盘，新增参数（如 ImageNumber / ImagePath{i}）不会因为
		// 模板槽位里原本没有就丢失。此前只做「已有槽位覆盖」，新参数保存后直接消失，
		// 重开方案时图像源按 ImageNumber/ImagePath{i} 重建列表只能得到空表。
		List<List<KeyValuePair<string, string>>> appended =
			new List<List<KeyValuePair<string, string>>>(regions.Count);
		// 追加位置必须落在槽位网格上（参数区起点 + 槽宽 × 已有槽数），
		// 否则解析侧按 1284 步长扫描时读不到新槽。
		List<int> insertPositions = new List<int>(regions.Count);
		for (int i = 0; i < regions.Count; i++)
		{
			int end = i + 1 < regions.Count ? regions[i + 1].NameOffset : buffer.Length;
			SevSolutionFileStore.ModuleNode owner = modules.FirstOrDefault(m => m.Id == regions[i].ModuleId);
			List<KeyValuePair<string, string>> missing = new List<KeyValuePair<string, string>>();
			appended.Add(missing);
			int scanned = Math.Max(0, (end - regions[i].RegionStart) / FrameSlotSize);
			int slotCount = regions[i].ParamCount >= 0
				? Math.Min(regions[i].ParamCount, scanned)
				: FindParamSlotCount(buffer, regions[i].RegionStart, scanned);
			HashSet<string> present = new HashSet<string>(StringComparer.Ordinal);
			for (int slot = 0; slot < slotCount; slot++)
			{
				int offset = regions[i].RegionStart + slot * FrameSlotSize;
				string name = ReadAscii(buffer, offset, FrameValueOffset - 1);
				if (string.IsNullOrEmpty(name))
				{
					continue;
				}
				present.Add(name);
				// 值不是「UTF-8 文本 + 终止符 + 全零」的槽属于不透明数据（原厂把二进制/多段数据
				// 放在 1024 字节值区里，可能带嵌入 NUL 或占满整槽）。本方按文本读回时会被截断，
				// 再按文本回写就会把剩余字节清零——ext-test.sev 实测一次保存被抹掉 1521 字节。
				// 这类槽一律原样保留，不参与覆盖。
				if (!IsPlainTextSlot(buffer, offset))
				{
					continue;
				}
				// 图像源的客户端投影参数（ImageNumber / ImagePath{i} / GetAllExecutePic）与界面命令参数
				// 都不写盘：模板里可能还留着上一次写进去的绝对路径，这里清空值，避免方案包带本机路径。
				if (owner != null && IsImageSource(owner)
					&& (IsClientProjectedImageParam(name) || TransientImageParams.Contains(name)))
				{
					for (int k = 0; k < FrameSlotSize - FrameValueOffset; k++)
					{
						buffer[offset + FrameValueOffset + k] = 0;
					}
					continue;
				}
				if (owner == null || !owner.Params.TryGetValue(name, out string value))
				{
					continue;
				}
				// 先清零旧值区域，避免短值留下残字。
				for (int k = 0; k < FrameSlotSize - FrameValueOffset; k++)
				{
					buffer[offset + FrameValueOffset + k] = 0;
				}
				WriteUtf8(buffer, offset + FrameValueOffset, value ?? string.Empty,
					FrameSlotSize - FrameValueOffset - 1);
			}
			insertPositions.Add(regions[i].RegionStart + slotCount * FrameSlotSize);
			if (owner == null)
			{
				continue;
			}
			foreach (KeyValuePair<string, string> pair in owner.Params)
			{
				if (!present.Contains(pair.Key))
				{
					missing.Add(pair);
				}
			}
			// 原厂块要把块头的两个 DWORD 一起改：参数个数 + 追加个数；
			// 前一个 DWORD 按「参数区 + 自定义数据段字节数 + 4」（两样本吻合）同步增加，
			// 否则块头与块内容不再自洽。本方旧布局没有这两个字段，跳过。
			if (regions[i].ParamCount >= 0 && missing.Count > 0)
			{
				int prefixOffset = regions[i].RegionStart - 8;
				int countOffset = regions[i].RegionStart - 4;
				WriteUInt32(buffer, countOffset, (uint)(slotCount + missing.Count));
				WriteUInt32(buffer, prefixOffset,
					ReadUInt32(buffer, prefixOffset) + (uint)(missing.Count * FrameSlotSize));
			}
		}

		if (appended.TrueForAll(list => list.Count == 0))
		{
			return buffer;
		}

		// 补槽位：每个模块参数区最后一个槽位之后追加定长槽位，尾部原字节保持原位。
		using MemoryStream output = new MemoryStream(buffer.Length + 4096);
		int cursor = 0;
		for (int i = 0; i < regions.Count; i++)
		{
			output.Write(buffer, cursor, insertPositions[i] - cursor);
			cursor = insertPositions[i];
			foreach (KeyValuePair<string, string> pair in appended[i])
			{
				byte[] slot = new byte[FrameSlotSize];
				WriteAscii(slot, 0, pair.Key, FrameValueOffset - 1);
				WriteUtf8(slot, FrameValueOffset, pair.Value ?? string.Empty, FrameSlotSize - FrameValueOffset - 1);
				output.Write(slot, 0, slot.Length);
			}
		}
		output.Write(buffer, cursor, buffer.Length - cursor);
		return output.ToArray();
	}

	/// <summary>一个模块块在帧里的范围：块尾与自定义数据段起点。</summary>
	private readonly struct ModuleSpan
	{
		public ModuleSpan(ModuleBlock block, int blockEnd, int dataStart)
		{
			Block = block;
			BlockEnd = blockEnd;
			DataStart = dataStart;
		}

		public ModuleBlock Block { get; }

		/// <summary>块尾：下一个块名起点，或最后一个块时的帧尾全局段起点。</summary>
		public int BlockEnd { get; }

		/// <summary>模块自定义数据段起点；等于 <see cref="BlockEnd"/> 表示该块没有自定义数据。</summary>
		public int DataStart { get; }
	}

	/// <summary>
	/// 按原厂块头算出块的实际范围（<c>CControlDelegate::WriteModuleData</c>，
	/// 01130_18004f320:169-171）：块内容字节数记在块名后 512 处，蕴含
	/// 「参数区 + 自定义数据段 + 4」，即块尾 = 参数区起点 + 内容字节数 - 4
	/// （probe-A.sol：528 + 30870 - 4 = 31394，正是下一个块名）。
	/// 本方旧布局（UTF-16 宽名、无计数）没有该字段，退化为下一个块名/帧尾。
	/// </summary>
	private static ModuleSpan ResolveModuleSpan(byte[] data, ModuleBlock block, int fallbackEnd)
	{
		int blockEnd = fallbackEnd;
		if (!block.Wide && block.RegionStart >= 8 && block.RegionStart <= data.Length - 8)
		{
			uint content = ReadUInt32(data, block.RegionStart - 8);
			long candidate = block.RegionStart + (long)content - 4;
			if (content > 4 && candidate > block.RegionStart && candidate <= fallbackEnd)
			{
				blockEnd = (int)candidate;
			}
		}
		int dataStart = blockEnd;
		int maxSlots = Math.Max(0, (blockEnd - block.RegionStart) / FrameSlotSize);
		int parameterSlots = block.ParamCount >= 0
			? block.ParamCount
			: FindParamSlotCount(data, block.RegionStart, maxSlots);
		if (parameterSlots >= 0 && parameterSlots <= maxSlots)
		{
			dataStart = block.RegionStart + parameterSlots * FrameSlotSize;
		}
		return new ModuleSpan(block, blockEnd, dataStart);
	}

	/// <summary>
	/// 模板未覆盖全部模块（新增或删除过模块）时按块重建。
	///
	/// 只重写参数槽：存活模块沿用模板的块头与自定义数据段，新增模块按同一布局追加；
	/// 最后一个块之后的<b>帧尾全局段</b>（<c>GlobalVarBinding</c>、<c>ModuleParamBinding</c>、
	/// <c>RunningPolicy</c>、<c>procedure-{id}-data</c>；probe-A.sol 从 171926 起）原样保留。
	/// 此前这种情形走全新生成，帧尾整段与模块自定义数据段一起丢掉。
	/// </summary>
	private static byte[] RebuildModuleFrame(byte[] template, SevSolutionFileStore.SolutionFile file)
	{
		List<ModuleBlock> blocks = FindModuleBlocks(template);
		Dictionary<uint, ModuleSpan> spans = new Dictionary<uint, ModuleSpan>();
		int tailStart = template.Length;
		for (int i = 0; i < blocks.Count; i++)
		{
			int fallbackEnd = i + 1 < blocks.Count ? blocks[i + 1].NameOffset : template.Length;
			ModuleSpan span = ResolveModuleSpan(template, blocks[i], fallbackEnd);
			spans[blocks[i].ModuleId] = span;
			if (i == blocks.Count - 1)
			{
				tailStart = span.BlockEnd;
			}
		}
		if (tailStart < 8 || tailStart > template.Length)
		{
			tailStart = template.Length;
		}

		bool wide = blocks[0].Wide;
		int headerSize = wide ? 264 : ModuleHeaderSize;
		HashSet<uint> procedureIds = new HashSet<uint>(file.Procedures.Select(p => p.Id));
		using MemoryStream output = new MemoryStream(template.Length + 4096);
		output.Write(template, 0, 8);
		foreach (SevSolutionFileStore.ModuleNode module in AllNodes(file))
		{
			if (procedureIds.Contains(module.Id))
			{
				continue;
			}
			byte[] header = new byte[headerSize];
			bool found = spans.TryGetValue(module.Id, out ModuleSpan existing);
			// 模板里该模块原来各槽位的偏移：不透明槽（二进制/多段值）按名字找到后原样拷贝，
			// 避免重建时被按文本重写而丢字节。
			Dictionary<string, int> originalSlots = null;
			if (found)
			{
				Array.Copy(template, existing.Block.NameOffset, header, 0, headerSize);
				int originalCount = existing.Block.ParamCount >= 0
					? existing.Block.ParamCount
					: FindParamSlotCount(template, existing.Block.RegionStart,
						Math.Max(0, (existing.DataStart - existing.Block.RegionStart) / FrameSlotSize));
				originalSlots = new Dictionary<string, int>(StringComparer.Ordinal);
				for (int slotIndex = 0; slotIndex < originalCount; slotIndex++)
				{
					int offset = existing.Block.RegionStart + slotIndex * FrameSlotSize;
					string slotName = ReadAscii(template, offset, FrameValueOffset - 1);
					if (!string.IsNullOrEmpty(slotName))
					{
						originalSlots[slotName] = offset;
					}
				}
			}
			else
			{
				string name = module.Id + "-" + (module.ModuleName ?? module.Name ?? "Module") + ".mdata";
				if (wide)
				{
					byte[] text = Encoding.Unicode.GetBytes(name);
					Array.Copy(text, 0, header, 0, Math.Min(text.Length, headerSize - 2));
				}
				else
				{
					WriteAscii(header, 0, name, headerSize - 8);
				}
			}

			using MemoryStream body = new MemoryStream();
			int slots = 0;
			if (module.Params != null)
			{
				foreach (KeyValuePair<string, string> pair in module.Params)
				{
					if (originalSlots != null && originalSlots.TryGetValue(pair.Key, out int originalOffset)
						&& !IsPlainTextSlot(template, originalOffset))
					{
						body.Write(template, originalOffset, FrameSlotSize);
						slots++;
						continue;
					}
					byte[] slot = new byte[FrameSlotSize];
					WriteAscii(slot, 0, pair.Key, FrameValueOffset - 1);
					// 图像源的客户端投影参数与界面命令参数不写值（与 <see cref="PatchModuleFrame"/> 同一口径）。
					string value = IsImageSource(module)
						&& (IsClientProjectedImageParam(pair.Key) || TransientImageParams.Contains(pair.Key))
						? string.Empty
						: pair.Value ?? string.Empty;
					WriteUtf8(slot, FrameValueOffset, value, FrameSlotSize - FrameValueOffset - 1);
					body.Write(slot, 0, slot.Length);
					slots++;
				}
			}
			int dataLength = found ? existing.BlockEnd - existing.DataStart : 0;
			// 全局变量模块：变量表按原厂放自定义数据段的 V440VarData（不是参数槽）。
			byte[] varSection = string.IsNullOrEmpty(module.VarDataXml) ? null : BuildVarDataSection(module.VarDataXml);
			if (!wide)
			{
				// 块头末 8 字节：内容字节数（参数区 + 自定义数据段 + 4）与参数槽个数。
				WriteUInt32(header, headerSize - 8, (uint)(body.Length + (varSection?.Length ?? dataLength) + 4));
				WriteUInt32(header, headerSize - 4, (uint)slots);
			}
			output.Write(header, 0, header.Length);
			body.WriteTo(output);
			if (varSection != null)
			{
				output.Write(varSection, 0, varSection.Length);
			}
			else if (dataLength > 0)
			{
				output.Write(template, existing.DataStart, dataLength);
			}
		}
		output.Write(template, tailStart, template.Length - tailStart);
		return output.ToArray();
	}

	/// <summary>
	/// 模块自定义数据段里的具名段：<c>名(260 字节 ASCII 补 0) + 长度(4 字节大端) + 载荷</c>。
	/// 原厂 vm-full.sol 的 13000 块实测：名 <c>V440VarData</c>、长度 <c>00 00 03 3d</c>、载荷为变量表 XML。
	/// </summary>
	internal const string VarDataSectionName = "V440VarData";

	private static byte[] BuildVarDataSection(string xml)
	{
		byte[] payload = Encoding.UTF8.GetBytes(xml ?? string.Empty);
		byte[] section = new byte[264 + payload.Length];
		byte[] name = Encoding.ASCII.GetBytes(VarDataSectionName);
		Array.Copy(name, section, name.Length);
		WriteUInt32BigEndian(section, 260, (uint)payload.Length);
		Array.Copy(payload, 0, section, 264, payload.Length);
		return section;
	}

	/// <summary>从块的 [start,end) 里读 <c>V440VarData</c> 段；段不存在或越界时返回 null。</summary>
	private static string ReadVarDataSection(byte[] data, int start, int end)
	{
		if (end <= start || end > data.Length)
		{
			return null;
		}
		byte[] marker = Encoding.ASCII.GetBytes(VarDataSectionName);
		int nameOffset = IndexOfBytes(data, marker, start);
		if (nameOffset < 0 || nameOffset + 264 > end)
		{
			return null;
		}
		uint length = ((uint)data[nameOffset + 260] << 24) | ((uint)data[nameOffset + 261] << 16)
			| ((uint)data[nameOffset + 262] << 8) | data[nameOffset + 263];
		if (length == 0 || nameOffset + 264 + length > end)
		{
			return null;
		}
		return Encoding.UTF8.GetString(data, nameOffset + 264, (int)length);
	}

	private static void WriteUInt32BigEndian(byte[] buffer, int offset, uint value)
	{
		buffer[offset] = (byte)(value >> 24);
		buffer[offset + 1] = (byte)(value >> 16);
		buffer[offset + 2] = (byte)(value >> 8);
		buffer[offset + 3] = (byte)value;
	}

	/// <summary>
	/// 模板里的模块块与当前对象图的模块<b>完全一致</b>时才走原地补丁。
	///
	/// 少一个块（旧版单块文件、或新增过模块）要重建：补丁只覆盖已有块，新模块参数会丢失。
	/// 多一个块（删除过模块）也要重建：补丁不删块，被删模块的块、参数与自定义数据段会留在文件里，
	/// 重开后按 id 匹配不到模型，成为孤儿数据。
	///
	/// 流程节点不算：原厂不为流程写 <c>.mdata</c> 块，流程数据在帧尾的 <c>"procedure-{id}-data"</c> 段
	/// （<c>probe-A.sol</c>：块只有 <c>0-ImageSourceModule</c> 与 <c>1-IMVSBlobFindModu</c>，
	/// 流程 10000 只有 <c>procedure-10000-data</c>）。此前把流程也算进覆盖要求，
	/// 导致任何原厂方案保存时都走整体重建，模块键值段（含全局变量绑定）被整段丢掉。
	/// </summary>
	private static bool TemplateCoversAllModules(byte[] template, SevSolutionFileStore.SolutionFile file)
	{
		HashSet<uint> ids = new HashSet<uint>();
		foreach (ModuleBlock block in FindModuleBlocks(template))
		{
			ids.Add(block.ModuleId);
		}
		HashSet<uint> procedureIds = new HashSet<uint>(file.Procedures.Select(p => p.Id));
		HashSet<uint> expected = new HashSet<uint>();
		foreach (SevSolutionFileStore.ModuleNode node in AllNodes(file))
		{
			if (!procedureIds.Contains(node.Id))
			{
				expected.Add(node.Id);
			}
		}
		return ids.SetEquals(expected);
	}

	/// <summary>
	/// 生成 <c>MoudleFrame</c>（格式 7）。仅用于没有原厂模板的新建方案。
	///
	/// 结构按解析侧同一份定义（<see cref="ApplyModuleFrame"/>）：
	/// <c>版本头 8 字节 | 每模块："{id}-{模块名}.mdata" 起 520 字节块 + 该模块参数槽 × N</c>。
	/// 旧实现只写第一个模块头、把全部模块的参数写成一段连续槽位，重开时所有参数都会被
	/// 归到第一个模块（流程节点）名下，模块自己的参数（如 ImageNumber / ImagePath{i}）全部丢失。
	/// </summary>
	private static byte[] BuildModuleFrame(SevSolutionFileStore.SolutionFile file)
	{
		List<SevSolutionFileStore.ModuleNode> modules = AllNodes(file).ToList();
		int total = 8;
		foreach (SevSolutionFileStore.ModuleNode module in modules)
		{
			total += 264 + (module.Params == null ? 0 : module.Params.Count) * FrameSlotSize;
			if (!string.IsNullOrEmpty(module.VarDataXml))
			{
				total += BuildVarDataSection(module.VarDataXml).Length;
			}
		}
		if (total < 8 + 264) total = 8 + 264;

		byte[] buffer = new byte[total];
		WriteUInt32(buffer, 0, 5u);
		WriteUInt32(buffer, 4, 7u);
		int position = 8;
		foreach (SevSolutionFileStore.ModuleNode module in modules)
		{
			string header = module.Id + "-" + (module.ModuleName ?? module.Name ?? "Module") + ".mdata";
			byte[] wide = Encoding.Unicode.GetBytes(header);
			Array.Copy(wide, 0, buffer, position, Math.Min(wide.Length, 262));
			position += 264;
			if (module.Params != null)
			{
				foreach (KeyValuePair<string, string> pair in module.Params)
				{
					WriteAscii(buffer, position, pair.Key, FrameValueOffset - 1);
					WriteUtf8(buffer, position + FrameValueOffset, pair.Value ?? string.Empty, FrameSlotSize - FrameValueOffset - 1);
					position += FrameSlotSize;
				}
			}
			if (!string.IsNullOrEmpty(module.VarDataXml))
			{
				byte[] section = BuildVarDataSection(module.VarDataXml);
				Array.Copy(section, 0, buffer, position, section.Length);
				position += section.Length;
			}
		}
		return buffer;
	}
	/// <summary>
	/// 界面参数条目（原厂 V4.4 形态，实测 <c>probe-A.sol</c> 四个条目）：
	/// <c>"fU3\"" | u32 标志(=1) | u32 条目数 | 条目 × N</c>，
	/// 每条目 <c>u32 键长 | 键(UTF-8) | u32 值长 | 值(原始字节)</c>。
	/// 例：<c>_0+0+ImageSourceModule</c> 共 156 字节 = 12 + 28(GUID) + 16(IsReady) + 32(Position, 两个 double)
	/// + 34(SourceIndexBlob分镜1, 4 字节) + 34(TargetIndexBlob分镜1, 4 字节)，逐条累加正好闭合。
	/// 值在模型里存 base64（<c>SevSolutionFileStore.cs:758</c> 同一口径），写盘时还原成原始字节。
	/// </summary>
	private static byte[] BuildUiParamData(SevSolutionFileStore.ModuleNode module)
	{
		using MemoryStream stream = new MemoryStream();
		stream.Write(UiParamMagic, 0, UiParamMagic.Length);
		WriteBigEndian(stream, 1u);
		WriteBigEndian(stream, (uint)module.UiParams.Count);
		foreach (KeyValuePair<string, string> pair in module.UiParams)
		{
			byte[] key = Encoding.UTF8.GetBytes(pair.Key ?? string.Empty);
			WriteBigEndian(stream, (uint)key.Length);
			stream.Write(key, 0, key.Length);
			byte[] value = DecodeUiParamValue(pair.Value);
			WriteBigEndian(stream, (uint)value.Length);
			stream.Write(value, 0, value.Length);
		}
		return stream.ToArray();
	}

	private static void WriteBigEndian(Stream stream, uint value)
	{
		// 原厂写大端（样本里条目数 5 是 00 00 00 05）。
		stream.WriteByte((byte)(value >> 24));
		stream.WriteByte((byte)(value >> 16));
		stream.WriteByte((byte)(value >> 8));
		stream.WriteByte((byte)value);
	}

	private static byte[] DecodeUiParamValue(string value)
	{
		// 与装载侧同口径：二进制型值写 base64，字符串型值写明文（原厂 3333.sev 实测）。
		return SevSolutionFileStore.DecodeParamBytes(value);
	}

	/// <summary>
	/// 绑定表序列化：首行是格式标记，其后每行
	/// <c>{0|1 全局变量}\t{模块ID}\t{参数名}\t{绑定值 base64}</c>。
	/// 参数名是模块侧标识符、模块 ID 是数字，字段不会被 Tab 打断。
	/// </summary>
	private static byte[] BuildBindingsData(IEnumerable<SevSolutionFileStore.ParamBindingNode> bindings)
	{
		StringBuilder builder = new StringBuilder();
		builder.Append(BindingsHeader).Append('\n');
		foreach (SevSolutionFileStore.ParamBindingNode node in bindings)
		{
			builder.Append(node.GlobalVar ? '1' : '0').Append('\t')
				.Append(node.ModuleId.ToString(CultureInfo.InvariantCulture)).Append('\t')
				.Append(node.ParamName ?? string.Empty).Append('\t')
				.Append(node.Data ?? string.Empty).Append('\n');
		}
		return Encoding.UTF8.GetBytes(builder.ToString());
	}

	private static List<SevSolutionFileStore.ParamBindingNode> ParseBindingsData(string text, string path)
	{
		List<SevSolutionFileStore.ParamBindingNode> nodes = new List<SevSolutionFileStore.ParamBindingNode>();
		if (string.IsNullOrWhiteSpace(text))
		{
			return nodes;
		}
		string[] lines = text.Replace("\r\n", "\n").Split('\n');
		if (lines.Length == 0 || !string.Equals(lines[0], BindingsHeader, StringComparison.Ordinal))
		{
			throw new InvalidDataException(
				"绑定表格式不匹配（期望首行 " + BindingsHeader + "）：" + path);
		}
		for (int i = 1; i < lines.Length; i++)
		{
			string line = lines[i];
			if (line.Length == 0)
			{
				continue;
			}
			string[] parts = line.Split('\t');
			if (parts.Length != 4)
			{
				throw new InvalidDataException("绑定表第 " + (i + 1) + " 行字段数不是 4：" + path);
			}
			if (!uint.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint moduleId))
			{
				throw new InvalidDataException("绑定表第 " + (i + 1) + " 行模块 ID 非法：" + parts[1]);
			}
			nodes.Add(new SevSolutionFileStore.ParamBindingNode
			{
				GlobalVar = parts[0] == "1",
				ModuleId = moduleId,
				ParamName = parts[2],
				Data = parts[3].Length == 0 ? null : parts[3]
			});
		}
		return nodes;
	}

	#endregion

	#region 读

	/// <summary>读方案包。缺少 <c>VmServer.xml</c> 时抛出。</summary>
	public static SevSolutionFileStore.SolutionFile Read(string path)
	{
		using ZipArchive archive = ZipFile.OpenRead(path);
		ZipArchiveEntry xmlEntry = FindEntry(archive, XmlEntry)
			?? throw new InvalidDataException("方案包缺少 " + XmlEntry + "：" + path);

		XDocument document;
		using (Stream stream = xmlEntry.Open())
		{
			document = XDocument.Load(stream);
		}

		SevSolutionFileStore.SolutionFile file = ParseXml(document);
		// 保留原始 XML：保存时就地更新已知节点，未建模的节点原样保留。
		file.SolutionXmlTemplate = document;
		// 全局脚本条目：原文保留，由对象图加载完成后交给脚本宿主。
		ZipArchiveEntry scriptEntry = FindEntry(archive, ScriptEntry);
		if (scriptEntry != null)
		{
			using Stream scriptStream = scriptEntry.Open();
			using StreamReader scriptReader = new StreamReader(scriptStream, Encoding.UTF8);
			file.ScriptData = scriptReader.ReadToEnd();
		}

		ZipArchiveEntry frameEntry = FindEntry(archive, FrameEntry);
		if (frameEntry != null)
		{
			using Stream stream = frameEntry.Open();
			using MemoryStream memory = new MemoryStream();
			stream.CopyTo(memory);
			byte[] frameBytes = memory.ToArray();
			// 缓存原始字节：保存时原样写回、只改参数值，保证除改动外与原厂逐字节一致。
			file.ModuleFrameTemplate = frameBytes;
			ApplyModuleFrame(file, frameBytes);
		}

		// 参数绑定表（本方条目；原厂文件没有这一条，读不到即为空表）。
		ZipArchiveEntry bindingsEntry = FindEntry(archive, BindingsEntry);
		if (bindingsEntry != null)
		{
			using Stream stream = bindingsEntry.Open();
			using StreamReader reader = new StreamReader(stream, Encoding.UTF8);
			file.ParamBindings = ParseBindingsData(reader.ReadToEnd(), path);
		}

		// 界面参数：按条目名回填到对应模块（名字规则 _{ID}+{类型}+{模块名}）。
		foreach (SevSolutionFileStore.ModuleNode module in AllNodes(file))
		{
			string uiName = UiParamPrefix + UiParamEntryName(module);
			ZipArchiveEntry uiEntry = FindEntry(archive, uiName);
			if (uiEntry == null)
			{
				continue;
			}
			using Stream stream = uiEntry.Open();
			using MemoryStream memory = new MemoryStream();
			stream.CopyTo(memory);
			foreach (KeyValuePair<string, string> pair in ParseUiParamData(memory.ToArray(), path))
			{
				module.UiParams[pair.Key] = pair.Value;
			}
		}

		// 其余条目（脚本、附件、界面参数等）原样缓存，保存时逐字节写回。
		foreach (ZipArchiveEntry entry in archive.Entries)
		{
			string name = entry.FullName.Replace('\\', '/');
			if (string.Equals(name, XmlEntry, StringComparison.OrdinalIgnoreCase)
				|| string.Equals(name, FrameEntry, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			using Stream stream = entry.Open();
			using MemoryStream memory = new MemoryStream();
			stream.CopyTo(memory);
			file.ExtraEntries[name] = memory.ToArray();
		}

		return file;
	}

	/// <summary>
	/// 解析界面参数条目。两种形态并存，按首 4 字节分流：
	/// <list type="bullet">
	/// <item>原厂 V4.4 二进制块（<c>probe-A.sol</c> 实测）：见 <see cref="BuildUiParamData"/> 注释。</item>
	/// <item>旧文本形态（历史样本 <c>111111.sev</c>）：
	/// <c>GUID....&lt;base64&gt;IsReady....&lt;base64&gt;…</c>，即「键 + 四个点 + 值」首尾相接，
	/// 值带 base64 填充，紧跟着下一个键；按 "...." 切开后用最后一个 '=' 处切开还原。</item>
	/// </list>
	/// 两种形态的模型口径一致：值是原始字节的 base64。
	/// </summary>
	private static List<KeyValuePair<string, string>> ParseUiParamData(byte[] data, string path)
	{
		if (data.Length >= 12 && data[0] == UiParamMagic[0] && data[1] == UiParamMagic[1]
			&& data[2] == UiParamMagic[2] && data[3] == UiParamMagic[3])
		{
			return ParseBinaryUiParamData(data, path);
		}
		return ParseTextUiParamData(Encoding.UTF8.GetString(data));
	}

	private static List<KeyValuePair<string, string>> ParseBinaryUiParamData(byte[] data, string path)
	{
		List<KeyValuePair<string, string>> result = new List<KeyValuePair<string, string>>();
		int offset = 4;
		offset += 4; // 标志（样本恒为 1），不解释语义
		uint count = ReadUInt32At(data, offset, path);
		offset += 4;
		for (uint i = 0; i < count; i++)
		{
			uint keyLength = ReadUInt32At(data, offset, path);
			offset += 4;
			if (offset + keyLength > data.Length)
			{
				throw new InvalidDataException($"界面参数条目键长越界（第 {i + 1} 条）：{path}");
			}
			string key = Encoding.UTF8.GetString(data, offset, (int)keyLength);
			offset += (int)keyLength;
			uint valueLength = ReadUInt32At(data, offset, path);
			offset += 4;
			if (offset + valueLength > data.Length)
			{
				throw new InvalidDataException($"界面参数条目值长越界（第 {i + 1} 条）：{path}");
			}
			string value = valueLength == 0
				? string.Empty
				: Convert.ToBase64String(data, offset, (int)valueLength);
			offset += (int)valueLength;
			result.Add(new KeyValuePair<string, string>(key, value));
		}
		return result;
	}

	private static uint ReadUInt32At(byte[] data, int offset, string path)
	{
		if (offset + 4 > data.Length)
		{
			throw new InvalidDataException($"界面参数条目在偏移 {offset} 处截断：{path}");
		}
		return ReadUInt32(data, offset);
	}

	private static List<KeyValuePair<string, string>> ParseTextUiParamData(string text)
	{
		List<KeyValuePair<string, string>> result = new List<KeyValuePair<string, string>>();
		string[] parts = text.Split("....", StringSplitOptions.None);
		if (parts.Length == 0)
		{
			return result;
		}
		string pendingKey = parts[0];
		for (int i = 1; i < parts.Length; i++)
		{
			string chunk = parts[i];
			int cut = chunk.LastIndexOf('=');
			if (cut < 0)
			{
				// 无填充的值（字节数能被 3 整除）。键一定以非 base64 字符（中文）或已知键名开头，
				// 这里不猜：原样作为值，后续段把键当作值会立刻在 Base64 解析处报错，暴露格式变化。
				result.Add(new KeyValuePair<string, string>(pendingKey, chunk));
				pendingKey = string.Empty;
				continue;
			}
			result.Add(new KeyValuePair<string, string>(pendingKey, chunk.Substring(0, cut + 1)));
			pendingKey = chunk.Substring(cut + 1);
		}
		if (!string.IsNullOrEmpty(pendingKey))
		{
			throw new InvalidDataException($"界面参数条目格式无法解析，残留键名：{pendingKey}");
		}
		return result;
	}

	private static SevSolutionFileStore.SolutionFile ParseXml(XDocument document)
	{
		SevSolutionFileStore.SolutionFile file = new SevSolutionFileStore.SolutionFile
		{
			SchemaVersion = SevSolutionFileStore.SchemaVersion,
			ProductVersion = (string)document.Root?.Element("SoftVersion")?.Element("Version")?.Attribute("CurrentVersion"),
			SavedAt = (string)document.Root?.Element("SaveInfo")?.Element("SaveInfo")?.Attribute("Time"),
			SolutionName = (string)document.Root?.Element("SolutionInfo")?.Element("Solution")?.Attribute("SolutionName")
		};

		Dictionary<uint, SevSolutionFileStore.ModuleNode> map = new Dictionary<uint, SevSolutionFileStore.ModuleNode>();
		foreach (XElement element in document.Root?.Element("ModulesInfo")?.Element("ModuleBase")?.Elements("Module")
			?? Enumerable.Empty<XElement>())
		{
			uint id = (uint?)element.Attribute("Index") ?? 0u;
			SevSolutionFileStore.ModuleNode module = new SevSolutionFileStore.ModuleNode
			{
				Id = id,
				Name = (string)element.Attribute("DisplayName"),
				ModuleName = (string)element.Attribute("Name"),
				ModuleType = (uint?)element.Attribute("Type") ?? 0u,
				Guid = (string)element.Attribute("Guid")
			};
			map[id] = module;
		}

		foreach (XElement moduleElement in document.Root?.Element("ModulesInfo")?.Element("ModuleCommonConnect")?.Elements("Module")
			?? Enumerable.Empty<XElement>())
		{
			uint from = (uint?)moduleElement.Attribute("Index") ?? 0u;
			foreach (XElement following in moduleElement.Element("FollowingModules")?.Elements("Following")
				?? Enumerable.Empty<XElement>())
			{
			uint to = (uint?)following.Attribute("Index") ?? 0u;
			if (file.Connections.Any(c => c.SrcModuleId == from && c.DstModuleId == to))
			{
				continue;
			}
			file.Connections.Add(new SevSolutionFileStore.ConnectionNode
			{
				SrcModuleId = from,
				DstModuleId = to
			});
			}
		}

		// 订阅表逐行保留（原厂 Relation 八段），同时把端口名回填到连线上（第 2/4 段是端口）。
		// 订阅表是客户端 RelateIO 的唯一来源，连接表只决定前后序模块；两张表必须同时还原。
		foreach (XElement subscribe in document.Root?.Element("ModulesInfo")?.Element("ModuleSubscribe")?.Elements("Subscribe")
			?? Enumerable.Empty<XElement>())
		{
			string relation = (string)subscribe.Attribute("Relation");
			if (string.IsNullOrEmpty(relation))
			{
				continue;
			}
			string[] parts = relation.Split('.');
		for (int pi = 0; pi < parts.Length; pi++) parts[pi] = parts[pi].Trim();
			if (parts.Length < 4
				|| !uint.TryParse(parts[0], out uint dstId)
				|| !uint.TryParse(parts[2], out uint srcId))
			{
				continue;
			}
			file.Subscriptions.Add(new SevSolutionFileStore.SubscriptionNode
			{
				SubModuleId = dstId,
				SubInput = parts[1],
				PubModuleId = srcId,
				PubOutput = parts[3],
				IndexModuleId = parts.Length > 4 && uint.TryParse(parts[4], out uint indexId) ? indexId : srcId,
				IsIndexConstant = parts.Length > 5 && uint.TryParse(parts[5], out uint isIndexConstant) ? isIndexConstant : 0u,
				Index = parts.Length > 6 ? parts[6] : "All",
				Raw = relation
			});
			SevSolutionFileStore.ConnectionNode connection = file.Connections.FirstOrDefault(
				c => c.SrcModuleId == srcId && c.DstModuleId == dstId);
			if (connection != null)
			{
				// 原厂一条连线对应多条订阅（图像 / 宽 / 高 / 像素格式），内存模型只保留一对端口，
				// 因此优先取主图像通道（形如 InImage / OutImage），避免取成 PixelFormat。
				bool isMain = parts[1].EndsWith("Image", StringComparison.OrdinalIgnoreCase)
					&& !parts[1].EndsWith("ImageWidth", StringComparison.OrdinalIgnoreCase)
					&& !parts[1].EndsWith("ImageHeight", StringComparison.OrdinalIgnoreCase);
				if (isMain || string.IsNullOrEmpty(connection.DstPort))
				{
					connection.DstPort = parts[1];
					connection.SrcPort = parts[3];
				}
			}
		}

		// 流程与流程内模块。
		XElement proceduresInfo = document.Root?.Element("ProceduresInfo");
		foreach (XElement element in proceduresInfo?.Element("ProcedureBase")?.Elements("Procedure")
			?? Enumerable.Empty<XElement>())
		{
			uint id = (uint?)element.Attribute("Index") ?? 0u;
			if (!map.TryGetValue(id, out SevSolutionFileStore.ModuleNode node))
			{
				node = new SevSolutionFileStore.ModuleNode { Id = id };
				map[id] = node;
			}
			node.Name = (string)element.Attribute("DisplayName") ?? node.Name;
			node.ModuleName = "IMVSProcessControl";
			node.Guid = (string)element.Attribute("Guid");
			node.ShieldGlobalCtrl = (int?)element.Attribute("ShieldGlobalCtrl") ?? 0;
			node.ContinueExecuteTimeGap = (int?)element.Attribute("ContinueExecuteTimGap") ?? 100;
			node.StopWhenNg = (int?)element.Attribute("StopWhenNG") == 1;
			int runTimeout = (int?)element.Attribute("RunTimeout") ?? 0;
			if (runTimeout > 0)
			{
				// 原厂服务端用 SolutionTimeoutMin/Max 约束方案处理超时；本仓按流程存 RunTimeout，
				// 0 表示未设置（不启用超时），非 0 值在装载时按服务级上下限校正。
				int min = SunEyeVision.PlatformSDKCS.SevServerSettings.SolutionTimeoutMinSeconds;
				int max = SunEyeVision.PlatformSDKCS.SevServerSettings.SolutionTimeoutMaxSeconds;
				if (min > max)
				{
					int swap = min;
					min = max;
					max = swap;
				}
				runTimeout = runTimeout < min ? min : runTimeout > max ? max : runTimeout;
			}
			node.RunTimeout = runTimeout;
			file.Procedures.Add(node);
		}

		foreach (XElement procedureElement in proceduresInfo?.Element("ProcedureInsideModules")?.Elements("Procedure")
			?? Enumerable.Empty<XElement>())
		{
			uint procedureId = (uint?)procedureElement.Attribute("Index") ?? 0u;
			SevSolutionFileStore.ModuleNode procedure = file.Procedures.FirstOrDefault(p => p.Id == procedureId);
			if (procedure == null)
			{
				continue;
			}
			foreach (XElement inside in procedureElement.Elements("Inside"))
			{
				uint childId = (uint?)inside.Attribute("Index") ?? 0u;
				if (map.TryGetValue(childId, out SevSolutionFileStore.ModuleNode child))
				{
					procedure.Children.Add(child);
				}
			}
		}

		// 组子模块成员关系：原厂写在 Root/GroupSonInfo，流程 Inside 只是扁平清单。
		// 读到时先把子模块从流程/容器的扁平挂载里摘下来，再按 Group/Son 顺序挂进组。
		foreach (XElement groupElement in document.Root?.Element("GroupSonInfo")?.Elements("Group")
			?? Enumerable.Empty<XElement>())
		{
			uint groupId = (uint?)groupElement.Attribute("Index") ?? 0u;
			if (!map.TryGetValue(groupId, out SevSolutionFileStore.ModuleNode group))
			{
				continue;
			}
			foreach (XElement son in groupElement.Elements("Son"))
			{
				uint sonId = (uint?)son.Attribute("Index") ?? 0u;
				if (!map.TryGetValue(sonId, out SevSolutionFileStore.ModuleNode child))
				{
					continue;
				}
				DetachChild(file.Procedures, sonId);
				group.Children.Add(child);
			}
		}

		// 方案级模块（全局变量 13000）：原厂写在 ModuleBase 里与普通模块并列
		// （vm-full.sol 实测：Index="13000" Name="GlobalVariableModule" Type="5"），不在 ProcedureBase/Inside 内。
		// 单收进 GlobalModules：Load 用它还服务端侧，ApplyModuleFrame 用它按块名填参数。
		if (map.TryGetValue(SevSolution.GlobalVariableModuleId, out SevSolutionFileStore.ModuleNode globalNode)
			&& !file.Procedures.Any(p => p.Id == globalNode.Id))
		{
			file.GlobalModules.Add(globalNode);
		}

		// 动态参数登记：原厂方案里只保存「谁有哪些动态参数、来源是哪」，
		// 参数值本身仍在模块参数/UiParamData 里；这里按登记重建，重开参数页才有行。
		RestoreDynamicParamInfo(document);

		return file;
	}

	/// <summary>把给定节点从流程与所有容器的子列表里摘掉（组关系重挂前先脱离原容器）。</summary>
	/// <summary>
	/// 写 &lt;c&gt;Root/DynamicParamInfo&lt;/c&gt;：原厂结构见 vm-comm2.sol 实测，
	/// <c>&lt;Object Index="组/流程ID"&gt;&lt;DynamicParam ParamName="%参数名%"&gt;&lt;Module Index="来源模块ID" ParamName="来源参数"&gt;</c>。
	/// 无登记时返回 null（调用方删除旧节点），不写空节点。
	/// </summary>
	private static XElement BuildDynamicParamInfo()
	{
		IDictionary<uint, IDictionary<string, IList<KeyValuePair<uint, string>>>> snapshot = SevDynamicParamStore.Snapshot();
		if (snapshot.Count == 0)
		{
			return null;
		}
		XElement info = new XElement("DynamicParamInfo");
		foreach (KeyValuePair<uint, IDictionary<string, IList<KeyValuePair<uint, string>>>> objectPair in snapshot.OrderBy(p => p.Key))
		{
			XElement objectElement = new XElement("Object", new XAttribute("Index", objectPair.Key));
			foreach (KeyValuePair<string, IList<KeyValuePair<uint, string>>> paramPair in objectPair.Value.OrderBy(p => p.Key, StringComparer.Ordinal))
			{
				XElement paramElement = new XElement("DynamicParam", new XAttribute("ParamName", paramPair.Key));
				foreach (KeyValuePair<uint, string> source in paramPair.Value)
				{
					paramElement.Add(new XElement("Module",
						new XAttribute("Index", source.Key),
						new XAttribute("ParamName", source.Value)));
				}
				objectElement.Add(paramElement);
			}
			info.Add(objectElement);
		}
		return info;
	}

	/// <summary>按 &lt;c&gt;Root/DynamicParamInfo&lt;/c&gt; 重建动态参数登记与来源关系（原厂服务端的对象模型在此产品对应进程内登记表）。</summary>
	private static void RestoreDynamicParamInfo(XDocument document)
	{
		XElement info = document.Root?.Element("DynamicParamInfo");
		if (info == null)
		{
			return;
		}
		foreach (XElement objectElement in info.Elements("Object"))
		{
			uint objectId = (uint?)objectElement.Attribute("Index") ?? 0u;
			if (objectId == 0)
			{
				continue;
			}
			foreach (XElement paramElement in objectElement.Elements("DynamicParam"))
			{
				string paramName = (string)paramElement.Attribute("ParamName");
				if (string.IsNullOrEmpty(paramName))
				{
					continue;
				}
				SevDynamicParamStore.Add(objectId, paramName);
				foreach (XElement moduleElement in paramElement.Elements("Module"))
				{
					uint sourceId = (uint?)moduleElement.Attribute("Index") ?? 0u;
					string sourceName = (string)moduleElement.Attribute("ParamName");
					if (sourceId != 0 && !string.IsNullOrEmpty(sourceName))
					{
						SevDynamicParamStore.AddRelation(objectId, paramName, sourceId, sourceName);
					}
				}
			}
		}
	}

	private static void DetachChild(IEnumerable<SevSolutionFileStore.ModuleNode> procedures, uint childId)
	{
		foreach (SevSolutionFileStore.ModuleNode procedure in procedures)
		{
			Detach(procedure);
		}

		void Detach(SevSolutionFileStore.ModuleNode parent)
		{
			parent.Children.RemoveAll(node => node.Id == childId);
			foreach (SevSolutionFileStore.ModuleNode child in parent.Children)
			{
				Detach(child);
			}
		}
	}

	/// <summary>
	/// 解析 <c>MoudleFrame</c>。版本 7 的结构实测为：
	/// <c>05 00 00 00 | 07 00 00 00 | 每模块：块名... | 块头 520 字节（末 8 字节 = 两个大端 DWORD）| 参数槽 × N | 自定义数据段</c>。
	/// 原厂块头末 8 字节依次是「块内容字节数（推断，含 +4）」与「参数槽个数」（<c>CControlDelegate::WriteModuleData</c>，
	/// 01130_18004f320:169-171）；参数槽每格 <see cref="FrameSlotSize"/> 字节（名字 260 + 值 1024）。
	/// 参数槽之后是模块自定义数据段（<c>u32 块数 [+ 单块时 u32] + 每块：名字 260 + 大端长度 + 载荷</c>），
	/// 全局变量绑定就存在其中，不属于参数，不能按参数解析或回写。
	/// 本方旧布局（块名 UTF-16LE、无计数）仍按块尾扫描。
	/// 其他版本忽略（格式尚未取证，不猜）。
	/// </summary>
	private static void ApplyModuleFrame(SevSolutionFileStore.SolutionFile file, byte[] data)
	{
		// 原厂文件头实测为「00 00 00 05 | 00 00 00 07」（ext-test.sol），第二个 DWORD 是布局版本；
		// 本产品旧版写的是「00 00 00 07 | 00 00 00 07」。两种都要读，只认 data[3] 会把原厂文件挡掉。
		if (data.Length < 8 || (data[3] != 7 && data[7] != 7))
		{
			return;
		}

		List<SevSolutionFileStore.ModuleNode> modules = AllNodes(file).ToList();
		List<ModuleBlock> regions = FindModuleBlocks(data);
		if (regions.Count == 0)
		{
			return;
		}

		for (int i = 0; i < regions.Count; i++)
		{
			int end = i + 1 < regions.Count ? regions[i + 1].NameOffset : data.Length;
			SevSolutionFileStore.ModuleNode owner = modules.FirstOrDefault(m => m.Id == regions[i].ModuleId);
			if (owner == null)
			{
				SunEyeVision.Log.LogHelper.Error(
					$"[方案参数] 块 {regions[i].ModuleId} 在流程树里找不到对应模块（块位于 {regions[i].NameOffset}）");
				continue;
			}
			// 原厂块头记了参数个数时只读这么多个槽：槽位之后的字节是模块自定义数据段
			// （块名 + 长度 + 二进制载荷，绑定表就在其中），按 1284 步长硬扫会把二进制当参数名和值读进来，
			// 保存时再按文本回写，等于把原厂的自定义数据改坏。
			int scanned = Math.Max(0, (end - regions[i].RegionStart) / FrameSlotSize);
			int slotCount = regions[i].ParamCount >= 0
				? Math.Min(regions[i].ParamCount, scanned)
				: FindParamSlotCount(data, regions[i].RegionStart, scanned);
			for (int slot = 0; slot < slotCount; slot++)
			{
				int offset = regions[i].RegionStart + slot * FrameSlotSize;
				string name = ReadAscii(data, offset, FrameValueOffset - 1);
				if (string.IsNullOrEmpty(name))
				{
					continue;
				}
				string value = ReadUtf8(data, offset + FrameValueOffset, FrameSlotSize - FrameValueOffset - 1);
				owner.Params[name] = value;
			}
			SunEyeVision.Log.LogHelper.Info(
				$"[方案参数] 块={regions[i].ModuleId} 模块={owner.Name} 起点={regions[i].RegionStart} " +
				$"可扫槽={scanned} 实读槽={slotCount} 参数数={owner.Params.Count}");
			// 自定义数据段的 V440VarData（全局变量表，属性式 XML）：原厂把它放在参数槽之后。
			string varData = ReadVarDataSection(data, regions[i].RegionStart, end);
			if (!string.IsNullOrEmpty(varData))
			{
				owner.VarDataXml = varData;
			}
		}
	}

	#endregion

	#region 工具

	private static IEnumerable<SevSolutionFileStore.ModuleNode> AllNodes(
		IEnumerable<SevSolutionFileStore.ModuleNode> roots)
	{
		foreach (SevSolutionFileStore.ModuleNode node in roots)
		{
			yield return node;
			foreach (SevSolutionFileStore.ModuleNode child in AllNodes(node.Children))
			{
				yield return child;
			}
		}
	}

	/// <summary>流程树 + 方案级模块（全局变量 13000 等）的全部节点。</summary>
	private static IEnumerable<SevSolutionFileStore.ModuleNode> AllNodes(SevSolutionFileStore.SolutionFile file)
	{
		return AllNodes(file.Procedures)
			.Concat(file.GlobalModules ?? Enumerable.Empty<SevSolutionFileStore.ModuleNode>());
	}

	private static string UiParamEntryName(SevSolutionFileStore.ModuleNode module)
	{
		return "_" + module.Id + "+" + module.ModuleType + "+" + (module.ModuleName ?? module.Name ?? "Module");
	}

	private static ZipArchiveEntry FindEntry(ZipArchive archive, string name)
	{
		return archive.Entries.FirstOrDefault(
			e => string.Equals(e.FullName.Replace('\\', '/'), name, StringComparison.OrdinalIgnoreCase));
	}

	private static string NewGuid()
	{
		return Guid.NewGuid().ToString("N").ToUpperInvariant();
	}

	private static void WriteUInt32(byte[] buffer, int offset, uint value)
	{
		// 原厂写大端（文件里 7 是 00 00 00 07）。
		buffer[offset] = (byte)(value >> 24);
		buffer[offset + 1] = (byte)(value >> 16);
		buffer[offset + 2] = (byte)(value >> 8);
		buffer[offset + 3] = (byte)value;
	}

	private static uint ReadUInt32(byte[] buffer, int offset)
	{
		return ((uint)buffer[offset] << 24) | ((uint)buffer[offset + 1] << 16)
			| ((uint)buffer[offset + 2] << 8) | buffer[offset + 3];
	}

	private static void WriteAscii(byte[] buffer, int offset, string text, int maxLength)
	{
		byte[] bytes = Encoding.ASCII.GetBytes(text ?? string.Empty);
		Array.Copy(bytes, 0, buffer, offset, Math.Min(bytes.Length, maxLength));
	}

	/// <summary>
	/// 参数值按 UTF-8 写槽位：原厂参数值是 ASCII 路径，本产品路径含中文目录，
	/// 用 ASCII 写会把中文替换成 '?'，重开后图像列表指向不存在的文件（缩略图全黑）。
	/// </summary>
	private static void WriteUtf8(byte[] buffer, int offset, string text, int maxLength)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(text ?? string.Empty);
		Array.Copy(bytes, 0, buffer, offset, Math.Min(bytes.Length, maxLength));
	}

	private static string ReadUtf8(byte[] buffer, int offset, int maxLength)
	{
		int end = offset;
		while (end < offset + maxLength && end < buffer.Length && buffer[end] != 0)
		{
			end++;
		}
		return Encoding.UTF8.GetString(buffer, offset, end - offset);
	}

	private static string ReadAscii(byte[] buffer, int offset, int maxLength)
	{
		int end = offset;
		while (end < offset + maxLength && end < buffer.Length && buffer[end] != 0)
		{
			end++;
		}
		return Encoding.ASCII.GetString(buffer, offset, end - offset);
	}

	#endregion
}
