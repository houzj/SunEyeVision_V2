using System.ComponentModel;
using System.Windows;

namespace SunEyeVision.Controls.RenderInterface;

public interface IPointROI : IROI, INotifyPropertyChanged
{
	Point CenterPoint { get; set; }
}
