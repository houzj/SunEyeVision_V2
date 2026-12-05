// 来源：原厂 DynamicObjectConfigControl/Apps.XmlParser.ParamTab/GroupRunParamSelectableTypeItem.cs:1-32
//   运行参数配置窗「类型」下拉项：一个显示名对应一组参数类型名。
using System.Collections.Generic;
using SunEyeVision.Data;

namespace SunEyeVision.XmlParser.ParamTab;

public class GroupRunParamSelectableTypeItem : NotifyPropertyChangedBase
{
	public List<string> TypeList;

	public string Name { get; set; }

	public override string ToString()
	{
		return Name;
	}
}
