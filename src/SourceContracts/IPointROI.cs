using System.ComponentModel;
using System.Windows;

namespace SunEyeVision.SourceContracts;

public interface IPointROI : IROI, INotifyPropertyChanged
{
	Point CenterPoint { get; set; }
}
