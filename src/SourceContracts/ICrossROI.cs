using System.ComponentModel;
using System.Windows;

namespace SunEyeVision.SourceContracts;

public interface ICrossROI : IROI, INotifyPropertyChanged
{
	Point CenterPoint { get; set; }
}
