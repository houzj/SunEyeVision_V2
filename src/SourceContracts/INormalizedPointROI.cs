using System.ComponentModel;

namespace SunEyeVision.SourceContracts;

public interface INormalizedPointROI : IPointROI, IROI, INotifyPropertyChanged, INormalizedROI
{
}
