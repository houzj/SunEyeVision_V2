using System.Windows.Input;
using System.Windows.Markup;
using HikVision.Controls;

namespace GateWayFramework;

public partial class ModifyEventDlg : BaseWindow, IComponentConnector
{
	public ModifyEventDlg()
	{
		InitializeComponent();
	}

	private void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
	}
}
