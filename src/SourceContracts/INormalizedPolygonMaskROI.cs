using System.ComponentModel;

namespace SunEyeVision.SourceContracts;

public interface INormalizedPolygonMaskROI : IPolygonMaskROI, IPolygonROI, IROI, INotifyPropertyChanged, INormalizedROI
{
}
