using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SunEyeVision.AppInterface;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 数据集合行容器（原厂 DataSetModuleDynamicIO，反编译同目录）。
/// 行即输出端口：DefaultName=var（var0、var1…）；行表按
/// DataCount + var{n}（名称）+ type{n}（类型）写回参数（原厂 DataSetDynamicIO.SetParamUnit）。
/// </summary>
public class DataSetModuleDynamicIO : DynamicIOContainer<DataSetDynamicIO>
{
	public DataSetModuleDynamicIO()
	{
	}

	public DataSetModuleDynamicIO(string name, IOwner dataSource)
		: base(name, dataSource)
	{
	}

	public override string DefaultName => "var";

	public override object AddIO(string name = null, string type = null, int index = -1)
	{
		object added = base.AddIO(name, type, index);
		if (added == null)
		{
			return null;
		}
		WriteAndText();
		return added;
	}

	public override void RemoveIO(object dymaicIO)
	{
		base.RemoveIO(dymaicIO);
		WriteAndText();
	}

	/// <summary>整表写回：DataCount + var{n} + type{n}（原厂 SetParamUnit 同键名）。</summary>
	public void WriteAndText()
	{
		SevModule module = DataSource;
		if (module == null)
		{
			return;
		}
		List<DataSetDynamicIO> rows = ItemsA.OfType<DataSetDynamicIO>().Where(p => p.CustomVisibleA).ToList();
		for (int i = 0; i < rows.Count; i++)
		{
			string suffix = i.ToString(CultureInfo.InvariantCulture);
			module.Params["var" + suffix] = rows[i].NameA;
			module.Params["type" + suffix] = rows[i].ValueTypeA;
		}
		module.Params["DataCount"] = rows.Count.ToString(CultureInfo.InvariantCulture);
	}
}
