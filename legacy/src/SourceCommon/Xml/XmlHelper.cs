namespace SunEyeVision.SourceCommon.Xml;

public static class XmlHelper
{
	public static string ChangeStringToXml(this string str)
	{
		return str.Replace(" ", "&nbsp;").Replace("&", "&amp;").Replace("<", "&lt;")
			.Replace(">", "&gt;")
			.Replace("'", "&apos;")
			.Replace("\"", "&quot;");
	}
}
