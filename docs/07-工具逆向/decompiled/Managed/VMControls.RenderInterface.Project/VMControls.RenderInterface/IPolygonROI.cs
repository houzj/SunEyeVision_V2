using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;

namespace VMControls.RenderInterface;

public interface IPolygonROI : IROI, INotifyPropertyChanged
{
	ObservableCollection<Point> PolygonPoints { get; set; }
}
