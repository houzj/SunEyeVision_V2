using System.ComponentModel;
using System.Windows;

namespace VMControls.RenderInterface;

public interface IPointROI : IROI, INotifyPropertyChanged
{
	Point CenterPoint { get; set; }
}
