// 来源：原厂 DynamicObjectConfigControl/Apps.XmlParser.ParamTab/GroupOutputParam.cs:1-72
//   组/流程输出参数页：目标集合为 Owner 的 Outputs，默认名前缀 out，参数名 DynamicOutputParam；
//   DisplayType 覆盖成 GroupInputParam（原件即复用输入页模板）。
//   IOModes 为组 IO 上报模式（0=累积/1=逐次），由引擎侧 GetGroupIOReportMode 取回。
using System;
using System.Collections.Generic;
using SunEyeVision.ErrorCode;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.DynamicObjectConfigControl;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.XmlParser.ParamTab;

public class GroupOutputParam : GroupParam
{
	private const string _DefaultStartName = "out";

	private Dictionary<string, uint> ioModes;

	public override string DisplayType => "GroupInputParam";

	public override SevIOCollection TargetSevIOs => Owner?.Outputs;

	public override string DefaultStartName => "out";

	public override string CurrentParamName => "DynamicOutputParam";

	public Dictionary<string, uint> IOModes
	{
		get
		{
			if (Owner != null && Owner is ISevGroup && ioModes == null)
			{
				ioModes = new Dictionary<string, uint>();
				ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO_LIST stGroupIOModeList = new ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO_LIST
				{
					nGroupId = Owner.ID,
					stGroupIOMode = new ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO[1024]
				};
				try
				{
					ServerSDKManager.serverSDKManager.mModuleManager.GetGroupIOReportMode(ref stGroupIOModeList);
					for (int i = 0; i < stGroupIOModeList.nIONum; i++)
					{
						string key = StringUtil.UTF8GetString(stGroupIOModeList.stGroupIOMode[i].strParamName);
						ioModes[key] = stGroupIOModeList.stGroupIOMode[i].nMode;
					}
				}
				catch (SevCoreException ex)
				{
					int errorCode = ex.errorCode;
					string message = AppLocalizationService.GetLang("errCode:") + errorCode.ToString("X") + Environment.NewLine + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(errorCode);
					LogHelper.Error(message);
				}
				catch (Exception ex2)
				{
					LogHelper.Error("GetGroupIOReportMode error: " + ex2.Message + Environment.NewLine + ex2.StackTrace);
				}
			}
			return ioModes;
		}
	}
}
