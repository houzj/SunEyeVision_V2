using System.ComponentModel;

namespace SunEyeVision.SourceContracts;

public interface INormalizedRectROI : IRectROI, IROI, INotifyPropertyChanged, INormalizedROI
{
}
