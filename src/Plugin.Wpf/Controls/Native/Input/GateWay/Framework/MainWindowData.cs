using System;
using System.Windows.Input;
using SunEyeVision.SourceCommon.GateWay.Data;
using SunEyeVision.SourceCommon.GateWay.Server;
using SunEyeVision.SourceCommon.Mvvm.Commands;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public partial class MainWindowData : NotifyPropertyChangedBase
{
	private static object syncObj = new object();

	private static volatile MainWindowData _MainWidowData = null;

	private TitleMenueItemData menuSource;

	private DelegateCommand _saveCommand;

	private DelegateCommand showVMCommand;

	public static MainWindowData Instance => GetInstance();

	public TitleMenueItemData MenuSource
	{
		get
		{
			if (menuSource == null)
			{
				TitleMenueItemData titleMenueItemData = new TitleMenueItemData();
				string fileName = AppDomain.CurrentDomain.BaseDirectory + "\\MenuItems.xml";
				titleMenueItemData.loadXml(fileName);
				menuSource = titleMenueItemData;
				menuSource.LangPropertyChanged += Refresh;
			}
			return menuSource;
		}
	}

	public ICommand SaveCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			DelegateCommand val = _saveCommand;
			if (val == null)
			{
				DelegateCommand val2 = new DelegateCommand((Action)SaveCmdExecute);
				DelegateCommand val3 = val2;
				_saveCommand = val2;
				val = val3;
			}
			return (ICommand)val;
		}
	}

	public ICommand ShowVMCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			DelegateCommand val = showVMCommand;
			if (val == null)
			{
				DelegateCommand val2 = new DelegateCommand((Action)ShowVMCommandExecute);
				DelegateCommand val3 = val2;
				showVMCommand = val2;
				val = val3;
			}
			return (ICommand)val;
		}
	}

	private MainWindowData()
	{
	}

	public static MainWindowData GetInstance()
	{
		if (_MainWidowData == null)
		{
			lock (syncObj)
			{
				if (_MainWidowData == null)
				{
					_MainWidowData = new MainWindowData();
				}
			}
		}
		return _MainWidowData;
	}

	public void Refresh(object sender, EventArgs e)
	{
		menuSource.LangPropertyChanged -= Refresh;
		menuSource = null;
		OnPropertyChanged("MenuSource");
	}

	private void SaveCmdExecute()
	{
		if (menuSource != null)
		{
			menuSource.SaveConfigure();
		}
	}

	private void ShowVMCommandExecute()
	{
	}

	public void Dispose()
	{
		GatewaySdkManager.Instance.DeInt();
	}

	public int InitSdk(int nPort, string strIP, bool isVM)
	{
		return GatewaySdkManager.Instance.InitSDK(nPort, strIP, isVM);
	}

	public int DeInitSdk()
	{
		return GatewaySdkManager.Instance.DeInitSDK();
	}
}
