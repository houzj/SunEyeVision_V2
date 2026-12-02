using System.ComponentModel;
using System.Windows;

namespace SunEyeVision.Controls.RenderInterface;

public interface ICoordinateROI : IROI, INotifyPropertyChanged
{
	Point OrgPoint { get; set; }

	double Angle { get; set; }
}
