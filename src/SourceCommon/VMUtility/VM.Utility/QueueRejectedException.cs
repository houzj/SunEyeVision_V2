using System;
using System.Runtime.Serialization;

namespace SunEyeVision.SourceCommon.VMUtility;

[Serializable]
public sealed class QueueRejectedException : Exception
{
	public QueueRejectedException()
	{
	}

	public QueueRejectedException(string message)
		: base(message)
	{
	}

	public QueueRejectedException(string message, Exception e)
		: base(message, e)
	{
	}

	public QueueRejectedException(SerializationInfo si, StreamingContext sc)
		: base(si, sc)
	{
	}
}
