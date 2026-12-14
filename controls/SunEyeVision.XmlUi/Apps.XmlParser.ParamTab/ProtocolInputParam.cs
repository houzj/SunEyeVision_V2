using System;
using System.Text;
using SunEyeVision.Localization;
using SunEyeVision.Controls;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 原厂 ProtocolInputParam（反编译同目录 ProtocolInputParam.cs:9-83）。逐行照搬，
/// SubscribeField key 链（每行名称+\r 写回）原样保留。
/// 仅机械改名 Apps.*→SunEyeVision.*、VM→Sev、Hik→Sev、VmModule→SevModule。
/// </summary>
public class ProtocolInputParam : BridgeItemBase, IBottomCommand
{
	public void ContinueRunExcute()
	{
		throw new NotImplementedException();
	}

	public object ExecuteFunction(object obj = null)
	{
		bool bRret = false;
		SetIOParams(out bRret);
		return bRret;
	}

	public void OkExcute()
	{
		throw new NotImplementedException();
	}

	public void ResetExcute()
	{
		throw new NotImplementedException();
	}

	public void SelfRunExcute()
	{
		throw new NotImplementedException();
	}

	public void SetIOParams(out bool bRret)
	{
		bRret = true;
		SevModule vmModule = GetSevModule();
		if (vmModule == null)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("获取") + AppLocalizationService.GetLang("ModuleInfo") + AppLocalizationService.GetLang("失败"), MessageIcons.Error);
			bRret = false;
			return;
		}
		DataAssembleModuleDynamicIO dataAssembleModuleDynamicIO = BridgeObjA as DataAssembleModuleDynamicIO;
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			if (dataAssembleModuleDynamicIO == null)
			{
				return;
			}
			foreach (DynamicIO item in dataAssembleModuleDynamicIO.ItemsA)
			{
				stringBuilder.Append(item.NameA);
				stringBuilder.Append("\r");
			}
			if (string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				bRret = true;
				return;
			}
			int num = 0;
			try
			{
				vmModule.Params["SubscribeField"] = stringBuilder.ToString();
			}
			catch (Exception)
			{
				num = -1;
			}
			bRret = num == 0;
		}
		catch (Exception ex2)
		{
			SevMessageBox.Show("Params Settings", ex2.Message, MessageIcons.Error);
			bRret = false;
		}
	}
}
