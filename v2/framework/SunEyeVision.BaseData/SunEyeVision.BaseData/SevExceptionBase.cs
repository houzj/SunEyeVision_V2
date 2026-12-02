using System;
using SunEyeVision.Controls.BaseInterface;

namespace SunEyeVision.BaseData;

[Serializable]
public class SevExceptionBase : ApplicationException, ISevException
{
	public int errorCode { get; internal set; }

	public string errorMessage { get; internal set; }

	protected SevExceptionBase()
	{
		errorCode = 0;
		errorMessage = "";
	}

	public SevExceptionBase(string message)
		: base(message)
	{
		errorMessage = message;
	}

	public SevExceptionBase(int errCode, string message)
		: base(message)
	{
		errorCode = errCode;
		errorMessage = message;
	}

	public SevExceptionBase(int errCode)
	{
		errorCode = errCode;
	}
}
