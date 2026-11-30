using System;
using System.IO;
using System.Security;
using System.Security.Principal;

namespace SunEyeVision.SourceCommon.BaseLog.Util.PatternStringConverters;

internal sealed class UserNamePatternConverter : PatternConverter
{
	private static readonly Type declaringType = typeof(UserNamePatternConverter);

	protected override void Convert(TextWriter writer, object state)
	{
		try
		{
			WindowsIdentity windowsIdentity = null;
			windowsIdentity = WindowsIdentity.GetCurrent();
			if (windowsIdentity != null && windowsIdentity.Name != null)
			{
				writer.Write(windowsIdentity.Name);
			}
		}
		catch (SecurityException)
		{
			LogLog.Debug(declaringType, "Security exception while trying to get current windows identity. Error Ignored.");
			writer.Write(SystemInfo.NotAvailableText);
		}
	}
}
