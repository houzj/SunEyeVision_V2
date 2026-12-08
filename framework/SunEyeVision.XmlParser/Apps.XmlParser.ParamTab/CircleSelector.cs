using System;
using System.Linq;
using System.Windows.Input;
using SunEyeVision.PcUi.ImageView;
using Mvvm.Commands;

namespace SunEyeVision.XmlParser.ParamTab;

public class CircleSelector : NameValueItem
{
	private bool isGettingValue = false;

	public string CurValue;

	public string DefaultValue;

	private SevCircleMesRoiParameter _circle = null;

	public bool _ifCircleMesA = false;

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
				if (!isGettingValue)
				{
					SetParamUnit();
				}
			}
		}
	}

	public SevCircleMesRoiParameter Circle
	{
		get
		{
			return _circle;
		}
		set
		{
			if (value != _circle)
			{
				_circle = value;
				OnPropertyChanged("Circle");
				UpdateCurValue(_circle);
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

	public bool IfCircleMesA
	{
		get
		{
			return _ifCircleMesA;
		}
		set
		{
			if (_ifCircleMesA != value)
			{
				_ifCircleMesA = value;
				OnPropertyChanged("IfCircleMesA");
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
					imageView.OnRoiCountChanged = (SevImageView.RoiCountChanged)Delegate.Remove(imageView.OnRoiCountChanged, new SevImageView.RoiCountChanged(RoiCountChanged));
					SevImageView imageView2 = ImageView;
					imageView2.OnRoiParamChange = (SevImageView.RoiParamChange)Delegate.Remove(imageView2.OnRoiParamChange, new SevImageView.RoiParamChange(RoiParamChanged));
				}
				_imageView = value;
				OnPropertyChanged("ImageView");
				if (ImageView != null)
				{
					SevImageView imageView3 = ImageView;
					imageView3.OnRoiCountChanged = (SevImageView.RoiCountChanged)Delegate.Combine(imageView3.OnRoiCountChanged, new SevImageView.RoiCountChanged(RoiCountChanged));
					SevImageView imageView4 = ImageView;
					imageView4.OnRoiParamChange = (SevImageView.RoiParamChange)Delegate.Combine(imageView4.OnRoiParamChange, new SevImageView.RoiParamChange(RoiParamChanged));
				}
				if (ImageView == null)
				{
					Circle = null;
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

	public event EventHandler IsUsingEvent;

	public override int GetParamUnit()
	{
		isGettingValue = true;
		int paramUnit = base.GetParamUnit();
		isGettingValue = false;
		return paramUnit;
	}

	private void RoiCountChanged(object Roi, EventArgs e = null)
	{
		ImageView.UnPrepareRawRoi();
		IfCircleMesA = false;
		RoiParamChanged(Roi);
	}

	private void RoiParamChanged(object Roi)
	{
		if (Roi is SevCircleMesRoiParameter circle)
		{
			Circle = circle;
		}
	}

	private void UpdateCurValue(SevCircleMesRoiParameter circle)
	{
		if (circle != null)
		{
			CurValueA = $"{circle.CenterPoint.X} {circle.CenterPoint.Y} {circle.Radius}";
		}
	}

	private void IsUsingCmdExecute(string e)
	{
		IsUsingEvent?.Invoke(this, new EventArgs());
		ImageView.UnPrepareRawRoi();
		ImageView.RoiList.Remove(ImageView.RoiList.FirstOrDefault((object p) => p is SevCircleMesRoiParameter));
		ImageView.PrepareRawRoi(RoiUIType.SevCircleMesRoi);
	}
}
