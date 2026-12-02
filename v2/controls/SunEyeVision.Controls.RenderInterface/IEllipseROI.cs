using System.ComponentModel;
using System.Windows;

namespace SunEyeVision.Controls.RenderInterface;

public interface IEllipseROI : IROI, INotifyPropertyChanged
{
	Point CenterPoint { get; set; }

	double RadiusX { get; set; }

	double RadiusY { get; set; }

	double Angle { get; set; }
}
