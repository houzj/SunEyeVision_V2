using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using SunEyeVision.AppInterface;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 字符比较行容器（原厂 StringCompareModuleDynamicIO，反编译同目录）。职责：
/// 1) 管理若干 string 动态输入（每行一个）；
/// 2) 把可见行序列化到二进制参数 StrCompareText —— 每行 "{名称}\n{序号-1}-{可见}--{真实索引}\r"，
///    末尾追加 "\0"，UTF-8 字节（SetDisplayIndexSetParamUnit，同原件行号）；
/// 3) UserData["RealIndex"] 存真实索引逗号串，供重开方案恢复。
/// </summary>
public class StringCompareDynamicIO : DynamicIOContainer<StringCompareItem>
{
	public override string DefaultTypeName => "string";

	public override string DefaultName => "InputString";

	public StringCompareDynamicIO()
	{
	}

	public StringCompareDynamicIO(string name, IOwner dataSource)
		: base(name, dataSource)
	{
	}

	public override ObservableCollection<object> ItemsA
	{
		get
		{
			ObservableCollection<object> items = base.ItemsA;
			// 输入 StringA 是模块固定输入，不参与比较表（原厂同名分支）。
			StringCompareItem fixedRow = items?.OfType<StringCompareItem>().FirstOrDefault(p => p.IoDataSource?.Name == "StringA");
			if (fixedRow != null && fixedRow.CustomVisibleA)
			{
				fixedRow.CustomVisibleA = false;
				UpdateItemIndex();
				UpdateCanDelete();
			}
			return items;
		}
		set => base.ItemsA = value;
	}

	public override object AddIO(string name = null, string type = null, int index = -1)
	{
		object added = base.AddIO(name, type, index);
		StringCompareItem item = added as StringCompareItem;
		if (item == null)
		{
			return added;
		}
		int max = 0;
		foreach (StringCompareItem visible in ItemsA.OfType<StringCompareItem>().Where(p => p.CustomVisibleA))
		{
			if (int.TryParse(visible.RealIndex, out int value) && value > max)
			{
				max = value;
			}
		}
		item.RealIndex = (max + 1).ToString();
		SetDisplayIndexSetParamUnit();
		return added;
	}

	public override void RemoveIO(object dymaicIO)
	{
		base.RemoveIO(dymaicIO);
		SetDisplayIndexSetParamUnit();
	}

	/// <summary>整表写回 StrCompareText（原件同方法名、同格式）。</summary>
	public void SetDisplayIndexSetParamUnit()
	{
		List<string> realIndices = new List<string>();
		StringBuilder builder = new StringBuilder();
		foreach (StringCompareItem item in ItemsA.OfType<StringCompareItem>())
		{
			if (!item.CustomVisibleA)
			{
				continue;
			}
			realIndices.Add(item.RealIndex);
			builder.Append(item.NameA);
			builder.Append("\n");
			builder.Append((Convert.ToInt32(item.IndexA) - 1).ToString());
			builder.Append("-");
			builder.Append(item.CustomVisibleA.ToString());
			builder.Append("-");
			builder.Append("");
			builder.Append("-");
			builder.Append(item.RealIndex);
			builder.Append("\r");
		}
		if (realIndices.Count < 1)
		{
			return;
		}
		SevModule module = DataSource;
		if (module == null)
		{
			throw new InvalidOperationException("字符比较比较表写回失败：模块数据源为空");
		}
		module.UserData["RealIndex"] = Encoding.UTF8.GetBytes(string.Join(",", realIndices));
		builder.Append("\0");
		((IUserBytesData)module.Params)["StrCompareText"] = Encoding.UTF8.GetBytes(builder.ToString());
		UpdateEnable();
	}

	public void InitSource()
	{
		GetDisplayIndex();
		UpdateEnable();
	}

	/// <summary>重开方案时按 UserData["RealIndex"] 恢复各行真实索引。</summary>
	public void GetDisplayIndex()
	{
		SevModule module = DataSource;
		if (module == null)
		{
			return;
		}
		byte[] data = module.UserData["RealIndex"];
		if (data == null || data.Length == 0)
		{
			return;
		}
		string[] indices = Encoding.UTF8.GetString(data).Split(',');
		List<StringCompareItem> visible = ItemsA.OfType<StringCompareItem>().Where(p => p.CustomVisibleA).ToList();
		for (int i = 0; i < visible.Count && i < indices.Length; i++)
		{
			visible[i].RealIndex = indices[i];
		}
	}

	public void UpdateEnable()
	{
		int count = ItemsA.OfType<StringCompareItem>().Count(p => p.CustomVisibleA);
		foreach (StringCompareItem item in ItemsA.OfType<StringCompareItem>())
		{
			if (string.IsNullOrEmpty(item.IndexA) || !int.TryParse(item.IndexA, out int index))
			{
				continue;
			}
			item.UpEnable = index > 1;
			item.DownEnable = index < count;
		}
	}
}
