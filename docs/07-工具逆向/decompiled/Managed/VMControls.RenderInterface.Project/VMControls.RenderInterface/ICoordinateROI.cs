using System.ComponentModel;
using System.Windows;

namespace VMControls.RenderInterface;

public interface ICoordinateROI : IROI, INotifyPropertyChanged
{
	Point OrgPoint { get; set; }

	double Angle { get; set; }
}
