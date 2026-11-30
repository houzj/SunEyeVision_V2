using System.Collections;
using System.ComponentModel;
using SunEyeVision.SourceCommon.Localization;

namespace SunEyeVision.SourceCommon.GateWay.Data.Common;

public class SubTreeNode : INotifyPropertyChanged
{
	public static string NullName = AppLocalizationService.GetLang("RunParam_None") ?? "无";

	private string _DisplayName;

	private object _HolderTarget;

	public object ParentNode { get; set; }

	public string DisplayNameA
	{
		get
		{
			return _DisplayName;
		}
		set
		{
			if (_DisplayName != value)
			{
				_DisplayName = value;
				OnPropertyChanged("DisplayNameA");
			}
		}
	}

	public object HolderTarget
	{
		get
		{
			return _HolderTarget;
		}
		set
		{
			if (_HolderTarget != value)
			{
				_HolderTarget = value;
				OnPropertyChanged("_HolderTarget");
			}
		}
	}

	public virtual IList EnumEntrysA { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	public void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	public object GetTopNode()
	{
		if (ParentNode is SubTreeNode subTreeNode)
		{
			return subTreeNode.GetTopNode();
		}
		return ParentNode;
	}
}
