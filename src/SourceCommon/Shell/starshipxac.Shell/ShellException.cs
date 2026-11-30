using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;

namespace SunEyeVision.SourceCommon.Shell.Shell;

[Serializable]
public class ShellException : ExternalException
{
	public ShellException()
	{
	}

	public ShellException(string message)
		: base(message)
	{
	}

	public ShellException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public ShellException(string message, int errorCode)
		: base(message, errorCode)
	{
	}

	internal ShellException(string message, HRESULT errorCode)
		: this(message, (int)errorCode)
	{
	}

	protected ShellException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	internal static Exception FromHRESULT(HRESULT hr)
	{
		Exception exceptionForHR = Marshal.GetExceptionForHR(hr);
		return new ShellException(exceptionForHR.Message, exceptionForHR);
	}
}
