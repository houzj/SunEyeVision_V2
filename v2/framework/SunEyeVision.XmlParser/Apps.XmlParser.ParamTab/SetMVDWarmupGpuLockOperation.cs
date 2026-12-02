using System;
using SunEyeVision.ErrorCode;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.XmlParser.ParamTab;

public class SetMVDWarmupGpuLockOperation : IOperation
{
	public string TargetName = "";

	public Setter Executor { get; set; }

	public bool Working
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public SetMVDWarmupGpuLockOperation(string TName)
	{
		TargetName = TName;
	}

	public void GetOriginalValue()
	{
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		NameValueItem parentNode = Executor.GetParentNode<NameValueItem>();
		try
		{
			int num = -536870657;
			uint nModuleID = 0u;
			string strName = "MVDFreqRationOfClocksGpu";
			num = ServerSDKManager.serverSDKManager.mSolutionManager.SetGlobalConfig(nModuleID, strName, parentNode.Value.ToString());
			if (num != 0)
			{
				SevCoreException ex = new SevCoreException(num);
				throw ex;
			}
		}
		catch (Exception ex2)
		{
			if (ex2 is SevCoreException ex3)
			{
				if (parentNode is IConfirm confirm)
				{
					confirm.MessageText = AppLocalizationService.GetLang("SetMVDFreqRationOfClocksGpuErrorInfo") + ErrorCodeInfo.GetErrorInfo(ex3.errorCode);
				}
				LogHelper.Error("MVDFreqRationOfClocksGpu is error:" + ex3.errorMessage);
			}
			LogHelper.Error(ex2);
		}
	}

	public void ReOperate()
	{
	}
}
