using System;
using System.Runtime.Serialization;

namespace SunEyeVision.CodeBuild;

[Serializable]
internal class TreePathNotFoundException : Exception
{
	public TreePathNotFoundException()
	{
	}

	public TreePathNotFoundException(string message)
		: base(message)
	{
	}

	public TreePathNotFoundException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected TreePathNotFoundException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
