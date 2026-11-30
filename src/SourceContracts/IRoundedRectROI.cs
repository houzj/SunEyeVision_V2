using System.ComponentModel;

namespace SunEyeVision.SourceContracts;

public interface IRoundedRectROI : IRectROI, IROI, INotifyPropertyChanged
{
	double CornerRadius { get; set; }
}
