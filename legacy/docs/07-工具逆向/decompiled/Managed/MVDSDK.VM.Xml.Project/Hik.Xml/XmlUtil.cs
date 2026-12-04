using System.Text;

namespace Hik.Xml;

public class XmlUtil
{
	public static string GetTab(int count, bool IsShort)
	{
		if (IsShort)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < count; i++)
		{
			stringBuilder.Append('\t');
		}
		return stringBuilder.ToString();
	}
}
