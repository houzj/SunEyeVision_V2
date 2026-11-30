using System.ComponentModel;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data;

public class NormalizedLineCaliperROIModel : LineCaliperROIModel, INormalizedLineCaliperROI, ILineCaliperROI, ICaliper, IROI, INotifyPropertyChanged, INormalizedROI
{
}
