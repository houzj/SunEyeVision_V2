using System.ComponentModel;

namespace SunEyeVision.SourceContracts;

public interface INormalizedCircleROI : ICircleROI, IROI, INotifyPropertyChanged, INormalizedROI
{
}
