using System.Text;

namespace SunEyeVision.GateWay.Base.Xml;

public class XmlUtil
{
	public static string GetTab(int count, bool IsShort)
	{
		if (IsShort)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < count; i++)
		{
			stringBuilder.Append('\t');
		}
		return stringBuilder.ToString();
	}
}
