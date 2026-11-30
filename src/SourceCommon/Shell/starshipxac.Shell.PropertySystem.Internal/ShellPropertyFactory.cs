using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.InteropServices.ComTypes;
using SunEyeVision.SourceCommon.HikCostomDialog;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;

namespace SunEyeVision.SourceCommon.Shell.Shell.PropertySystem.Internal;

internal static class ShellPropertyFactory
{
	private static readonly ConcurrentDictionary<int, Func<ShellPropertyKey, ShellPropertyDescription, object, IShellProperty>> ConstructorCache;

	static ShellPropertyFactory()
	{
		ConstructorCache = new ConcurrentDictionary<int, Func<ShellPropertyKey, ShellPropertyDescription, object, IShellProperty>>();
	}

	public static IShellProperty Create(ShellPropertyKey propertyKey, ShellObject shellObject)
	{
		ShellPropertyDescription shellPropertyDescription = ShellPropertyDescriptionFactory.Create(propertyKey);
		Type sourceType = typeof(ShellObject);
		Type type = typeof(ShellProperty<>).MakeGenericType(VarEnumToSystemType(shellPropertyDescription.VarEnumType));
		return ConstructorCache.GetOrAdd(GetTypeHash(type, sourceType), (int hashValue) =>
		{
			Type[] argTypes = new Type[3]
			{
				typeof(ShellPropertyKey),
				typeof(ShellPropertyDescription),
				sourceType
			};
			return CreateConstructorExpression(type, argTypes);
		})(propertyKey, shellPropertyDescription, shellObject);
	}

	public static IShellProperty Create(ShellPropertyKey propertyKey, ShellPropertyStore propertyStore)
	{
		ShellPropertyDescription shellPropertyDescription = ShellPropertyDescriptionFactory.Create(propertyKey);
		Type sourceType = typeof(ShellPropertyStore);
		Type type = typeof(ShellProperty<>).MakeGenericType(VarEnumToSystemType(shellPropertyDescription.VarEnumType));
		return ConstructorCache.GetOrAdd(GetTypeHash(type, sourceType), (int hashValue) =>
		{
			Type[] argTypes = new Type[3]
			{
				typeof(ShellPropertyKey),
				typeof(ShellPropertyDescription),
				sourceType
			};
			return CreateConstructorExpression(type, argTypes);
		})(propertyKey, shellPropertyDescription, propertyStore);
	}

	internal static Type VarEnumToSystemType(VARENUM varEnumType)
	{
		switch (varEnumType)
		{
		case VARENUM.VT_EMPTY:
		case VARENUM.VT_NULL:
			return typeof(object);
		case VARENUM.VT_UI1:
			return typeof(byte?);
		case VARENUM.VT_I2:
			return typeof(short?);
		case VARENUM.VT_UI2:
			return typeof(ushort?);
		case VARENUM.VT_I4:
			return typeof(int?);
		case VARENUM.VT_UI4:
			return typeof(uint?);
		case VARENUM.VT_I8:
			return typeof(long?);
		case VARENUM.VT_UI8:
			return typeof(ulong?);
		case VARENUM.VT_R8:
			return typeof(double?);
		case VARENUM.VT_BOOL:
			return typeof(bool?);
		case VARENUM.VT_FILETIME:
			return typeof(DateTime?);
		case VARENUM.VT_CLSID:
			return typeof(IntPtr?);
		case VARENUM.VT_CF:
			return typeof(IntPtr?);
		case VARENUM.VT_BLOB:
			return typeof(byte[]);
		case VARENUM.VT_LPWSTR:
			return typeof(string);
		case VARENUM.VT_UNKNOWN:
			return typeof(IntPtr?);
		case VARENUM.VT_STREAM:
			return typeof(IStream);
		case VARENUM.VT_UI1 | VARENUM.VT_VECTOR:
			return typeof(byte[]);
		case VARENUM.VT_I2 | VARENUM.VT_VECTOR:
			return typeof(short[]);
		case VARENUM.VT_UI2 | VARENUM.VT_VECTOR:
			return typeof(ushort[]);
		case VARENUM.VT_I4 | VARENUM.VT_VECTOR:
			return typeof(int[]);
		case VARENUM.VT_UI4 | VARENUM.VT_VECTOR:
			return typeof(uint[]);
		case VARENUM.VT_I8 | VARENUM.VT_VECTOR:
			return typeof(long[]);
		case VARENUM.VT_UI8 | VARENUM.VT_VECTOR:
			return typeof(ulong[]);
		case VARENUM.VT_R8 | VARENUM.VT_VECTOR:
			return typeof(double[]);
		case VARENUM.VT_BOOL | VARENUM.VT_VECTOR:
			return typeof(bool[]);
		case VARENUM.VT_FILETIME | VARENUM.VT_VECTOR:
			return typeof(DateTime[]);
		case VARENUM.VT_CLSID | VARENUM.VT_VECTOR:
			return typeof(IntPtr[]);
		case VARENUM.VT_CF | VARENUM.VT_VECTOR:
			return typeof(IntPtr[]);
		case VARENUM.VT_LPWSTR | VARENUM.VT_VECTOR:
			return typeof(string[]);
		default:
			return typeof(object);
		}
	}

	private static Func<ShellPropertyKey, ShellPropertyDescription, object, IShellProperty> CreateConstructorExpression(Type type, Type[] argTypes)
	{
		ConstructorInfo constructorInfo = type.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).FirstOrDefault((ConstructorInfo x) => (from p in x.GetParameters()
			select p.ParameterType).SequenceEqual(argTypes));
		if (constructorInfo == null)
		{
			throw new ArgumentException(string.Format(ErrorMessages.ShellPropertyFactoryConstructorNotFound, argTypes.Cast<object>()), type.GetType().Name);
		}
		ParameterExpression parameterExpression = Expression.Parameter(argTypes[0], "propertyKey");
		ParameterExpression parameterExpression2 = Expression.Parameter(argTypes[1], "description");
		ParameterExpression parameterExpression3 = Expression.Parameter(typeof(object), "source");
		return Expression.Lambda<Func<ShellPropertyKey, ShellPropertyDescription, object, IShellProperty>>(Expression.New(constructorInfo, parameterExpression, parameterExpression2, Expression.Convert(parameterExpression3, argTypes[2])), new ParameterExpression[3] { parameterExpression, parameterExpression2, parameterExpression3 }).Compile();
	}

	private static int GetTypeHash(Type propertyType, Type sourceType)
	{
		return propertyType.GetHashCode() ^ sourceType.GetHashCode();
	}
}
