using System.ComponentModel;

namespace VMControls.RenderInterface;

public interface IRoundedRectROI : IRectROI, IROI, INotifyPropertyChanged
{
	double CornerRadius { get; set; }
}
