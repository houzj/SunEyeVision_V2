using System.Windows.Input;

namespace ICSharpCode.WpfDesign.UIExtensions;

public class MouseHorizontalWheelEventArgs : MouseEventArgs
{
	public int HorizontalDelta { get; private set; }

	public MouseHorizontalWheelEventArgs(MouseDevice mouse, int timestamp, int horizontalDelta)
		: base(mouse, timestamp)
	{
		HorizontalDelta = horizontalDelta;
	}
}
