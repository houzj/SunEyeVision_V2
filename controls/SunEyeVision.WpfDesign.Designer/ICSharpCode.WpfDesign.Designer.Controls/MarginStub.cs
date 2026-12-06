using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// Display a stub indicating that the margin is not set.
/// </summary>
public class MarginStub : Control
{
	private MarginHandle marginHandle;

	/// <summary>
	/// Gets the margin handle using this stub.
	/// </summary>
	public MarginHandle Handle => marginHandle;

	static MarginStub()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(MarginStub), new FrameworkPropertyMetadata(typeof(MarginStub)));
	}

	public MarginStub(MarginHandle marginHandle)
	{
		this.marginHandle = marginHandle;
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonDown(e);
		marginHandle.DecideVisiblity(marginHandle.HandleLength);
	}

	protected override void OnMouseEnter(MouseEventArgs e)
	{
		base.OnMouseEnter(e);
		Cursor = Cursors.Hand;
	}

	protected override void OnMouseLeave(MouseEventArgs e)
	{
		base.OnMouseLeave(e);
		Cursor = Cursors.Arrow;
	}
}
