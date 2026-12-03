using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;

namespace SunEyeVision.Controls.RenderInterface;

public interface IMultiLineROI : IROI, INotifyPropertyChanged
{
	ObservableCollection<Point> Points { get; set; }
}
