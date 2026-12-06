using System.Windows;
using SunEyeVision.FrontendUI.Wpf.Helper;

namespace SunEyeVision.FrontendUI.Wpf.Controls;

public class Root : RootControl
{
	public static readonly DependencyProperty IsParamsEditStateProperty = DependencyProperty.Register("IsParamsEditState", typeof(bool), typeof(Root), new PropertyMetadata(true));

	public static readonly DependencyProperty TitleProperty = DependencyProperty.Register("Title", typeof(string), typeof(Root), new PropertyMetadata((object)null));

	public static readonly DependencyProperty ShowTitleProperty = DependencyProperty.Register("ShowTitle", typeof(bool), typeof(Root), new PropertyMetadata(false));

	public static readonly DependencyProperty FrontendTopmostAbleProperty = DependencyProperty.Register("FrontendTopmostAble", typeof(bool), typeof(Root), new PropertyMetadata(false));

	public static readonly DependencyProperty FrontendWindowMoveAbleProperty = DependencyProperty.Register("FrontendWindowMoveAble", typeof(bool), typeof(Root), new PropertyMetadata(false));

	public static readonly DependencyProperty HideTaskBarEnableProperty = DependencyProperty.Register("HideTaskBarEnable", typeof(bool), typeof(Root), new PropertyMetadata(false));

	public bool IsParamsEditState
	{
		get
		{
			return (bool)GetValue(IsParamsEditStateProperty);
		}
		set
		{
			SetValue(IsParamsEditStateProperty, value);
		}
	}

	public string Title
	{
		get
		{
			return (string)GetValue(TitleProperty);
		}
		set
		{
			SetValue(TitleProperty, value);
		}
	}

	public bool ShowTitle
	{
		get
		{
			return (bool)GetValue(ShowTitleProperty);
		}
		set
		{
			SetValue(ShowTitleProperty, value);
		}
	}

	public bool FrontendTopmostAble
	{
		get
		{
			return (bool)GetValue(FrontendTopmostAbleProperty);
		}
		set
		{
			SetValue(FrontendTopmostAbleProperty, value);
		}
	}

	public bool FrontendWindowMoveAble
	{
		get
		{
			return (bool)GetValue(FrontendWindowMoveAbleProperty);
		}
		set
		{
			SetValue(FrontendWindowMoveAbleProperty, value);
		}
	}

	public bool HideTaskBarEnable
	{
		get
		{
			return (bool)GetValue(HideTaskBarEnableProperty);
		}
		set
		{
			SetValue(HideTaskBarEnableProperty, value);
		}
	}

	public Root()
	{
		_propertyFilters = new string[7] { "Size", "Background", "Title", "HeaderBrush", "FrontendTopmostAble", "FrontendWindowMoveAble", "HideTaskBarEnable" };
		Loaded += (object s, RoutedEventArgs e) =>
		{
			if (Title == null)
			{
				Title = ResourceBinding.FindResoure("Lang_RunSet");
			}
		};
	}

	internal static Root Genarate()
	{
		return FrontendWindow.ParseXaml() as Root;
	}

	internal void AutoChangeSizeForSDKMode(Size oldsize, Size newsize)
	{
		AutoChangeSize(oldsize, newsize);
	}
}
