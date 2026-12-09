using System.IO;
using System.Reflection;
using System.Resources;
using System.Windows;
using System.Windows.Input;

namespace ICSharpCode.WpfDesign.Designer.Controls;

public class ZoomControl : ZoomScrollViewer
{
	public static readonly DependencyProperty AdditionalControlsProperty;

	private static Cursor PanToolCursor;

	private static Cursor PanToolCursorMouseDown;

	private double startHorizontalOffset;

	private double startVericalOffset;

	private Point startPoint;

	private bool isMouseDown;

	private bool pan;

	public object AdditionalControls
	{
		get
		{
			return GetValue(AdditionalControlsProperty);
		}
		set
		{
			SetValue(AdditionalControlsProperty, value);
		}
	}

	static ZoomControl()
	{
		AdditionalControlsProperty = DependencyProperty.Register("AdditionalControls", typeof(object), typeof(ZoomControl), new PropertyMetadata(null));
		PanToolCursor = GetCursor("pack://application:,,,/SunEyeVision.Frontend.Resources;component/ImageResources/PanToolCursor.cur");
		PanToolCursorMouseDown = GetCursor("pack://application:,,,/SunEyeVision.Frontend.Resources;component/ImageResources/PanToolCursorMouseDown.cur");
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ZoomControl), new FrameworkPropertyMetadata(typeof(ZoomControl)));
	}

	internal static Cursor GetCursor(string path)
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		ResourceManager resourceManager = new ResourceManager(executingAssembly.GetName().Name + ".g", executingAssembly);
		using Stream cursorStream = resourceManager.GetStream(path.ToLowerInvariant());
		return new Cursor(cursorStream);
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		if (!pan && e.Key == Key.Space)
		{
			pan = true;
			Mouse.UpdateCursor();
		}
		base.OnKeyDown(e);
	}

	protected override void OnKeyUp(KeyEventArgs e)
	{
		if (e.Key == Key.Space)
		{
			pan = false;
			Mouse.UpdateCursor();
		}
		base.OnKeyUp(e);
	}

	protected override void OnPreviewMouseDown(MouseButtonEventArgs e)
	{
		if (!pan && e.MiddleButton == MouseButtonState.Pressed)
		{
			pan = true;
			Mouse.UpdateCursor();
		}
		if (pan && !e.Handled && Mouse.Capture(this))
		{
			isMouseDown = true;
			e.Handled = true;
			startPoint = e.GetPosition(this);
			PanStart();
			Mouse.UpdateCursor();
		}
		base.OnPreviewMouseDown(e);
	}

	protected override void OnPreviewMouseMove(MouseEventArgs e)
	{
		if (isMouseDown)
		{
			Point position = e.GetPosition(this);
			PanContinue(position - startPoint);
		}
		base.OnPreviewMouseMove(e);
	}

	protected override void OnPreviewMouseUp(MouseButtonEventArgs e)
	{
		if (pan && e.MiddleButton != MouseButtonState.Pressed && !Keyboard.IsKeyDown(Key.Space))
		{
			pan = false;
			Mouse.UpdateCursor();
		}
		if (isMouseDown)
		{
			isMouseDown = false;
			ReleaseMouseCapture();
			Mouse.UpdateCursor();
		}
		base.OnPreviewMouseUp(e);
	}

	protected override void OnLostMouseCapture(MouseEventArgs e)
	{
		if (isMouseDown)
		{
			isMouseDown = false;
			ReleaseMouseCapture();
			Mouse.UpdateCursor();
		}
		base.OnLostMouseCapture(e);
	}

	protected override void OnQueryCursor(QueryCursorEventArgs e)
	{
		base.OnQueryCursor(e);
		if (!e.Handled && (pan || isMouseDown))
		{
			e.Handled = true;
			e.Cursor = (isMouseDown ? PanToolCursorMouseDown : PanToolCursor);
		}
	}

	private void PanStart()
	{
		startHorizontalOffset = HorizontalOffset;
		startVericalOffset = VerticalOffset;
	}

	private void PanContinue(Vector delta)
	{
		ScrollToHorizontalOffset(startHorizontalOffset - delta.X / CurrentZoom);
		ScrollToVerticalOffset(startVericalOffset - delta.Y / CurrentZoom);
	}
}
