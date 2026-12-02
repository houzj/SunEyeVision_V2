using System;
using System.Reflection;
using System.Runtime.Serialization;

namespace SunEyeVision.Framework.Container;

[Serializable]
public class ResolutionFailedException : Exception
{
	[Serializable]
	private struct ResolutionFailedExceptionSerializationData(string typeRequested, string nameRequested) : ISafeSerializationData
	{
		private readonly string _typeRequested = typeRequested;

		private readonly string _nameRequested = nameRequested;

		public void CompleteDeserialization(object deserialized)
		{
			ResolutionFailedException ex = (ResolutionFailedException)deserialized;
			ex.TypeRequested = _typeRequested;
			ex.NameRequested = _nameRequested;
		}
	}

	public string TypeRequested { get; private set; }

	public string NameRequested { get; private set; }

	public ResolutionFailedException(Type type, string name, string message, Exception innerException = null)
		: base(message, innerException)
	{
		TypeRequested = (type ?? throw new ArgumentNullException("type")).GetTypeInfo().Name;
		NameRequested = name;
		RegisterSerializationHandler();
	}

	private void RegisterSerializationHandler()
	{
		// .NET 9 起 BinaryFormatter 与 Exception.SerializeObjectState 已移除，
		// 异常不再参与二进制序列化；本产品方案持久化走 System.Text.Json。
	}
}
