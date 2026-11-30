using System.Collections.ObjectModel;

namespace SunEyeVision.SourceContracts;

public interface IMultiPoint : IShape, IShapeBase
{
	ObservableCollection<IOutlinePoint> OutlinePoints { get; }

	ObservableCollection<IMicroPoint> MicroPoints { get; }

	ObservableCollection<IRectangle> Rectangles { get; }
}
