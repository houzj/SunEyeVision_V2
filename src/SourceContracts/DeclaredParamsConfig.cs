using System.Collections.Generic;

namespace SunEyeVision.SourceContracts;

/// <summary>
/// 声明驱动的通用参数宿主：实现原厂 IParamsConfig 合同
/// （原厂 SourceContracts IParamsConfig.cs:3-8：XmlPath/TimeOut + IUserStringData/IUserBytesData
/// 各一个索引器）。字符串/字节索引器按接口显式实现（两者键空间独立，同原厂 Params 类做法）。
/// XmlPath 指向本方工具导出的 declarations/&lt;工具Id&gt;AlgorithmTab.xml（ManifestXmlExporter 产物，
/// 与原厂 &lt;模块目录&gt;/&lt;模块名&gt;AlgorithmTab.xml 同构）；渲染由迁移件 ParamsConfigControlBase
/// 驱动（反编译 ParamsConfigControlBase.xaml.cs:217-257）。用户在参数页的改动经索引器写回，
/// 对应原厂 NameValueItem 的 SetParam/GetParam 通道。
/// </summary>
public sealed class DeclaredParamsConfig : IParamsConfig
{
	private readonly Dictionary<string, string> _strings = new Dictionary<string, string>();
	private readonly Dictionary<string, byte[]> _bytes = new Dictionary<string, byte[]>();

	public string XmlPath { get; set; } = string.Empty;

	public uint TimeOut { get; set; }

	string IUserStringData.this[string key]
	{
		get { return _strings.TryGetValue(key, out var value) ? value : string.Empty; }
		set { _strings[key] = value; }
	}

	byte[] IUserBytesData.this[string key]
	{
		get { return _bytes.TryGetValue(key, out var value) ? value : System.Array.Empty<byte>(); }
		set { _bytes[key] = value; }
	}
}
