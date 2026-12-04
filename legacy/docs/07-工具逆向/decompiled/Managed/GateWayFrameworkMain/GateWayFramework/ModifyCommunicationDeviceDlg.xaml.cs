using System.Windows.Input;
using System.Windows.Markup;
using HikVision.Controls;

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
