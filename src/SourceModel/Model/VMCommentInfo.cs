using System.Windows;

namespace SunEyeVision.SourceModel.Model;

public class VMCommentInfo
{
	public string Name { get; set; }

	public Point OriginPoint { get; set; }

	public double Width { get; set; }

	public double Height { get; set; }

	public string Text { get; set; }

	public int ZIndex { get; set; }
}
