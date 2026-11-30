using System.ComponentModel;
using System.Windows;

namespace VMControls.RenderInterface;

public interface ICircleROI : IROI, INotifyPropertyChanged
{
	Point CenterPoint { get; set; }

	double Radius { get; set; }

	double MinRadius { get; set; }
}
