// 来源：原厂 Apps.XmlParser.ParamTab/IOFilterPickData.cs（41 行），机械改名 + 依赖适配。
// 本方适配：原厂继承 DynamicObjectConfigControl.UI.Data.PickDataBase，该程序集反向引用 XmlParser，
//          引用方向不可反转；此处在解析层内联等价的 Holder 树勾选收集逻辑。
//          Picker 已按原厂控件树照搬到本层，本类型作为其 DataContext（成员名与行为保持一致）。
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

public class IOFilterPickData : INotifyPropertyChanged
{
	public static readonly string[] allType = new string[2] { "int", "float" };

	private SevIOCollection targetVmIOs;

	private bool _isNeedIncludeModuleName = true;

	private IList enumEntrys;

	public object Node = null;

	public SevIOCollection TargetVmIOs
	{
		get => targetVmIOs;
		set => targetVmIOs = value;
	}

	public SevModule SelectedModule { get; set; }

	public bool IsNeedIncludeModuleName
	{
		get => _isNeedIncludeModuleName;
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
		get => enumEntrys;
		set
		{
			enumEntrys = value;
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
		IList frontVmIOTree = (Node as SevModule).GetFrontSevIOTree((SevModule p) => true, "Output", allType, IsIncludeSelf: false, IsIncludeInside: false, IsNeedNull: false, IsGlobalVar: false);
		List<Holder> list = new List<Holder>();
		foreach (object item in frontVmIOTree)
		{
			if (item is Holder holder && holder.HolderTarget == SelectedModule)
			{
				list.Add(holder);
			}
		}
		EnumEntrysA = list;
	}

	/// <summary>等价 PickDataBase.GetCheckedLeafNode：只收全选且可见输出的叶子。</summary>
	public IList GetCheckedLeafNode()
	{
		if (EnumEntrysA == null)
		{
			return null;
		}
		List<object> leafNodes = new List<object>();
		GetLeafNode(leafNodes, EnumEntrysA);
		return leafNodes;
	}

	private void GetLeafNode(List<object> leafNodes, IList ls)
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

	private static bool IsFullConfig(Holder node)
	{
		if (!node.OutputEnabled)
		{
			return false;
		}
		foreach (Holder item in node.EnumEntrysA.OfType<Holder>())
		{
			if (!IsFullConfig(item))
			{
				return false;
			}
		}
		return true;
	}
}
