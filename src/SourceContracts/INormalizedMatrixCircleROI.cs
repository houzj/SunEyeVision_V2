using System.ComponentModel;

namespace SunEyeVision.SourceContracts;

public interface INormalizedMatrixCircleROI : IMatrixCircleROI, IRectROI, IROI, INotifyPropertyChanged, INormalizedROI
{
}
