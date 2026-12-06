using System;
using System.Windows;
using System.Windows.Markup;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.Controls;
using SunEyeVision.Controls.Utility;
using SunEyeVision.Core;
using SunEyeVision.Utility;
using SunEyeVision.Utility.SingleInstance;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Controls.Wpf.CalibGuide;

namespace SunEyeVision.CalibGuide;

public partial class TypeSelectWindow : BaseWindow, IComponentConnector
{
	private DelegateCommand _openHelpCommand;

	private CalibrationType _SelectedType = CalibrationType.Static;

	public const string LANG_CHINESE = "zh-cn";

	public DelegateCommand OpenHelpCommand
	{
		get
		{
			if (_openHelpCommand == null)
			{
				_openHelpCommand = new DelegateCommand(ExecuteOpenHelp);
			}
			return _openHelpCommand;
		}
	}

	public CalibrationType SelectedType
	{
		get
		{
			return _SelectedType;
		}
		set
		{
			if (_SelectedType != value)
			{
				_SelectedType = value;
				OnPropertyChanged("SelectedType");
			}
		}
	}

	private void ExecuteOpenHelp()
	{
		string toolItemInfoPath = $"{CurrentPathHelper.Instance.GetCurrentPath()}\\\\Resources\\CalibGuide\\ToolItemInfo.xml";
		HelpDocumentUtil.OpenHelpDocument(toolItemInfoPath);
	}

	public TypeSelectWindow()
	{
		InitializeComponent();
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		LogHelper.objLog.Info("Create calibration guide procedure start.");
		Close();
		string text = Environment.CurrentDirectory + "\\CalibGuideSample\\";
		switch (SelectedType)
		{
		case CalibrationType.Dynamic:
			try
			{
				if (AppLocalizationService.GetLangParm() == "zh-cn")
				{
					LogHelper.objLog.Info(string.Format("Want to load file,file name:{0}.", text + "dynamic.prc"));
					((ISevSolution)SevSolution.Instance)?.LoadProcedure(text + "dynamic.prc", (string)null, (object)new CalibrationGuideData
					{
						CalibrationType = 1,
						NeedGetAllModulesCallBack = true
					});
				}
				else
				{
					LogHelper.objLog.Info(string.Format("Want to load file,file name:{0}.", text + "dynamic_en.prc"));
					((ISevSolution)SevSolution.Instance)?.LoadProcedure(text + "dynamic_en.prc", (string)null, (object)new CalibrationGuideData
					{
						CalibrationType = 1,
						NeedGetAllModulesCallBack = true
					});
				}
			}
			catch (Exception ex3)
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("Add Process Err"));
				LogHelper.objLog.Error($"Load procedure error:{ex3.Message}");
				return;
			}
			break;
		case CalibrationType.Static:
			try
			{
				if (AppLocalizationService.GetLangParm() == "zh-cn")
				{
					LogHelper.objLog.Info(string.Format("Want to load file,file name:{0}.", text + "static.prc"));
					((ISevSolution)SevSolution.Instance)?.LoadProcedure(text + "static.prc", (string)null, (object)new CalibrationGuideData
					{
						CalibrationType = 0,
						NeedGetAllModulesCallBack = true
					});
				}
				else
				{
					LogHelper.objLog.Info(string.Format("Want to load file,file name:{0}.", text + "static_en.prc"));
					((ISevSolution)SevSolution.Instance)?.LoadProcedure(text + "static_en.prc", (string)null, (object)new CalibrationGuideData
					{
						CalibrationType = 0,
						NeedGetAllModulesCallBack = true
					});
				}
			}
			catch (Exception ex2)
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("Add Process Err"));
				LogHelper.objLog.Error($"Load procedure error:{ex2.Message}");
				return;
			}
			break;
		case CalibrationType.Reflect:
			try
			{
				if (AppLocalizationService.GetLangParm() == "zh-cn")
				{
					LogHelper.objLog.Info(string.Format("Want to load file,file name:{0}.", text + "reflect.prc"));
					((ISevSolution)SevSolution.Instance)?.LoadProcedure(text + "reflect.prc", (string)null, (object)new CalibrationGuideData
					{
						CalibrationType = 2,
						NeedGetAllModulesCallBack = true,
						CalibrationWay = 2
					});
				}
				else
				{
					LogHelper.objLog.Info(string.Format("Want to load file,file name:{0}.", text + "reflect_en.prc"));
					((ISevSolution)SevSolution.Instance)?.LoadProcedure(text + "reflect_en.prc", (string)null, (object)new CalibrationGuideData
					{
						CalibrationType = 2,
						NeedGetAllModulesCallBack = true,
						CalibrationWay = 2
					});
				}
			}
			catch (Exception ex)
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("Add Process Err"));
				LogHelper.objLog.Error($"Load procedure error:{ex.Message}");
				return;
			}
			break;
		default:
			LogHelper.objLog.Info($"Set error type:{SelectedType}");
			break;
		}
		LogHelper.objLog.Info("Create calibration guide procedure end.");
	}
}
