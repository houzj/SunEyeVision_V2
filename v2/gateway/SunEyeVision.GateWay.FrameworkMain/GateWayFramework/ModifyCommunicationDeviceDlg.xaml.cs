using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.Wpf.Controls;

namespace GateWayFramework;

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
