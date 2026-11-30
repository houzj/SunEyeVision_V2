using System.ComponentModel;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data;

public class NormalizedSectorCaliperROIModel : SectorCaliperROIModel, INormalizedSectorCaliperROI, ISectorCaliperROI, IROI, INotifyPropertyChanged, ICaliper, INormalizedROI
{
}
