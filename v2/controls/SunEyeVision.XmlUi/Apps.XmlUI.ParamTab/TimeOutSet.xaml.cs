using System.ComponentModel;
using System.Windows;
using System.Windows.Markup;
using SunEyeVision.Log;
using SunEyeVision.Controls;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.XmlUi.ParamTab;

public partial class TimeOutSet : BaseWindow, INotifyPropertyChanged, IComponentConnector
{
	private uint ProcessID = 0u;

	public new event PropertyChangedEventHandler PropertyChanged;

	public TimeOutSet(uint processID)
	{
		InitializeComponent();
		ProcessID = processID;
		Loaded += TimeOutSet_Loaded;
	}

	protected new virtual void OnPropertyChanged(string proName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(proName));
		}
	}

	private void TimeOutSet_Loaded(object sender, RoutedEventArgs e)
	{
		try
		{
			uint num = 0u;
			try
			{
				num = ServerSDKManager.serverSDKManager.mProcessManager.GetProcedureWaitTime(ProcessID);
				timeSpan.StartValue = num;
			}
			catch
			{
				SevMessageBox.Show("Lang_SetCnfg", "Lang_GetParamError", MessageIcons.Error, isTranslate: true);
			}
		}
		catch
		{
			timeSpan.StartValue = 100.0;
			Close();
		}
	}

	private void ButtonApply_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			ServerSDKManager.serverSDKManager.mProcessManager.SetProcedureWaitTime(ProcessID, (uint)timeSpan.StartValue);
			DialogResult = true;
		}
		catch (SevCoreException ex)
		{
			string text = "IMVS_GetProcContinousRunInterval Failed!：" + ex.errorCode + ",:" + ex.errorMessage;
			LogHelper.objLog.Error(text);
			SevMessageBox.Show(text, MessageIcons.Error);
			DialogResult = false;
		}
	}

	private void ButtonClose_Click(object sender, RoutedEventArgs e)
	{
		Close();
	}
}
