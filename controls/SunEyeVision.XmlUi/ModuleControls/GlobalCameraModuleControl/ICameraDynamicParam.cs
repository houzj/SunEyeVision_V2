using System.Collections.ObjectModel;
using SunEyeVision.XmlParser.ParamTab;
using GlobalCameraModuleControl.XmlData;
using SunEyeVision.Core;

namespace GlobalCameraModuleControl;

public interface ICameraDynamicParam
{
	ObservableCollection<DynamicCameraNameItemOfGroupCategory> GroupCollection { get; }

	ObservableCollection<DynamicCameraNameItemOfGroup> Collections { get; }

	SevModule Owner { get; }
}
