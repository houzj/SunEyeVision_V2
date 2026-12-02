using System.Configuration;
using System.Xml;

namespace SunEyeVision.BaseLog.Config;

public class Log4NetConfigurationSectionHandler : IConfigurationSectionHandler
{
	public object Create(object parent, object configContext, XmlNode section)
	{
		return section;
	}
}
