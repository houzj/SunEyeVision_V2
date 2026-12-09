using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml.Linq;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.XmlParser.Variable;

namespace SunEyeVision.Tool.GlobalVariableModule;

/// <summary>
/// 全局变量模块自身的变量表，对应原厂 <c>GlobalVariableModule.dll</c> 中
/// <c>CVariableModuBase</c> 持有的 <c>map&lt;name, shared_ptr&lt;IMVS_VARIABLE&gt;&gt;</c>（对象偏移 0xf8）
/// 与变量组集合（偏移 0x105c8）。
/// </summary>
/// <remarks>
/// 证据（<c>docs/07-工具逆向/native/GlobalVariableModule/functions/</c>）：
/// <list type="bullet">
/// <item><c>0x18001f8c0.c:1755-1837</c> AddVar（载荷即完整 <c>IMVS_VARIABLE</c>，索引取表内数量）</item>
/// <item><c>0x18001f8c0.c:1842-1912</c> DeleteVar（名字即载荷，删除后大于被删索引的变量索引减一）</item>
/// <item><c>0x18001f8c0.c:1919-2600</c> ModifyVar（action 0 改名、1 改类型、2 改备注、3/9 改值、4/5 绑定、6 通讯使能、7 索引、8 置顶）</item>
/// <item><c>0x18001f8c0.c:1431/1456/1575/1702</c> AddGroup / ReNameGroup / DeleteGroup / InitGroupInfo</item>
/// <item><c>0x18001c5a0.c:309-410</c> 读取 <c>GlobalValueList</c>（每项 0x498 字节）、<c>VarCount</c>（十进制串）、<c>GlobalValueList-str</c></item>
/// <item><c>0x18001c5a0.c:993-1030</c> 读取 <c>VarGroupInfo</c>（组名以 '\v' 分隔）</item>
/// <item><c>0x180030470.c</c> 文本清单字段偏移与节点（Root/Version=V440/VarItem/Value/LinkItem/SubIOInfo）</item>
/// </list>
/// 指针类字段（<c>stVarValue</c> 与链接数组）在模块侧持有的非托管内存中构造，
/// 供 <see cref="VariableManager.GetAllVar(ref ImvsSdkDefine.IMVS_VARIABLE[])"/> 直接读取。
/// </remarks>
internal sealed class GlobalVariableStore : IDisposable
{
	/// <summary>单个变量结构大小（原厂 <c>0x18001c5a0.c:321</c> 的 <c>IMVS_VARIABLE</c>）。</summary>
	internal const int VariableSize = 0x498;

	private const int IndexOffset = 0x00;
	private const int GuidOffset = 0x04;
	private const int GuidLength = 36;
	private const int CommEnableOffset = 0x28;
	private const int NameOffset = 0x29;
	private const int NameLength = 256;
	private const int TypeOffset = 0x129;
	private const int TypeLength = 16;
	private const int ValueTextOffset = 0x139;
	private const int ValueTextLength = 256;
	private const int RemarkOffset = 0x239;
	private const int RemarkLength = 256;
	private const int GroupOffset = 0x339;
	private const int GroupLength = 256;
	private const int LinkCountOffset = 0x43C;
	private const int LinkListOffset = 0x440;
	private const int CombinationOffset = 0x448;
	private const int ValueNumOffset = 0x450;
	private const int IntValueOffset = 0x458;
	private const int FloatValueOffset = 0x460;
	private const int ByteValueOffset = 0x468;
	private const int IoValueOffset = 0x470;

	/// <summary>链接项 <c>IMVS_LINKMODULE</c>：ModuleID(4) + RunParamType(16) + RunParamName(128)。</summary>
	private const int LinkItemSize = 0x94;

	/// <summary>组合子项 <c>IMVS_SUB_VALUE</c>：Name(256) + 类型(4) + 数量(4) + 4 个指针(32) + 保留(16)。</summary>
	private const int SubItemSize = 0x130;

	/// <summary>字符串值项 <c>ByteDataArray</c>：pData(8) + 长度(4) + 容量(4) + 保留(64) + 保留(16)。</summary>
	private const int ByteDataItemSize = 96;

	/// <summary>变量值的类型标记，与 <see cref="VariableManager.IO_VALUE_TYPE"/> 同值。</summary>
	private const int SubTypeInt = 0;
	private const int SubTypeFloat = 1;
	private const int SubTypeString = 2;
	private const int SubTypeByte = 3;
	private const int SubTypeImage = 4;
	private const int SubTypePointSet = 5;

	/// <summary>原厂置顶动作的索引分隔符（<c>VariableManager</c> 写端 <c>"旧索引_新索引"</c>）。</summary>
	private const char SetTopSeparator = '_';

	/// <summary>原厂组清单在读取方向的项分隔符（<c>0x18001c5a0.c</c> 以 '\v' 拼接）。</summary>
	private const char GroupReadSeparator = '\v';

	/// <summary>原厂组清单在写入方向的项分隔符（对话框下发端以 '\r' 拼接）。</summary>
	private const char GroupWriteSeparator = '\r';

	private sealed class LinkItem
	{
		public int ModuleId;

		public string RunParamType = string.Empty;

		public string RunParamName = string.Empty;
	}

	private sealed class SubItem
	{
		public string Name = string.Empty;

		public int ValueType = SubTypeInt;

		/// <summary>元素个数（原厂 <c>IMVS_SUB_VALUE.nValueNum</c>，偏移 0x104）。</summary>
		public int Count;

		/// <summary>运行期值（int/float 为 4 字节元素，其余为原始字节）；不参与方案持久化。</summary>
		public byte[] ValueBytes = Array.Empty<byte>();
	}

	private sealed class VariableEntry
	{
		public int Index;

		public string Guid = string.Empty;

		public bool CommEnable;

		public string Name = string.Empty;

		public string Type = string.Empty;

		public string ValueText = string.Empty;

		public string Remark = string.Empty;

		public string GroupInfo = string.Empty;

		public bool Combination;

		public LinkItem[] Links = Array.Empty<LinkItem>();

		public SubItem[] SubItems = Array.Empty<SubItem>();

		/// <summary>标量/字节值的原始载荷：int、float 为 4 字节元素的连续缓冲，byte/image/pointset 为原始字节。</summary>
		public byte[] ValueBytes = Array.Empty<byte>();

		/// <summary>int/float 的元素个数；byte/image/pointset 的字节数。</summary>
		public int ValueCount;

		/// <summary>string 类型的多条文本值（原厂 <c>ByteDataArray[]</c>）。</summary>
		public string[] StringValues = Array.Empty<string>();
	}

	private readonly List<VariableEntry> entries = new List<VariableEntry>();

	private readonly List<string> groups = new List<string>();

	private readonly List<IntPtr> valueAllocations = new List<IntPtr>();

	private bool disposed;

	public int Count => entries.Count;

	/// <summary>
	/// 各变量的当前值文本（变量名 → <c>chszValue</c>）。
	/// 原厂读取端按 <c>GlobalScipt-&lt;变量名&gt;</c> 参数取当前值，本产品据此物化同名参数。
	/// </summary>
	public IReadOnlyDictionary<string, string> GetValueTexts()
	{
		Dictionary<string, string> result = new Dictionary<string, string>(entries.Count, StringComparer.Ordinal);
		foreach (VariableEntry entry in entries)
		{
			result[entry.Name] = entry.ValueText ?? string.Empty;
		}
		return result;
	}

	/// <summary>变量条数参数的文本（原厂 <c>snprintf("%d")</c>）。</summary>
	public string GetVarCountText()
	{
		return entries.Count.ToString(CultureInfo.InvariantCulture);
	}

	/// <summary>组清单参数文本：原厂逐项拼接后以 '\v' 分隔（<c>0x18001c5a0.c:1006-1020</c>）。</summary>
	public string GetGroupInfoText()
	{
		return string.Join(GroupReadSeparator.ToString(), groups);
	}

	/// <summary>
	/// <c>GlobalValueList</c>：每项 <c>0x498</c> 字节的连续变量结构。
	/// 结构内 <c>stVarValue</c> 各指针指向本对象持有的非托管缓冲，
	/// 调用方（<see cref="VariableManager.GetAllVar(ref ImvsSdkDefine.IMVS_VARIABLE[])"/>）
	/// 在返回后立即解引用。
	/// </summary>
	public byte[] BuildVariableBuffer()
	{
		ThrowIfDisposed();
		ReleaseValueAllocations();
		int size = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_VARIABLE));
		if (size != VariableSize)
		{
			throw new InvalidOperationException(
				$"IMVS_VARIABLE 托管布局为 {size} 字节，与原厂 {VariableSize} 字节不一致，拒绝生成变量表。");
		}
		byte[] buffer = new byte[VariableSize * entries.Count];
		IntPtr staging = Marshal.AllocHGlobal(VariableSize);
		try
		{
			for (int i = 0; i < entries.Count; i++)
			{
				ImvsSdkDefine.IMVS_VARIABLE variable = BuildVariable(entries[i]);
				// GlobalValueList 是跨进程参数（模式 2 下客户端从服务端读同一份字节）。
				// 进程内指针在另一进程里无效，客户端解引用会直接 AccessViolation；
				// 因此写参数表前把指针与数组计数清零，数组/组合值统一由 chszValue 文本与
				// GlobalValueList-str（XML，含 LinkInfo）携带。
				variable.stVarValue = new ImvsSdkDefine.IMVS_VARIABLE_VALUE
				{
					nReserved = new int[4]
				};
				variable.nLinkCount = 0;
				variable.pLinkModuleList = IntPtr.Zero;
				Marshal.StructureToPtr(variable, staging, false);
				Marshal.Copy(staging, buffer, i * VariableSize, VariableSize);
			}
		}
		finally
		{
			Marshal.FreeHGlobal(staging);
		}
		return buffer;
	}

	/// <summary>
	/// <c>GlobalValueList-str</c>：原厂 tinyxml2 文本清单，
	/// 根节点 <c>Root</c>、属性 <c>Version="V440"</c>，逐项 <c>VarItem</c>（<c>0x180030470.c</c>）。
	/// <paramref name="frameSection"/> 为真时产出方案帧 13000 块的自定义数据段
	/// （原厂 <c>V440VarData</c>）：布尔写成 <c>true</c>/<c>false</c>，
	/// <c>LinkInfo</c> 带 <c>LinkCount</c> 属性；实测原文见 ../evidence。
	/// </summary>
	public string BuildXml(bool frameSection = false)
	{
		ThrowIfDisposed();
		StringBuilder builder = new StringBuilder();
		builder.Append("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
		builder.Append("<Root Version=\"V440\">");
		if (groups.Count > 0)
		{
			builder.Append("<GroupInfo>");
			foreach (string group in groups)
			{
				builder.Append(Escape(group)).Append(GroupReadSeparator);
			}
			builder.Append("</GroupInfo>");
		}
		foreach (VariableEntry entry in entries)
		{
			builder.Append("<VarItem");
			AppendAttribute(builder, "Index", entry.Index.ToString(CultureInfo.InvariantCulture));
			AppendAttribute(builder, "Name", entry.Name);
			AppendAttribute(builder, "Type", entry.Type);
			AppendAttribute(builder, "CommEnable", BoolText(entry.CommEnable, frameSection));
			AppendAttribute(builder, "Combination", BoolText(entry.Combination, frameSection));
			AppendAttribute(builder, "Remark", entry.Remark);
			AppendAttribute(builder, "GroupInfo", entry.GroupInfo);
			AppendAttribute(builder, "Guid", entry.Guid);
			builder.Append('>');
			// 原厂写出函数只有 int/float/string 能产出 Value（0x180030470.c:158-166 调
			// FUN_18002b9e0；其余类型返回 0xe00000ff 且不建 Value 节点）。
			// byte/image/几何组合的值是运行期或绑定得来，不属于方案持久化数据，不写 Value；
			// 重开后按原厂语义为空值，不能为对话框显示另造原厂文件里不存在的字段。
			if (IsPersistedValueType(entry.Type))
			{
				string valueText = entry.ValueText ?? string.Empty;
				if (valueText.Length == 0 && IsNumericType(entry.Type))
				{
					valueText = "0";
				}
				bool base64 = IsMultiCharString(entry.Type, valueText);
				builder.Append("<Value");
				if (base64)
				{
					AppendAttribute(builder, "Base64", "1");
				}
				builder.Append('>')
					.Append(base64
						? Convert.ToBase64String(Encoding.UTF8.GetBytes(valueText))
						: Escape(valueText))
					.Append("</Value>");
			}
			if (entry.Links.Length > 0)
			{
				// 原厂 LinkInfo 把 LinkCount 写成属性（0x180030470.c:219-251），LinkItem 逐项列
				// ModuleID/Name/Type；读取端按同名属性还原（0x180030eb0.c:366-458）。
				builder.Append("<LinkInfo LinkCount=\"")
					.Append(entry.Links.Length.ToString(CultureInfo.InvariantCulture))
					.Append("\">");
				foreach (LinkItem link in entry.Links)
				{
					builder.Append("<LinkItem");
					AppendAttribute(builder, "ModuleID", link.ModuleId.ToString(CultureInfo.InvariantCulture));
					AppendAttribute(builder, "Name", link.RunParamName);
					AppendAttribute(builder, "Type", link.RunParamType);
					builder.Append("/>");
				}
				builder.Append("</LinkInfo>");
			}
			if (entry.Combination && entry.SubItems.Length > 0)
			{
				// 原厂组合子项：SubIOInfo 带 SubCount 属性，子项元素名 IOItem，Type 写数值
				// （0x180030470.c:254-272；读取端 0x180030eb0.c:369-415）。
				builder.Append("<SubIOInfo SubCount=\"")
					.Append(entry.SubItems.Length.ToString(CultureInfo.InvariantCulture))
					.Append("\">");
				foreach (SubItem item in entry.SubItems)
				{
					builder.Append("<IOItem");
					AppendAttribute(builder, "Name", item.Name);
					AppendAttribute(builder, "Type", item.ValueType.ToString(CultureInfo.InvariantCulture));
					builder.Append("/>");
				}
				builder.Append("</SubIOInfo>");
			}
			builder.Append("</VarItem>");
		}
		builder.Append("</Root>");
		return builder.ToString();
	}

	/// <summary>
	/// 方案帧 13000 块的自定义数据段（原厂 <c>V440VarData</c>）。
	///
	/// 证据：vm-full.sol 的 <c>13000-GlobalVariableModule.mdata</c> 自定义段原文 —
	/// <c>&lt;Root Version="V440"&gt;&lt;VarItem Index="1" Name="%var0%" Type="int"
	/// CommEnable="false" Combination="false" Remark="" GroupInfo="分组0" Guid="..."&gt;
	/// &lt;Value&gt;0&lt;/Value&gt;&lt;LinkInfo LinkCount="1"&gt;&lt;LinkItem ModuleID="9"
	/// Name="LowThreshold" Type="int"/&gt;&lt;/LinkInfo&gt;&lt;/VarItem&gt;&lt;GroupInfo&gt;分组0&lt;/GroupInfo&gt;&lt;/Root&gt;</c>，
	/// 且该块参数区没有 <c>VarCount</c> / <c>GlobalValueList</c>：原厂变量表只落在自定义段。
	/// </summary>
	public string BuildVarDataXml()
	{
		return BuildXml(frameSection: true);
	}

	private static string BoolText(bool value, bool frameSection)
	{
		if (frameSection)
		{
			return value ? "true" : "false";
		}
		return value ? "1" : "0";
	}

	/// <summary>数值型变量（原厂 Type 取值 int / float）；默认值文本为空时按 0 输出。</summary>
	private static bool IsNumericType(string typeName)
	{
		return string.Equals(typeName, "int", StringComparison.OrdinalIgnoreCase)
			|| string.Equals(typeName, "float", StringComparison.OrdinalIgnoreCase);
	}

	/// <summary>
	/// 能写出 Value 的类型。原厂序列化函数只处理 int/float/string（<c>0x18002b9e0.c:57-135</c>）；
	/// byte/image/几何组合不落值（<c>0x180030470.c:158-166</c> 返回 0xe00000ff 且不建 Value）。
	/// </summary>
	private static bool IsPersistedValueType(string typeName)
	{
		return IsNumericType(typeName)
			|| string.Equals(typeName, "string", StringComparison.OrdinalIgnoreCase);
	}

	/// <summary>
	/// 原厂对 string 值的 Base64 判据：长度大于 1 且首字符不是空白
	/// （<c>0x180030470.c:166-210</c>）。读取端见 <c>0x180030eb0.c:198-219</c>。
	/// </summary>
	private static bool IsMultiCharString(string typeName, string valueText)
	{
		if (!string.Equals(typeName, "string", StringComparison.OrdinalIgnoreCase)
			|| string.IsNullOrEmpty(valueText)
			|| valueText.Length <= 1)
		{
			return false;
		}
		char first = valueText[0];
		return first != ' ' && first != '\t' && first != '\r' && first != '\n';
	}

	/// <summary>原厂自定义段的布尔写 <c>true</c>/<c>false</c>，参数清单写 <c>1</c>/<c>0</c>，读取两种都认。</summary>
	private static bool ParseBoolText(string text)
	{
		return string.Equals(text, "1", StringComparison.Ordinal)
			|| string.Equals(text, "true", StringComparison.OrdinalIgnoreCase);
	}

	/// <summary>
	/// 从 <c>GlobalValueList-str</c> 文本清单恢复变量表（方案重开时使用）。
	/// 节点结构见 <see cref="BuildXml"/> 与原厂 <c>0x180030470.c</c>；
	/// 文本里只带首个值（原厂 <c>FUN_18002b9e0</c> 同样只序列化第一个元素），
	/// 多值缓冲由方案容器按原厂模块状态序列化后再补。
	/// </summary>
	/// <returns>恢复出至少一个变量返回 true。</returns>
	public bool LoadFromXml(string xml)
	{
		ThrowIfDisposed();
		entries.Clear();
		groups.Clear();
		if (string.IsNullOrWhiteSpace(xml))
		{
			return false;
		}
		// 原厂 tinyxml2 直接在文本里用 0x0B('\v') 分隔组名（vm-full.sol 的 V440VarData 实测），
		// 而 XML 1.0 不允许该控制字符，.NET 解析器会直接抛「无效的字符」。
		// 解析前把分隔符换成换行，组名按分隔符正则还原，两边口径不变。
		xml = xml.Replace(GroupReadSeparator, '\n');
		XElement root = XDocument.Parse(xml).Root;
		if (root == null || !string.Equals(root.Name.LocalName, "Root", StringComparison.Ordinal))
		{
			throw new InvalidOperationException("GlobalValueList-str 的根节点不是 Root，拒绝恢复变量表。");
		}
		// 组清单两种落点都认：原厂单个 GroupInfo 内用 '\v' 拼接（已换成换行），
		// 本方导出按每组建一个 GroupInfo 元素。
		foreach (XElement groupNode in root.Elements("GroupInfo"))
		{
			foreach (string item in (groupNode.Value ?? string.Empty).Split(GroupReadSeparator, GroupWriteSeparator, '\n'))
			{
				string name = item.TrimEnd('\0');
				if (!string.IsNullOrEmpty(name) && !groups.Contains(name))
				{
					groups.Add(name);
				}
			}
		}
		foreach (XElement node in root.Elements("VarItem"))
		{
			XElement valueNode = node.Element("Value");
			VariableEntry entry = new VariableEntry
			{
				Index = ReadAttributeInt(node, "Index"),
				Name = ReadAttribute(node, "Name"),
				Type = ReadAttribute(node, "Type"),
				CommEnable = ParseBoolText(ReadAttribute(node, "CommEnable")),
				Combination = ParseBoolText(ReadAttribute(node, "Combination")),
				Remark = ReadAttribute(node, "Remark"),
				GroupInfo = ReadAttribute(node, "GroupInfo"),
				Guid = ReadAttribute(node, "Guid"),
				ValueText = ReadValueText(valueNode)
			};
			if (string.IsNullOrEmpty(entry.Name))
			{
				continue;
			}
			XElement linkInfo = node.Element("LinkInfo");
			if (linkInfo != null)
			{
				entry.Links = linkInfo.Elements("LinkItem").Select(item => new LinkItem
				{
					ModuleId = ReadAttributeInt(item, "ModuleID"),
					RunParamName = ReadAttribute(item, "Name"),
					RunParamType = ReadAttribute(item, "Type")
				}).ToArray();
			}
			// 原厂 <SubIOInfo SubCount="n"><IOItem Name Type(数值)/></SubIOInfo>
			// （0x180030470.c:254-272，读取端 0x180030eb0.c:369-415）；
			// 兼容本方旧版本写出的 <SubName Type="类型名"/> + 子元素 SubCount。
			XElement subInfo = node.Element("SubIOInfo");
			if (subInfo != null)
			{
				entry.SubItems = subInfo.Elements("IOItem")
					.Concat(subInfo.Elements("Sub"))
					.Select(item => new SubItem
					{
						Name = ReadAttribute(item, "Name"),
						ValueType = GetTypeValue(ReadAttribute(item, "Type"))
					}).ToArray();
			}
			RestoreValueFromText(entry);
			entries.Add(entry);
			if (!string.IsNullOrEmpty(entry.GroupInfo) && !groups.Contains(entry.GroupInfo))
			{
				groups.Add(entry.GroupInfo);
			}
		}
		return entries.Count > 0;
	}

	/// <summary>
	/// 从 <c>GlobalValueList</c> 二进制清单恢复变量表。
	/// 结构内 <c>stVarValue</c> 指针不跨方案保存（指向模块自有内存），
	/// 因此值只按 <c>chszValue</c> 文本重建，组合子项与链接信息需由文本清单补齐。
	/// </summary>
	/// <returns>恢复出至少一个变量返回 true。</returns>
	public bool LoadFromVariableBuffer(byte[] table)
	{
		ThrowIfDisposed();
		entries.Clear();
		groups.Clear();
		if (table == null || table.Length == 0)
		{
			return false;
		}
		if (table.Length % VariableSize != 0)
		{
			throw new InvalidOperationException(
				$"GlobalValueList 长度 {table.Length} 不是 {VariableSize} 的整数倍，拒绝恢复变量表。");
		}
		int count = table.Length / VariableSize;
		for (int i = 0; i < count; i++)
		{
			int offset = i * VariableSize;
			VariableEntry entry = new VariableEntry
			{
				Index = BitConverter.ToInt32(table, offset + IndexOffset),
				Guid = ReadFixedString(table, offset + GuidOffset, GuidLength),
				CommEnable = table[offset + CommEnableOffset] != 0,
				Name = ReadFixedString(table, offset + NameOffset, NameLength),
				Type = ReadFixedString(table, offset + TypeOffset, TypeLength),
				ValueText = ReadFixedString(table, offset + ValueTextOffset, ValueTextLength),
				Remark = ReadFixedString(table, offset + RemarkOffset, RemarkLength),
				GroupInfo = ReadFixedString(table, offset + GroupOffset, GroupLength),
				Combination = table[offset + CombinationOffset] != 0
			};
			if (string.IsNullOrEmpty(entry.Name))
			{
				continue;
			}
			RestoreValueFromText(entry);
			entries.Add(entry);
			if (!string.IsNullOrEmpty(entry.GroupInfo) && !groups.Contains(entry.GroupInfo))
			{
				groups.Add(entry.GroupInfo);
			}
		}
		return entries.Count > 0;
	}

	/// <summary>按变量类型把 <c>chszValue</c> 文本还原成值缓冲（原厂保存的是首个元素文本）。</summary>
	private static void RestoreValueFromText(VariableEntry entry)
	{
		string text = entry.ValueText ?? string.Empty;
		if (string.IsNullOrEmpty(text))
		{
			entry.ValueBytes = Array.Empty<byte>();
			entry.ValueCount = 0;
			entry.StringValues = Array.Empty<string>();
			return;
		}
		switch (entry.Type)
		{
		case "int":
			entry.ValueCount = 1;
			entry.ValueBytes = BitConverter.GetBytes(int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int intValue) ? intValue : 0);
			break;
		case "float":
			entry.ValueCount = 1;
			entry.ValueBytes = BitConverter.GetBytes((float)(float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float floatValue) ? floatValue : 0));
			break;
		case "string":
			entry.ValueCount = 1;
			entry.ValueBytes = Array.Empty<byte>();
			entry.StringValues = new[] { text };
			break;
		case "byte":
			// 对话框的 byte 值以十六进制文本呈现（GlobalVarExtern.cs:73-94），落盘/回读同口径。
			byte[] byteValues = null;
			if (StringUtil.CheckByteString(text, ref byteValues) && byteValues.Length > 0)
			{
				entry.ValueBytes = byteValues;
				entry.ValueCount = byteValues.Length;
			}
			else
			{
				entry.ValueBytes = Array.Empty<byte>();
				entry.ValueCount = 0;
			}
			entry.StringValues = Array.Empty<string>();
			break;
		default:
			// 原厂 V440VarData 对 image/几何组合不写 Value（0x180030470.c:158-166），
			// 不要用 UTF-8 文本伪造二进制值。
			entry.ValueBytes = Array.Empty<byte>();
			entry.ValueCount = 0;
			entry.StringValues = Array.Empty<string>();
			break;
		}
	}

	/// <summary>
	/// 读 VarItem 的值文本。原厂写出函数对多字符 string 值加 <c>Base64="1"</c>，
	/// 读取端按属性是否存在决定解码（<c>0x180030eb0.c:198-219</c>）。
	/// </summary>
	private static string ReadValueText(XElement valueNode)
	{
		if (valueNode == null)
		{
			return string.Empty;
		}
		string raw = valueNode.Value ?? string.Empty;
		if (valueNode.Attribute("Base64") == null || raw.Length == 0)
		{
			return raw;
		}
		return Encoding.UTF8.GetString(Convert.FromBase64String(raw));
	}

	private static string ReadAttribute(XElement node, string name)
	{
		return node.Attribute(name)?.Value ?? string.Empty;
	}

	private static int ReadAttributeInt(XElement node, string name)
	{
		return int.TryParse(ReadAttribute(node, name), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) ? value : 0;
	}

	private static int GetTypeValue(string typeName)
	{
		switch (typeName)
		{
		case "int":
			return SubTypeInt;
		case "float":
			return SubTypeFloat;
		case "string":
			return SubTypeString;
		case "byte":
			return SubTypeByte;
		case "image":
			return SubTypeImage;
		case "pointset":
			return SubTypePointSet;
		default:
			// 原厂 SubIOInfo/IOItem 的 Type 写数值（0..5，与 IO_VALUE_TYPE 同值）。
			return int.TryParse(typeName, NumberStyles.Integer, CultureInfo.InvariantCulture, out int numeric)
				&& numeric >= SubTypeInt && numeric <= SubTypePointSet
				? numeric
				: SubTypeInt;
		}
	}

	/// <summary>
	/// <c>GlobalScipt-&lt;变量名&gt;</c> 字符串赋值：原厂按变量自身类型把文本转成
	/// int（<c>atoi</c>）/ float（<c>atof</c>）/ string（<c>ByteDataArray</c>）后写入，
	/// 其他类型在该函数里没有分支，即不改值（<c>0x18002b5b0.c:57-165</c>）。
	/// </summary>
	public int SetValueFromText(string name, string text)
	{
		ThrowIfDisposed();
		if (string.IsNullOrEmpty(name) || text == null)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		VariableEntry entry = FindEntry(name);
		if (entry == null)
		{
			return unchecked((int)0xE000001F);
		}
		switch (entry.Type)
		{
		case "int":
			entry.ValueCount = 1;
			entry.ValueBytes = BitConverter.GetBytes(int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int intValue) ? intValue : 0);
			entry.ValueText = BitConverter.ToInt32(entry.ValueBytes, 0).ToString(CultureInfo.InvariantCulture);
			entry.StringValues = Array.Empty<string>();
			break;
		case "float":
			entry.ValueCount = 1;
			entry.ValueBytes = BitConverter.GetBytes((float)(float.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float floatValue) ? floatValue : 0));
			entry.ValueText = BitConverter.ToSingle(entry.ValueBytes, 0).ToString(CultureInfo.InvariantCulture);
			entry.StringValues = Array.Empty<string>();
			break;
		case "string":
			entry.ValueCount = 1;
			entry.ValueBytes = Array.Empty<byte>();
			entry.StringValues = new[] { text };
			entry.ValueText = text;
			break;
		}
		return 0;
	}

	/// <summary>
	/// 变量是否有「子值」承载：组合类型（<c>bCombination</c>，原厂 0x448）或点集叶子类型。
	/// 点集在对象值通道里按单个 POINTSET 子值承载（<c>libShTool.pyd</c> 0x18000a540）。
	/// </summary>
	private static bool SupportsSubValues(VariableEntry entry)
	{
		return entry.Combination
			|| string.Equals(entry.Type, "pointset", StringComparison.OrdinalIgnoreCase);
	}

	/// <summary>
	/// 读组合变量的运行期子值（脚本通道）。
	/// 组合变量 <c>bCombination</c> 为真，点集/图像叶子变量在对象值通道里同样以子值承载
	/// （<c>libShTool.pyd</c> 的 SetGlobalPointSet 就给点集变量发一个 POINTSET 子值）。
	/// 没有值返回 false，不伪造空子值。
	/// </summary>
	public bool TryGetSubValues(string name, out IReadOnlyList<SevSubValue> values)
	{
		ThrowIfDisposed();
		values = null;
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		VariableEntry entry = FindEntry(name);
		if (entry == null || !SupportsSubValues(entry) || entry.SubItems.Length == 0)
		{
			return false;
		}
		List<SevSubValue> result = new List<SevSubValue>(entry.SubItems.Length);
		foreach (SubItem item in entry.SubItems)
		{
			result.Add(new SevSubValue
			{
				Name = item.Name,
				ValueType = item.ValueType,
				Count = item.Count,
				Value = item.ValueBytes ?? Array.Empty<byte>()
			});
		}
		values = result;
		return true;
	}

	/// <summary>
	/// 写组合变量的运行期子值（脚本通道，不落盘）。
	/// 子项数量/名字/类型与声明不符时返回 <c>IMVS_EC_DATA_ERROR</c>，不做部分写入；
	/// 变量不是组合类型时返回 <c>IMVS_EC_DATA_ERROR</c>（没有子值通道，也不静默改类型）。
	/// </summary>
	public int SetSubValues(string name, IReadOnlyList<SevSubValue> values)
	{
		ThrowIfDisposed();
		if (string.IsNullOrEmpty(name) || values == null || values.Count == 0)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		VariableEntry entry = FindEntry(name);
		if (entry == null)
		{
			return unchecked((int)0xE000001F);
		}
		if (!SupportsSubValues(entry))
		{
			return ImvsSdkDefine.IMVS_EC_DATA_ERROR;
		}
		List<SevSubValueShape> declared = new List<SevSubValueShape>(entry.SubItems.Length);
		foreach (SubItem item in entry.SubItems)
		{
			declared.Add(new SevSubValueShape(item.Name, item.ValueType));
		}
		if (!SevCombinationValueCodec.TryValidate(values, declared, out int errorCode))
		{
			return errorCode;
		}
		SubItem[] items = new SubItem[values.Count];
		for (int i = 0; i < values.Count; i++)
		{
			items[i] = new SubItem
			{
				Name = values[i].Name,
				ValueType = values[i].ValueType,
				Count = values[i].Count,
				ValueBytes = values[i].Value ?? Array.Empty<byte>()
			};
		}
		entry.SubItems = items;
		entry.ValueCount = values.Count;
		return 0;
	}

	/// <summary>
	/// <c>AddVar</c>：载荷为完整 <c>IMVS_VARIABLE</c>，名字在偏移 0x29
	/// （<c>0x18001f8c0.c:1766</c> <c>basic_string(param_3 + 0x29)</c>）。
	/// 已存在同名变量返回 <c>0xE0000001</c>（<c>:1770</c> <c>-0x1fffffff</c>）。
	/// </summary>
	public int AddVariable(byte[] payload)
	{
		ThrowIfDisposed();
		if (payload == null || payload.Length != VariableSize)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		ImvsSdkDefine.IMVS_VARIABLE variable = ReadVariable(payload);
		string name = StringUtil.UTF8GetString(variable.chszValueName);
		if (string.IsNullOrEmpty(name))
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		if (FindEntry(name) != null)
		{
			return unchecked((int)0xE0000001);
		}
		VariableEntry entry = new VariableEntry
		{
			Index = entries.Count + 1,
			Guid = StringUtil.UTF8GetString(variable.chszGuid),
			CommEnable = variable.bCommEnable,
			Name = name,
			Type = StringUtil.UTF8GetString(variable.chszValueType),
			ValueText = StringUtil.UTF8GetString(variable.chszValue),
			Remark = StringUtil.UTF8GetString(variable.chszRemark),
			GroupInfo = StringUtil.UTF8GetString(variable.chsGroupInfo),
			Combination = variable.bCombination
		};
		// 默认值文本按类型还原成值缓冲（int/float 是 4 字节元素，string 是文本项，
		// byte 是十六进制文本）；不能把 "0" 的 ASCII 字节直接当成 int 缓冲。
		RestoreValueFromText(entry);
		entries.Add(entry);
		if (!string.IsNullOrEmpty(entry.GroupInfo) && !groups.Contains(entry.GroupInfo))
		{
			groups.Add(entry.GroupInfo);
		}
		return 0;
	}

	/// <summary>
	/// <c>DeleteVar</c>：载荷即变量名（<c>0x18001f8c0.c:1866</c> <c>basic_string(param_3)</c>）。
	/// 不存在返回 <c>0xE000001F</c>（<c>:1874</c> <c>-0x1fffffe1</c>）；
	/// 删除后大于被删索引的变量索引减一（<c>:1901-1908</c>）。
	/// </summary>
	public int DeleteVariable(string name)
	{
		ThrowIfDisposed();
		if (string.IsNullOrEmpty(name))
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		VariableEntry entry = FindEntry(name);
		if (entry == null)
		{
			return unchecked((int)0xE000001F);
		}
		int removedIndex = entry.Index;
		entries.Remove(entry);
		foreach (VariableEntry item in entries)
		{
			if (item.Index > removedIndex)
			{
				item.Index--;
			}
		}
		return 0;
	}

	/// <summary>
	/// <c>ModifyVar</c>：载荷为 <c>IMVS_MODIFY_VAR</c>（action + 名字 + 变更值 + 数量 + 二进制指针）。
	/// 名字偏移 4、变更值偏移 0x204、数量偏移 0x304、指针偏移 0x308（<c>0x18001f8c0.c:1919-2020</c>）。
	/// </summary>
	public int ModifyVariable(byte[] payload)
	{
		ThrowIfDisposed();
		if (payload == null || payload.Length < 0x310)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		int action = BitConverter.ToInt32(payload, 0);
		string name = ReadFixedString(payload, 0x04, NameLength);
		string changeValue = ReadFixedString(payload, 0x204, NameLength);
		int valueNum = BitConverter.ToInt32(payload, 0x304);
		long pointerBits = BitConverter.ToInt64(payload, 0x308);
		IntPtr pointer = unchecked((IntPtr)pointerBits);
		VariableEntry entry = FindEntry(name);
		if (entry == null)
		{
			return unchecked((int)0xE000001F);
		}
		// 载荷尾部携带的值数据（跨进程约定）：0x310 之后是数据本体。
		// 客户端发来的 pBinaryValue 在模式 2 下是本进程地址，禁止解引用；
		// 有尾部数据时把它拷到服务端本地缓冲再沿用既有解析路径，没有则按「无值」处理。
		IntPtr ownedPointer = IntPtr.Zero;
		byte[] tail = null;
		if (pointer == IntPtr.Zero && valueNum > 0 && payload.Length > 0x310)
		{
			int tailLength = payload.Length - 0x310;
			tail = new byte[tailLength];
			Buffer.BlockCopy(payload, 0x310, tail, 0, tailLength);
			ownedPointer = Marshal.AllocHGlobal(tailLength);
			Marshal.Copy(tail, 0, ownedPointer, tailLength);
			pointer = ownedPointer;
		}
		try
		{
		switch (action)
		{
		case (int)VariableManager.MODIFYACTION.VAR_NAME:
			if (string.IsNullOrEmpty(changeValue))
			{
				return ImvsSdkDefine.IMVS_EC_PARAM;
			}
			if (FindEntry(changeValue) != null)
			{
				return unchecked((int)0xE0000001);
			}
			entry.Name = changeValue;
			return 0;
		case (int)VariableManager.MODIFYACTION.VAR_TYPE:
			if (string.IsNullOrEmpty(changeValue))
			{
				return ImvsSdkDefine.IMVS_EC_PARAM;
			}
			entry.Type = changeValue.Length > TypeLength ? changeValue.Substring(0, TypeLength) : changeValue;
			entry.ValueText = string.Empty;
			entry.ValueBytes = Array.Empty<byte>();
			entry.ValueCount = 0;
			entry.StringValues = Array.Empty<string>();
			entry.Combination = valueNum > 0;
			entry.SubItems = entry.Combination ? ReadSubItems(pointer, valueNum) : Array.Empty<SubItem>();
			return 0;
		case (int)VariableManager.MODIFYACTION.VAR_REMARK:
			entry.Remark = changeValue;
			return 0;
		case (int)VariableManager.MODIFYACTION.VAR_LINKMODULE:
			entry.Links = ReadLinks(pointer, valueNum);
			return 0;
		case (int)VariableManager.MODIFYACTION.VAR_LINKMODULEBYPARAM:
			return ModifyLinkByParam(entry, changeValue, pointer, valueNum);
		case (int)VariableManager.MODIFYACTION.VAR_VALUE:
			if (!entry.Combination && !string.Equals(changeValue, entry.Type, StringComparison.Ordinal))
			{
				return unchecked((int)0xE000030F);
			}
			return SetValue(entry, changeValue, pointer, valueNum, tail);
		case (int)VariableManager.MODIFYACTION.VAR_COMMENABLE:
			entry.CommEnable = string.Equals(changeValue, "true", StringComparison.OrdinalIgnoreCase);
			return 0;
		case (int)VariableManager.MODIFYACTION.VAR_INDEX:
			if (!int.TryParse(changeValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out int index))
			{
				return ImvsSdkDefine.IMVS_EC_PARAM;
			}
			entry.Index = index;
			return 0;
		case (int)VariableManager.MODIFYACTION.VAR_SETTOP:
			return SetTop(entry, changeValue);
		default:
			return ImvsSdkDefine.IMVS_EC_MODULE_PARAM_NOT_SUPPORT;
		}
		}
		finally
		{
			if (ownedPointer != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(ownedPointer);
			}
		}
	}

	/// <summary>
	/// <c>InitGroupInfo</c>：为尚无分组的所有变量写入该分组名（<c>0x18001f8c0.c:1722-1754</c>）。
	/// </summary>
	public int InitGroupInfo(string groupName)
	{
		ThrowIfDisposed();
		if (string.IsNullOrEmpty(groupName))
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		if (!groups.Contains(groupName))
		{
			groups.Add(groupName);
		}
		foreach (VariableEntry entry in entries)
		{
			if (string.IsNullOrEmpty(entry.GroupInfo))
			{
				entry.GroupInfo = groupName;
			}
		}
		return 0;
	}

	/// <summary><c>AddGroup</c>：插入分组名（<c>0x18001f8c0.c:1437-1443</c> set 插入）。</summary>
	public int AddGroup(string groupName)
	{
		ThrowIfDisposed();
		if (string.IsNullOrEmpty(groupName))
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		if (!groups.Contains(groupName))
		{
			groups.Add(groupName);
		}
		return 0;
	}

	/// <summary>
	/// <c>DeleteGroup</c>：只移除分组名；组内变量由界面逐个 <c>DeleteVar</c>
	/// （<c>GlobalVariableDialog.DelVarGroup</c> 先 <c>DeleteGroup</c> 再 <c>DeleteVarFromGroup</c>）。
	/// </summary>
	public int DeleteGroup(string groupName)
	{
		ThrowIfDisposed();
		if (string.IsNullOrEmpty(groupName))
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		groups.Remove(groupName);
		return 0;
	}

	/// <summary>
	/// <c>ReNameGroup</c>：载荷为 <c>旧名\v新名</c>（<c>0x18001f8c0.c:1465-1470</c>），
	/// 段数不足返回 <c>0xE0000018</c>；改名的同时更新组内变量的分组字段。
	/// </summary>
	public int RenameGroup(string value)
	{
		ThrowIfDisposed();
		if (string.IsNullOrEmpty(value))
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		string[] parts = value.Split(GroupReadSeparator);
		if (parts.Length < 2)
		{
			return unchecked((int)0xE0000018);
		}
		int index = groups.IndexOf(parts[0]);
		if (index < 0)
		{
			return unchecked((int)0xE0000018);
		}
		groups[index] = parts[1];
		foreach (VariableEntry entry in entries)
		{
			if (string.Equals(entry.GroupInfo, parts[0], StringComparison.Ordinal))
			{
				entry.GroupInfo = parts[1];
			}
		}
		return 0;
	}

	/// <summary>
	/// <c>VarGroupInfo</c> 写入方向：界面把组名按 '\r' 拼接下发（<c>GlobalVariableDialog.SetVarGroupMsg</c>），
	/// 这里按整表替换处理；读取方向仍按原厂 '\v' 输出。
	/// </summary>
	public int SetGroupInfo(string value)
	{
		ThrowIfDisposed();
		groups.Clear();
		if (!string.IsNullOrEmpty(value))
		{
			foreach (string item in value.Split(GroupWriteSeparator, GroupReadSeparator))
			{
				string name = item.TrimEnd('\0');
				if (!string.IsNullOrEmpty(name) && !groups.Contains(name))
				{
					groups.Add(name);
				}
			}
		}
		return 0;
	}

	/// <summary>按当前表重建 <c>VarCount</c> / <c>VarGroupInfo</c> / <c>GlobalValueList</c> 所需内容。</summary>
	public void Dispose()
	{
		if (!disposed)
		{
			disposed = true;
			ReleaseValueAllocations();
		}
	}

	private VariableEntry FindEntry(string name)
	{
		foreach (VariableEntry entry in entries)
		{
			if (string.Equals(entry.Name, name, StringComparison.Ordinal))
			{
				return entry;
			}
		}
		return null;
	}

	private static ImvsSdkDefine.IMVS_VARIABLE ReadVariable(byte[] payload)
	{
		GCHandle handle = GCHandle.Alloc(payload, GCHandleType.Pinned);
		try
		{
			return Marshal.PtrToStructure<ImvsSdkDefine.IMVS_VARIABLE>(handle.AddrOfPinnedObject());
		}
		finally
		{
			handle.Free();
		}
	}

	private static string ReadFixedString(byte[] buffer, int offset, int length)
	{
		int end = offset;
		int limit = offset + length;
		while (end < limit && buffer[end] != 0)
		{
			end++;
		}
		return Encoding.UTF8.GetString(buffer, offset, end - offset);
	}

	private static LinkItem[] ReadLinks(IntPtr pointer, int count)
	{
		if (pointer == IntPtr.Zero || count <= 0)
		{
			return Array.Empty<LinkItem>();
		}
		LinkItem[] links = new LinkItem[count];
		for (int i = 0; i < count; i++)
		{
			IntPtr item = IntPtr.Add(pointer, i * LinkItemSize);
			links[i] = new LinkItem
			{
				ModuleId = Marshal.ReadInt32(item),
				RunParamType = Marshal.PtrToStringAnsi(IntPtr.Add(item, 0x04)) ?? string.Empty,
				RunParamName = Marshal.PtrToStringAnsi(IntPtr.Add(item, 0x14)) ?? string.Empty
			};
		}
		return links;
	}

	private static SubItem[] ReadSubItems(IntPtr pointer, int count)
	{
		if (pointer == IntPtr.Zero || count <= 0)
		{
			return Array.Empty<SubItem>();
		}
		SubItem[] items = new SubItem[count];
		for (int i = 0; i < count; i++)
		{
			IntPtr item = IntPtr.Add(pointer, i * SubItemSize);
			items[i] = new SubItem
			{
				Name = Marshal.PtrToStringAnsi(item) ?? string.Empty,
				ValueType = Marshal.ReadInt32(IntPtr.Add(item, 0x100)),
				Count = Marshal.ReadInt32(IntPtr.Add(item, 0x104))
			};
		}
		return items;
	}

	/// <summary>
	/// 组合值写入：载荷尾部是「描述块（<c>valueNum * 0x130</c>）+ 值段（逐子项 [int32 字节数][字节]）」，
	/// 描述块与模块内 <c>IMVS_SUB_VALUE</c> 布局一致，值段承载原本靠指针传递的值本体。
	///
	/// 证据：原厂同进程把 <c>nValueNum * 0x130</c> 字节从调用方指针整段 <c>memcpy</c> 进模块
	/// （<c>0x18001f8c0.c:2140-2156</c>），子值里的三个值指针直指调用方缓冲；
	/// 跨进程指针无效（<see cref="BuildVariableBuffer"/> 的同一约束），因此按「结构 + 值段」分两段传，
	/// 服务端用自己的缓冲重建，不把「个数」当字节数冒充子值解析。
	/// </summary>
	private static int SetCombinationValues(VariableEntry entry, int valueNum, byte[] tail)
	{
		int descriptorLength = valueNum * SubItemSize;
		if (tail == null || tail.Length < descriptorLength)
		{
			// 只有描述没有值、或载荷被截断：明确拒绝，不写入半套子项。
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		byte[] descriptorBlock = new byte[descriptorLength];
		Buffer.BlockCopy(tail, 0, descriptorBlock, 0, descriptorLength);
		byte[] valueSection = new byte[tail.Length - descriptorLength];
		Buffer.BlockCopy(tail, descriptorLength, valueSection, 0, valueSection.Length);
		if (!SevCombinationValueCodec.TryParse(descriptorBlock, valueSection, valueNum, out List<SevSubValue> values, out int errorCode))
		{
			return errorCode;
		}
		List<SevSubValueShape> declared = new List<SevSubValueShape>(entry.SubItems.Length);
		foreach (SubItem item in entry.SubItems)
		{
			declared.Add(new SevSubValueShape(item.Name, item.ValueType));
		}
		if (!SevCombinationValueCodec.TryValidate(values, declared, out errorCode))
		{
			return errorCode;
		}
		SubItem[] items = new SubItem[values.Count];
		for (int i = 0; i < values.Count; i++)
		{
			items[i] = new SubItem
			{
				Name = values[i].Name,
				ValueType = values[i].ValueType,
				Count = values[i].Count,
				ValueBytes = values[i].Value ?? Array.Empty<byte>()
			};
		}
		entry.SubItems = items;
		entry.ValueBytes = Array.Empty<byte>();
		entry.StringValues = Array.Empty<string>();
		entry.ValueCount = valueNum;
		entry.ValueText = string.Empty;
		return 0;
	}

	/// <summary>
	/// <c>VAR_VALUE</c>：非组合值按类型解析（<c>0x18001f8c0.c:2225-2230</c>），
	/// 组合值按 <c>IMVS_SUB_VALUE[]</c> 解析（同文件 :2140-2156 的整段拷贝分支）。
	/// </summary>
	private int SetValue(VariableEntry entry, string typeTag, IntPtr pointer, int valueNum, byte[] tail)
	{
		if (valueNum <= 0 || pointer == IntPtr.Zero)
		{
			entry.ValueBytes = Array.Empty<byte>();
			entry.ValueCount = 0;
			entry.StringValues = Array.Empty<string>();
			entry.ValueText = string.Empty;
			entry.SubItems = Array.Empty<SubItem>();
			return 0;
		}
		if (entry.Combination)
		{
			return SetCombinationValues(entry, valueNum, tail);
		}
		switch (entry.Type)
		{
		case "int":
			entry.ValueBytes = CopyBytes(pointer, valueNum * sizeof(int));
			entry.ValueCount = valueNum;
			entry.ValueText = BitConverter.ToInt32(entry.ValueBytes, 0).ToString(CultureInfo.InvariantCulture);
			break;
		case "float":
			entry.ValueBytes = CopyBytes(pointer, valueNum * sizeof(float));
			entry.ValueCount = valueNum;
			entry.ValueText = BitConverter.ToSingle(entry.ValueBytes, 0).ToString(CultureInfo.InvariantCulture);
			break;
		case "string":
			// 跨进程字符串值：客户端按 [int32 字节数][UTF8 字节] 逐项拼接放在载荷尾部，
			// 这里直接解析，不能再按 ByteDataArray 结构去解引用内部 pData 指针（跨进程无效）。
			if (tail != null)
			{
				return SetStringValuesFromTail(entry, tail, valueNum);
			}
			entry.StringValues = new string[valueNum];
			for (int i = 0; i < valueNum; i++)
			{
				IntPtr item = IntPtr.Add(pointer, i * ByteDataItemSize);
				int length = Marshal.ReadInt32(IntPtr.Add(item, 0x08));
				IntPtr data = Marshal.ReadIntPtr(item);
				byte[] bytes = length > 0 && data != IntPtr.Zero ? CopyBytes(data, length) : Array.Empty<byte>();
				entry.StringValues[i] = Encoding.UTF8.GetString(bytes).TrimEnd('\0');
			}
			entry.ValueBytes = Array.Empty<byte>();
			entry.ValueCount = valueNum;
			entry.ValueText = entry.StringValues[0];
			break;
		case "byte":
			entry.ValueBytes = CopyBytes(pointer, valueNum);
			entry.ValueCount = valueNum;
			entry.StringValues = Array.Empty<string>();
			// 与变量对话框 byte 值的显示契约一致（BitConverter 无分隔大写十六进制）。
			entry.ValueText = StringUtil.ByteGetHexString(entry.ValueBytes);
			break;
		default:
			// 非持久化类型（image/pointset/几何组合）只保留值缓冲，不伪造文本；
			// 原厂 V440VarData 也不写它们的 Value（0x180030470.c:158-166）。
			entry.ValueBytes = CopyBytes(pointer, valueNum);
			entry.ValueCount = valueNum;
			entry.StringValues = Array.Empty<string>();
			entry.ValueText = string.Empty;
			break;
		}
		return 0;
	}

	/// <summary>
	/// 解析跨进程字符串值载荷：<c>[int32 字节数][UTF8 字节]</c> 重复 <paramref name="count"/> 项。
	/// 长度越界按参数错误返回，不做截断或静默容错。
	/// </summary>
	private static int SetStringValuesFromTail(VariableEntry entry, byte[] tail, int count)
	{
		string[] values = new string[count];
		int offset = 0;
		for (int i = 0; i < count; i++)
		{
			if (offset + sizeof(int) > tail.Length)
			{
				return ImvsSdkDefine.IMVS_EC_PARAM;
			}
			int length = BitConverter.ToInt32(tail, offset);
			offset += sizeof(int);
			if (length < 0 || offset + length > tail.Length)
			{
				return ImvsSdkDefine.IMVS_EC_PARAM;
			}
			values[i] = Encoding.UTF8.GetString(tail, offset, length).TrimEnd('\0');
			offset += length;
		}
		entry.StringValues = values;
		entry.ValueBytes = Array.Empty<byte>();
		entry.ValueCount = count;
		entry.ValueText = values.Length > 0 ? values[0] : string.Empty;
		return 0;
	}

	/// <summary>
	/// <c>VAR_LINKMODULEBYPARAM</c>：变更值为 <c>add</c> 时把新项追加到链接表，
	/// 为 <c>unbind</c> 时把匹配的项标记移除（<c>0x18001f8c0.c:2335-2500</c>）。
	/// </summary>
	private int ModifyLinkByParam(VariableEntry entry, string changeValue, IntPtr pointer, int valueNum)
	{
		// 界面新增绑定走 "add"（GlobalVariableDialog 选择运行参数），模块参数复制/粘贴走
		// "bind"（SevModuleExtern.SetLinkWithVar:2177 isBind:true）；两者都追加链接项。
		if (string.Equals(changeValue, "add", StringComparison.Ordinal)
			|| string.Equals(changeValue, "bind", StringComparison.Ordinal))
		{
			LinkItem[] added = ReadLinks(pointer, valueNum);
			entry.Links = entry.Links.Concat(added).ToArray();
			return 0;
		}
		if (string.Equals(changeValue, "unbind", StringComparison.Ordinal))
		{
			LinkItem[] targets = ReadLinks(pointer, valueNum);
			if (targets.Length == 0)
			{
				return ImvsSdkDefine.IMVS_EC_PARAM;
			}
			// 原厂 unbind 不只清当前变量：同一模块参数可能出现在多个变量的链接表里，
			// 解绑后逐个变量把匹配项清掉（0x18001f8c0.c:2400-2500）。
			foreach (VariableEntry item in entries)
			{
				item.Links = item.Links
					.Where(link => !targets.Any(target => target.ModuleId == link.ModuleId
						&& string.Equals(target.RunParamName, link.RunParamName, StringComparison.Ordinal)
						&& string.Equals(target.RunParamType, link.RunParamType, StringComparison.Ordinal)))
					.ToArray();
			}
			return 0;
		}
		return ImvsSdkDefine.IMVS_EC_PARAM;
	}

	/// <summary>
	/// <c>VAR_SETTOP</c>：载荷为 <c>当前索引_目标索引</c>（<c>0x18001f8c0.c:2527-2600</c>），
	/// 把索引落在 <c>[目标, 当前)</c> 的变量加一，自身索引置为目标。
	/// </summary>
	private int SetTop(VariableEntry entry, string changeValue)
	{
		string[] parts = changeValue.Split(SetTopSeparator);
		if (parts.Length < 2
			|| !int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int current)
			|| !int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int target))
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		if (target < 0 || target > entries.Count)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		foreach (VariableEntry item in entries)
		{
			if (item.Index >= target && item.Index < current)
			{
				item.Index++;
			}
		}
		entry.Index = target;
		entries.Sort((left, right) => left.Index.CompareTo(right.Index));
		return 0;
	}

	private ImvsSdkDefine.IMVS_VARIABLE BuildVariable(VariableEntry entry)
	{
		ImvsSdkDefine.IMVS_VARIABLE variable = new ImvsSdkDefine.IMVS_VARIABLE
		{
			nIndex = entry.Index,
			chszGuid = FixedBytes(entry.Guid, GuidLength),
			bCommEnable = entry.CommEnable,
			chszValueName = FixedBytes(entry.Name, NameLength),
			chszValueType = FixedBytes(entry.Type, TypeLength),
			chszValue = FixedBytes(entry.ValueText, ValueTextLength),
			chszRemark = FixedBytes(entry.Remark, RemarkLength),
			chsGroupInfo = FixedBytes(entry.GroupInfo, GroupLength),
			bCombination = entry.Combination
		};
		if (entry.Combination && entry.SubItems.Length > 0)
		{
			IntPtr subBuffer = Marshal.AllocHGlobal(SubItemSize * entry.SubItems.Length);
			valueAllocations.Add(subBuffer);
			for (int i = 0; i < entry.SubItems.Length; i++)
			{
				IntPtr item = IntPtr.Add(subBuffer, i * SubItemSize);
				for (int b = 0; b < SubItemSize; b++)
				{
					Marshal.WriteByte(IntPtr.Add(item, b), 0);
				}
				SubItem sub = entry.SubItems[i];
				byte[] nameBytes = Encoding.UTF8.GetBytes(sub.Name ?? string.Empty);
				Marshal.Copy(nameBytes, 0, item, Math.Min(nameBytes.Length, NameLength - 1));
				Marshal.WriteInt32(IntPtr.Add(item, 0x100), sub.ValueType);
			}
			variable.stVarValue.nValueNum = (uint)entry.SubItems.Length;
			variable.stVarValue.pIoValue = subBuffer;
		}
		else if (entry.Type == "string")
		{
			int count = entry.StringValues.Length;
			if (count > 0)
			{
				IntPtr arrayBuffer = Marshal.AllocHGlobal(ByteDataItemSize * count);
				valueAllocations.Add(arrayBuffer);
				for (int i = 0; i < count; i++)
				{
					IntPtr item = IntPtr.Add(arrayBuffer, i * ByteDataItemSize);
					for (int b = 0; b < ByteDataItemSize; b++)
					{
						Marshal.WriteByte(IntPtr.Add(item, b), 0);
					}
					byte[] text = Encoding.UTF8.GetBytes(entry.StringValues[i] ?? string.Empty);
					IntPtr data = Marshal.AllocHGlobal(text.Length + 1);
					valueAllocations.Add(data);
					Marshal.Copy(text, 0, data, text.Length);
					Marshal.WriteByte(IntPtr.Add(data, text.Length), 0);
					Marshal.WriteIntPtr(item, data);
					Marshal.WriteInt32(IntPtr.Add(item, 0x08), text.Length + 1);
					Marshal.WriteInt32(IntPtr.Add(item, 0x0C), text.Length + 1);
				}
				variable.stVarValue.nValueNum = (uint)count;
				variable.stVarValue.pByteValue = arrayBuffer;
			}
		}
		else if (entry.ValueCount > 0 && entry.ValueBytes.Length > 0)
		{
			IntPtr data = Marshal.AllocHGlobal(entry.ValueBytes.Length);
			valueAllocations.Add(data);
			Marshal.Copy(entry.ValueBytes, 0, data, entry.ValueBytes.Length);
			variable.stVarValue.nValueNum = (uint)entry.ValueCount;
			if (entry.Type == "int")
			{
				variable.stVarValue.pIntValue = data;
			}
			else if (entry.Type == "float")
			{
				variable.stVarValue.pFloatValue = data;
			}
			else
			{
				variable.stVarValue.pByteValue = data;
			}
		}
		if (entry.Links.Length > 0)
		{
			IntPtr linkBuffer = Marshal.AllocHGlobal(LinkItemSize * entry.Links.Length);
			valueAllocations.Add(linkBuffer);
			for (int i = 0; i < entry.Links.Length; i++)
			{
				IntPtr item = IntPtr.Add(linkBuffer, i * LinkItemSize);
				for (int b = 0; b < LinkItemSize; b++)
				{
					Marshal.WriteByte(IntPtr.Add(item, b), 0);
				}
				LinkItem link = entry.Links[i];
				Marshal.WriteInt32(item, link.ModuleId);
				byte[] typeBytes = Encoding.UTF8.GetBytes(link.RunParamType ?? string.Empty);
				Marshal.Copy(typeBytes, 0, IntPtr.Add(item, 0x04), Math.Min(typeBytes.Length, 15));
				byte[] nameBytes = Encoding.UTF8.GetBytes(link.RunParamName ?? string.Empty);
				Marshal.Copy(nameBytes, 0, IntPtr.Add(item, 0x14), Math.Min(nameBytes.Length, 127));
			}
			variable.nLinkCount = entry.Links.Length;
			variable.pLinkModuleList = linkBuffer;
		}
		return variable;
	}

	private static byte[] FixedBytes(string value, int length)
	{
		byte[] buffer = new byte[length];
		if (string.IsNullOrEmpty(value))
		{
			return buffer;
		}
		byte[] source = Encoding.UTF8.GetBytes(value);
		Array.Copy(source, buffer, Math.Min(source.Length, length - 1));
		return buffer;
	}

	private static byte[] CopyBytes(IntPtr pointer, int length)
	{
		byte[] buffer = new byte[length];
		Marshal.Copy(pointer, buffer, 0, length);
		return buffer;
	}

	private static string GetTypeName(int valueType)
	{
		switch (valueType)
		{
		case SubTypeInt:
			return "int";
		case SubTypeFloat:
			return "float";
		case SubTypeString:
			return "string";
		case SubTypeByte:
			return "byte";
		case SubTypeImage:
			return "image";
		case SubTypePointSet:
			return "pointset";
		default:
			return string.Empty;
		}
	}

	private static string Escape(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return string.Empty;
		}
		return value
			.Replace("&", "&amp;")
			.Replace("<", "&lt;")
			.Replace(">", "&gt;");
	}

	private static void AppendAttribute(StringBuilder builder, string name, string value)
	{
		builder.Append(' ').Append(name).Append("=\"").Append(Escape(value)).Append('"');
	}

	private void ReleaseValueAllocations()
	{
		foreach (IntPtr pointer in valueAllocations)
		{
			Marshal.FreeHGlobal(pointer);
		}
		valueAllocations.Clear();
	}

	private void ThrowIfDisposed()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(nameof(GlobalVariableStore));
		}
	}
}
