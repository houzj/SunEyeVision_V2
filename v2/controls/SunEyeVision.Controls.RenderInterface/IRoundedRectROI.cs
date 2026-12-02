using System.ComponentModel;

namespace SunEyeVision.Controls.RenderInterface;

public interface IRoundedRectROI : IRectROI, IROI, INotifyPropertyChanged
{
	double CornerRadius { get; set; }
}
