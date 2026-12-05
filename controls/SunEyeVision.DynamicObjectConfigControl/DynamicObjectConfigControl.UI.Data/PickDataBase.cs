// 来源：原厂 DynamicObjectConfigControl.UI.Data/PickDataBase.cs:8-95
//   多选窗口的数据基类：EnumEntrysA 为 Holder 树，GetCheckedLeafNode 只收「全选且可见输出」的叶子。
//   原厂程序集 DynamicObjectConfigControl → 本方新建同名职责程序集 SunEyeVision.DynamicObjectConfigControl；
//   命名空间沿用 SunEyeVision.XmlParser.ParamTab（与原厂 Apps.XmlParser.ParamTab 同形）。
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using SunEyeVision.AppInterface;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

public class PickDataBase : IPropertyChanged, INotifyPropertyChanged
{
	private bool _isNeedIncludeModuleName = true;

	public object Node = null;

	private IList EnumEntrys;

	public bool IsNeedIncludeModuleName
	{
		get
		{
			return _isNeedIncludeModuleName;
		}
		set
		{
			if (_isNeedIncludeModuleName != value)
			{
				_isNeedIncludeModuleName = value;
				OnPropertyChanged("IsNeedIncludeModuleName");
			}
		}
	}

	public IList EnumEntrysA
	{
		get
		{
			return EnumEntrys;
		}
		set
		{
			EnumEntrys = value;
			OnPropertyChanged("EnumEntrysA");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public virtual void OnPropertyChanged(string proName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(proName));
	}

	public virtual void Init()
	{
	}

	public IList GetCheckedLeafNode()
	{
		if (EnumEntrysA == null)
		{
			return null;
		}
		List<object> list = new List<object>();
		GetLeafNode(list, EnumEntrysA);
		return list;
	}

	protected virtual void GetLeafNode(List<object> leafNodes, IList ls)
	{
		foreach (Holder item in ls.OfType<Holder>())
		{
			if (item.HolderTarget is SevModule)
			{
				GetLeafNode(leafNodes, item.EnumEntrysA);
			}
			else if (IsFullConfig(item))
			{
				leafNodes.Add(item.HolderTarget);
			}
			else
			{
				GetLeafNode(leafNodes, item.EnumEntrysA);
			}
		}
	}

	private bool IsFullConfig(Holder node)
	{
		if (!node.OutputEnabled)
		{
			return false;
		}
		foreach (Holder item in node.EnumEntrysA)
		{
			if (!IsFullConfig(item))
			{
				return false;
			}
		}
		return true;
	}
}
