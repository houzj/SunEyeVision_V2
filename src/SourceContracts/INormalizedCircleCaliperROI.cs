using System.ComponentModel;

namespace SunEyeVision.SourceContracts;

public interface INormalizedCircleCaliperROI : ICircleCaliperROI, ICaliper, IROI, INotifyPropertyChanged, INormalizedROI
{
}
