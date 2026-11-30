using System.ComponentModel;
using System.Windows;

namespace SunEyeVision.SourceContracts;

public interface ICircleROI : IROI, INotifyPropertyChanged
{
	Point CenterPoint { get; set; }

	double Radius { get; set; }

	double MinRadius { get; set; }
}
