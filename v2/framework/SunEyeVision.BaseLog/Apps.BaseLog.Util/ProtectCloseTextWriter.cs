using System.IO;

namespace SunEyeVision.BaseLog.Util;

public class ProtectCloseTextWriter : TextWriterAdapter
{
	public ProtectCloseTextWriter(TextWriter writer)
		: base(writer)
	{
	}

	public void Attach(TextWriter writer)
	{
		Writer = writer;
	}

	public override void Close()
	{
	}
}
