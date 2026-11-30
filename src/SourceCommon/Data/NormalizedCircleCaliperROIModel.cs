using System.ComponentModel;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data;

public class NormalizedCircleCaliperROIModel : CircleCaliperROIModel, INormalizedCircleCaliperROI, ICircleCaliperROI, ICaliper, IROI, INotifyPropertyChanged, INormalizedROI
{
}
