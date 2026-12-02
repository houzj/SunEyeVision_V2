using System.ComponentModel;
using System.Windows;

namespace SunEyeVision.Controls.RenderInterface;

public interface IRectROI : IROI, INotifyPropertyChanged
{
	Point CenterPoint { get; set; }

	double Width { get; set; }

	double Height { get; set; }

	double Angle { get; set; }
}
