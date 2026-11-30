using System.ComponentModel;

namespace SunEyeVision.SourceContracts;

public interface INormalizedPolygonROI : IPolygonROI, IROI, INotifyPropertyChanged, INormalizedROI
{
}
