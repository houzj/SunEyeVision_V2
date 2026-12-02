using System;
using System.Reflection;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.PolicyInjection;

public struct HandlerPipelineKey : IEquatable<HandlerPipelineKey>
{
	private readonly Module _module;

	private readonly int _methodMetadataToken;

	public static HandlerPipelineKey ForMethod(MethodBase methodBase)
	{
		Guard.ArgumentNotNull(methodBase, "methodBase");
		return new HandlerPipelineKey(methodBase.DeclaringType.Module, methodBase.MetadataToken);
	}

	private HandlerPipelineKey(Module module, int methodMetadataToken)
	{
		_module = module;
		_methodMetadataToken = methodMetadataToken;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is HandlerPipelineKey))
		{
			return false;
		}
		return this == (HandlerPipelineKey)obj;
	}

	public override int GetHashCode()
	{
		return _module.GetHashCode() ^ _methodMetadataToken;
	}

	public static bool operator ==(HandlerPipelineKey left, HandlerPipelineKey right)
	{
		if (left._module == right._module)
		{
			return left._methodMetadataToken == right._methodMetadataToken;
		}
		return false;
	}

	public static bool operator !=(HandlerPipelineKey left, HandlerPipelineKey right)
	{
		return !(left == right);
	}

	public bool Equals(HandlerPipelineKey other)
	{
		return this == other;
	}
}
