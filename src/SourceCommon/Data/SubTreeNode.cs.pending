using System.Collections;
using System.ComponentModel;
using System.Windows;

namespace SunEyeVision.SourceCommon.Data.Common;

public class SubTreeNode : INotifyPropertyChanged
{
	public static string NullName = (string)(Application.Current.TryFindResource("RunParam_None") ?? "无");

	private string _DisplayName;

	private object _HolderTarget;

	private bool _bIsSelected = false;

	private string _ownerGuid;

	private string _parentGuid;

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

	public bool IsSelected
	{
		get
		{
			return _bIsSelected;
		}
		set
		{
			_bIsSelected = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public string OwnerGuid
	{
		get
		{
			return _ownerGuid;
		}
		set
		{
			_ownerGuid = value;
		}
	}

	public string ParentGuid
	{
		get
		{
			return _parentGuid;
		}
		set
		{
			_parentGuid = value;
		}
	}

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
