using DelegateCommand = SunEyeVision.SourceCommon.Mvvm.Commands.DelegateCommand;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Windows.Input;
using SunEyeVision.SourceCommon.Data;
using SunEyeVision.SourceCommon.Log;
using SunEyeVision.SourceCommon.Xml;
using SunEyeVision.SourceCommon.Mvvm.Commands;
using SunEyeVision.SourceCommon.Utility.SingleInstance;

namespace SunEyeVision.Plugin.Wpf.Native.Shell.ControlsData;

public class GlobalToolDataItem : ItemData
{
	private string resourcePath = CurrentPathHelper.Instance.GetCurrentPath() + "\\";

	public bool isDisplayInMenu = true;

	public bool isShowSeparator;

	public string imageEnablePath;

	public string imageDisablePath;

	public bool isShowExternal;

	public GroupItemInfo toolGroupItemInfo;

	public string dynamicGetItemsMethodName;

	public string methodName;

	private DelegateCommand itemClickCommand = null;

	public override IList Items
	{
		get
		{
			if (string.IsNullOrEmpty(dynamicGetItemsMethodName))
			{
				return items;
			}
			Type type = GetType();
			try
			{
				MethodInfo method = type.GetMethod(dynamicGetItemsMethodName);
				items = method.Invoke(this, null) as List<ItemData>;
				return items;
			}
			catch (Exception)
			{
				return null;
			}
		}
	}

	public bool IsDisplayInMenu
	{
		get
		{
			return isDisplayInMenu;
		}
		set
		{
			if (isDisplayInMenu != value)
			{
				isDisplayInMenu = value;
				OnPropertyChanged("IsDisplayInMenu");
			}
		}
	}

	public bool IsShowSeparator
	{
		get
		{
			return isShowSeparator;
		}
		set
		{
			if (isShowSeparator != value)
			{
				isShowSeparator = value;
				OnPropertyChanged("IsShowSeparator");
			}
		}
	}

	public string ImageEnablePath => resourcePath + imageEnablePath;

	public string ImageDisablePath => resourcePath + imageDisablePath;

	public bool IsShowExternal => isShowExternal;

	public GroupItemInfo ToolGroupItemInfo => toolGroupItemInfo;

	public string DynamicGetItemsMethodName => dynamicGetItemsMethodName;

	public string MethodName => methodName;

	public ICommand ItemClickCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			DelegateCommand val = itemClickCommand;
			if (val == null)
			{
				DelegateCommand val2 = new DelegateCommand((Action)ItemClickCommandExecute);
				DelegateCommand val3 = val2;
				itemClickCommand = val2;
				val = val3;
			}
			return (ICommand)val;
		}
	}

	public event Action<string> FunctionExecuteEvent = null;

	private void ItemClickCommandExecute()
	{
		if (IsEnabled && MethodName != null)
		{
			ExcuteMethodByName(MethodName);
		}
	}

	protected void ExcuteMethodByName(string methodName)
	{
		Type type = GetType();
		try
		{
			type.GetMethod(methodName)?.Invoke(this, null);
		}
		catch (Exception)
		{
		}
	}

	public void LoadXmlExtern(string path)
	{
		string text = BaseNode.defaultNameSpace;
		BaseNode.defaultNameSpace = "VMControls.Data";
		loadXml(path);
		BaseNode.defaultNameSpace = text;
	}

	private void ExecuteFcuntion(string funcName)
	{
		try
		{
			FunctionExecuteEvent?.Invoke(funcName);
		}
		catch (Exception ex)
		{
			LogHelper.Error("function " + funcName + " execute error:" + ex.ToString());
		}
	}

	public void CommSet()
	{
		ExecuteFcuntion("GlobalCommSet");
	}

	public void LightSet()
	{
		ExecuteFcuntion("GlobalLightSet");
	}

	public void CameraSet()
	{
		ExecuteFcuntion("GlobalCameraSet");
	}

	public void GlobalVariable()
	{
		ExecuteFcuntion("GlobalVariableSet");
	}

	public void GlobalScript()
	{
		ExecuteFcuntion("GlobalScriptSet");
	}

	public void GlobalTrigger()
	{
		ExecuteFcuntion("GlobalTriggerSet");
	}

	public void SaveSolution()
	{
		ExecuteFcuntion("SaveSolution");
	}

	public void SaveAsSolution()
	{
		ExecuteFcuntion("SaveAsSolution");
	}

	public void OpenSolution()
	{
		ExecuteFcuntion("OpenSolution");
	}

	public void EditFrontendUI()
	{
		ExecuteFcuntion("EditFrontendUI");
	}

	public void ComprehensiveConfig()
	{
		ExecuteFcuntion("ComprehensiveConfig");
	}
}
