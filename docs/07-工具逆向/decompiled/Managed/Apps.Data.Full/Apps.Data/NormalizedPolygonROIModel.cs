using System.ComponentModel;
using VMControls.RenderInterface;

namespace Apps.Data;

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
