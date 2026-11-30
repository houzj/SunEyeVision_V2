using System.ComponentModel;

namespace VMControls.RenderInterface;

public interface INormalizedPolygonMaskROI : IPolygonMaskROI, IPolygonROI, IROI, INotifyPropertyChanged, INormalizedROI
{
}
