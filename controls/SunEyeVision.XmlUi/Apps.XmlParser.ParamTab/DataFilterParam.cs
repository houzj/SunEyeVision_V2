using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using SunEyeVision.AppInterface;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 数据筛选「数据输入」页（原厂 DataFilterParam，反编译同目录）。
/// 行即输出端口（DefaultName=out）；行表写回 InputText："{名称}:{类型}:{数据源};"
/// （原厂 DataFilterConfig.SetParamUnitInput）。
/// </summary>
public class DataFilterParam : DynamicIOContainer<DataFilterInputItem>
{
	public DataFilterParam()
	{
	}

	public DataFilterParam(string name, IOwner dataSource)
		: base(name, dataSource)
	{
	}

	public override string DefaultName => "out";

	public override object AddIO(string name = null, string type = null, int index = -1)
	{
		object added = base.AddIO(name, type, index);
		if (added == null)
		{
			return null;
		}
		WriteInputText();
		return added;
	}

	public override void RemoveIO(object dymaicIO)
	{
		base.RemoveIO(dymaicIO);
		WriteInputText();
	}

	public void WriteInputText()
	{
		SevModule module = DataSource;
		if (module == null)
		{
			return;
		}
		StringBuilder builder = new StringBuilder();
		foreach (DataFilterInputItem item in ItemsA.OfType<DataFilterInputItem>().Where(p => p.CustomVisibleA))
		{
			builder.Append(item.NameA);
			builder.Append(':');
			builder.Append(item.ValueTypeA);
			builder.Append(':');
			builder.Append(item.FilterSelecter?.CurValue ?? string.Empty);
			builder.Append(';');
		}
		byte[] bytes = Encoding.UTF8.GetBytes(builder.ToString());
		byte[] buffer = new byte[bytes.Length + 1];
		System.Buffer.BlockCopy(bytes, 0, buffer, 0, bytes.Length);
		((IUserBytesData)module.Params)["InputText"] = buffer;
	}
}
