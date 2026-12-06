using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shell;

namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// A custom control that imitates the properties of <see cref="T:System.Windows.Window" />, but is not a top-level control.
/// </summary>
public class WindowClone : ContentControl
{
	private Window owner;

	private WindowStartupLocation windowStartupLocation;

	/// <summary>
	/// This property has no effect. (for compatibility with <see cref="T:System.Windows.Window" /> only).
	/// </summary>
	public bool AllowsTransparency
	{
		get
		{
			return (bool)GetValue(Window.AllowsTransparencyProperty);
		}
		set
		{
			SetValue(Window.AllowsTransparencyProperty, SharedInstances.Box(value));
		}
	}

	/// <summary>
	/// This property has no effect. (for compatibility with <see cref="T:System.Windows.Window" /> only).
	/// </summary>
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[TypeConverter(typeof(DialogResultConverter))]
	public bool? DialogResult
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public ImageSource Icon
	{
		get
		{
			return (ImageSource)GetValue(Window.IconProperty);
		}
		set
		{
			SetValue(Window.IconProperty, value);
		}
	}

	/// <summary>
	/// This property has no effect. (for compatibility with <see cref="T:System.Windows.Window" /> only).
	/// </summary>
	[TypeConverter(typeof(LengthConverter))]
	public double Left
	{
		get
		{
			return (double)GetValue(Window.LeftProperty);
		}
		set
		{
			SetValue(Window.LeftProperty, value);
		}
	}

	/// <summary>
	/// This property has no effect. (for compatibility with <see cref="T:System.Windows.Window" /> only).
	/// </summary>
	public Window Owner
	{
		get
		{
			return owner;
		}
		set
		{
			owner = value;
		}
	}

	/// <summary>
	/// Gets or sets the resize mode.
	/// </summary>
	public ResizeMode ResizeMode
	{
		get
		{
			return (ResizeMode)GetValue(Window.ResizeModeProperty);
		}
		set
		{
			SetValue(Window.ResizeModeProperty, value);
		}
	}

	/// <summary>
	/// This property has no effect. (for compatibility with <see cref="T:System.Windows.Window" /> only).
	/// </summary>
	public bool ShowActivated
	{
		get
		{
			return (bool)GetValue(Window.ShowActivatedProperty);
		}
		set
		{
			SetValue(Window.ShowActivatedProperty, value);
		}
	}

	/// <summary>
	/// This property has no effect. (for compatibility with <see cref="T:System.Windows.Window" /> only).
	/// </summary>
	public bool ShowInTaskbar
	{
		get
		{
			return (bool)GetValue(Window.ShowInTaskbarProperty);
		}
		set
		{
			SetValue(Window.ShowInTaskbarProperty, SharedInstances.Box(value));
		}
	}

	/// <summary>
	/// Gets or sets a value that specifies whether a window will automatically size itself to fit the size of its content.
	/// </summary>
	public SizeToContent SizeToContent
	{
		get
		{
			return (SizeToContent)GetValue(Window.SizeToContentProperty);
		}
		set
		{
			SetValue(Window.SizeToContentProperty, value);
		}
	}

	/// <summary>
	/// This property has no effect. (for compatibility with <see cref="T:System.Windows.Window" /> only).
	/// </summary>
	public TaskbarItemInfo TaskbarItemInfo
	{
		get
		{
			return (TaskbarItemInfo)GetValue(Window.TaskbarItemInfoProperty);
		}
		set
		{
			SetValue(Window.TaskbarItemInfoProperty, value);
		}
	}

	/// <summary>
	/// The title to display in the Window's title bar.
	/// </summary>
	public string Title
	{
		get
		{
			return (string)GetValue(Window.TitleProperty);
		}
		set
		{
			SetValue(Window.TitleProperty, value);
		}
	}

	/// <summary>
	/// This property has no effect. (for compatibility with <see cref="T:System.Windows.Window" /> only).
	/// </summary>
	[TypeConverter(typeof(LengthConverter))]
	public double Top
	{
		get
		{
			return (double)GetValue(Window.TopProperty);
		}
		set
		{
			SetValue(Window.TopProperty, value);
		}
	}

	/// <summary>
	/// This property has no effect. (for compatibility with <see cref="T:System.Windows.Window" /> only).
	/// </summary>
	public bool Topmost
	{
		get
		{
			return (bool)GetValue(Window.TopmostProperty);
		}
		set
		{
			SetValue(Window.TopmostProperty, SharedInstances.Box(value));
		}
	}

	/// <summary>
	/// This property has no effect. (for compatibility with <see cref="T:System.Windows.Window" /> only).
	/// </summary>
	public WindowStartupLocation WindowStartupLocation
	{
		get
		{
			return windowStartupLocation;
		}
		set
		{
			windowStartupLocation = value;
		}
	}

	/// <summary>
	/// This property has no effect. (for compatibility with <see cref="T:System.Windows.Window" /> only).
	/// </summary>
	public WindowState WindowState
	{
		get
		{
			return (WindowState)GetValue(Window.WindowStateProperty);
		}
		set
		{
			SetValue(Window.WindowStateProperty, value);
		}
	}

	/// <summary>
	/// This property has no effect. (for compatibility with <see cref="T:System.Windows.Window" /> only).
	/// </summary>
	public WindowStyle WindowStyle
	{
		get
		{
			return (WindowStyle)GetValue(Window.WindowStyleProperty);
		}
		set
		{
			SetValue(Window.WindowStyleProperty, value);
		}
	}

	/// <summary>
	/// This event is never raised. (for compatibility with <see cref="T:System.Windows.Window" /> only).
	/// </summary>
	public event EventHandler Activated
	{
		add
		{
		}
		remove
		{
		}
	}

	/// <summary>
	/// This event is never raised. (for compatibility with <see cref="T:System.Windows.Window" /> only).
	/// </summary>
	public event EventHandler Closed
	{
		add
		{
		}
		remove
		{
		}
	}

	/// <summary>
	/// This event is never raised. (for compatibility with <see cref="T:System.Windows.Window" /> only).
	/// </summary>
	public event EventHandler Closing
	{
		add
		{
		}
		remove
		{
		}
	}

	/// <summary>
	/// This event is never raised. (for compatibility with <see cref="T:System.Windows.Window" /> only).
	/// </summary>
	public event EventHandler ContentRendered
	{
		add
		{
		}
		remove
		{
		}
	}

	/// <summary>
	/// This event is never raised. (for compatibility with <see cref="T:System.Windows.Window" /> only).
	/// </summary>
	public event EventHandler Deactivated
	{
		add
		{
		}
		remove
		{
		}
	}

	/// <summary>
	/// This event is never raised. (for compatibility with <see cref="T:System.Windows.Window" /> only).
	/// </summary>
	public event EventHandler LocationChanged
	{
		add
		{
		}
		remove
		{
		}
	}

	/// <summary>
	/// This event is never raised. (for compatibility with <see cref="T:System.Windows.Window" /> only).
	/// </summary>
	public event EventHandler SourceInitialized
	{
		add
		{
		}
		remove
		{
		}
	}

	/// <summary>
	/// This event is never raised. (for compatibility with <see cref="T:System.Windows.Window" /> only).
	/// </summary>
	public event EventHandler StateChanged
	{
		add
		{
		}
		remove
		{
		}
	}

	static WindowClone()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(WindowClone), new FrameworkPropertyMetadata(typeof(WindowClone)));
		Control.IsTabStopProperty.OverrideMetadata(typeof(WindowClone), new FrameworkPropertyMetadata(SharedInstances.BoxedFalse));
		KeyboardNavigation.DirectionalNavigationProperty.OverrideMetadata(typeof(WindowClone), new FrameworkPropertyMetadata(SharedInstances<KeyboardNavigationMode>.Box(KeyboardNavigationMode.Cycle)));
		KeyboardNavigation.TabNavigationProperty.OverrideMetadata(typeof(WindowClone), new FrameworkPropertyMetadata(SharedInstances<KeyboardNavigationMode>.Box(KeyboardNavigationMode.Cycle)));
		KeyboardNavigation.ControlTabNavigationProperty.OverrideMetadata(typeof(WindowClone), new FrameworkPropertyMetadata(SharedInstances<KeyboardNavigationMode>.Box(KeyboardNavigationMode.Cycle)));
		FocusManager.IsFocusScopeProperty.OverrideMetadata(typeof(WindowClone), new FrameworkPropertyMetadata(SharedInstances.BoxedTrue));
	}
}
