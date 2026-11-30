using System.Xml;

namespace Apps.BaseLog.Repository;

public interface IXmlRepositoryConfigurator
{
	void Configure(XmlElement element);
}
