using System.IO;

namespace SunEyeVision.SourceCommon.BaseLog.Util.PatternStringConverters;

internal sealed class PropertyPatternConverter : PatternConverter
{
	protected override void Convert(TextWriter writer, object state)
	{
		CompositeProperties compositeProperties = new CompositeProperties();
		PropertiesDictionary propertiesDictionary = LogicalThreadContext.Properties.GetProperties(create: false);
		if (propertiesDictionary != null)
		{
			compositeProperties.Add(propertiesDictionary);
		}
		PropertiesDictionary propertiesDictionary2 = ThreadContext.Properties.GetProperties(create: false);
		if (propertiesDictionary2 != null)
		{
			compositeProperties.Add(propertiesDictionary2);
		}
		compositeProperties.Add(GlobalContext.Properties.GetReadOnlyProperties());
		if (Option != null)
		{
			PatternConverter.WriteObject(writer, null, compositeProperties[Option]);
		}
		else
		{
			PatternConverter.WriteDictionary(writer, null, compositeProperties.Flatten());
		}
	}
}
