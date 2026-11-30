using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data;

public class PolygonROIModel : RoiBaseParameter, IPolygonROI, IROI, INotifyPropertyChanged
{
	public ObservableCollection<Point> _PolygonPoints = new ObservableCollection<Point>();

	public ObservableCollection<Point> PolygonPoints
	{
		get
		{
			return _PolygonPoints;
		}
		set
		{
			if (_PolygonPoints != value)
			{
				_PolygonPoints = value;
				NotifyPropertyChanged("Points");
			}
		}
	}

	public override void PastROI(Point center)
	{
		double num = PolygonPoints.Min((Point p) => p.X);
		double num2 = PolygonPoints.Min((Point p) => p.Y);
		double num3 = PolygonPoints.Max((Point p) => p.X);
		double num4 = PolygonPoints.Max((Point p) => p.Y);
		Point point = new Point(num + (num3 - num) / 2.0, num2 + (num4 - num2) / 2.0);
		Vector vector = center - point;
		for (int num5 = 0; num5 < PolygonPoints.Count; num5++)
		{
			PolygonPoints[num5] = new Point(PolygonPoints[num5].X + vector.X, PolygonPoints[num5].Y + vector.Y);
		}
	}
}
