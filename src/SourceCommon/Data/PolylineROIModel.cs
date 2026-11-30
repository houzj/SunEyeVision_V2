using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data;

public class PolylineROIModel : RoiBaseParameter, IPolylineROI, IROI, INotifyPropertyChanged
{
	public ObservableCollection<Point> _PolylinePoints = new ObservableCollection<Point>();

	public ObservableCollection<Point> PolylinePoints
	{
		get
		{
			return _PolylinePoints;
		}
		set
		{
			if (_PolylinePoints != value)
			{
				_PolylinePoints = value;
				NotifyPropertyChanged("Points");
			}
		}
	}

	public new void PastROI(Point center)
	{
		double num = PolylinePoints.Min((Point p) => p.X);
		double num2 = PolylinePoints.Min((Point p) => p.Y);
		double num3 = PolylinePoints.Max((Point p) => p.X);
		double num4 = PolylinePoints.Max((Point p) => p.Y);
		Point point = new Point(num + (num3 - num) / 2.0, num2 + (num4 - num2) / 2.0);
		Vector vector = center - point;
		for (int num5 = 0; num5 < PolylinePoints.Count; num5++)
		{
			PolylinePoints[num5] = new Point(PolylinePoints[num5].X + vector.X, PolylinePoints[num5].Y + vector.Y);
		}
	}
}
