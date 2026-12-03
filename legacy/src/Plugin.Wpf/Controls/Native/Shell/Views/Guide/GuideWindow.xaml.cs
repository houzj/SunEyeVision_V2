using SunEyeVision.Plugin.Wpf.Native.Shell;
using ConfigurationHelper = SunEyeVision.SourceCommon.Utility.ConfigurationHelper;
using BaseWindow = SunEyeVision.Plugin.Wpf.Controls.Foundation.BaseWindow;
using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using SunEyeVision.SourceCommon.GateWay.Localization;
using SunEyeVision.Plugin.Wpf.Native.Shell.ApplicationData;
using SunEyeVision.Plugin.Wpf.Controls.Foundation;
using SunEyeVision.SourceCommon.Utility;

namespace SunEyeVision.Plugin.Wpf.Native.Shell.Views.Guide;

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
		// 版本单一真源（rule-022）：不再取语言包里的 Lang_version（那是原厂版本号），走宿主注册的版本提供者。
		titleVersion.Text = NativeShellBootstrap.GetVersionText();
		Loaded += GuideWindow_Loaded;
		AppData appData = AppDataFactory.Instance();
		if (appData.IsUseCustomName)
		{
			LearnStr = AppLocalizationService.GetLang("Learn use") + appData.CustomName.ToUpper();
		}
		else
		{
			LearnStr = AppLocalizationService.GetLang("Learn use") + "VISIONMASTER";
		}

		// 品牌接缝：logo 走自研资源（XAML 用 DynamicResource SunEyeVision.BrandLogo），不再读原厂 Resources 下的 png。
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

	/// <summary>是否以模态方式打开（<see cref="ShowDialog"/>）；非模态时不得设置 <c>DialogResult</c>，
	/// 否则 WPF 抛 “只能在创建 Window 并且作为对话框显示之后才能设置 DialogResult” 并终止进程。</summary>
	private bool _shownModal;

	/// <summary>以模态方式打开（原厂 <c>Program.WecPage</c> 的语义：返回值即 DialogResult）。</summary>
	public new bool? ShowDialog()
	{
		_shownModal = true;
		try
		{
			return base.ShowDialog();
		}
		finally
		{
			_shownModal = false;
		}
	}

	private void Close_OnClick(object sender, RoutedEventArgs e)
	{
		if (_shownModal)
		{
			DialogResult = true;
		}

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
