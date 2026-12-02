using System;
using System.Windows.Input;
using SunEyeVision.GateWay.Data;
using SunEyeVision.GateWay.Server;
using Mvvm.Commands;

namespace GateWayFramework;

public class MainWindowData : NotifyPropertyChangedBase
{
	private static object syncObj = new object();

	private static volatile MainWindowData _MainWidowData = null;

	private TitleMenueItemData menuSource;

	private DelegateCommand _saveCommand;

	private DelegateCommand showSevCommand;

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

	public ICommand ShowSevCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			DelegateCommand val = showSevCommand;
			if (val == null)
			{
				DelegateCommand val2 = new DelegateCommand((Action)ShowSevCommandExecute);
				DelegateCommand val3 = val2;
				showSevCommand = val2;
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

	private void ShowSevCommandExecute()
	{
	}

	public void Dispose()
	{
		GatewaySdkManager.Instance.DeInt();
	}

	public int InitSdk(int nPort, string strIP, bool isSev)
	{
		return GatewaySdkManager.Instance.InitSDK(nPort, strIP, isSev);
	}

	public int DeInitSdk()
	{
		return GatewaySdkManager.Instance.DeInitSDK();
	}
}
