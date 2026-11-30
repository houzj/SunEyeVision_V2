using System.ComponentModel;

namespace VMControls.RenderInterface;

public interface INormalizedPolygonCaliperROI : IPolygonCaliperROI, IRectROI, IROI, INotifyPropertyChanged, INormalizedROI
{
}
