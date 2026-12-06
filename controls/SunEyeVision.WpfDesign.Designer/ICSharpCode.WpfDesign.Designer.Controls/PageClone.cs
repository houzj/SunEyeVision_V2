using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Navigation;

namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// Description of PageClone.
/// </summary>
[ContentProperty("Content")]
public class PageClone : FrameworkElement, IAddChild
{
	public static readonly DependencyProperty ContentProperty;

	private ContentPresenter content;

	protected override int VisualChildrenCount => 1;

	[Category("Appearance")]
	public Brush Background
	{
		get
		{
			return (Brush)GetValue(Page.BackgroundProperty);
		}
		set
		{
			SetValue(Page.BackgroundProperty, value);
		}
	}

	public object Content
	{
		get
		{
			VerifyAccess();
			return GetValue(ContentProperty);
		}
		set
		{
			VerifyAccess();
			SetValue(ContentProperty, value);
		}
	}

	[Bindable(true)]
	[Category("Appearance")]
	[Localizability(LocalizationCategory.Font, Modifiability = Modifiability.Unmodifiable)]
	public FontFamily FontFamily
	{
		get
		{
			return (FontFamily)GetValue(Page.FontFamilyProperty);
		}
		set
		{
			SetValue(Page.FontFamilyProperty, value);
		}
	}

	[Bindable(true)]
	[Category("Appearance")]
	[TypeConverter(typeof(FontSizeConverter))]
	[Localizability(LocalizationCategory.None)]
	public double FontSize
	{
		get
		{
			return (double)GetValue(Page.FontSizeProperty);
		}
		set
		{
			SetValue(Page.FontSizeProperty, value);
		}
	}

	[Bindable(true)]
	[Category("Appearance")]
	public Brush Foreground
	{
		get
		{
			return (Brush)GetValue(Page.ForegroundProperty);
		}
		set
		{
			SetValue(Page.ForegroundProperty, value);
		}
	}

	public bool KeepAlive
	{
		get
		{
			return JournalEntry.GetKeepAlive(this);
		}
		set
		{
			JournalEntry.SetKeepAlive(this, value);
		}
	}

	public NavigationService NavigationService => NavigationService.GetNavigationService(this);

	public ControlTemplate Template
	{
		get
		{
			return (ControlTemplate)GetValue(Page.TemplateProperty);
		}
		set
		{
			SetValue(Page.TemplateProperty, value);
		}
	}

	public bool ShowsNavigationUI { get; set; }

	public string Title
	{
		get
		{
			return (string)GetValue(Page.TitleProperty);
		}
		set
		{
			SetValue(Page.TitleProperty, value);
		}
	}

	public string WindowTitle
	{
		get
		{
			return Title;
		}
		set
		{
			Title = value;
		}
	}

	public double WindowWidth { get; set; }

	public double WindowHeight { get; set; }

	static PageClone()
	{
		ContentProperty = Page.ContentProperty.AddOwner(typeof(PageClone));
		Control.IsTabStopProperty.OverrideMetadata(typeof(PageClone), new FrameworkPropertyMetadata(SharedInstances.BoxedFalse));
		KeyboardNavigation.DirectionalNavigationProperty.OverrideMetadata(typeof(PageClone), new FrameworkPropertyMetadata(SharedInstances<KeyboardNavigationMode>.Box(KeyboardNavigationMode.Cycle)));
		KeyboardNavigation.TabNavigationProperty.OverrideMetadata(typeof(PageClone), new FrameworkPropertyMetadata(SharedInstances<KeyboardNavigationMode>.Box(KeyboardNavigationMode.Cycle)));
		KeyboardNavigation.ControlTabNavigationProperty.OverrideMetadata(typeof(PageClone), new FrameworkPropertyMetadata(SharedInstances<KeyboardNavigationMode>.Box(KeyboardNavigationMode.Cycle)));
		FocusManager.IsFocusScopeProperty.OverrideMetadata(typeof(PageClone), new FrameworkPropertyMetadata(SharedInstances.BoxedTrue));
	}

	public PageClone()
	{
		content = new ContentPresenter();
		content.SetBinding(ContentPresenter.ContentProperty, new Binding("Content")
		{
			Source = this
		});
		AddVisualChild(content);
	}

	protected override Visual GetVisualChild(int index)
	{
		if (index != 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		return content;
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		content.Arrange(new Rect(finalSize));
		return finalSize;
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		content.Measure(availableSize);
		return content.DesiredSize;
	}

	void IAddChild.AddChild(object value)
	{
		VerifyAccess();
		if (Content == null || value == null)
		{
			Content = value;
			return;
		}
		throw new InvalidOperationException();
	}

	void IAddChild.AddText(string text)
	{
		if (text == null)
		{
			return;
		}
		for (int i = 0; i < text.Length; i++)
		{
			if (!char.IsWhiteSpace(text[i]))
			{
				throw new ArgumentException();
			}
		}
	}
}
