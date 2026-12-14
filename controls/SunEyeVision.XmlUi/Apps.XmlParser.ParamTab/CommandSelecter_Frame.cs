using System;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.Localization;
using SunEyeVision.Controls;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 帧平均"运行参数"命令选择器（原厂 IMVSFrameMeanModuControl 程序集
/// <c>Apps.XmlParser.ParamTab.CommandSelecter_Frame</c>，反编译源
/// <c>legacy/docs/07-工具逆向/decompiled/ModuleControls/IMVSFrameMeanModuControl/Apps.XmlParser.ParamTab/CommandSelecter_Frame.cs</c>）。
/// 这是 IMVSFrameMeanModuAlgorithmTab.xml 里 Tab_Run Params/ProcStep 节点对应的 ParamObject；
/// 本仓此前缺该类，BaseNode.LoadNodeListE 报"声明节点类型未登记，已跳过"致该 tab 空白。
/// 逐字照搬原厂字段/ImgCountA/注册相机取数/GetParamUnit/GetMeanResultFlag 链；仅做改名表内机械改名
/// （VmModule→SevModule、FunctionCameraManager→SunEyeVision.Data.FunctionCameraManager、
/// GetVmModule→GetSevModule、HikMessageBox→SevMessageBox、VM.Controls→SunEyeVision.Controls）。
/// </summary>
public class CommandSelecter_Frame : CommandSelecter
{
	private static object lockObj = new object();

	public int ImgCount;

	public int ImgCountA
	{
		get
		{
			return ImgCount;
		}
		set
		{
			lock (lockObj)
			{
				if (ImgCount != value)
				{
					ImgCount = value;
					OnPropertyChanged("ImgCountA");
				}
			}
		}
	}

	public override void OnInniterBusinessFinish()
	{
		FunctionCameraManager.Register("GetFrameMeanCount", GetFrameMeanCount);
	}

	private void GetFrameMeanCount()
	{
		GetParamUnit();
	}

	public override int GetParamUnit()
	{
		lock (lockObj)
		{
			try
			{
				MyItemState = ItemState.Normal;
				_ = string.Empty;
				SevModule vmModule = GetSevModule();
				if (vmModule == null)
				{
					return -1;
				}
				string text = vmModule.Params[Name];
				string text2 = "3";
				string[] array = text.ToString().Split('*');
				if (array.Length >= 2)
				{
					text2 = array[0];
					ImgCountA = Convert.ToInt32(array[1]);
				}
				try
				{
					OldValue = text2;
					Value = text2;
				}
				catch (Exception ex)
				{
					SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ParamGet") + ex.Message, MessageIcons.Error);
				}
				return 0;
			}
			catch (Exception)
			{
				return -1;
			}
		}
	}

	public bool GetMeanResultFlag()
	{
		bool result = false;
		try
		{
			_ = string.Empty;
			SevModule vmModule = GetSevModule();
			if (vmModule == null)
			{
				return false;
			}
			string[] array = vmModule.Params[Name].Split('*');
			if (array.Length >= 3)
			{
				result = (("1" == array[2]) ? true : false);
			}
			return result;
		}
		catch (Exception)
		{
			return false;
		}
	}
}
