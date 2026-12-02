using System.Xml;

namespace SunEyeVision.BaseLog.Repository;

public interface IXmlRepositoryConfigurator
{
	void Configure(XmlElement element);
}
