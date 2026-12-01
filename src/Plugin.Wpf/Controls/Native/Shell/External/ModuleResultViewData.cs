using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using SunEyeVision.SourceCommon.Controls.HikPcUI.ImageView;

namespace SunEyeVision.Plugin.Wpf.Native.Shell.ControlsData;

public class ModuleResultViewData : INotifyPropertyChanged
{
	public ObservableCollection<object> _ROIItemsData = new ObservableCollection<object>();

	private object _CurSelectedROIData;

	private bool _roiflag;

	public bool _ROIVisible = false;

	public ObservableCollection<object> ROIItemsData
	{
		get
		{
			return _ROIItemsData;
		}
		set
		{
			if (_ROIItemsData != value)
			{
				_ROIItemsData = value;
				NotifyPropertyChanged("ROIItemsData");
			}
		}
	}

	public RoiParameter CurROIData
	{
		get
		{
			if (_ROIItemsData.Count > 0)
			{
				return _ROIItemsData.OfType<RoiParameter>().LastOrDefault((RoiParameter p) => p.Tag == null);
			}
			return null;
		}
	}

	public object CurSelectedROIData
	{
		get
		{
			return _CurSelectedROIData;
		}
		set
		{
			if (_CurSelectedROIData != value)
			{
				_CurSelectedROIData = value;
				NotifyPropertyChanged("CurSelectedROIData");
			}
		}
	}

	public bool ROIFlag
	{
		get
		{
			return _roiflag;
		}
		set
		{
			_roiflag = value;
		}
	}

	public bool ROIVisible
	{
		get
		{
			return _ROIVisible;
		}
		set
		{
			if (_ROIVisible != value)
			{
				if (value)
				{
				}
				_ROIVisible = value;
				NotifyPropertyChanged("ROIVisible");
			}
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

	public void GetROIItemByType<T>(ref T Item)
	{
		IEnumerable<RoiParameter> enumerable = from p in ROIItemsData.OfType<RoiParameter>()
			where p.Tag == null
			select p;
		foreach (RoiParameter item in enumerable)
		{
			if (item is T)
			{
				Item = (T)(object)item;
				break;
			}
		}
	}
}
