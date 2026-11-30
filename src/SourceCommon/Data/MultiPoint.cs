using System.Collections.ObjectModel;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data.ShapeDefine;

public class MultiPoint : Shape, IMultiPoint, IShape, IShapeBase
{
	private ObservableCollection<IOutlinePoint> outlinePoints;

	private ObservableCollection<IMicroPoint> microPoints;

	private ObservableCollection<IRectangle> rectangles;

	public ObservableCollection<IOutlinePoint> OutlinePoints
	{
		get
		{
			return outlinePoints;
		}
		set
		{
			if (outlinePoints != value)
			{
				outlinePoints = value;
				OnPropertyChanged("OutlinePoints");
			}
		}
	}

	public ObservableCollection<IMicroPoint> MicroPoints
	{
		get
		{
			return microPoints;
		}
		set
		{
			if (microPoints != value)
			{
				microPoints = value;
				OnPropertyChanged("MicroPoints");
			}
		}
	}

	public ObservableCollection<IRectangle> Rectangles
	{
		get
		{
			return rectangles;
		}
		set
		{
			if (rectangles != value)
			{
				rectangles = value;
				OnPropertyChanged("Rectangles");
			}
		}
	}
}
