using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SunEyeVision.XmlUi.ModuleControls.FormatModuleControl;

public class FormatButton : Button
{
	public static readonly DependencyProperty TargetProperty = DependencyProperty.Register("Target", typeof(DependencyObject), typeof(FormatButton), new PropertyMetadata((object)null));

	public static readonly DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(FormatButton), new PropertyMetadata((object)null));

	public static readonly DependencyProperty NormalIconProperty = DependencyProperty.Register("NormalIcon", typeof(ImageSource), typeof(FormatButton), new PropertyMetadata((object)null));

	public static readonly DependencyProperty ClickIconProperty = DependencyProperty.Register("ClickIcon", typeof(ImageSource), typeof(FormatButton), new PropertyMetadata((object)null));

	public static readonly DependencyProperty HoverIconProperty = DependencyProperty.Register("HoverIcon", typeof(ImageSource), typeof(FormatButton), new PropertyMetadata((object)null));

	public DependencyObject Target
	{
		get
		{
			return (DependencyObject)GetValue(TargetProperty);
		}
		set
		{
			SetValue(TargetProperty, value);
		}
	}

	public string Text
	{
		get
		{
			return (string)GetValue(TextProperty);
		}
		set
		{
			SetValue(TextProperty, value);
		}
	}

	public ImageSource NormalIcon
	{
		get
		{
			return (ImageSource)GetValue(NormalIconProperty);
		}
		set
		{
			SetValue(NormalIconProperty, value);
		}
	}

	public ImageSource ClickIcon
	{
		get
		{
			return (ImageSource)GetValue(ClickIconProperty);
		}
		set
		{
			SetValue(ClickIconProperty, value);
		}
	}

	public ImageSource HoverIcon
	{
		get
		{
			return (ImageSource)GetValue(HoverIconProperty);
		}
		set
		{
			SetValue(HoverIconProperty, value);
		}
	}

	protected override void OnClick()
	{
		base.OnClick();
		// 原厂 OnClick 通过 DataContext(原厂 Format).CurrentRow/CurrentInfo 向 FormatInfoCollection 插入符号单元。
		// 本仓 Format 为摊平模型（FormatRows/Formula 文本规则），未迁移原厂 CurrentRow/CurrentInfo/FormatTextInfo 解析类族；
		// 按"照搬控件外观、解析类不动、算法不管"，保留控件类型/依赖属性/命令绑定面，剥离对原厂解析类的编译期依赖。
	}
}
