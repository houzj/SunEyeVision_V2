using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using SunEyeVision.Util;

namespace SunEyeVision.DesignerModifyDataSource;

public class DesignerDataSourceHelper : SingletonBase<DesignerDataSourceHelper>
{
	public delegate List<ClassReflection> GetPropInfo(string searchType, ConcurrentDictionary<string, IReflectionResult> propInfoPathDic);

	public delegate bool IsWantToReflectFunc(Type t);

	private static readonly object _dataLock = new object();

	private ConcurrentDictionary<ReflectionType, IReflectionAlgorithom> _reflectionAlgorithomLst = new ConcurrentDictionary<ReflectionType, IReflectionAlgorithom>();

	public bool IsUpdateDataSourceA { get; set; } = false;

	public event GetPropInfo GetOpPropInfoEvent = null;

	public event GetPropInfo GetVMPropInfoEvent = null;

	public event GetPropInfo GetGlobalVariableSourceInfoEvent = null;

	private DesignerDataSourceHelper()
	{
	}

	public void UpdateSourceInfo(bool bVMLoadSuccess = true)
	{
		if (IsUpdateDataSourceA)
		{
			return;
		}
		foreach (ReflectionType key in _reflectionAlgorithomLst.Keys)
		{
			if (_reflectionAlgorithomLst.TryGetValue(key, out var value))
			{
				value?.ReflectionResultDicA?.Clear();
			}
		}
		foreach (ReflectionType value2 in Enum.GetValues(typeof(ReflectionType)))
		{
			GetCustomDataSourceInfo(value2);
		}
		IsUpdateDataSourceA = true;
	}

	public PropInfo GetPropInfoByDataPath(string strDataPath)
	{
		return getResultByDataPath(strDataPath, ReflectionType.Member) as PropInfo;
	}

	public FuncInfo GetFuncInfoByDataPath(string strDataPath)
	{
		return getResultByDataPath(strDataPath, ReflectionType.Method) as FuncInfo;
	}

	public FuncInfo GetControlFuncInfoByDataPath(string strDataPath)
	{
		return getResultByDataPath(strDataPath, ReflectionType.ControlMethod) as FuncInfo;
	}

	public ClassReflection GetCustomControlCRByDataPath(string strDataPath)
	{
		return getResultByDataPath(strDataPath, ReflectionType.CustomControl) as ClassReflection;
	}

	public ClassReflection GetBaseControlCRByDataPath(string strDataPath)
	{
		return getResultByDataPath(strDataPath, ReflectionType.BaseControl) as ClassReflection;
	}

	public ClassReflection GetExpendViewBoxCRByDataPath(string strDataPath)
	{
		return getResultByDataPath(strDataPath, ReflectionType.ExpendViewBox) as ClassReflection;
	}

	public List<ClassReflection> GetCustomDataSourceInfo(ReflectionType reflectionType, IsWantToReflectFunc isWantToReflectFunc = null)
	{
		List<ClassReflection> list = new List<ClassReflection>();
		IReflectionAlgorithom reflectionAlgorithom = getReflectionAlgorithom(reflectionType);
		if (reflectionAlgorithom == null)
		{
			return list;
		}
		foreach (object key in ActivatorWrap.TypeTable.Keys)
		{
			Type t = (Type)ActivatorWrap.TypeTable[key];
			if (reflectionAlgorithom.IsWantToReflect(t, isWantToReflectFunc))
			{
				ClassReflection classReflection = reflectionAlgorithom.GetClassReflection(t);
				if (classReflection != null)
				{
					list.Add(classReflection);
				}
			}
		}
		return list;
	}

	public ConcurrentDictionary<string, IReflectionResult> GetResultDic(ReflectionType reflectionType)
	{
		return getReflectionAlgorithom(reflectionType)?.ReflectionResultDicA;
	}

	public List<ClassReflection> GetOpDataSourceInfo(string searchType = "")
	{
		if (GetOpPropInfoEvent != null)
		{
			return GetOpPropInfoEvent(searchType, GetResultDic(ReflectionType.Member));
		}
		return new List<ClassReflection>();
	}

	public List<ClassReflection> GetVMDataSourceInfo(string searchType = "")
	{
		if (GetVMPropInfoEvent != null)
		{
			return GetVMPropInfoEvent(searchType, GetResultDic(ReflectionType.Member));
		}
		return new List<ClassReflection>();
	}

	public List<ClassReflection> GetGlobalVariableDataSourceInfo(string searchType = "")
	{
		return (GetGlobalVariableSourceInfoEvent != null) ? GetGlobalVariableSourceInfoEvent(searchType, GetResultDic(ReflectionType.Member)) : new List<ClassReflection>();
	}

	private IReflectionResult getResultByDataPath(string strDataPath, ReflectionType reflectionType)
	{
		if (string.IsNullOrEmpty(strDataPath))
		{
			return null;
		}
		IReflectionResult value = null;
		IReflectionAlgorithom reflectionAlgorithom = getReflectionAlgorithom(reflectionType);
		if (reflectionAlgorithom != null && reflectionAlgorithom.ReflectionResultDicA?.ContainsKey(strDataPath) == true)
		{
			reflectionAlgorithom?.ReflectionResultDicA?.TryGetValue(strDataPath, out value);
			return value;
		}
		return null;
	}

	private IReflectionAlgorithom getReflectionAlgorithom(ReflectionType reflectionType)
	{
		IReflectionAlgorithom value = null;
		lock (_dataLock)
		{
			if (!_reflectionAlgorithomLst.TryGetValue(reflectionType, out value) || value == null)
			{
				value = createReflectionAlgorithom(reflectionType);
				_reflectionAlgorithomLst.TryAdd(reflectionType, value);
			}
		}
		return value;
	}

	private IReflectionAlgorithom createReflectionAlgorithom(ReflectionType reflectionType)
	{
		IReflectionAlgorithom result = null;
		switch (reflectionType)
		{
		case ReflectionType.Member:
		{
			MemberReflectionAlgorithom memberReflectionAlgorithom = new MemberReflectionAlgorithom();
			result = memberReflectionAlgorithom;
			break;
		}
		case ReflectionType.Method:
		{
			MethodReflectionAlgorithom methodReflectionAlgorithom = new MethodReflectionAlgorithom();
			result = methodReflectionAlgorithom;
			break;
		}
		case ReflectionType.CustomControl:
		{
			CustomControlReflectionAlgorithom customControlReflectionAlgorithom = new CustomControlReflectionAlgorithom();
			result = customControlReflectionAlgorithom;
			break;
		}
		case ReflectionType.ExpendViewBox:
		{
			ExpendViewBoxlReflectionAlgorithom expendViewBoxlReflectionAlgorithom = new ExpendViewBoxlReflectionAlgorithom();
			result = expendViewBoxlReflectionAlgorithom;
			break;
		}
		case ReflectionType.ControlMethod:
		{
			ControlMethodRefectionAlgorithom controlMethodRefectionAlgorithom = new ControlMethodRefectionAlgorithom();
			result = controlMethodRefectionAlgorithom;
			break;
		}
		case ReflectionType.BaseControl:
		{
			BaseControlReflectionAlgorithom baseControlReflectionAlgorithom = new BaseControlReflectionAlgorithom();
			result = baseControlReflectionAlgorithom;
			break;
		}
		}
		return result;
	}
}
