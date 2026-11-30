using System.ComponentModel;
using System.Windows;

namespace SunEyeVision.SourceContracts;

public interface ICoordinateROI : IROI, INotifyPropertyChanged
{
	Point OrgPoint { get; set; }

	double Angle { get; set; }
}
