using System.ComponentModel;

namespace SunEyeVision.SourceContracts;

public interface INormalizedLineRectROI : ILineRectROI, IRectROI, IROI, INotifyPropertyChanged, INormalizedROI
{
}
