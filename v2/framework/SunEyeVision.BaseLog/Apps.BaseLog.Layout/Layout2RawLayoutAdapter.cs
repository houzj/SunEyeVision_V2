using System.Globalization;
using System.IO;
using SunEyeVision.BaseLog.Core;

namespace SunEyeVision.BaseLog.Layout;

public class Layout2RawLayoutAdapter : IRawLayout
{
	private ILayout m_layout;

	public Layout2RawLayoutAdapter(ILayout layout)
	{
		m_layout = layout;
	}

	public virtual object Format(LoggingEvent loggingEvent)
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		m_layout.Format(stringWriter, loggingEvent);
		return stringWriter.ToString();
	}
}
