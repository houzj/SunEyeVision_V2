using System;
using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using SunEyeVision.Data;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class ImageListBase : INotifyPropertyChanged, IDisposable
{
	private uint _ExecuteCount;

	private ImageData _ImageSource;

	private ConcurrentDictionary<object, object> _shapeStore = new ConcurrentDictionary<object, object>();

	private ObservableCollection<object> oshapeListObject = new ObservableCollection<object>();

	private bool isChecked;

	public int ImageIndex { get; set; }

	public uint ExecuteCount
	{
		get
		{
			return _ExecuteCount;
		}
		set
		{
			if (_ExecuteCount != value)
			{
				_ExecuteCount = value;
				OnPropertyChanged("ExecuteCount");
			}
		}
	}

	public ImageData ImageSource
	{
		get
		{
			return _ImageSource;
		}
		set
		{
			if (_ImageSource != value)
			{
				_ImageSource = value;
				OnPropertyChanged("ImageSource");
			}
		}
	}

	public ConcurrentDictionary<object, object> ShapeStore
	{
		get
		{
			return _shapeStore;
		}
		set
		{
			if (_shapeStore != value)
			{
				_shapeStore = value;
				OnPropertyChanged("ShpaeStore");
			}
		}
	}

	public ObservableCollection<object> OShapeListObject
	{
		get
		{
			return oshapeListObject;
		}
		set
		{
			if (oshapeListObject != value)
			{
				oshapeListObject = value;
				OnPropertyChanged("OShapeListObject");
			}
		}
	}

	public string ImagePath { get; set; }

	public string ImageName => Path.GetFileName(ImagePath);

	public bool IsChecked
	{
		get
		{
			return isChecked;
		}
		set
		{
			if (isChecked != value)
			{
				isChecked = value;
				OnPropertyChanged("IsChecked");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void OnPropertyChanged(string propname)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propname));
		}
	}

	public void Dispose()
	{
		ImageSource = null;
		OShapeListObject?.Clear();
		OShapeListObject = null;
		ShapeStore?.Clear();
		ShapeStore = null;
	}
}
