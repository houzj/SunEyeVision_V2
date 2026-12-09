using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Core;
using SunEyeVision.ExternalCall.Common;
using SunEyeVision.Log;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.XmlParser.ParamTab;

namespace SunEyeVision.XmlParser.Variable;

/// <summary>
/// 全局变量模块（原厂 <c>GlobalVariableModule</c>，ID 13000；同一实现也承担流程/组的局部变量模块）。
///
/// 原厂由 <c>GlobalVariableModuleCs.dll</c> 提供该模块（<c>ToolControl.xaml.cs:605</c> 按此路径加载），
/// 变量表存在模块内部，界面通过 <see cref="VariableManager"/> 以模块参数命令读写；
/// 本产品没有该插件，也没有原生服务端解释这些命令，因此由本类接住：
///
///   写入命令（<see cref="VariableManager"/> 写端，行号见各方法注释）
///     字符串：DeleteVar(:1019) / VarGroupInfo(GlobalVariableDialog.xaml.cs:1916) / AddGroup(:1642) /
///             DeleteGroup(:1651) / ReNameGroup(:1660) / InitGroupInfo(:1669) / GlobalScipt-&lt;名&gt;(:1762，≤256 字节)
///     二进制：AddVar(:975) / ModifyVar(:1513,:1542) / GlobalValueExport(:1572) / GlobalValueImport(:1581) /
///             GlobalScipt-&lt;名&gt;(:1771，&gt;256 字节)
///   派生读参数：VarCount(:1026) / VarGroupInfo(:1551) / GlobalValueList(:1030) / GlobalScipt-&lt;名&gt;(:1753)
///
/// 与原厂实现的差异：原厂模块的 <c>GetParam</c> 在读取时现场合成读参数
/// （<c>GlobalVariableModule.dll</c> sha256 <c>e2997c67…</c>，<c>FUN_18001c5a0</c>）：
/// <c>VarValue-&lt;模块ID|"null"&gt;-&lt;名&gt;</c> 返回整条 <c>IMVS_VARIABLE</c>（1176 字节）、
/// <c>VarIOValue-</c>/<c>VarSubValue-</c> 返回 <c>IMVS_VARIABLE_VALUE</c>（56 字节）、
/// <c>VarSubIO-&lt;名&gt;</c> 返回 <c>IMVS_SUB_VALUE[]</c>（每项 304 字节）；
/// 这些块里的值是指向原生内存的指针，只有原生进程才有意义。
/// 本产品没有原生进程，读值改由 <see cref="IVarModule"/> 从本类变量表直接返回（同一份值，不复制数据），
/// 因此不生成带指针的读参数块。
/// </summary>
public sealed class SevGlobalVariableModule : SevModule, IVarModule, ISevVarReportSink, ISevCombinationVariableSink
{
	/// <summary>方案级全局变量模块 ID（<c>ToolControl.xaml.cs:72</c> <c>globalVarID = 13000</c>）。</summary>
	public const uint GlobalVariableModuleId = 13000u;

	/// <summary>新增变量命令（<c>VariableManager.AddVar</c>，VariableManager.cs:975）。</summary>
	public const string AddVarParam = "AddVar";

	/// <summary>修改变量命令（<c>VariableManager.Modify*</c>，VariableManager.cs:1513/1542）。</summary>
	public const string ModifyVarParam = "ModifyVar";

	/// <summary>删除变量命令（VariableManager.cs:1019）。</summary>
	public const string DeleteVarParam = "DeleteVar";

	/// <summary>变量条数（VariableManager.cs:1026）。</summary>
	public const string VarCountParam = "VarCount";

	/// <summary>
	/// 方案内变量表所在的自定义数据段名（原厂 vm-full.sol 的 13000 块实测：<c>V440VarData</c>）。
	/// 文件层把它作为模块 UI 参数随方案还原，本类在 <see cref="EnsureLoaded"/> 里优先解析。
	/// </summary>
	public const string VarDataParamName = "V440VarData";

	/// <summary>分组清单，读取端按 '\v' 切分（VariableManager.cs:1556）。</summary>
	public const string VarGroupInfoParam = "VarGroupInfo";

	/// <summary>新增分组（VariableManager.cs:1642）。</summary>
	public const string AddGroupParam = "AddGroup";

	/// <summary>删除分组（VariableManager.cs:1651）。</summary>
	public const string DeleteGroupParam = "DeleteGroup";

	/// <summary>分组改名，值为 "旧名\v新名"（VariableManager.cs:1660）。</summary>
	public const string RenameGroupParam = "ReNameGroup";

	/// <summary>重置分组清单（VariableManager.cs:1669）。</summary>
	public const string InitGroupInfoParam = "InitGroupInfo";

	/// <summary>
	/// 变量表（<c>IMVS_VARIABLE[]</c> 连续字节，VariableManager.cs:1030）；
	/// 参数名以 <see cref="SevScriptVariableChannel.ValueListParam"/> 为唯一来源（脚本侧按同一键读取类型）。
	/// </summary>
	public const string GlobalValueListParam = SevScriptVariableChannel.ValueListParam;

	/// <summary>
	/// 变量表文本投影（V440VarData 结构，含 LinkInfo/SubIOInfo）。
	/// 二进制 <c>GlobalValueList</c> 的链接指针不跨进程，客户端靠本参数还原绑定与组合子项。
	/// </summary>
	public const string GlobalValueListTextParam = "GlobalValueList-str";

	/// <summary>导出变量表到 .gvar（VariableManager.cs:1572）。</summary>
	public const string ExportParam = "GlobalValueExport";

	/// <summary>从 .gvar 导入变量表（VariableManager.cs:1581）。</summary>
	public const string ImportParam = "GlobalValueImport";

	/// <summary>变量值参数前缀，参数名 = 前缀 + 变量名（VariableManager.cs:1751/1769）。</summary>
	public const string ScriptValuePrefix = "GlobalScipt-";

	/// <summary>变量在模块内的记录（对应参数页与变量表的一行）。</summary>
	private sealed class VariableEntry
	{
		public string Name = string.Empty;

		public string Type = "int";

		public string Value = string.Empty;

		public string Group = string.Empty;

		public string Remark = string.Empty;

		public string Guid = string.Empty;

		public int Index;

		public bool CommEnable;

		public bool Combination;

		/// <summary>变量的模块参数链接（V440VarData <c>LinkInfo/LinkItem</c>）。</summary>
		public List<LinkEntry> Links = new List<LinkEntry>();

		/// <summary>组合变量的子项定义（V440VarData <c>SubIOInfo/IOItem</c>）。</summary>
		public List<SubEntry> SubItems = new List<SubEntry>();
	}

	/// <summary>V440VarData <c>LinkItem</c>（<c>0x180030470.c:219-251</c>）。</summary>
	private sealed class LinkEntry
	{
		public int ModuleId;

		public string RunParamName = string.Empty;

		public string RunParamType = string.Empty;
	}

	/// <summary>V440VarData <c>SubIOInfo/IOItem</c>（<c>0x180030470.c:254-272</c>）。</summary>
	private sealed class SubEntry
	{
		public string Name = string.Empty;

		public int Type;

		/// <summary>元素个数（原厂 <c>IMVS_SUB_VALUE.nValueNum</c>，子值项偏移 0x104）。</summary>
		public int Count;

		/// <summary>运行期值（不落盘；原厂组合值只存在于模块内存，见 <see cref="ExportVarDataXml"/> 注释）。</summary>
		public byte[] ValueBytes = Array.Empty<byte>();
	}

	/// <summary>组合子项 <c>IMVS_SUB_VALUE</c> 长度（Name 256 + 类型 4 + 数量 4 + 指针 32 + 保留 16）。</summary>
	private const int SubItemSize = 0x130;

	/// <summary>链接项 <c>IMVS_LINKMODULE</c> 长度（ModuleID 4 + RunParamType 16 + RunParamName 128）。</summary>
	private const int LinkItemSize = 0x94;

	private readonly object gate = new object();

	private readonly List<VariableEntry> entries = new List<VariableEntry>();

	private readonly List<string> groups = new List<string>();

	/// <summary>变量表是否已从模块参数装载（方案打开后第一次访问时装载）。</summary>
	private bool loaded;

	/// <summary>本类正在回写派生参数：此时收到的参数写入是自己发的，不重复解释。</summary>
	private bool syncing;

	private int reportUseCount;

	/// <summary>值上报开关：由平台入口 <c>IMVS_SetVarReportState</c> 设置（原厂该状态在服务端）。</summary>
	private bool reportEnabled;

	private event EventHandler varValueReport;

	/// <summary>
	/// 全局变量模块（方案级/流程级/组级共用）。
	/// </summary>
	/// <param name="param">创建来源：<see cref="SevSolution"/>（挂在方案下）或 <see cref="ImvsSdkDefine.IMVS_MODULE_INFO"/>（按给定 ID 重建）。</param>
	public SevGlobalVariableModule(object param)
		: this(param, "GlobalVariableModule")
	{
	}

	/// <summary>按模块名创建（局部变量模块的模块名由调用方给出）。</summary>
	public SevGlobalVariableModule(object param, string typeName)
		: base(param, string.IsNullOrEmpty(typeName) ? "GlobalVariableModule" : typeName)
	{
		Outputs.CollectionChanged += OnOutputCollectionChanged;
	}

	/// <summary>代理模块（组/流程复制时由框架创建）。</summary>
	public SevGlobalVariableModule(ISubjectModel proxyModule)
		: base(proxyModule)
	{
	}

	/// <summary>全局模块：参数写入直接落本模块，不登记撤销历史（SevModule.PreAddModuleTo:1819 / ModuleParam:43）。</summary>
	public override bool IsGlobalModu => true;

	/// <summary>模块自身的 IO 容器（代理模块用宿主模块的）。</summary>
	private SevModule IoOwner => IsParastic && HostModule != null ? HostModule : this;

	/// <summary>
	/// 按变量表重建输出端口（原厂 <c>GlobalVariableModuleTool.InitGlobalIo</c>：
	/// <c>base.InitGlobalIo(); GlobalVarHelper.InitGlobalVarOutputIO(IsParastic ? HostModule : this);</c>）。
	/// 变量端口是其它工具输入的订阅来源，方案打开后恢复订阅时要能按名取到端口（SevModule.cs:4540）。
	/// </summary>
	public override void InitGlobalIo()
	{
		base.InitGlobalIo();
		EnsureLoaded();
		SevModule owner = IoOwner;
		if (owner == null)
		{
			return;
		}
		GlobalVarHelper.InitGlobalVarOutputIO(owner);
		PublishAllValues();
	}

	/// <summary>
	/// 方案导入覆盖全局模块时重建 IO（原厂 <c>GlobalVariableModuleTool.ReloadModuleData</c>：
	/// 释放现有输出端口后重新按变量表建立）。
	/// </summary>
	protected override void ReloadModuleData()
	{
		lock (gate)
		{
			loaded = false;
			entries.Clear();
			groups.Clear();
		}
		EnsureLoaded();
		InitGlobalIo();
	}

	/// <summary>
	/// 字符串参数写入（命令由 <see cref="VariableManager"/> 以模块参数下发）。
	/// </summary>
	protected override void OnParamChanged(string key, string value)
	{
		if (string.IsNullOrEmpty(key))
		{
			return;
		}
		lock (gate)
		{
			// 本类回写派生参数时（WriteDerivedParameters）收到的写入不再解释，否则 VarGroupInfo 会自递归。
			if (syncing)
			{
				return;
			}
		}
		if (key.StartsWith(ScriptValuePrefix, StringComparison.Ordinal))
		{
			HandleSetValue(key.Substring(ScriptValuePrefix.Length), value ?? string.Empty);
			return;
		}
		switch (key)
		{
		case DeleteVarParam:
			HandleDeleteVar(value);
			break;
		case VarGroupInfoParam:
			HandleSetGroupInfo(value);
			break;
		case AddGroupParam:
			HandleAddGroup(value);
			break;
		case DeleteGroupParam:
			HandleDeleteGroup(value);
			break;
		case RenameGroupParam:
			HandleRenameGroup(value);
			break;
		case InitGroupInfoParam:
			HandleInitGroupInfo(value);
			break;
		}
	}

	/// <summary>
	/// 二进制参数写入：<c>AddVar</c>/<c>ModifyVar</c>/<c>GlobalValueExport</c>/<c>GlobalValueImport</c>
	/// 以及超过 256 字节的 <c>GlobalScipt-&lt;名&gt;</c>。
	/// 载荷按主分支约定从自己的二进制参数表读取（<see cref="ReadBinaryParam"/>），
	/// 与匹配类工具的 <c>CommandBytes</c> 同一条读取路径。
	/// </summary>
	protected override void OnBinaryParamChanged(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return;
		}
		byte[] value = ReadBinaryParam(key);
		lock (gate)
		{
			if (syncing)
			{
				return;
			}
		}
		switch (key)
		{
		case AddVarParam:
			HandleAddVar(value);
			break;
		case ModifyVarParam:
			HandleModifyVar(value);
			break;
		case ExportParam:
			HandleExport(value);
			break;
		case ImportParam:
			HandleImport(value);
			break;
		default:
			if (key.StartsWith(ScriptValuePrefix, StringComparison.Ordinal))
			{
				HandleSetValue(key.Substring(ScriptValuePrefix.Length), value == null ? string.Empty : StringUtil.UTF8GetString(value));
			}
			break;
		}
	}

	/// <summary>输出端口新增时补发该变量的当前值（新增变量/导入后端口由界面侧建立）。</summary>
	private void OnOutputCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action != NotifyCollectionChangedAction.Add || e.NewItems == null)
		{
			return;
		}
		EnsureLoaded();
		foreach (SevIO io in e.NewItems.OfType<SevIO>())
		{
			lock (gate)
			{
				VariableEntry entry = FindEntry(io.Name);
				if (entry == null)
				{
					continue;
				}
				PublishValue(io, entry);
			}
		}
	}

	private void EnsureLoaded()
	{
		lock (gate)
		{
			if (loaded)
			{
				return;
			}
			// 方案内的变量表优先：原厂把变量定义/值/绑定写成 13000 块自定义数据段的
			// V440VarData（属性式 XML，vm-full.sol 实测），装载时由文件层经 UI 参数带进来。
			// 没有该段（新建方案、旧文件）时才回落参数通道（VarCount / GlobalValueList）。
			byte[] varData = GetCustomData(VarDataParamName);
			if (varData != null && varData.Length > 0)
			{
				ImportVarDataXml(Encoding.UTF8.GetString(varData));
				return;
			}
			entries.Clear();
			groups.Clear();
			string countText = ReadStringParam(VarCountParam);
			int count = 0;
			if (!string.IsNullOrEmpty(countText)
				&& !int.TryParse(countText, NumberStyles.Integer, CultureInfo.InvariantCulture, out count))
			{
				throw new InvalidDataException($"全局变量模块参数 {VarCountParam} 不是整数：{countText}");
			}
			if (count < 0)
			{
				throw new InvalidDataException($"全局变量模块参数 {VarCountParam} 为负数：{count}");
			}
			byte[] list = ReadBinaryParam(GlobalValueListParam);
			int size = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_VARIABLE));
			if (count == 0)
			{
				if (list != null && list.Length != 0)
				{
					throw new InvalidDataException($"全局变量模块参数 {GlobalValueListParam} 与条数不符：条数=0，表={list.Length} 字节。");
				}
			}
			else
			{
				if (list == null || list.Length != size * count)
				{
					throw new InvalidDataException(
						$"全局变量模块参数 {GlobalValueListParam} 与条数不符：条数={count}，表={(list == null ? 0 : list.Length)} 字节（单条 {size} 字节）。");
				}
				List<ImvsSdkDefine.IMVS_VARIABLE> variables = ExternalCallHelper.BytesToStructs<ImvsSdkDefine.IMVS_VARIABLE>(list);
				for (int i = 0; i < variables.Count; i++)
				{
					ImvsSdkDefine.IMVS_VARIABLE variable = variables[i];
					VariableEntry entry = new VariableEntry
					{
						Index = i,
						Name = StringUtil.UTF8GetString(variable.chszValueName),
						Type = StringUtil.UTF8GetString(variable.chszValueType),
						Value = StringUtil.UTF8GetString(variable.chszValue),
						Remark = StringUtil.UTF8GetString(variable.chszRemark),
						Group = StringUtil.UTF8GetString(variable.chsGroupInfo),
						Guid = StringUtil.UTF8GetString(variable.chszGuid),
						CommEnable = variable.bCommEnable,
						Combination = variable.bCombination
					};
					// 超过 256 字节的值只存在于 GlobalScipt-<名> 通道（VariableManager.SetVarValue:1771）。
					byte[] longValue = ReadBinaryParam(ScriptValuePrefix + entry.Name);
					if (longValue != null && longValue.Length != 0)
					{
						entry.Value = StringUtil.UTF8GetString(longValue);
					}
					entries.Add(entry);
				}
			}
			foreach (string group in SplitGroupInfo(ReadStringParam(VarGroupInfoParam)))
			{
				AddGroupName(group);
			}
			foreach (VariableEntry entry2 in entries)
			{
				AddGroupName(entry2.Group);
			}
			loaded = true;
			if (string.IsNullOrEmpty(countText) && count == 0 && list == null)
			{
				// 新建模块还没有任何参数：建立空的派生参数，后续读取（GetAllVar/GetGroupInfo）才有确定的空值。
				WriteDerivedParameters(force: true);
			}
		}
	}

	private static IEnumerable<string> SplitGroupInfo(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			yield break;
		}
		// 读取端按 '\v' 切分（VariableManager.cs:1556），界面下发端按 '\r' 拼接（GlobalVariableDialog.xaml.cs:1912）。
		foreach (string part in text.Split(new[] { '\v', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
		{
			yield return part;
		}
	}

	private void AddGroupName(string name)
	{
		if (!string.IsNullOrEmpty(name) && !groups.Contains(name))
		{
			groups.Add(name);
		}
	}

	private VariableEntry FindEntry(string name)
	{
		return entries.FirstOrDefault(e => string.Equals(e.Name, name, StringComparison.Ordinal));
	}

	/// <summary>
	/// 刷新派生读参数：<c>VarCount</c> / <c>VarGroupInfo</c> / <c>GlobalValueList</c> /
	/// <c>GlobalScipt-&lt;名&gt;</c>（供变量窗口与执行期取值读取）。
	/// </summary>
	private void WriteDerivedParameters(bool force = false)
	{
		lock (gate)
		{
			syncing = true;
			byte[] listBytes = BuildVariableListBytes();
			try
			{
				WriteStringParam(VarCountParam, entries.Count.ToString(CultureInfo.InvariantCulture), force);
				WriteStringParam(VarGroupInfoParam, string.Join("\v", groups), force);
				WriteBinaryParam(GlobalValueListParam, listBytes, force);
				// 客户端跨进程还原 LinkInfo/SubIOInfo 依赖同一份文本投影（GlobalValueList-str）。
				WriteStringParam(GlobalValueListTextParam, ExportVarDataXml(), force);
				foreach (VariableEntry entry in entries)
				{
					WriteBinaryParam(ScriptValuePrefix + entry.Name, Encoding.UTF8.GetBytes(entry.Value ?? string.Empty), force);
				}
			}
			finally
			{
				syncing = false;
			}
		}
	}

	private byte[] BuildVariableListBytes()
	{
		int size = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_VARIABLE));
		if (entries.Count == 0)
		{
			return Array.Empty<byte>();
		}
		byte[] buffer = new byte[size * entries.Count];
		for (int i = 0; i < entries.Count; i++)
		{
			VariableEntry entry = entries[i];
			ImvsSdkDefine.IMVS_VARIABLE variable = new ImvsSdkDefine.IMVS_VARIABLE
			{
				nIndex = i,
				chszGuid = StringUtil.UTF8GetFixLenBytes(string.IsNullOrEmpty(entry.Guid) ? Guid.NewGuid().ToString("D") : entry.Guid, 36),
				bCommEnable = entry.CommEnable,
				chszValueName = StringUtil.UTF8GetFixLenBytes(entry.Name, 256),
				chszValueType = StringUtil.UTF8GetFixLenBytes((entry.Type ?? string.Empty).ToLowerInvariant(), 16),
				chszValue = StringUtil.UTF8GetFixLenBytes(entry.Value, 256),
				chszRemark = StringUtil.UTF8GetFixLenBytes(entry.Remark, 256),
				chsGroupInfo = StringUtil.UTF8GetFixLenBytes(entry.Group, 256),
				nLinkCount = 0,
				pLinkModuleList = IntPtr.Zero,
				bCombination = entry.Combination,
				stVarValue = new ImvsSdkDefine.IMVS_VARIABLE_VALUE
				{
					nReserved = new int[4]
				},
				nReserved = new int[4]
			};
			byte[] one = ExternalCallHelper.StructToBytes(variable, size);
			Buffer.BlockCopy(one, 0, buffer, i * size, size);
		}
		return buffer;
	}

	/// <summary>方案保存时把变量表交给文件层（原厂 13000 块的 <c>V440VarData</c> 自定义段）。</summary>
	public override string ExportCustomData()
	{
		return ExportVarDataXml();
	}

	/// <summary>方案装载时从 <c>V440VarData</c> 段还原变量表。</summary>
	public override void ImportCustomData(string data)
	{
		if (!string.IsNullOrWhiteSpace(data))
		{
			lock (gate)
			{
				loaded = false;
			}
			ImportVarDataXml(data);
		}
	}

	/// <summary>
	/// 导出方案内变量表（原厂 <c>V440VarData</c> 段，属性式 XML）。
	///
	/// 证据（vm-full.sol 的 <c>13000-GlobalVariableModule.mdata</c> 自定义数据段原文）：
	/// <c>&lt;Root Version="V440"&gt;&lt;VarItem Index="1" Name="%var0%" Type="int" CommEnable="false"
	/// Combination="false" Remark="" GroupInfo="分组0" Guid="..."&gt;&lt;Value&gt;0&lt;/Value&gt;
	/// &lt;LinkInfo LinkCount="1"&gt;&lt;LinkItem ModuleID="9" Name="LowThreshold" Type="int"/&gt;&lt;/LinkInfo&gt;
	/// &lt;/VarItem&gt;&lt;GroupInfo&gt;分组0&lt;/GroupInfo&gt;&lt;/Root&gt;</c>。
	/// 与 <see cref="SevGlobalVariableFile"/>（.gvar 导出文件，元素式）不是同一格式，不能混用。
	/// </summary>
	internal string ExportVarDataXml()
	{
		lock (gate)
		{
			EnsureLoaded();
			System.Xml.Linq.XElement root = new System.Xml.Linq.XElement("Root",
				new System.Xml.Linq.XAttribute("Version", "V440"));
			foreach (VariableEntry entry in entries)
			{
				string type = (entry.Type ?? "int").ToLowerInvariant();
				System.Xml.Linq.XElement item = new System.Xml.Linq.XElement("VarItem",
					new System.Xml.Linq.XAttribute("Index", entry.Index + 1),
					new System.Xml.Linq.XAttribute("Name", entry.Name ?? string.Empty),
					new System.Xml.Linq.XAttribute("Type", type),
					new System.Xml.Linq.XAttribute("CommEnable", entry.CommEnable ? "true" : "false"),
					new System.Xml.Linq.XAttribute("Combination", entry.Combination ? "true" : "false"),
					new System.Xml.Linq.XAttribute("Remark", entry.Remark ?? string.Empty),
					new System.Xml.Linq.XAttribute("GroupInfo", entry.Group ?? string.Empty),
					new System.Xml.Linq.XAttribute("Guid", string.IsNullOrEmpty(entry.Guid) ? Guid.NewGuid().ToString("D") : entry.Guid));
				// 原厂 V440VarData 只有 int/float/string 写 Value，多字符 string 加 Base64="1"
				// （0x180030470.c:158-210）；image/几何组合不写值。
				if (type == "int" || type == "float" || type == "string")
				{
					string valueText = entry.Value ?? string.Empty;
					System.Xml.Linq.XElement valueElement = new System.Xml.Linq.XElement("Value");
					if (type == "string" && valueText.Length > 1
						&& valueText[0] != ' ' && valueText[0] != '\t' && valueText[0] != '\r' && valueText[0] != '\n')
					{
						valueElement.Add(new System.Xml.Linq.XAttribute("Base64", "1"));
						valueElement.Value = Convert.ToBase64String(Encoding.UTF8.GetBytes(valueText));
					}
					else
					{
						valueElement.Value = valueText;
					}
					item.Add(valueElement);
				}
				if (entry.Links.Count > 0)
				{
					item.Add(new System.Xml.Linq.XElement("LinkInfo",
						new System.Xml.Linq.XAttribute("LinkCount", entry.Links.Count),
						entry.Links.Select(link => new System.Xml.Linq.XElement("LinkItem",
							new System.Xml.Linq.XAttribute("ModuleID", link.ModuleId),
							new System.Xml.Linq.XAttribute("Name", link.RunParamName ?? string.Empty),
							new System.Xml.Linq.XAttribute("Type", link.RunParamType ?? string.Empty)))));
				}
				if (entry.SubItems.Count > 0)
				{
					item.Add(new System.Xml.Linq.XElement("SubIOInfo",
						new System.Xml.Linq.XAttribute("SubCount", entry.SubItems.Count),
						entry.SubItems.Select(sub => new System.Xml.Linq.XElement("IOItem",
							new System.Xml.Linq.XAttribute("Name", sub.Name ?? string.Empty),
							new System.Xml.Linq.XAttribute("Type", sub.Type)))));
				}
				root.Add(item);
			}
			foreach (string group in groups)
			{
				root.Add(new System.Xml.Linq.XElement("GroupInfo", group));
			}
			System.Xml.Linq.XDocument document = new System.Xml.Linq.XDocument(
				new System.Xml.Linq.XDeclaration("1.0", "UTF-8", null), root);
			return document.ToString(System.Xml.Linq.SaveOptions.DisableFormatting);
		}
	}

	/// <summary>
	/// 从方案内的 <c>V440VarData</c> 段还原变量表（Element/Attribute 名与 <see cref="ExportVarDataXml"/> 一致）。
	/// Value 带 <c>Base64</c> 属性时按原厂读取端解码（<c>0x180030eb0.c:198-219</c>）。
	/// </summary>
	internal void ImportVarDataXml(string xml)
	{
		if (string.IsNullOrWhiteSpace(xml))
		{
			return;
		}
		System.Xml.Linq.XDocument document = System.Xml.Linq.XDocument.Parse(
			xml.Replace('\v', '\n'));
		System.Xml.Linq.XElement root = document.Root;
		if (root == null || root.Name != "Root")
		{
			throw new InvalidDataException("全局变量数据段根元素应为 Root。");
		}
		lock (gate)
		{
			entries.Clear();
			groups.Clear();
			foreach (System.Xml.Linq.XElement item in root.Elements("VarItem"))
			{
				VariableEntry entry = new VariableEntry
				{
					Index = (int?)item.Attribute("Index") ?? (entries.Count + 1),
					Name = (string)item.Attribute("Name") ?? string.Empty,
					Type = ((string)item.Attribute("Type") ?? "int").ToLowerInvariant(),
					CommEnable = string.Equals((string)item.Attribute("CommEnable"), "true", StringComparison.OrdinalIgnoreCase),
					Combination = string.Equals((string)item.Attribute("Combination"), "true", StringComparison.OrdinalIgnoreCase),
					Remark = (string)item.Attribute("Remark") ?? string.Empty,
					Group = (string)item.Attribute("GroupInfo") ?? string.Empty,
					Guid = (string)item.Attribute("Guid") ?? string.Empty,
					Value = ReadValueText(item.Element("Value"))
				};
				System.Xml.Linq.XElement linkInfo = item.Element("LinkInfo");
				if (linkInfo != null)
				{
					entry.Links = linkInfo.Elements("LinkItem").Select(link => new LinkEntry
					{
						ModuleId = (int?)link.Attribute("ModuleID") ?? 0,
						RunParamName = (string)link.Attribute("Name") ?? string.Empty,
						RunParamType = (string)link.Attribute("Type") ?? string.Empty
					}).ToList();
				}
				System.Xml.Linq.XElement subInfo = item.Element("SubIOInfo");
				if (subInfo != null)
				{
					entry.SubItems = subInfo.Elements("IOItem").Select(sub => new SubEntry
					{
						Name = (string)sub.Attribute("Name") ?? string.Empty,
						Type = (int?)sub.Attribute("Type") ?? 0
					}).ToList();
				}
				entries.Add(entry);
				AddGroupName(entry.Group);
			}
			foreach (System.Xml.Linq.XElement group in root.Elements("GroupInfo"))
			{
				AddGroupName(group.Value);
			}
			loaded = true;
		}
	}

	/// <summary>新增变量（载荷为单个 <c>IMVS_VARIABLE</c>，VariableManager.AddVar:949-975）。</summary>
	private void HandleAddVar(byte[] payload)
	{
		int size = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_VARIABLE));
		if (payload == null || payload.Length != size)
		{
			throw new SevCoreException(ImvsSdkDefine.IMVS_EC_PARAM);
		}
		ImvsSdkDefine.IMVS_VARIABLE variable = ExternalCallHelper.BytesToStruct<ImvsSdkDefine.IMVS_VARIABLE>(payload, 0, size);
		string name = StringUtil.UTF8GetString(variable.chszValueName);
		string type = StringUtil.UTF8GetString(variable.chszValueType);
		if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(type))
		{
			throw new SevCoreException(ImvsSdkDefine.IMVS_EC_PARAM);
		}
		lock (gate)
		{
			EnsureLoaded();
			if (FindEntry(name) != null)
			{
				throw new SevCoreException(ImvsSdkDefine.IMVS_EC_PARAM);
			}
			VariableEntry entry = new VariableEntry
			{
				Index = entries.Count,
				Name = name,
				Type = type.ToLowerInvariant(),
				Value = StringUtil.UTF8GetString(variable.chszValue),
				Remark = StringUtil.UTF8GetString(variable.chszRemark),
				Group = StringUtil.UTF8GetString(variable.chsGroupInfo),
				Guid = StringUtil.UTF8GetString(variable.chszGuid),
				CommEnable = variable.bCommEnable,
				Combination = variable.bCombination
			};
			if (string.IsNullOrEmpty(entry.Guid))
			{
				entry.Guid = Guid.NewGuid().ToString("D");
			}
			entries.Add(entry);
			AddGroupName(entry.Group);
			WriteDerivedParameters();
			SevIO io = IoOwner?.Outputs.GetIO(name);
			if (io != null)
			{
				PublishValue(io, entry);
			}
			NotifyValueReport(entry);
		}
	}

	/// <summary>
	/// 修改变量：<c>MODIFYACTION</c> 九个分支（VariableManager.cs:1137-1293 / 1420-1543）。
	/// 值/组合/链接的本体数据由 <c>PackModifyPayload</c> 放在 0x310 之后（跨进程不传指针），
	/// 这里从尾部解析，和 GlobalVariableStore.ModifyVariable 同一口径。
	/// </summary>
	private void HandleModifyVar(byte[] payload)
	{
		int size = Marshal.SizeOf(typeof(VariableManager.IMVS_MODIFY_VAR));
		if (payload == null || payload.Length < size)
		{
			throw new SevCoreException(ImvsSdkDefine.IMVS_EC_PARAM);
		}
		VariableManager.IMVS_MODIFY_VAR modify = ExternalCallHelper.BytesToStruct<VariableManager.IMVS_MODIFY_VAR>(payload, 0, size);
		byte[] tail = payload.Length > size ? payload.AsSpan(size).ToArray() : null;
		IntPtr pointer = modify.pBinaryValue;
		IntPtr owned = IntPtr.Zero;
		if (pointer == IntPtr.Zero && modify.nValueNum > 0 && tail != null && tail.Length > 0)
		{
			owned = Marshal.AllocHGlobal(tail.Length);
			Marshal.Copy(tail, 0, owned, tail.Length);
			pointer = owned;
		}
		try
		{
			lock (gate)
			{
				EnsureLoaded();
				string name = StringUtil.UTF8GetString(modify.chszVarName);
				VariableEntry entry = FindEntry(name);
				if (entry == null)
				{
					// 原厂 SetParam「ModifyVar」名不存在返回该码（见 <c>SetParam</c> 伪代码 :1976）。
					throw new SevCoreException(ImvsSdkDefine.IMVS_EC_DYNAMICIO_PARAM_NOT_FOUND);
				}
				string changeValue = StringUtil.UTF8GetString(modify.chszChangeValue);
				switch (modify.enumAction)
				{
				case VariableManager.MODIFYACTION.VAR_NAME:
				{
					if (string.IsNullOrEmpty(changeValue) || FindEntry(changeValue) != null)
					{
						throw new SevCoreException(ImvsSdkDefine.IMVS_EC_PARAM);
					}
					string oldName = entry.Name;
					entry.Name = changeValue;
					// 旧名的值参数作废：读值通道按名字取值，留着会让旧名仍能读回值。
					syncing = true;
					try
					{
						ClearValueParams(oldName);
					}
					finally
					{
						syncing = false;
					}
					break;
				}
				case VariableManager.MODIFYACTION.VAR_TYPE:
					if (string.IsNullOrEmpty(changeValue))
					{
						throw new SevCoreException(ImvsSdkDefine.IMVS_EC_PARAM);
					}
					entry.Type = changeValue.ToLowerInvariant();
					entry.Value = string.Empty;
					entry.Combination = modify.nValueNum > 0;
					entry.SubItems = entry.Combination && pointer != IntPtr.Zero
						? ReadSubItems(pointer, (int)modify.nValueNum)
						: new List<SubEntry>();
					break;
				case VariableManager.MODIFYACTION.VAR_REMARK:
					entry.Remark = changeValue;
					break;
				case VariableManager.MODIFYACTION.VAR_COMMENABLE:
					entry.CommEnable = string.Equals(changeValue, "true", StringComparison.OrdinalIgnoreCase);
					break;
				case VariableManager.MODIFYACTION.VAR_VALUE:
					ApplyValue(entry, changeValue, pointer, (int)modify.nValueNum, tail);
					break;
				case VariableManager.MODIFYACTION.VAR_INDEX:
				case VariableManager.MODIFYACTION.VAR_SETTOP:
					ApplyMove(entry, modify.enumAction == VariableManager.MODIFYACTION.VAR_SETTOP, changeValue);
					break;
				case VariableManager.MODIFYACTION.VAR_LINKMODULE:
					entry.Links = ReadLinks(pointer, (int)modify.nValueNum).ToList();
					break;
				case VariableManager.MODIFYACTION.VAR_LINKMODULEBYPARAM:
					ApplyLinkByParam(entry, changeValue, pointer, (int)modify.nValueNum);
					break;
				default:
					throw new SevCoreException(ImvsSdkDefine.IMVS_EC_MODULE_PARAM_NOT_SUPPORT);
				}
				WriteDerivedParameters();
				SevIO io = IoOwner?.Outputs.GetIO(entry.Name);
				if (io != null && modify.enumAction != VariableManager.MODIFYACTION.VAR_NAME)
				{
					PublishValue(io, entry);
				}
				if (modify.enumAction == VariableManager.MODIFYACTION.VAR_VALUE)
				{
					NotifyValueReport(entry);
				}
			}
		}
		finally
		{
			if (owned != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(owned);
			}
		}
	}

	/// <summary>
	/// 写变量值：<c>chszChangeValue</c> 是类型标签，值本体在载荷尾部（指针只在客户端进程有效）。
	/// 组合类型按 <c>IMVS_SUB_VALUE[]</c> 写子项定义与子值（<c>0x18001f8c0.c:2140-2156</c>）；
	/// int/float/string/byte 写当前值。
	/// </summary>
	private void ApplyValue(VariableEntry entry, string typeTag, IntPtr binaryValue, int valueNum, byte[] tail)
	{
		if (valueNum < 1 || binaryValue == IntPtr.Zero)
		{
			entry.Value = string.Empty;
			entry.SubItems.Clear();
			return;
		}
		if (entry.Combination)
		{
			ApplyCombinationValues(entry, valueNum, tail);
			return;
		}
		switch (typeTag)
		{
		case "int":
			entry.Value = Marshal.ReadInt32(binaryValue).ToString(CultureInfo.InvariantCulture);
			break;
		case "float":
			entry.Value = BitConverter.ToSingle(BitConverter.GetBytes(Marshal.ReadInt32(binaryValue)), 0)
				.ToString(CultureInfo.InvariantCulture);
			break;
		case "string":
			if (tail == null || tail.Length < sizeof(int))
			{
				throw new SevCoreException(ImvsSdkDefine.IMVS_EC_PARAM);
			}
			int length = BitConverter.ToInt32(tail, 0);
			if (length < 0 || sizeof(int) + length > tail.Length)
			{
				throw new SevCoreException(ImvsSdkDefine.IMVS_EC_PARAM);
			}
			entry.Value = Encoding.UTF8.GetString(tail, sizeof(int), length).TrimEnd('\0');
			break;
		case "byte":
			if (tail == null || tail.Length < valueNum)
			{
				throw new SevCoreException(ImvsSdkDefine.IMVS_EC_PARAM);
			}
			entry.Value = StringUtil.ByteGetHexString(tail.AsSpan(0, valueNum).ToArray());
			break;
		default:
			// 图像/点集/几何组合的值没有文本通道，明确拒绝而不是写入假值。
			throw new SevCoreException(ImvsSdkDefine.IMVS_EC_MODULE_PARAM_NOT_SUPPORT);
		}
	}

	/// <summary>
	/// 组合值写入：载荷尾部是「描述块（<c>valueNum * 0x130</c>）+ 值段（逐子项 [int32 字节数][字节]）」。
	///
	/// 证据：原厂在同一进程把 <c>nValueNum * 0x130</c> 字节从调用方指针整段拷进组合值缓冲
	/// （<c>0x18001f8c0.c:2140-2156</c>；子值项布局见 <c>0x18001c5a0.c:560-575</c> 的
	/// <c>nValueNum * 0x130</c>），子值内三个值指针直指调用方缓冲。跨进程指针无效，
	/// 因此值本体改由值段承载，由服务端重建自己的缓冲；描述块里的指针区必须为 0。
	/// 子项数量/名字/类型与声明不符直接拒绝（<c>IMVS_EC_DATA_ERROR</c>），不做部分写入。
	/// </summary>
	private void ApplyCombinationValues(VariableEntry entry, int valueNum, byte[] tail)
	{
		int descriptorLength = valueNum * SevCombinationValueCodec.SubValueSize;
		if (tail == null || tail.Length < descriptorLength)
		{
			throw new SevCoreException(ImvsSdkDefine.IMVS_EC_PARAM);
		}
		byte[] descriptorBlock = new byte[descriptorLength];
		Buffer.BlockCopy(tail, 0, descriptorBlock, 0, descriptorLength);
		byte[] valueSection = new byte[tail.Length - descriptorLength];
		Buffer.BlockCopy(tail, descriptorLength, valueSection, 0, valueSection.Length);
		if (!SevCombinationValueCodec.TryParse(descriptorBlock, valueSection, valueNum, out List<SevSubValue> values, out int errorCode))
		{
			throw new SevCoreException(errorCode);
		}
		List<SevSubValueShape> declared = entry.SubItems
			.Select(item => new SevSubValueShape(item.Name, item.Type))
			.ToList();
		if (!SevCombinationValueCodec.TryValidate(values, declared, out errorCode))
		{
			throw new SevCoreException(errorCode);
		}
		entry.SubItems = values.Select(value => new SubEntry
		{
			Name = value.Name,
			Type = value.ValueType,
			Count = value.Count,
			ValueBytes = value.Value ?? Array.Empty<byte>()
		}).ToList();
	}

	/// <summary>VAR_LINKMODULEBYPARAM：add 追加；unbind 从所有变量清掉同一模块参数（0x18001f8c0.c:2335-2500）。</summary>
	private void ApplyLinkByParam(VariableEntry entry, string action, IntPtr pointer, int valueNum)
	{
		LinkEntry[] targets = ReadLinks(pointer, valueNum);
		if (string.Equals(action, "add", StringComparison.Ordinal)
			|| string.Equals(action, "bind", StringComparison.Ordinal))
		{
			entry.Links.AddRange(targets);
			return;
		}
		if (string.Equals(action, "unbind", StringComparison.Ordinal))
		{
			if (targets.Length == 0)
			{
				throw new SevCoreException(ImvsSdkDefine.IMVS_EC_PARAM);
			}
			foreach (VariableEntry item in entries)
			{
				item.Links.RemoveAll(link => targets.Any(target => target.ModuleId == link.ModuleId
					&& string.Equals(target.RunParamName, link.RunParamName, StringComparison.Ordinal)
					&& string.Equals(target.RunParamType, link.RunParamType, StringComparison.Ordinal)));
			}
			return;
		}
		throw new SevCoreException(ImvsSdkDefine.IMVS_EC_PARAM);
	}

	private static List<SubEntry> ReadSubItems(IntPtr pointer, int count)
	{
		List<SubEntry> items = new List<SubEntry>(Math.Max(0, count));
		for (int i = 0; i < count; i++)
		{
			IntPtr item = IntPtr.Add(pointer, i * SubItemSize);
			items.Add(new SubEntry
			{
				Name = Marshal.PtrToStringAnsi(item) ?? string.Empty,
				Type = Marshal.ReadInt32(IntPtr.Add(item, 0x100)),
				Count = Marshal.ReadInt32(IntPtr.Add(item, 0x104))
			});
		}
		return items;
	}

	private static LinkEntry[] ReadLinks(IntPtr pointer, int count)
	{
		if (pointer == IntPtr.Zero || count <= 0)
		{
			return Array.Empty<LinkEntry>();
		}
		LinkEntry[] links = new LinkEntry[count];
		for (int i = 0; i < count; i++)
		{
			IntPtr item = IntPtr.Add(pointer, i * LinkItemSize);
			links[i] = new LinkEntry
			{
				ModuleId = Marshal.ReadInt32(item),
				RunParamType = Marshal.PtrToStringAnsi(IntPtr.Add(item, 0x04)) ?? string.Empty,
				RunParamName = Marshal.PtrToStringAnsi(IntPtr.Add(item, 0x14)) ?? string.Empty
			};
		}
		return links;
	}

	/// <summary>
	/// 调整顺序：<c>VAR_INDEX</c> 的载荷是目标序号；<c>VAR_SETTOP</c> 是 "起始序号_目标序号"
	/// （VariableManager.ModifyIndex:1529-1543，置顶见 GlobalVariableDialog.xaml.cs:1366）。
	/// </summary>
	private void ApplyMove(VariableEntry entry, bool setTop, string changeValue)
	{
		int target;
		if (setTop)
		{
			string[] parts = (changeValue ?? string.Empty).Split('_');
			if (parts.Length != 2 || !int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out target))
			{
				throw new SevCoreException(ImvsSdkDefine.IMVS_EC_PARAM);
			}
		}
		else if (!int.TryParse(changeValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out target))
		{
			throw new SevCoreException(ImvsSdkDefine.IMVS_EC_PARAM);
		}
		if (target < 0 || target >= entries.Count)
		{
			throw new SevCoreException(ImvsSdkDefine.IMVS_EC_PARAM);
		}
		entries.Remove(entry);
		entries.Insert(target, entry);
		for (int i = 0; i < entries.Count; i++)
		{
			entries[i].Index = i;
		}
	}

	/// <summary>删除变量（VariableManager.cs:1019；原厂 SetParam「DeleteVar」名不存在返回 <c>IMVS_EC_DYNAMICIO_PARAM_NOT_FOUND</c>）。</summary>
	private void HandleDeleteVar(string name)
	{
		lock (gate)
		{
			EnsureLoaded();
			VariableEntry entry = FindEntry(name);
			if (entry == null)
			{
				throw new SevCoreException(ImvsSdkDefine.IMVS_EC_DYNAMICIO_PARAM_NOT_FOUND);
			}
			entries.Remove(entry);
			for (int i = 0; i < entries.Count; i++)
			{
				entries[i].Index = i;
			}
			syncing = true;
			try
			{
				ClearValueParams(entry.Name);
			}
			finally
			{
				syncing = false;
			}
			WriteDerivedParameters();
		}
	}

	/// <summary>下发分组清单（GlobalVariableDialog.SetVarGroupMsg:1905-1917 以 '\r' 拼接）。</summary>
	private void HandleSetGroupInfo(string value)
	{
		lock (gate)
		{
			EnsureLoaded();
			groups.Clear();
			foreach (string group in SplitGroupInfo(value))
			{
				AddGroupName(group);
			}
			foreach (VariableEntry entry in entries)
			{
				AddGroupName(entry.Group);
			}
			WriteDerivedParameters();
		}
	}

	/// <summary>新增分组（VariableManager.cs:1642）。原厂只是把分组名追加进清单，不做空值校验。</summary>
	private void HandleAddGroup(string groupName)
	{
		lock (gate)
		{
			EnsureLoaded();
			AddGroupName(groupName);
			WriteDerivedParameters();
		}
	}

	/// <summary>删除分组（VariableManager.cs:1651）。分组内变量由界面先删除，这里只处理分组清单。</summary>
	private void HandleDeleteGroup(string groupName)
	{
		lock (gate)
		{
			EnsureLoaded();
			groups.Remove(groupName);
			WriteDerivedParameters();
		}
	}

	/// <summary>
	/// 分组改名，值为 "旧名\v新名"（VariableManager.cs:1660）。
	/// 原厂 SetParam「ReNameGroup」在分段不足或旧组不存在时返回 <c>IMVS_EC_DATA_ERROR</c>。
	/// </summary>
	private void HandleRenameGroup(string value)
	{
		string[] parts = (value ?? string.Empty).Split('\v');
		if (parts.Length != 2 || string.IsNullOrEmpty(parts[0]) || string.IsNullOrEmpty(parts[1]))
		{
			throw new SevCoreException(ImvsSdkDefine.IMVS_EC_DATA_ERROR);
		}
		lock (gate)
		{
			EnsureLoaded();
			int index = groups.IndexOf(parts[0]);
			if (index < 0)
			{
				throw new SevCoreException(ImvsSdkDefine.IMVS_EC_DATA_ERROR);
			}
			groups[index] = parts[1];
			foreach (VariableEntry entry in entries)
			{
				if (string.Equals(entry.Group, parts[0], StringComparison.Ordinal))
				{
					entry.Group = parts[1];
				}
			}
			WriteDerivedParameters();
		}
	}

	/// <summary>重置分组清单（VariableManager.SetDefaultGroupInfo:1669）。</summary>
	private void HandleInitGroupInfo(string groupName)
	{
		lock (gate)
		{
			EnsureLoaded();
			groups.Clear();
			AddGroupName(groupName);
			foreach (VariableEntry entry in entries)
			{
				AddGroupName(entry.Group);
			}
			WriteDerivedParameters();
		}
	}

	/// <summary>
	/// 设置变量值（字符串通道 ≤256 字节：VariableManager.SetVarValue:1769；二进制通道为长值）。
	/// 组合变量的值不是文本：原厂经 <c>ModifyVar</c> 的 <c>IMVS_SUB_VALUE[]</c> 写入
	/// （<c>0x18001f8c0.c:2140-2156</c>），因此这里明确拒绝，不把文本塞进组合值。
	/// </summary>
	private void HandleSetValue(string varName, string value)
	{
		if (string.IsNullOrEmpty(varName))
		{
			throw new SevCoreException(ImvsSdkDefine.IMVS_EC_PARAM);
		}
		lock (gate)
		{
			EnsureLoaded();
			VariableEntry entry = FindEntry(varName);
			if (entry == null)
			{
				throw new SevCoreException(ImvsSdkDefine.IMVS_EC_PARAM);
			}
			if (entry.Combination)
			{
				throw new SevCoreException(ImvsSdkDefine.IMVS_EC_MODULE_PARAM_NOT_SUPPORT);
			}
			entry.Value = value ?? string.Empty;
			WriteDerivedParameters();
			SevIO io = IoOwner?.Outputs.GetIO(entry.Name);
			if (io != null)
			{
				PublishValue(io, entry);
			}
			NotifyValueReport(entry);
		}
	}

	/// <summary>导出变量表到 .gvar（VariableManager.ExportVar:1566-1572，载荷为路径的 UTF-8 零填充字节）。</summary>
	private void HandleExport(byte[] payload)
	{
		string path = ReadPathPayload(payload);
		List<VariableEntry> snapshot;
		lock (gate)
		{
			EnsureLoaded();
			snapshot = entries.Select(Clone).ToList();
		}
		SevGlobalVariableFile.Write(path, ID, snapshot.Select(e => (e.Name, e.Type, e.Value, e.Group, e.Remark)));
	}

	/// <summary>从 .gvar 导入变量表（VariableManager.ImportVar:1575-1634，界面随后按新表重建端口）。</summary>
	private void HandleImport(byte[] payload)
	{
		string path = ReadPathPayload(payload);
		List<(string Name, string Type, string Value, string Group, string Remark)> imported = SevGlobalVariableFile.Read(path);
		lock (gate)
		{
			EnsureLoaded();
			List<string> previousNames = entries.Select(e => e.Name).ToList();
			entries.Clear();
			int index = 0;
			foreach ((string Name, string Type, string Value, string Group, string Remark) item in imported)
			{
				if (string.IsNullOrEmpty(item.Name) || string.IsNullOrEmpty(item.Type))
				{
					throw new InvalidDataException($"全局变量文件缺少变量名或类型：{path}");
				}
				if (FindEntry(item.Name) != null)
				{
					throw new InvalidDataException($"全局变量文件中变量名重复：{item.Name}");
				}
				entries.Add(new VariableEntry
				{
					Index = index++,
					Name = item.Name,
					Type = item.Type.ToLowerInvariant(),
					Value = item.Value ?? string.Empty,
					Group = item.Group ?? string.Empty,
					Remark = item.Remark ?? string.Empty,
					Guid = Guid.NewGuid().ToString("D")
				});
				AddGroupName(item.Group ?? string.Empty);
			}
			syncing = true;
			try
			{
				foreach (string previousName in previousNames)
				{
					if (FindEntry(previousName) == null)
					{
						ClearValueParams(previousName);
					}
				}
			}
			finally
			{
				syncing = false;
			}
			WriteDerivedParameters();
			SevModule owner = IoOwner;
			if (owner != null)
			{
				GlobalVarHelper.InitGlobalVarOutputIO(owner);
				PublishAllValues();
			}
		}
	}

	/// <summary>按原厂规则读 Value：带 <c>Base64</c> 属性即 Base64 解码（0x180030eb0.c:198-219）。</summary>
	private static string ReadValueText(System.Xml.Linq.XElement valueElement)
	{
		if (valueElement == null)
		{
			return string.Empty;
		}
		string raw = valueElement.Value ?? string.Empty;
		if (valueElement.Attribute("Base64") == null || raw.Length == 0)
		{
			return raw;
		}
		return Encoding.UTF8.GetString(Convert.FromBase64String(raw));
	}

	private static string ReadPathPayload(byte[] payload)
	{
		string path = payload == null ? string.Empty : StringUtil.UTF8GetString(payload);
		path = path.TrimEnd('\0');
		if (string.IsNullOrWhiteSpace(path))
		{
			throw new SevCoreException(ImvsSdkDefine.IMVS_EC_PARAM);
		}
		return path;
	}

	private static VariableEntry Clone(VariableEntry source)
	{
		return new VariableEntry
		{
			Name = source.Name,
			Type = source.Type,
			Value = source.Value,
			Group = source.Group,
			Remark = source.Remark,
			Guid = source.Guid,
			Index = source.Index,
			CommEnable = source.CommEnable,
			Combination = source.Combination
		};
	}

	/// <summary>把变量当前值发布到它的输出端口（绑定方读 <c>RelateIO.Value</c>）。</summary>
	private void PublishValue(SevIO io, VariableEntry entry)
	{
		string type = (entry.Type ?? string.Empty).ToLowerInvariant();
		switch (type)
		{
		case "int":
			PublishOutputValue(io, new object[] { ParseInt(entry) });
			break;
		case "float":
			PublishOutputValue(io, new object[] { ParseFloat(entry) });
			break;
		case "string":
			PublishStringOutputValue(io, entry.Value ?? string.Empty);
			break;
		default:
			// 组合变量按子值发布到各自的叶子端口；非组合的图像/几何量在当前模型里没有值编辑通道，
			// 端口值由写值命令建立，新增/装载时不伪造值。
			if (entry.Combination)
			{
				PublishCombinationValues(io, entry);
			}
			break;
		}
	}

	/// <summary>
	/// 把组合变量的子值发布到对应叶子端口（名字与子项同名）。
	/// 只发布 int/float/string 子值：这三类的端口承载是裸数组/字符串包装，与原厂一致；
	/// image/pointset 叶子端口需要 <c>ImageData</c>/chunk 形态，本批未接入，按调试日志如实跳过。
	/// </summary>
	private void PublishCombinationValues(SevIO io, VariableEntry entry)
	{
		if (io == null || entry.SubItems.Count == 0)
		{
			return;
		}
		foreach (SevIO leaf in io.GetAllLeafIO())
		{
			SubEntry sub = entry.SubItems.FirstOrDefault(item => string.Equals(item.Name, leaf.Name, StringComparison.Ordinal));
			if (sub == null)
			{
				continue;
			}
			byte[] bytes = sub.ValueBytes ?? Array.Empty<byte>();
			switch (sub.Type)
			{
			case SevCombinationValueCodec.ValueTypeInt:
				if (bytes.Length == 0 || bytes.Length % sizeof(int) != 0)
				{
					continue;
				}
				object[] ints = new object[bytes.Length / sizeof(int)];
				for (int i = 0; i < ints.Length; i++)
				{
					ints[i] = BitConverter.ToInt32(bytes, i * sizeof(int));
				}
				PublishOutputValue(leaf, ints);
				break;
			case SevCombinationValueCodec.ValueTypeFloat:
				if (bytes.Length == 0 || bytes.Length % sizeof(float) != 0)
				{
					continue;
				}
				object[] floats = new object[bytes.Length / sizeof(float)];
				for (int i = 0; i < floats.Length; i++)
				{
					floats[i] = BitConverter.ToSingle(bytes, i * sizeof(float));
				}
				PublishOutputValue(leaf, floats);
				break;
			case SevCombinationValueCodec.ValueTypeString:
				PublishStringOutputValue(leaf, Encoding.UTF8.GetString(bytes).TrimEnd('\0'));
				break;
			default:
				LogHelper.Debug($"组合变量 {entry.Name} 的子值 {sub.Name}（类型 {sub.Type}）暂无端口承载，跳过发布");
				break;
			}
		}
	}

	private void PublishAllValues()
	{
		SevModule owner = IoOwner;
		if (owner == null)
		{
			return;
		}
		lock (gate)
		{
			foreach (VariableEntry entry in entries)
			{
				SevIO io = owner.Outputs.GetIO(entry.Name);
				if (io != null)
				{
					PublishValue(io, entry);
				}
			}
		}
	}

	private static int ParseInt(VariableEntry entry)
	{
		if (int.TryParse(entry.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
		{
			return value;
		}
		throw new InvalidDataException($"全局变量 {entry.Name} 的值 \"{entry.Value}\" 不是 int。");
	}

	private static float ParseFloat(VariableEntry entry)
	{
		if (float.TryParse(entry.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
		{
			return value;
		}
		throw new InvalidDataException($"全局变量 {entry.Name} 的值 \"{entry.Value}\" 不是 float。");
	}

	/// <summary>
	/// 值变化上报（原厂模块在执行期把端口值变化推给变量窗口：
	/// <c>GlobalVariableModuleTool.VarValueReport</c> 构造 <c>VarItem</c> 后触发事件）。
	/// </summary>
	private void NotifyValueReport(VariableEntry entry)
	{
		if (!reportEnabled || varValueReport == null)
		{
			return;
		}
		string[] values = null;
		SevIO io = IoOwner?.Outputs.GetIO(entry.Name);
		if (io?.Value is IEnumerable enumerable)
		{
			List<string> list = new List<string>();
			foreach (object item in enumerable)
			{
				list.Add(item?.ToString() ?? string.Empty);
			}
			values = list.ToArray();
		}
		else if (!string.IsNullOrEmpty(entry.Value))
		{
			values = new[] { entry.Value };
		}
		if (values == null)
		{
			return;
		}
		VarItem varItem = new VarItem
		{
			Name = entry.Name,
			Type = entry.Type,
			ValueArray = values
		};
		varValueReport.Invoke(this, new ValueEventArgs
		{
			Value = varItem
		});
	}

	private string ReadStringParam(string key)
	{
		string value = string.Empty;
		ServerSDKManager.serverSDKManager.mModuleManager.GetParamValue(ID, key, 4096, ref value, bThrowException: false);
		return value;
	}

	private byte[] ReadBinaryParam(string key)
	{
		byte[] data = null;
		int errorCode = ServerSDKManager.serverSDKManager.mModuleManager.GetBinaryData(ID, key, ref data);
		return errorCode == 0 ? data : null;
	}

	private void WriteStringParam(string key, string value, bool force)
	{
		if (!force && string.Equals(ReadStringParam(key), value, StringComparison.Ordinal))
		{
			return;
		}
		ServerSDKManager.serverSDKManager.mModuleManager.SetParamValue(ID, key, value, bThrowException: true);
	}

	private void WriteBinaryParam(string key, byte[] value, bool force)
	{
		if (!force)
		{
			byte[] current = ReadBinaryParam(key);
			if (current != null && value != null && current.Length == value.Length
				&& current.AsSpan().SequenceEqual(value))
			{
				return;
			}
		}
		int errorCode = ServerSDKManager.serverSDKManager.mModuleManager.SetBinaryData(ID, key, value ?? Array.Empty<byte>());
		if (errorCode != 0)
		{
			throw new SevCoreException(errorCode);
		}
	}

	private void RemoveStringParam(string key)
	{
		ServerSDKManager.serverSDKManager.mModuleManager.SetParamValue(ID, key, string.Empty, bThrowException: false);
	}

	private void RemoveBinaryParam(string key)
	{
		ServerSDKManager.serverSDKManager.mModuleManager.SetBinaryData(ID, key, Array.Empty<byte>());
	}

	/// <summary>清掉某个变量名的值参数（改名/删除后不留可读到的旧值）。</summary>
	private void ClearValueParams(string name)
	{
		RemoveStringParam(ScriptValuePrefix + name);
		RemoveBinaryParam(ScriptValuePrefix + name);
	}

	/// <summary>
	/// 组合变量子值读取（脚本通道 <see cref="ISevCombinationVariableSink"/>）。
	/// 原厂脚本经 <c>Shell_GetObjectValueForModuleParams</c> 直读模块内存里的
	/// <c>IMVS_SUB_VALUE[]</c>（<c>nValueNum * 0x130</c>，<c>0x18001c5a0.c:560-575</c>）；
	/// 本类与脚本同进程，直接返回同一份子值，不生成带指针的参数块。
	/// </summary>
	public bool TryReadSubValues(string name, out IReadOnlyList<SevSubValue> values)
	{
		values = null;
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		lock (gate)
		{
			EnsureLoaded();
			VariableEntry entry = FindEntry(name);
			if (entry == null || !SupportsSubValues(entry) || entry.SubItems.Count == 0)
			{
				return false;
			}
			values = entry.SubItems.Select(item => new SevSubValue
			{
				Name = item.Name,
				ValueType = item.Type,
				Count = item.Count,
				Value = item.ValueBytes ?? Array.Empty<byte>()
			}).ToList();
			return true;
		}
	}

	/// <summary>
	/// 组合变量子值写入（脚本通道）。校验子项数量/名字/类型与声明一致，失败不部分写入；
	/// 值只存在模块内存里，不写 <c>V440VarData</c>（原厂写出函数对组合类型不建 Value 节点，
	/// <c>0x180030470.c:158-166</c>）。
	/// </summary>
	public int WriteSubValues(string name, IReadOnlyList<SevSubValue> values)
	{
		if (string.IsNullOrEmpty(name) || values == null || values.Count == 0)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		lock (gate)
		{
			EnsureLoaded();
			VariableEntry entry = FindEntry(name);
			if (entry == null)
			{
				return unchecked((int)0xE000001F);
			}
			if (!SupportsSubValues(entry))
			{
				return ImvsSdkDefine.IMVS_EC_DATA_ERROR;
			}
			List<SevSubValueShape> declared = entry.SubItems
				.Select(item => new SevSubValueShape(item.Name, item.Type))
				.ToList();
			if (!SevCombinationValueCodec.TryValidate(values, declared, out int errorCode))
			{
				return errorCode;
			}
			entry.SubItems = values.Select(value => new SubEntry
			{
				Name = value.Name,
				Type = value.ValueType,
				Count = value.Count,
				ValueBytes = value.Value ?? Array.Empty<byte>()
			}).ToList();
			SevIO io = IoOwner?.Outputs.GetIO(entry.Name);
			if (io != null)
			{
				PublishValue(io, entry);
			}
			return 0;
		}
	}

	/// <summary>读变量声明的子项形状（<c>SubIOInfo/IOItem</c>，原厂 <c>0x180030470.c:254-272</c>）。</summary>
	public bool TryGetSubValueShape(string name, out IReadOnlyList<SevSubValueShape> shape)
	{
		shape = null;
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		lock (gate)
		{
			EnsureLoaded();
			VariableEntry entry = FindEntry(name);
			if (entry == null)
			{
				return false;
			}
			shape = entry.SubItems.Select(item => new SevSubValueShape(item.Name, item.Type)).ToList();
			return true;
		}
	}

	/// <summary>
	/// 变量是否有「子值」承载：组合类型（<c>bCombination</c>，原厂变量结构偏移 0x448）或点集叶子。
	/// 点集在对象值通道里按单个 POINTSET 子值承载（<c>libShTool.pyd</c> 0x18000a540）。
	/// </summary>
	private static bool SupportsSubValues(VariableEntry entry)
	{
		return entry.Combination
			|| string.Equals(entry.Type, "pointset", StringComparison.OrdinalIgnoreCase);
	}

	bool IVarModule.VarValueReportEnable
	{
		set
		{
			// 与原厂一致（GlobalVariableModuleCs.VarValueReportEnable）：首个订阅者到来时打开上报，
			// 最后一个离开时关闭；开关本身由平台入口 IMVS_SetVarReportState 落到模块上。
			bool enable = false;
			bool disable = false;
			lock (gate)
			{
				if (value)
				{
					if (reportUseCount == 0)
					{
						enable = true;
					}
					reportUseCount++;
				}
				else if (reportUseCount != 0)
				{
					reportUseCount--;
					if (reportUseCount == 0)
					{
						disable = true;
					}
				}
			}
			if (enable)
			{
				ServerSDKManager.serverSDKManager.mModuleManager.SetVarReportState(ID, 1);
			}
			else if (disable)
			{
				ServerSDKManager.serverSDKManager.mModuleManager.SetVarReportState(ID, 0);
			}
		}
	}

	/// <summary>
	/// 值上报开关（原厂由服务端持有，经 <c>IMVS_SetVarReportState</c> 设置）。
	/// </summary>
	void ISevVarReportSink.SetVarReportState(bool enabled)
	{
		lock (gate)
		{
			reportEnabled = enabled;
		}
	}

	event EventHandler IVarModule.VarValueReportEvent
	{
		add
		{
			varValueReport += value;
		}
		remove
		{
			varValueReport -= value;
		}
	}

	void IVarModule.VarValueReport(object obj)
	{
		if (!(obj is IEnumerable ioList))
		{
			return;
		}
		foreach (SevIO io in ioList.OfType<SevIO>())
		{
			lock (gate)
			{
				VariableEntry entry = FindEntry(io.Name);
				if (entry == null)
				{
					continue;
				}
				NotifyValueReport(entry);
			}
		}
	}

	void IVarModule.SetVarInt(string varName, int[] intList)
	{
		new VariableManager(this).SetVarIntValue(varName, intList);
	}

	void IVarModule.SetVarFloat(string varName, float[] floatList)
	{
		new VariableManager(this).SetVarFloatValue(varName, floatList);
	}

	void IVarModule.SetVarString(string varName, string[] stringList)
	{
		new VariableManager(this).SetVarStringValue(varName, stringList);
	}

	IntDataArray IVarModule.GetVarInt(string varName)
	{
		VariableEntry entry = RequireScalar(varName, "int");
		return new IntDataArray
		{
			pIntVal = new[] { ParseInt(entry) },
			nValueNum = 1
		};
	}

	FloatDataArray IVarModule.GetVarFloat(string varName)
	{
		VariableEntry entry = RequireScalar(varName, "float");
		return new FloatDataArray
		{
			pFloatVal = new[] { ParseFloat(entry) },
			nValueNum = 1
		};
	}

	string[] IVarModule.GetVarString(string varName)
	{
		VariableEntry entry = RequireScalar(varName, "string");
		return new[] { entry.Value ?? string.Empty };
	}

	/// <summary>按类型取变量条目；类型不符直接报错（原厂 <c>CheckVarType</c> 同义）。</summary>
	private VariableEntry RequireScalar(string varName, string type)
	{
		if (string.IsNullOrEmpty(varName))
		{
			throw new SevCoreException(ImvsSdkDefine.IMVS_EC_PARAM);
		}
		lock (gate)
		{
			EnsureLoaded();
			VariableEntry entry = FindEntry(varName);
			if (entry == null)
			{
				throw new SevCoreException(ImvsSdkDefine.IMVS_EC_PARAM);
			}
			if (!string.Equals(entry.Type, type, StringComparison.OrdinalIgnoreCase))
			{
				throw new SevCoreException(ImvsSdkDefine.IMVS_EC_DATA_ERROR);
			}
			return entry;
		}
	}

	// 复杂类型变量的存取全部由 VariableManager 承担：该类按原厂实现逐类型维护变量表与子 IO
	// （VariableManager.cs:1921-3562，SetVarByteValue/SetVarImageValue/SetVarPointValue/
	// SetVarBox/SetVarAnnulus/SetVarEllipse/SetVarLine/SetVarRect/SetVarFixture/SetVarPolygon
	// 与对应的 GetVar*Array/GetVarImageData）。本类只做 IVarModule 接口转发，不另立存储。
	private VariableManager Vars => new VariableManager(this);

	void IVarModule.SetVarByte(string varName, ByteArrayData stBytesData)
	{
		byte[] data = stBytesData.pData;
		if (data != null && stBytesData.nDataLen > 0 && stBytesData.nDataLen < data.Length)
		{
			Array.Resize(ref data, (int)stBytesData.nDataLen);
		}
		Vars.SetVarByteValue(varName, data);
	}

	void IVarModule.SetVarImage(string varName, ImageBaseData stImageData)
	{
		Vars.SetVarImageValue(varName, stImageData);
	}

	void IVarModule.SetVarPoint(string varName, List<SunEyeVision.PlatformSDKCS.PointF> pointList)
	{
		Vars.SetVarPointValue(varName, pointList);
	}

	void IVarModule.SetVarBox(string varName, List<RectBox> stRoiBox)
	{
		Vars.SetVarBox(varName, stRoiBox);
	}

	void IVarModule.SetVarAnnulus(string varName, List<Annulus> stAnnulus)
	{
		Vars.SetVarAnnulus(varName, stAnnulus);
	}

	void IVarModule.SetVarEllipse(string varName, List<Ellipse> stEllipse)
	{
		Vars.SetVarEllipse(varName, stEllipse);
	}

	void IVarModule.SetVarLine(string varName, List<Line> stLine)
	{
		Vars.SetVarLine(varName, stLine);
	}

	void IVarModule.SetVarRect(string varName, List<RectF> stRectF)
	{
		Vars.SetVarRect(varName, stRectF);
	}

	void IVarModule.SetVarFixture(string varName, List<Fixture> stFixture)
	{
		Vars.SetVarFixture(varName, stFixture);
	}

	void IVarModule.SetVarPolygon(string varName, List<Polygon> stPolygon)
	{
		Vars.SetVarPolygon(varName, stPolygon);
	}

	ByteArrayData IVarModule.GetVarByte(string varName)
	{
		return Vars.GetVarByteStringValue(varName);
	}

	ImageBaseData IVarModule.GetVarImage(string varName)
	{
		return Vars.GetVarImageData(varName);
	}

	List<SunEyeVision.PlatformSDKCS.PointF> IVarModule.GetVarPoint(string varName)
	{
		return Vars.GetVarPointArray(varName);
	}

	List<Line> IVarModule.GetVarLine(string varName)
	{
		return Vars.GetVarLineArray(varName);
	}

	List<Ellipse> IVarModule.GetVarEllipse(string varName)
	{
		return Vars.GetVarEllipseArray(varName);
	}

	List<RectBox> IVarModule.GetVarBox(string varName)
	{
		return Vars.GetVarRectBoxArray(varName);
	}

	List<RectF> IVarModule.GetVarRect(string varName)
	{
		return Vars.GetVarRectFArray(varName);
	}

	List<Annulus> IVarModule.GetVarAnnulus(string varName)
	{
		return Vars.GetVarAnnulusArray(varName);
	}

	List<Fixture> IVarModule.GetVarFixture(string varName)
	{
		return Vars.GetVarFixtureArray(varName);
	}

	List<Polygon> IVarModule.GetVarPolygon(string varName)
	{
		return Vars.GetVarPolygonArray(varName);
	}
}
