using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;

namespace SunEyeVision.Controls.RenderInterface;

public interface IPolylineROI : IROI, INotifyPropertyChanged
{
	ObservableCollection<Point> PolylinePoints { get; set; }
}
