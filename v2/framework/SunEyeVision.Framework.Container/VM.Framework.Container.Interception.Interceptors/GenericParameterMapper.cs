using System;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.Framework.Container.Interception.Properties;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.Interceptors;

public class GenericParameterMapper
{
	private static readonly KeyValuePair<Type, Type>[] EmptyMappings = new KeyValuePair<Type, Type>[0];

	private readonly IDictionary<Type, Type> _mappedTypesCache = new Dictionary<Type, Type>();

	private readonly ICollection<KeyValuePair<Type, Type>> _localMappings;

	private readonly GenericParameterMapper _parent;

	public static GenericParameterMapper DefaultMapper { get; } = new GenericParameterMapper(Type.EmptyTypes, Type.EmptyTypes, null);

	public GenericParameterMapper(Type type, GenericParameterMapper parent)
	{
		Guard.ArgumentNotNull(type, "type");
		if (type.IsGenericType)
		{
			if (type.IsGenericTypeDefinition)
			{
				throw new ArgumentException(Resources.ExceptionCannotMapGenericTypeDefinition, "type");
			}
			_parent = parent;
			_localMappings = CreateMappings(type.GetGenericTypeDefinition().GetGenericArguments(), type.GetGenericArguments());
		}
		else
		{
			_localMappings = EmptyMappings;
			_parent = null;
		}
	}

	public GenericParameterMapper(Type[] reflectedParameters, Type[] generatedParameters)
		: this(reflectedParameters, generatedParameters, null)
	{
	}

	public GenericParameterMapper(Type[] reflectedParameters, Type[] generatedParameters, GenericParameterMapper parent)
	{
		_parent = parent;
		_localMappings = CreateMappings(reflectedParameters, generatedParameters);
	}

	private static ICollection<KeyValuePair<Type, Type>> CreateMappings(Type[] reflectedParameters, Type[] generatedParameters)
	{
		Guard.ArgumentNotNull(reflectedParameters, "reflectedParameters");
		Guard.ArgumentNotNull(generatedParameters, "generatedParameters");
		if (reflectedParameters.Length != generatedParameters.Length)
		{
			throw new ArgumentException(Resources.ExceptionMappedParametersDoNotMatch, "reflectedParameters");
		}
		List<KeyValuePair<Type, Type>> list = new List<KeyValuePair<Type, Type>>();
		for (int i = 0; i < reflectedParameters.Length; i++)
		{
			list.Add(new KeyValuePair<Type, Type>(reflectedParameters[i], generatedParameters[i]));
		}
		return list;
	}

	public Type Map(Type typeToMap)
	{
		if (!_mappedTypesCache.TryGetValue(typeToMap, out var value))
		{
			value = DoMap(typeToMap);
			_mappedTypesCache[typeToMap] = value;
		}
		return value;
	}

	private Type DoMap(Type typeToMap)
	{
		if (!typeToMap.IsGenericParameter)
		{
			if (typeToMap.IsArray)
			{
				Type type = Map(typeToMap.GetElementType());
				if (typeToMap.GetArrayRank() != 1)
				{
					return type.MakeArrayType(typeToMap.GetArrayRank());
				}
				return type.MakeArrayType();
			}
			if (typeToMap.IsGenericType)
			{
				Type[] typeArguments = (from gp in typeToMap.GetGenericArguments()
					select Map(gp)).ToArray();
				return typeToMap.GetGenericTypeDefinition().MakeGenericType(typeArguments);
			}
			return typeToMap;
		}
		Type type2 = (from kvp in _localMappings
			where kvp.Key == typeToMap
			select kvp.Value).FirstOrDefault() ?? typeToMap;
		if (_parent != null)
		{
			type2 = _parent.Map(type2);
		}
		return type2;
	}

	public Type[] GetReflectedParameters()
	{
		return _localMappings.Select((KeyValuePair<Type, Type> kvp) => kvp.Key).ToArray();
	}

	public Type[] GetGeneratedParameters()
	{
		return _localMappings.Select((KeyValuePair<Type, Type> kvp) => kvp.Value).ToArray();
	}
}
