using SunEyeVision.Data;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.XmlParser.ParamTab;

public class BooleanLx : BooleanBx
{
	public override int SetParamUnit()
	{
		if (MyItemState == ItemState.Normal)
		{
			SevModule sevModule = GetSevModule();
			if (sevModule != null)
			{
				int num = ServerSDKManager.serverSDKManager.mModuleManager.SetBinaryData(sevModule.ID, "ConnectIP", StringUtil.UTF8GetBytesPadZero(Value), 60000u);
				if (num != 0)
				{
					SevMessageBox.Show(AppLocalizationService.GetLang("Lang_CamLinkFail"), MessageIcons.Error);
					LogHelper.Error("相机连接失败 ," + num);
				}
			}
			(GetTopBaseNode() as AlgorithmTabRoot).GetItemsValueUnit();
			return 0;
		}
		return -1;
	}
}
