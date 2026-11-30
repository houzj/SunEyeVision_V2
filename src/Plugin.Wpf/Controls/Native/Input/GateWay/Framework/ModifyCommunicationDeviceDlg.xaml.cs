using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.SourceCommon.Controls;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public partial class ModifyCommunicationDeviceDlg : BaseWindow, IComponentConnector
{
	public ModifyCommunicationDeviceDlg()
	{
		InitializeComponent();
	}

	private void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
	}
}
