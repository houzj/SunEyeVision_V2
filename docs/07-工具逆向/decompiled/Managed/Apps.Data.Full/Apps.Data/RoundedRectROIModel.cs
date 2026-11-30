using System.ComponentModel;
using VMControls.RenderInterface;

namespace Apps.Data;

public class RoundedRectROIModel : RectROIModel, IRoundedRectROI, IRectROI, IROI, INotifyPropertyChanged
{
	public double _cornerRadius = 0.0;

	public double CornerRadius
	{
		get
		{
			return _cornerRadius;
		}
		set
		{
			SetProperty(ref _cornerRadius, value, "CornerRadius");
		}
	}
}
