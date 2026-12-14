using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.PlatformSDKCS;

namespace ImageCollectHikModuControl;

public partial class EnumerationLxControl : UserControl, IComponentConnector
{
	public EnumerationLxControl()
	{
		InitializeComponent();
		myUserControl.Loaded += EnumerationLxControl_Loaded;
	}

	private void EnumerationLxControl_Loaded(object sender, RoutedEventArgs e)
	{
		if (DataContext is EnumerationLx)
		{
			ServerSDKManager.serverSDKManager.mSolutionManager.OnReportDataToSev += (DataContext as EnumerationLx).ServerManager_OnReportDataToSev;
		}
	}

	private void EnumerationLxControl_Unloaded(object sender, RoutedEventArgs e)
	{
		if (DataContext is EnumerationLx)
		{
			ServerSDKManager.serverSDKManager.mSolutionManager.OnReportDataToSev -= (DataContext as EnumerationLx).ServerManager_OnReportDataToSev;
		}
	}
}
