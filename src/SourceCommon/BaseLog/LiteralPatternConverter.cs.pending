using System;
using System.IO;

namespace SunEyeVision.SourceCommon.BaseLog.Util.PatternStringConverters;

internal class LiteralPatternConverter : PatternConverter
{
	public override PatternConverter SetNext(PatternConverter pc)
	{
		if (pc is LiteralPatternConverter literalPatternConverter)
		{
			Option += literalPatternConverter.Option;
			return this;
		}
		return base.SetNext(pc);
	}

	public override void Format(TextWriter writer, object state)
	{
		writer.Write(Option);
	}

	protected override void Convert(TextWriter writer, object state)
	{
		throw new InvalidOperationException("Should never get here because of the overridden Format method");
	}
}
