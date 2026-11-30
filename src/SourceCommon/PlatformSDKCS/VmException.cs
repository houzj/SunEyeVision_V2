using System;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 异常信息类
///  | 
/// Exception information class
/// </summary>
[Serializable]
public class VmException : ApplicationException, IVMException
{
	/// <summary>
	/// CH: 异常错误码 | EN: The error code of exception
	/// </summary>
	public int errorCode { get; internal set; }

	/// <summary>
	/// CH: 异常错误信息 | EN: The error message of exception
	/// </summary>
	public string errorMessage { get; internal set; }

	/// <summary>
	/// 构造函数 | Constructs a new instance of this class
	/// </summary>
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

	/// <summary>
	/// 复制构造函数 | Constructs a new instance of this class as a deep copy of the given instance
	/// </summary>
	public VmException(int errCode, string message)
		: base(message)
	{
		errorCode = errCode;
		errorMessage = message;
	}

	/// <summary>
	/// 复制构造函数 | Constructs a new instance of this class as a deep copy of the given instance
	/// </summary>
	public VmException(int errCode)
	{
		errorCode = errCode;
		errorMessage = ServerSDKAPI.IMVS_PF_GetErrorMsg_CS(errorCode);
	}
}
