using System.ComponentModel;
using System.Windows;

namespace SunEyeVision.SourceContracts;

public interface ILineROI : IROI, INotifyPropertyChanged
{
	Point StartPoint { get; set; }

	Point EndPoint { get; set; }
}
