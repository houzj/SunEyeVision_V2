using System;

namespace SunEyeVision.SourceCommon.UtilSpace.MathUtil;

public class MatrixException : Exception
{
	public MatrixException()
	{
	}

	public MatrixException(string message)
		: base(message)
	{
	}

	public MatrixException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
