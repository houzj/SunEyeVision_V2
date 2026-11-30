using System;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.BaseData;

[Serializable]
public class VmExceptionBase : ApplicationException, IVMException
{
	public int errorCode { get; internal set; }

	public string errorMessage { get; internal set; }

	protected VmExceptionBase()
	{
		errorCode = 0;
		errorMessage = "";
	}

	public VmExceptionBase(string message)
		: base(message)
	{
		errorMessage = message;
	}

	public VmExceptionBase(int errCode, string message)
		: base(message)
	{
		errorCode = errCode;
		errorMessage = message;
	}

	public VmExceptionBase(int errCode)
	{
		errorCode = errCode;
	}
}
