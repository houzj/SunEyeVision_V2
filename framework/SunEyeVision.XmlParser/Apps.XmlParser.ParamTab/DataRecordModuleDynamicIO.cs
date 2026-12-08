using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SunEyeVision.AppInterface;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 数据记录行容器（原厂 DataRecordModuleDynamicIO，反编译同目录）。
/// 行即输出端口：DefaultName=var；行表按 DataCount + var{n} + type{n} 写回；
/// 删除行时额外下发 DeleteIO=名称（原厂 DataRecordDynamicIO.DeleteIOCommandExecuteDataRecord）。
/// </summary>
public class DataRecordModuleDynamicIO : DynamicIOContainer<DataRecordDynamicIO>
{
	public DataRecordModuleDynamicIO()
	{
	}

	public DataRecordModuleDynamicIO(string name, IOwner dataSource)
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
		string deletedName = (dymaicIO as DataRecordDynamicIO)?.NameA;
		base.RemoveIO(dymaicIO);
		WriteAndText();
		if (!string.IsNullOrEmpty(deletedName) && DataSource != null)
		{
			DataSource.Params["DeleteIO"] = deletedName;
		}
	}

	/// <summary>整表写回：DataCount + var{n} + type{n}（原厂 SetParamUnit 同键名）。</summary>
	public void WriteAndText()
	{
		SevModule module = DataSource;
		if (module == null)
		{
			return;
		}
		List<DataRecordDynamicIO> rows = ItemsA.OfType<DataRecordDynamicIO>().Where(p => p.CustomVisibleA).ToList();
		for (int i = 0; i < rows.Count; i++)
		{
			string suffix = i.ToString(CultureInfo.InvariantCulture);
			module.Params["var" + suffix] = rows[i].NameA;
			module.Params["type" + suffix] = rows[i].ValueTypeA;
		}
		module.Params["DataCount"] = rows.Count.ToString(CultureInfo.InvariantCulture);
	}
}
