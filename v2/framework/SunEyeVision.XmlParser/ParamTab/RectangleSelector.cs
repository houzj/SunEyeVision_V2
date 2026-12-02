using System;
using System.Windows.Input;
using System.Windows.Media;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.PcUi.ImageView;
using Mvvm.Commands;

namespace SunEyeVision.ParamTab;

public class RectangleSelector : NameValueItem
{
	public OnRoiChanged onRoiChanged;

	public string CurValue;

	public string DefaultValue;

	public bool _BoxA = false;

	private SevImageView _imageView = null;

	private DelegateCommand<string> _ValueChangedCommand;

	public string CurValueA
	{
		get
		{
			return CurValue;
		}
		set
		{
			if (value != CurValue)
			{
				CurValue = value;
				OnPropertyChanged("CurValueA");
				SetParamUnit();
			}
		}
	}

	public string DefaultValueA
	{
		get
		{
			return DefaultValue;
		}
		set
		{
			DefaultValue = value;
			OnPropertyChanged("DefaultValueA");
		}
	}

	public bool BoxA
	{
		get
		{
			return _BoxA;
		}
		set
		{
			if (_BoxA != value)
			{
				_BoxA = value;
				OnPropertyChanged("BoxA");
				if (_imageView == null)
				{
				}
			}
		}
	}

	public override string Value
	{
		get
		{
			return CurValueA;
		}
		set
		{
			CurValueA = value;
		}
	}

	public SevImageView ImageView
	{
		get
		{
			return _imageView;
		}
		set
		{
			if (_imageView != value)
			{
				if (ImageView != null)
				{
					SevImageView imageView = ImageView;
					imageView.OnRoiParamChange = (SevImageView.RoiParamChange)Delegate.Remove(imageView.OnRoiParamChange, new SevImageView.RoiParamChange(RoiParamChanged));
				}
				_imageView = value;
				OnPropertyChanged("ImageView");
				if (ImageView != null)
				{
					SevImageView imageView2 = ImageView;
					imageView2.OnRoiParamChange = (SevImageView.RoiParamChange)Delegate.Combine(imageView2.OnRoiParamChange, new SevImageView.RoiParamChange(RoiParamChanged));
				}
			}
		}
	}

	public ICommand ValueChangedCommand
	{
		get
		{
			if (_ValueChangedCommand == null)
			{
				_ValueChangedCommand = new DelegateCommand<string>((Action<string>)IsUsingCmdExecute);
			}
			return (ICommand)_ValueChangedCommand;
		}
	}

	public RectangleSelector()
	{
		AccessMode = "RW";
	}

	private void RoiParamChanged(object Roi)
	{
		if (Roi != null)
		{
			RectChanged(Roi);
			if (_BoxA)
			{
				ImageView.UnPrepareRawRoi();
				Update();
				ImageView.RoiList.Remove(Roi);
				BoxA = false;
			}
		}
	}

	private void Update()
	{
		if (!(ImageView.ImageDataSource.PixelFormat != PixelFormats.Rgb24))
		{
			onRoiChanged?.Invoke(Value);
		}
	}

	private void RectChanged(object Roi)
	{
		SevCoverRoiParameter hikCoverRoiParameter;
		if (Roi != null && (hikCoverRoiParameter = Roi as SevCoverRoiParameter) == null)
		{
		}
	}

	private void IsUsingCmdExecute(string e)
	{
		ImageView.PrepareRawRoi(RoiUIType.SevCoverRoi);
	}
}
