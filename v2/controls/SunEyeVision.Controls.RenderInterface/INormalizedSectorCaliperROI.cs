using System.ComponentModel;

namespace SunEyeVision.Controls.RenderInterface;

public interface INormalizedSectorCaliperROI : ISectorCaliperROI, IROI, INotifyPropertyChanged, ICaliper, INormalizedROI
{
}
