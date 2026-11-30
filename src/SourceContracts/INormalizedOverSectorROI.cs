using System.ComponentModel;

namespace SunEyeVision.SourceContracts;

public interface INormalizedOverSectorROI : IOverSectorROI, IROI, INotifyPropertyChanged, INormalizedROI
{
}
