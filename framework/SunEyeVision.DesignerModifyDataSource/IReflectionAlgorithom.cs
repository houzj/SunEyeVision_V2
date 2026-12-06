using System;
using System.Collections.Concurrent;

namespace SunEyeVision.DesignerModifyDataSource;

internal interface IReflectionAlgorithom
{
	ConcurrentDictionary<string, IReflectionResult> ReflectionResultDicA { get; set; }

	ClassReflection GetClassReflection(Type t);

	bool IsWantToReflect(Type t, DesignerDataSourceHelper.IsWantToReflectFunc isWantToReflectFunc = null);
}
