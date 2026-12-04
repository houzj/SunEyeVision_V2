using System;

namespace Apps.BaseLog.Config;

[Serializable]
[AttributeUsage(AttributeTargets.Assembly)]
[Obsolete("Use XmlConfiguratorAttribute instead of DOMConfiguratorAttribute")]
public sealed class DOMConfiguratorAttribute : XmlConfiguratorAttribute
{
}
