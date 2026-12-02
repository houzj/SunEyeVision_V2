using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SunEyeVision.Controls.RenderInterface;

namespace SunEyeVision.ModuleControl.Controls.FeatureMatch;

public class RoiSignView : INotifyPropertyChanged
{
	private SignViewItem _sign;

	private IROI _roi;

	private IROI _displayRoi;

	private bool _isVisible = true;

	private bool _isSelected = false;

	public SignViewItem Sign
	{
		get
		{
			return _sign;
		}
		set
		{
			SetProperty(ref _sign, value, "Sign");
		}
	}

	public bool IsVisible
	{
		get
		{
			return _isVisible;
		}
		set
		{
			SetProperty(ref _isVisible, value, "IsVisible");
		}
	}

	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			SetProperty(ref _isSelected, value, "IsSelected");
		}
	}

	public IROI RealRoi
	{
		get
		{
			return _roi;
		}
		set
		{
			SetProperty(ref _roi, value, "RealRoi");
		}
	}

	public IROI DispalyRoi
	{
		get
		{
			return _displayRoi;
		}
		set
		{
			SetProperty(ref _displayRoi, value, "DispalyRoi");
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

	protected void SetProperty<T>(ref T prop, T value, [CallerMemberName] string propertyName = null)
	{
		if (!EqualityComparer<T>.Default.Equals(prop, value))
		{
			prop = value;
			NotifyPropertyChanged(propertyName);
		}
	}

	public RoiSignView()
	{
		PropertyChanged -= RoiSignView_PropertyChanged;
		PropertyChanged += RoiSignView_PropertyChanged;
	}

	private void RoiSignView_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
	}
}
