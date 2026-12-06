using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using SunEyeVision.Localization;
using SunEyeVision.AppData;
using SunEyeVision.Controls;
using SunEyeVision.Identity;
using SunEyeVision.Utility;

namespace SunEyeVision.HostShell.AppMainWindow;

public partial class GuideWindow : BaseWindow, IComponentConnector
{
	private string _LearnStr;

	public static readonly DependencyProperty RecentlySolutionsProperty = DependencyProperty.Register("RecentlySolutions", typeof(IList), typeof(GuideWindow), new PropertyMetadata(null));

	public static readonly DependencyProperty OpenSolutionCommandProperty = DependencyProperty.Register("OpenSolutionCommand", typeof(ICommand), typeof(GuideWindow), new PropertyMetadata(null));

	public string LearnStr
	{
		get
		{
			return _LearnStr;
		}
		set
		{
			if (_LearnStr != value)
			{
				_LearnStr = value;
				OnPropertyChanged("LearnStr");
			}
		}
	}

	public IList RecentlySolutions
	{
		get
		{
			return (IList)GetValue(RecentlySolutionsProperty);
		}
		set
		{
			SetValue(RecentlySolutionsProperty, value);
		}
	}

	public ICommand OpenSolutionCommand
	{
		get
		{
			return (ICommand)GetValue(OpenSolutionCommandProperty);
		}
		set
		{
			SetValue(OpenSolutionCommandProperty, value);
		}
	}

	public GuideWindow()
	{
		InitializeComponent();
		// 界面版本号只认统一入口（rule-022）：原先绑 Lang_version，资源里是原厂的 "V4.4.0"，
		// 与产品真源不一致，且属硬编码版本字面量。
		titleVersion.Text = "V" + AppVersionInfo.DisplayVersion;
		Loaded += GuideWindow_Loaded;
		var appData = AppDataFactory.Instance();
		if (appData.IsUseCustomName)
		{
			LearnStr = AppLocalizationService.GetLang("Learn use") + appData.CustomName.ToUpper();
		}
		else
		{
			LearnStr = AppLocalizationService.GetLang("Learn use") + PlatformIdentity.ProductName.ToUpperInvariant();
		}
		if (appData.IsHideLogo)
		{
			titleLogo.Visibility = Visibility.Collapsed;
		}
		if (appData.IsHideGuideLine)
		{
			areaGuideLine.Visibility = Visibility.Collapsed;
		}
	}

	private void GuideWindow_Loaded(object sender, RoutedEventArgs e)
	{
		buttonShow.IsChecked = !GuideHelper.IsGuideWindowShow();
	}

	private void LocalHelp_OnClick(object sender, RoutedEventArgs e)
	{
		GuideHelper.GetHelp(local: true);
	}

	private void OnLineHelp_OnClick(object sender, RoutedEventArgs e)
	{
		GuideHelper.GetHelp(local: false);
	}

	private void Close_OnClick(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		Close();
	}

	private void DoNotShow_OnChecked(object sender, RoutedEventArgs e)
	{
		GuideHelper.SetGuideWindowOff();
	}

	private void DoNotShow_OnUnchecked(object sender, RoutedEventArgs e)
	{
		GuideHelper.SetGuideWindowOn();
	}

	private void GuideButton_OnClick(object sender, RoutedEventArgs e)
	{
		if (sender is GuideButton guideButton)
		{
			ConfigurationHelper.SaveConfig("ToolBoxType", guideButton.ToolBoxType.ToString());
		}
		Close();
	}

	private void Open_Demo(object sender, RoutedEventArgs e)
	{
		GuideHelper.OpenSolution(opendemo: true, out var filename);
		if (File.Exists(filename))
		{
			OpenSolutionCommand?.Execute(filename);
			Close();
		}
	}

	private void OpenFile_OnClick(object sender, RoutedEventArgs e)
	{
		OpenSolutionCommand?.Execute(null);
		Close();
	}

}
