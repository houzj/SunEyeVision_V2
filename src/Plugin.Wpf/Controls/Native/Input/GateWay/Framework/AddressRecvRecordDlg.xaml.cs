using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.SourceCommon.Controls;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public partial class AddressRecvRecordDlg : BaseWindow, IComponentConnector
{
	public AddressRecvRecordDlg()
	{
		InitializeComponent();
	}

	private void tbxReceiveData_TextChanged(object sender, TextChangedEventArgs e)
	{
		tbxRecvData.ScrollToEnd();
	}
}
