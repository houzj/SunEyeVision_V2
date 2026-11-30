using System.ComponentModel;

namespace VMControls.RenderInterface;

public interface INormalizedSectorCaliperROI : ISectorCaliperROI, IROI, INotifyPropertyChanged, ICaliper, INormalizedROI
{
}
