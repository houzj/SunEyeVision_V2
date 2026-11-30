using System;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.SourceCommon.GateWay.Localization;
using SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;
using SunEyeVision.SourceCommon.GateWay.CommonLib;
using SunEyeVision.SourceCommon.GateWay.Server;
using SunEyeVision.SourceCommon.Controls;


namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class ReceiveScript : ReceiveEventDataItem
{
	private OpenFileDialog _shellFileDialog;

	public OpenFileDialog ShellFileDialog
	{
		get
		{
			if (_shellFileDialog == null)
			{
				_shellFileDialog = new OpenFileDialog
				{
					DisplayName = AppLocalizationService.GetLang("Lang_FilePath"),
					Description = AppLocalizationService.GetLang("Lang_FilePath"),
					AccessMode = "O"
				};
				_shellFileDialog.FileOption = new HikFileOption
				{
					FilterName = "Script|*.py"
				};
				_shellFileDialog.IsRemoteMode = CommunicationDeviceMgr.IsRemoteMode;
				_shellFileDialog.OnCurValueChanged += FileName_OnCurValueChanged;
			}
			return _shellFileDialog;
		}
	}

	private void FileName_OnCurValueChanged(object sender, EventArgs e)
	{
		if (sender == null)
		{
			return;
		}
		GatewaySdkDefine.RECV_EVENT_OUTPUT_TEXT_RULE[] outputRules = null;
		if (string.IsNullOrEmpty((sender as OpenFileDialog).CurValueA))
		{
			return;
		}
		int num = GatewaySdkManager.Instance.GW_SetRecvScript(NodeID, (sender as OpenFileDialog).CurValueA, ref outputRules);
		if (num != 0)
		{
			HikMessageBox.Show(AppLocalizationService.GetLang("Lang_SetScriptError") + " ErrorCode:" + ErrorCodeInfo.GetErrorInfo(num));
			if (OutputParams.Count > 0)
			{
				OutputParams.Clear();
			}
		}
		else
		{
			if (outputRules == null || outputRules.Length == 0)
			{
				return;
			}
			if (OutputParams.Count > 0)
			{
				OutputParams.Clear();
			}
			int i;
			for (i = 0; i < outputRules.Length; i++)
			{
				ParamObject paramObject = new ParamObject();
				if (outputRules[i].byParamName != null)
				{
					paramObject.NameA = CommonTool.GeStringByByte(outputRules[i].byParamName);
				}
				KeyValuePair<string, GatewaySdkDefine.GW_PF_eFIELD_TYPE> keyValuePair = ValueTypeDict.FirstOrDefault((KeyValuePair<string, GatewaySdkDefine.GW_PF_eFIELD_TYPE> x) => x.Value == outputRules[i].eFieldType);
				if (!string.IsNullOrEmpty(keyValuePair.Key))
				{
					paramObject.ValueTypeA = keyValuePair.Key;
				}
				paramObject.index = i + 1;
				OutputParams.Add(paramObject);
			}
		}
	}
}
