using System.ComponentModel;
using System.Windows;

namespace VMControls.RenderInterface;

public interface ICrossROI : IROI, INotifyPropertyChanged
{
	Point CenterPoint { get; set; }
}
