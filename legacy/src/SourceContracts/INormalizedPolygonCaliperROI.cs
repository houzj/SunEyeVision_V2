using System.ComponentModel;

namespace SunEyeVision.SourceContracts;

public interface INormalizedPolygonCaliperROI : IPolygonCaliperROI, IRectROI, IROI, INotifyPropertyChanged, INormalizedROI
{
}
