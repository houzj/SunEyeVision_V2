using System.ComponentModel;

namespace SunEyeVision.SourceContracts;

public interface INormalizedSectorCaliperROI : ISectorCaliperROI, IROI, INotifyPropertyChanged, ICaliper, INormalizedROI
{
}
