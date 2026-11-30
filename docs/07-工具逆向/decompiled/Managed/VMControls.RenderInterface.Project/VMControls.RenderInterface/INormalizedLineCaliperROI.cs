using System.ComponentModel;

namespace VMControls.RenderInterface;

public interface INormalizedLineCaliperROI : ILineCaliperROI, ICaliper, IROI, INotifyPropertyChanged, INormalizedROI
{
}
