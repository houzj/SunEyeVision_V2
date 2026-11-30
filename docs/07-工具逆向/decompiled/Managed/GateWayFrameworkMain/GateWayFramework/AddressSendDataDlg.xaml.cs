using System.ComponentModel;
using System.Windows.Markup;
using HikVision.Controls;

namespace GateWayFramework;

public partial class AddressSendDataDlg : BaseWindow, IComponentConnector
{
	public AddressSendDataDlg()
	{
		InitializeComponent();
	}

	private void dlgSend_Closing(object sender, CancelEventArgs e)
	{
		SendDataAddress.CurrentWindows = null;
	}
}
