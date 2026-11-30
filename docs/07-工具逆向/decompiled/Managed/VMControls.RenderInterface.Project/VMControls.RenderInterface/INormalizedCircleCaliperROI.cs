using System.ComponentModel;

namespace VMControls.RenderInterface;

public interface INormalizedCircleCaliperROI : ICircleCaliperROI, ICaliper, IROI, INotifyPropertyChanged, INormalizedROI
{
}
