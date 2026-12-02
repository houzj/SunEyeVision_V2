using System.ComponentModel;
using SunEyeVision.Controls.RenderInterface;

namespace SunEyeVision.Data;

public class NormalizedPolygonROIModel : PolygonROIModel, INormalizedPolygonROI, IPolygonROI, IROI, INotifyPropertyChanged, INormalizedROI, IROISign
{
	private bool? _sign = true;

	public bool? Sign
	{
		get
		{
			return _sign;
		}
		set
		{
			if (_sign != value)
			{
				_sign = value;
				NotifyPropertyChanged("Sign");
			}
		}
	}
}
