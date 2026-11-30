using System.ComponentModel;
using System.Windows.Markup;
using SunEyeVision.SourceCommon.Controls;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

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
