using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;

namespace VMControls.RenderInterface;

public interface IPolylineROI : IROI, INotifyPropertyChanged
{
	ObservableCollection<Point> PolylinePoints { get; set; }
}
