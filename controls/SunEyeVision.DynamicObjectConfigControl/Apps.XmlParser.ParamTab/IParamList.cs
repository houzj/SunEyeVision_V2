// 来源：原厂 DynamicObjectConfigControl/Apps.XmlParser.ParamTab/IParamList.cs:1-8
//   运行参数配置窗给参数树使用的「已存在参数路径」清单。
using System.Collections.Generic;

namespace SunEyeVision.XmlParser.ParamTab;

public interface IParamList
{
	List<string> ParamList { get; }
}
