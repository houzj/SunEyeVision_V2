using System.ComponentModel;
using System.Windows;

namespace SunEyeVision.Controls.RenderInterface;

public interface ISectorCaliperROI : IROI, INotifyPropertyChanged, ICaliper
{
	Point StartPoint { get; set; }

	Point EndPoint { get; set; }

	double Radius { get; set; }

	bool IsLargeArc { get; set; }

	bool IsClockwise { get; set; }
}
