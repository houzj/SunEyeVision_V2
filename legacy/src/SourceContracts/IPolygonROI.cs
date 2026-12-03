using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;

namespace SunEyeVision.SourceContracts;

public interface IPolygonROI : IROI, INotifyPropertyChanged
{
	ObservableCollection<Point> PolygonPoints { get; set; }
}
