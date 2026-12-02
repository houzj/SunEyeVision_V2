using System;
using System.Runtime.Serialization;

namespace SunEyeVision.Utility.TaskbarSingleInstance;

[Serializable]
public sealed class ApplicationInstanceAlreadyExistsException : Exception
{
	internal ApplicationInstanceAlreadyExistsException()
		: base("Application instance already exists")
	{
	}

	private ApplicationInstanceAlreadyExistsException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
