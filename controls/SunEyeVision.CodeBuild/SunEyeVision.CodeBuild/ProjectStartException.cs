using System;
using System.Runtime.Serialization;

namespace SunEyeVision.CodeBuild;

[Serializable]
internal class ProjectStartException : Exception
{
	public ProjectStartException()
	{
	}

	public ProjectStartException(string message)
		: base(message)
	{
	}

	public ProjectStartException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected ProjectStartException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
