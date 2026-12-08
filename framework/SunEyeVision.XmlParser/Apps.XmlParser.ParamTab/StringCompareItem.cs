using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows.Input;
using Mvvm.Commands;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 字符比较行（原厂 StringCompareDynamicIO，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/StringCompareModuleControl/Apps.XmlParser.ParamTab/StringCompareDynamicIO.cs）。
/// 每行 = 一个 string 动态输入 + 真实索引（输出 Index 用），可上移/下移/删除。
/// </summary>
public class StringCompareItem : DynamicIO
{
	private string _realIndex = "0";

	private bool _upEnable;

	private bool _downEnable;

	private DelegateCommand _upCommand;

	private DelegateCommand _downCommand;

	private DelegateCommand _realIndexCommand;

	public string RealIndex
	{
		get => _realIndex;
		set
		{
			if (_realIndex == value)
			{
				return;
			}
			string text = string.IsNullOrEmpty(value) ? "0" : value;
			if (int.TryParse(text, out _))
			{
				_realIndex = text;
				OnPropertyChanged("RealIndex");
			}
		}
	}

	public bool UpEnable
	{
		get => _upEnable;
		set
		{
			if (_upEnable != value)
			{
				_upEnable = value;
				OnPropertyChanged("UpEnable");
			}
		}
	}

	public bool DownEnable
	{
		get => _downEnable;
		set
		{
			if (_downEnable != value)
			{
				_downEnable = value;
				OnPropertyChanged("DownEnable");
			}
		}
	}

	public ICommand MoveUpCommand => _upCommand ?? (_upCommand = new DelegateCommand(MoveUp));

	public ICommand MoveDownCommand => _downCommand ?? (_downCommand = new DelegateCommand(MoveDown));

	public ICommand RealIndexCommand => _realIndexCommand ?? (_realIndexCommand = new DelegateCommand(CommitRealIndex));

	public override int SetParamUnit()
	{
		(GetParentNode() as StringCompareDynamicIO)?.SetDisplayIndexSetParamUnit();
		return 0;
	}

	private void CommitRealIndex()
	{
		(GetParentNode() as StringCompareDynamicIO)?.SetDisplayIndexSetParamUnit();
	}

	private void MoveUp()
	{
		if (GetParentNode() is StringCompareDynamicIO parent)
		{
			List<StringCompareItem> visible = VisibleRows(parent);
			int position = visible.IndexOf(this);
			if (position > 0)
			{
				Swap(parent, visible[position - 1]);
			}
		}
	}

	private void MoveDown()
	{
		if (GetParentNode() is StringCompareDynamicIO parent)
		{
			List<StringCompareItem> visible = VisibleRows(parent);
			int position = visible.IndexOf(this);
			if (position >= 0 && position < visible.Count - 1)
			{
				Swap(parent, visible[position + 1]);
			}
		}
	}

	/// <summary>原厂 Swap：交换两行的输入引用与真实索引后整表回写（StringCompareDynamicIO.cs:168-181）。</summary>
	private void Swap(StringCompareDynamicIO parent, StringCompareItem other)
	{
		string value = FilterSelecter.CurValueA;
		string realIndex = RealIndex;
		FilterSelecter.CurValueA = other.FilterSelecter.CurValueA;
		RealIndex = other.RealIndex;
		other.FilterSelecter.CurValueA = value;
		other.RealIndex = realIndex;
		parent.SetDisplayIndexSetParamUnit();
	}

	private static List<StringCompareItem> VisibleRows(StringCompareDynamicIO parent)
	{
		return parent.ItemsA.OfType<StringCompareItem>().Where(p => p.CustomVisibleA).ToList();
	}
}
