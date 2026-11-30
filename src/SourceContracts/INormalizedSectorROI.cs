using System.ComponentModel;

namespace SunEyeVision.SourceContracts;

public interface INormalizedSectorROI : ISectorROI, IROI, INotifyPropertyChanged, INormalizedROI
{
}
