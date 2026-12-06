namespace ICSharpCode.WpfDesign.XamlDom;

public class XamlElementLineInfo
{
	public int LineNumber { get; set; }

	public int LinePosition { get; set; }

	public int Position { get; set; }

	public int Length { get; set; }

	public XamlElementLineInfo(int lineNumber, int linePosition)
	{
		LineNumber = lineNumber;
		LinePosition = linePosition;
	}
}
