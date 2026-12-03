using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Xml;
using SunEyeVision.SourceCommon.Xml;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data;

public abstract class RoiBaseParameter : BaseNode, INotifyPropertyChanged, IROI, IROIVisible, IROISelectable, IROILabel, IROIPaste, IROIClone, IROIUIType, IROIType
{
	public byte SaveROISign;

	private bool _IsSelected = false;

	public bool _IsVisible = true;

	public string _Label;

	public string strUserType;

	public int _nUseType;

	public bool _UIType = false;

	public string _displayName;

	public int _maskType;

	public string RoiType => GetType().Name.Replace("ROIModel", "").Replace("Normalized", "");

	public virtual bool IsSelected
	{
		get
		{
			return _IsSelected;
		}
		set
		{
			if (_IsSelected != value)
			{
				_IsSelected = value;
				NotifyPropertyChanged("IsSelected");
			}
		}
	}

	public bool IsVisible
	{
		get
		{
			return _IsVisible;
		}
		set
		{
			if (_IsVisible != value)
			{
				_IsVisible = value;
				NotifyPropertyChanged("IsVisible");
			}
		}
	}

	public string Label
	{
		get
		{
			return _Label;
		}
		set
		{
			if (_Label != value)
			{
				_Label = value;
				NotifyPropertyChanged("Lable");
			}
		}
	}

	public ICommand DataChangedCommand { get; set; }

	public bool UIType
	{
		get
		{
			return _UIType;
		}
		set
		{
			if (_UIType != value)
			{
				_UIType = value;
				NotifyPropertyChanged("UIType");
			}
		}
	}

	bool IROIVisible.IsVisible
	{
		get
		{
			return IsVisible;
		}
		set
		{
			if (IsVisible != value)
			{
				IsVisible = value;
				NotifyPropertyChanged("IsVisible");
			}
		}
	}

	string IROILabel.Label
	{
		get
		{
			return _Label;
		}
		set
		{
			Label = value;
		}
	}

	public string DisplayName
	{
		get
		{
			return _displayName;
		}
		set
		{
			SetProperty(ref _displayName, value, "DisplayName");
		}
	}

	public int MaskType
	{
		get
		{
			return _maskType;
		}
		set
		{
			SetProperty(ref _maskType, value, "MaskType");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	protected override void BeforSaveBaseNode()
	{
		if (this is IROISign { Sign: var sign } iROISign)
		{
			if (sign == false)
			{
				SaveROISign = 1;
			}
			else if (!iROISign.Sign.HasValue)
			{
				SaveROISign = 2;
			}
			else
			{
				SaveROISign = 0;
			}
		}
		base.BeforSaveBaseNode();
	}

	public override BaseNode Init(XmlNode node)
	{
		base.Init(node);
		if (this is IROISign iROISign)
		{
			if (SaveROISign == 1)
			{
				iROISign.Sign = false;
			}
			else if (SaveROISign == 2)
			{
				iROISign.Sign = null;
			}
			else
			{
				iROISign.Sign = true;
			}
		}
		return this;
	}

	public virtual void PastROI(Point center)
	{
	}

	IROI IROIClone.Clone()
	{
		return Clone<IROI>();
	}

	protected void SetProperty<T>(ref T prop, T value, [CallerMemberName] string propertyName = null)
	{
		if (!EqualityComparer<T>.Default.Equals(prop, value))
		{
			prop = value;
			NotifyPropertyChanged(propertyName);
		}
	}
}
