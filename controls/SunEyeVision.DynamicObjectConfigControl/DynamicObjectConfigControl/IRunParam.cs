// 来源：原厂 DynamicObjectConfigControl/DynamicObjectConfigControl/IRunParam.cs:1-20
//   运行参数页面对「分组集合 / 参数集合 / 宿主 / 三个 UserData 键」的合同。
using System.Collections.ObjectModel;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.DynamicObjectConfigControl.XmlData;
using SunEyeVision.Core;

namespace SunEyeVision.DynamicObjectConfigControl;

public interface IRunParam
{
	ObservableCollection<DynamicNameValueItemOfGroupCategory> GroupCollection { get; }

	ObservableCollection<DynamicNameValueItemOfGroup> Collections { get; }

	SevModuleSet Owner { get; }

	string GroupNamesKey { get; }

	string GroupIDsKey { get; }

	string ParamIndexListKey { get; }
}
