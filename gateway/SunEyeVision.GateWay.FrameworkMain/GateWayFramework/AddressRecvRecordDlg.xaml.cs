using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.Wpf.Controls;

namespace GateWayFramework;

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
