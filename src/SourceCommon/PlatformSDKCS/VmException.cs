using System;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

[Serializable]
public class VmException : ApplicationException, IVMException
{
	public int errorCode { get; internal set; }

	public string errorMessage { get; internal set; }

	protected VmException()
	{
		errorCode = 0;
		errorMessage = "";
	}

	public VmException(string message)
		: base(message)
	{
		errorMessage = message;
	}

	public VmException(int errCode, string message)
		: base(message)
	{
		errorCode = errCode;
		errorMessage = message;
	}

	public VmException(int errCode)
	{
		errorCode = errCode;
		errorMessage = ServerSDKAPI.IMVS_PF_GetErrorMsg_CS(errorCode);
	}
}
