using System.Collections;
using System.ComponentModel;
using SunEyeVision.Utility;

namespace SunEyeVision.Frontend.Data;

public class SubTreeNode : INotifyPropertyChanged
{
	public static string NullName = ResourceHelper.FindResoure("RunParam_None", "无");

	private string _DisplayName;

	private object _HolderTarget;

	private bool _bIsSelected;

	private string _ownerGuid;

	private string _parentGuid;

	private string _typeAFullName;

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

	public string TypeAFullName
	{
		get
		{
			return _typeAFullName;
		}
		set
		{
			if (_typeAFullName != value)
			{
				_typeAFullName = value;
				OnPropertyChanged("TypeAFullName");
			}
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
