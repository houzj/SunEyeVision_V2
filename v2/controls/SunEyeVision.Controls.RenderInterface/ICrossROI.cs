using System.ComponentModel;
using System.Windows;

namespace SunEyeVision.Controls.RenderInterface;

public interface ICrossROI : IROI, INotifyPropertyChanged
{
	Point CenterPoint { get; set; }
}
