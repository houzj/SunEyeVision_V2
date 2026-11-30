using System.ComponentModel;

namespace SunEyeVision.SourceContracts;

public interface INormalizedSeqRectROI : ISeqRectROI, IRectROI, IROI, INotifyPropertyChanged, INormalizedROI
{
}
