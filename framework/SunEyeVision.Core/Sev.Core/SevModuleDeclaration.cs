using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using SunEyeVision.Log;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Core;

/// <summary>
/// 模块端口声明的读取器。
///
/// 原厂每个工具包目录里有一份与目录同名的 XML（如 Collection/ImageSourceModule/ImageSourceModule.xml），
/// 结构固定为 Categorys/Base、Input、Output、TransmitInfo；Input/Output 下逐个 Filter（叶子端口）
/// 与 Combination（组合端口，可递归嵌套）。原厂由原生模块读这份声明后经平台接口返回，
/// 本产品没有原生模块，改由这里直接解析同一份文件，语义不变。
/// </summary>
internal static class SevModuleDeclaration
{
	private static readonly object SyncRoot = new object();

	private static readonly Dictionary<string, XElement> CategoryCache = new Dictionary<string, XElement>(StringComparer.OrdinalIgnoreCase);

	private static readonly Dictionary<string, Dictionary<string, string>> DefaultCache = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

	private static readonly Dictionary<string, Dictionary<string, string>> DeclaredCache = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

	private static readonly Dictionary<string, HashSet<string>> BooleanParamCache = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);

	/// <summary>
	/// 取模块参数默认值：包内 &lt;模块名&gt;Algorithm.xml 的 AlgorithmParamList/ParamItem（Name + DefaultValue）。
	/// 原厂由服务端在创建模块时写入参数表；没有该文件时返回空表，由上层按「无默认值」处理。
	/// </summary>
	internal static Dictionary<string, string> GetDefaultParams(string moduleDir, string moduleName)
	{
		Dictionary<string, string> result = new Dictionary<string, string>(StringComparer.Ordinal);
		if (string.IsNullOrEmpty(moduleDir) || string.IsNullOrEmpty(moduleName))
		{
			return result;
		}
		string path = Path.Combine(moduleDir.TrimEnd('\\', '/'), moduleName + "Algorithm.xml");
		lock (SyncRoot)
		{
			if (DefaultCache.TryGetValue(path, out Dictionary<string, string> cached))
			{
				return cached ?? result;
			}
		}
		if (!File.Exists(path))
		{
			LogHelper.Info("模块参数默认值声明不存在:" + path);
			lock (SyncRoot)
			{
				DefaultCache[path] = null;
			}
			return result;
		}
		XElement list = XDocument.Load(path).Root;
		foreach (XElement item in list.Elements("ParamItem"))
		{
			string name = (string)item.Element("Name");
			if (string.IsNullOrEmpty(name))
			{
				continue;
			}
			result[name] = (string)item.Element("DefaultValue") ?? string.Empty;
		}
		lock (SyncRoot)
		{
			DefaultCache[path] = result;
		}
		return result;
	}

	/// <summary>
	/// 取「界面声明里连带声明的参数默认值」：包内 &lt;模块名&gt;AlgorithmTab.xml 以及它引用的
	/// Module(sp)/Group.xml 分组，凡元素带 Name 且有 DefaultValue 子节点，都视为该模块应有的参数。
	///
	/// 原厂由服务端在创建模块时按这些声明建参数（例：ROIAreaType 出现在 25 个工具的界面里，
	/// 但没有任何工具的 Algorithm.xml 声明它，默认值来自 Group.xml 的 &lt;DefaultValue&gt;0&lt;/DefaultValue&gt;）。
	/// 本产品没有服务端，改在模块初始化时补齐，缺参数不会让整张参数页读取失败。
	/// </summary>
	internal static Dictionary<string, string> GetDeclaredDefaults(string moduleDir, string moduleName)
	{
		Dictionary<string, string> result = new Dictionary<string, string>(StringComparer.Ordinal);
		if (string.IsNullOrEmpty(moduleDir) || string.IsNullOrEmpty(moduleName))
		{
			return result;
		}
		string tabPath = Path.Combine(moduleDir.TrimEnd('\\', '/'), moduleName + "AlgorithmTab.xml");
		Dictionary<string, string> tabDefaults;
		lock (SyncRoot)
		{
			if (!DeclaredCache.TryGetValue(tabPath, out tabDefaults))
			{
				tabDefaults = null;
			}
		}
		if (tabDefaults == null)
		{
			tabDefaults = new Dictionary<string, string>(StringComparer.Ordinal);
			HashSet<string> booleanNames = new HashSet<string>(StringComparer.Ordinal);
			if (File.Exists(tabPath))
			{
				CollectDeclaredDefaults(XDocument.Load(tabPath).Root, tabDefaults, booleanNames);
			}
			lock (SyncRoot)
			{
				DeclaredCache[tabPath] = tabDefaults;
				BooleanParamCache[tabPath] = booleanNames;
			}
		}
		foreach (KeyValuePair<string, string> pair in tabDefaults)
		{
			result[pair.Key] = pair.Value;
		}
		// 分组库里的同名参数（LinkName 引用），用同一规则补。
		foreach (KeyValuePair<string, string> pair in GroupDefaults)
		{
			if (!result.ContainsKey(pair.Key))
			{
				result[pair.Key] = pair.Value;
			}
		}
		return result;
	}

	/// <summary>
	/// 取界面声明里被当作布尔控件使用的参数名（Boolean / BooleanBx / BooleanLx 等）。
	/// 这些参数的取值必须能按布尔解析，界面读取时不做兼容（BooleanBx 直接 Convert.ToBoolean）。
	/// </summary>
	internal static HashSet<string> GetBooleanParamNames(string moduleDir, string moduleName)
	{
		HashSet<string> result = new HashSet<string>(StringComparer.Ordinal);
		if (string.IsNullOrEmpty(moduleDir) || string.IsNullOrEmpty(moduleName))
		{
			return result;
		}
		string tabPath = Path.Combine(moduleDir.TrimEnd('\\', '/'), moduleName + "AlgorithmTab.xml");
		// 先保证声明默认值已解析（同一个解析过程顺带收集布尔参数名）。
		GetDeclaredDefaults(moduleDir, moduleName);
		lock (SyncRoot)
		{
			if (BooleanParamCache.TryGetValue(tabPath, out HashSet<string> cached) && cached != null)
			{
				foreach (string name in cached)
				{
					result.Add(name);
				}
			}
		}
		return result;
	}

	/// <summary>
	/// 取模块包声明的模块类型（&lt;模块名&gt;.xml 的 <c>Category Name="Base"</c> 里
	/// <c>Integer Name="ModuleType"</c> 的 CurValue）。
	/// 原厂全局模块靠这一项登记类型：GlobalVariableModule.xml 声明 5，
	/// 与 vm-full.sol 里 <c>Index="13000" Type="5"</c> 一致。包里没有该项时返回 0（普通模块）。
	/// </summary>
	internal static uint GetModuleType(string moduleDir, string moduleName)
	{
		if (string.IsNullOrEmpty(moduleDir))
		{
			return 0u;
		}
		XElement categorys = LoadCategorys(moduleDir);
		if (categorys == null)
		{
			return 0u;
		}
		foreach (XElement category in categorys.Elements("Category"))
		{
			if (!string.Equals((string)category.Attribute("Name"), "Base", StringComparison.Ordinal))
			{
				continue;
			}
			XElement items = category.Element("Items");
			if (items == null)
			{
				continue;
			}
			foreach (XElement item in items.Elements())
			{
				if (!string.Equals(item.Name.LocalName, "Integer", StringComparison.Ordinal)
					|| !string.Equals((string)item.Attribute("Name"), "ModuleType", StringComparison.Ordinal))
				{
					continue;
				}
				XElement curValue = item.Element("CurValue");
				if (curValue != null && uint.TryParse(curValue.Value.Trim(), out uint moduleType))
				{
					return moduleType;
				}
			}
		}
		return 0u;
	}

	/// <summary>把一棵声明树里「Name + DefaultValue」的节点收进结果（后出现的覆盖先出现的）。</summary>
	private static void CollectDeclaredDefaults(XElement root, Dictionary<string, string> result, HashSet<string> booleanNames)
	{
		if (root == null)
		{
			return;
		}
		foreach (XElement element in root.DescendantsAndSelf())
		{
			XAttribute name = element.Attribute("Name");
			XElement defaultValue = element.Element("DefaultValue");
			if (name == null || defaultValue == null)
			{
				continue;
			}
			if (booleanNames != null && element.Name.LocalName.StartsWith("Boolean", StringComparison.OrdinalIgnoreCase))
			{
				booleanNames.Add(name.Value);
				result[name.Value] = NormalizeBooleanText(defaultValue.Value);
				continue;
			}
			result[name.Value] = defaultValue.Value;
		}
	}

	/// <summary>布尔声明里的 0/1 是原厂配置的常见写法，统一成 BooleanBx 能解析的 True/False。</summary>
	private static string NormalizeBooleanText(string value)
	{
		if (value == "0")
		{
			return bool.FalseString;
		}
		if (value == "1")
		{
			return bool.TrueString;
		}
		return value;
	}

	/// <summary>分组库（Modules/Group.xml）声明的参数默认值，进程内只解析一次。</summary>
	private static Dictionary<string, string> GroupDefaults
	{
		get
		{
			lock (SyncRoot)
			{
				if (_groupDefaults != null)
				{
					return _groupDefaults;
				}
				_groupDefaults = new Dictionary<string, string>(StringComparer.Ordinal);
				string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Module(sp)", "Group.xml");
				if (File.Exists(path))
				{
					CollectDeclaredDefaults(XDocument.Load(path).Root, _groupDefaults, null);
				}
				return _groupDefaults;
			}
		}
	}

	private static Dictionary<string, string> _groupDefaults;

	/// <summary>
	/// 取模块某类端口声明。<paramref name="ioClass"/> 1 = 输入、2 = 输出（原厂 nIoClass）。
	/// 返回 null 表示包目录里没有声明文件；返回空集合表示声明文件存在但该类别没有端口。
	/// </summary>
	internal static IList<SevModuleIoPort> GetPorts(string moduleDir, int ioClass)
	{
		if (string.IsNullOrEmpty(moduleDir))
		{
			return null;
		}
		XElement categorys = LoadCategorys(moduleDir);
		if (categorys == null)
		{
			return null;
		}
		List<SevModuleIoPort> ports = new List<SevModuleIoPort>();
		foreach (XElement category in categorys.Elements("Category"))
		{
			string name = (string)category.Attribute("Name");
			if (!IsCategoryOf(name, ioClass))
			{
				continue;
			}
			XElement items = category.Element("Items");
			if (items == null)
			{
				continue;
			}
			foreach (XElement item in items.Elements())
			{
				ports.Add(MakePort(item));
			}
		}
		return ports;
	}

	/// <summary>
	/// 输入类别只认 <c>Input</c>、输出只认 <c>Output</c> —— 与原厂 <c>VM.Core/VmModule.cs:3810/3815</c>
	/// 的精确匹配一致（原厂代码里没有 "Input2" 字面量）。
	/// 本仓曾额外把 "Input2" 当输入，会把 ShellModule/PyShellModule 的 <c>InputImage</c>
	/// 图像通道注册成普通输入端口，使 DynamicIOContainer.ItemsA 的"可见行数为 0"不成立、in0 补不出来。
	/// </summary>
	private static bool IsCategoryOf(string categoryName, int ioClass)
	{
		if (ioClass == 1)
		{
			return categoryName == "Input";
		}
		return categoryName == "Output";
	}

	private static SevModuleIoPort MakePort(XElement item)
	{
		bool isCombination = item.Name.LocalName == "Combination";
		SevModuleIoPort port = new SevModuleIoPort
		{
			Name = (string)item.Attribute("Name"),
			TypeName = isCombination ? (string)item.Attribute("Style") : (string)item.Attribute("ValueType"),
			IsCombination = isCombination,
			IsForce = string.Equals((string)item.Attribute("IsForce"), "true", StringComparison.OrdinalIgnoreCase),
			IsPrefer = string.Equals((string)item.Attribute("IsPrefer"), "true", StringComparison.OrdinalIgnoreCase),
			ExtraData = BuildExtraData(item)
		};
		if (isCombination)
		{
			XElement filters = item.Element("Filters");
			if (filters != null)
			{
				foreach (XElement child in filters.Elements())
				{
					port.Children.Add(MakePort(child));
				}
			}
		}
		return port;
	}

	/// <summary>
	/// 原厂 szExtraData 的 "键=值;键=值" 串：把 XML 上的属性按书写顺序原样写出。
	/// 消费端（SevModule.AnalysisIOInfo）只识别其中一部分键，未知键会被忽略，保留全部便于后续扩展。
	/// </summary>
	private static string BuildExtraData(XElement item)
	{
		List<string> parts = new List<string>();
		foreach (XAttribute attribute in item.Attributes())
		{
			if (attribute.Name.LocalName == "Name")
			{
				continue;
			}
			parts.Add(attribute.Name.LocalName + "=" + attribute.Value);
		}
		return string.Join(";", parts);
	}

	private static XElement LoadCategorys(string moduleDir)
	{
		string directory = moduleDir.TrimEnd('\\', '/');
		string moduleName = Path.GetFileName(directory);
		string path = Path.Combine(directory, moduleName + ".xml");
		lock (SyncRoot)
		{
			if (CategoryCache.TryGetValue(path, out XElement cached))
			{
				return cached;
			}
		}
		if (!File.Exists(path))
		{
			// 不是所有包都带声明文件（例如流程容器），缺文件按「无端口声明」处理，不伪造端口。
			LogHelper.Info("模块端口声明不存在:" + path);
			lock (SyncRoot)
			{
				CategoryCache[path] = null;
			}
			return null;
		}
		// 声明文件根节点有三种形态：直接是 Categorys、ParamRoot 下挂 Categorys、或更深层嵌套。
		// 只按 Root.Element("Categorys") 取，ParamRoot 形态会取不到（异常被上层吞掉表现为“无端口”）。
		XElement root = XDocument.Load(path).Root;
		XElement categorys = null;
		if (root != null)
		{
			if (root.Name.LocalName == "Categorys")
			{
				categorys = root;
			}
			else
			{
				categorys = root.Element("Categorys") ?? root.Descendants("Categorys").FirstOrDefault();
			}
		}
		if (categorys == null)
		{
			throw new FormatException("模块端口声明缺少 Categorys 节点:" + path);
		}
		lock (SyncRoot)
		{
			CategoryCache[path] = categorys;
		}
		return categorys;
	}
}
