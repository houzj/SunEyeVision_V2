using System.Collections.Generic;
using System.Text;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 原厂 DataAssembleDynamicIO（反编译同目录 DataAssembleDynamicIO.cs:6-38）。逐行照搬，
/// SubscribeField key 链（每行名称+\r）原样保留。
/// 仅机械改名 Apps.*→SunEyeVision.*、VmIO→SevIO。
/// </summary>
public class DataAssembleDynamicIO : DynamicIO
{
	public override List<string> IoSelectValueTypes => new List<string> { "int", "float", "string" };

	public override string FilterTypeA => "int;float;string";

	public override int SetParamUnit()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (DynamicIO item in (GetParentNode() as DataAssembleModuleDynamicIO).ItemsA)
		{
			if (item.CustomVisibleA)
			{
				stringBuilder.Append(item.NameA);
				stringBuilder.Append("\r");
			}
		}
		if (string.IsNullOrEmpty(stringBuilder.ToString()))
		{
			return -1;
		}
		int result = 0;
		try
		{
			IoDataSource.Root.Params["SubscribeField"] = stringBuilder.ToString();
		}
		catch
		{
			result = -1;
		}
		return result;
	}
}
