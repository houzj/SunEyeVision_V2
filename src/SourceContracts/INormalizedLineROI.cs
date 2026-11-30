using System.ComponentModel;

namespace SunEyeVision.SourceContracts;

public interface INormalizedLineROI : ILineROI, IROI, INotifyPropertyChanged, INormalizedROI
{
}
