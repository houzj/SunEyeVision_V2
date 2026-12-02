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

	/// <summary>输入类别有 Input 与 Input2 两种写法（原厂仅 2 个模块用 Input2）；输出只有 Output。</summary>
	private static bool IsCategoryOf(string categoryName, int ioClass)
	{
		if (ioClass == 1)
		{
			return categoryName == "Input" || categoryName == "Input2";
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
		XElement categorys = XDocument.Load(path).Root?.Element("Categorys");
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
