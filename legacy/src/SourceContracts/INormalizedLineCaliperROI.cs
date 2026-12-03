using System.ComponentModel;

namespace SunEyeVision.SourceContracts;

public interface INormalizedLineCaliperROI : ILineCaliperROI, ICaliper, IROI, INotifyPropertyChanged, INormalizedROI
{
}
