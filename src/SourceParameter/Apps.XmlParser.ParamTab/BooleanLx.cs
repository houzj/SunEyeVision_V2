using SunEyeVision.SourceCommon.Data;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.SourceCommon.Log;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceModel.Model;
using SunEyeVision.SourceCommon.PlatformSDKCS;

namespace SunEyeVision.SourceParameter.ParamTab;

public class BooleanLx : BooleanBx
{
	public override int SetParamUnit()
	{
		if (MyItemState == ItemState.Normal)
		{
			VmModule vmModule = GetVmModule();
			if (vmModule != null)
			{
				int num = ServerSDKManager.serverSDKManager.mModuleManager.SetBinaryData(vmModule.ID, "ConnectIP", StringUtil.UTF8GetBytesPadZero(Value), 60000u);
				if (num != 0)
				{
					HikMessageBox.Show(AppLocalizationService.GetLang("Lang_CamLinkFail"), MessageIcons.Error);
					LogHelper.Error("相机连接失败 ," + num);
				}
			}
			(GetTopBaseNode() as AlgorithmTabRoot).GetItemsValueUnit();
			return 0;
		}
		return -1;
	}
}
