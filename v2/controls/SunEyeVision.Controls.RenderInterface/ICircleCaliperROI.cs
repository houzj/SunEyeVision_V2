using System.ComponentModel;
using System.Windows;

namespace SunEyeVision.Controls.RenderInterface;

public interface ICircleCaliperROI : ICaliper, IROI, INotifyPropertyChanged
{
	double StartAngle { get; set; }

	Point CenterPoint { get; set; }

	double Radius { get; set; }
}
