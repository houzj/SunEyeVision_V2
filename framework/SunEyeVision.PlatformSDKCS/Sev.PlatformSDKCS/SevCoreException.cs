using System;
using SunEyeVision.Contracts;
using SunEyeVision.Controls.BaseInterface;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// 异常信息类
///  | 
/// Exception information class
/// </summary>
[Serializable]
public class SevCoreException : ApplicationException, global::SunEyeVision.Contracts.ISevException, global::SunEyeVision.Controls.BaseInterface.ISevException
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
	protected SevCoreException()
	{
		errorCode = 0;
		errorMessage = "";
	}

	public SevCoreException(string message)
		: base(message)
	{
		errorMessage = message;
	}

	/// <summary>
	/// 由内部异常构造：保留原始异常作为 InnerException，避免真实原因在包装时丢失。
	/// </summary>
	public SevCoreException(Exception innerException)
		: base(innerException?.Message, innerException)
	{
		errorMessage = innerException?.Message;
	}

	/// <summary>
	/// 复制构造函数 | Constructs a new instance of this class as a deep copy of the given instance
	/// </summary>
	public SevCoreException(int errCode, string message)
		: base(message)
	{
		errorCode = errCode;
		errorMessage = message;
	}

	/// <summary>
	/// 复制构造函数 | Constructs a new instance of this class as a deep copy of the given instance
	/// </summary>
	public SevCoreException(int errCode)
	{
		errorCode = errCode;
		errorMessage = ServerSDKAPI.IMVS_PF_GetErrorMsg_CS(errorCode);
	}
}
