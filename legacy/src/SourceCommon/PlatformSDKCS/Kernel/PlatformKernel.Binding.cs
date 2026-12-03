using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.PlatformSDKCS;

namespace SunEyeVision.SourceCommon.PlatformSDKCS.Kernel;

/// <summary>
/// 进程内托管内核：模块参数与全局变量之间的绑定表。
/// </summary>
/// <remarks>
/// 原厂导出 <c>IMVS_SetModuleParamBinding @18064aee0</c> / <c>IMVS_DelModuleParamBinding</c> /
/// <c>IMVS_GetBindGlobalVarParam @18064af10</c> / <c>IMVS_GetModuleParamBindingList</c> /
/// <c>IMVS_BindGlobalVarParam</c> / <c>IMVS_UnBindGlobalVarParam</c> 都只是句柄校验后转发服务端
/// （反编译产物 <c>build_temp/ghidra-out/*Bind*.c</c>），绑定表本身在服务端。
/// 进程内内核按结构体字段与托管层用法维护同一张表：
/// 以 <see cref="ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO"/> 为记录，
/// <c>nModuleId</c> + <c>strParamName</c> 是被绑定的来源参数（全局变量模块的变量输出），
/// <c>stBindValue</c> 是订阅目标；两个 Get 导出是同一张表的两种列表视图（分页，每页最多 128 条）。
/// </remarks>
public static partial class PlatformKernel
{
	/// <summary>原厂分页列表的固定容量。</summary>
	private const int BindingPageSize = 128;

	private static readonly List<ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO> ParamBindings = new List<ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO>();

	/// <summary>登记若干参数绑定；同键记录被覆盖。</summary>
	public static int IMVS_SetModuleParamBinding(IntPtr handle, IntPtr pstModuParamInfo)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (pstModuParamInfo == IntPtr.Zero)
		{
			return ImvsSdkDefine.IMVS_EC_NULL_PTR;
		}
		ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO_LIST list = Marshal.PtrToStructure<ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO_LIST>(pstModuParamInfo);
		if (list.nNum > BindingPageSize)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		lock (Sync)
		{
			for (int i = 0; i < list.nNum; i++)
			{
				ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO item = list.astBindModuVarList[i];
				int index = ParamBindings.FindIndex(existing => SameBinding(existing, item));
				if (index >= 0)
				{
					ParamBindings[index] = item;
				}
				else
				{
					ParamBindings.Add(item);
				}
			}
		}
		return IMVS_OK;
	}

	/// <summary>登记全局变量侧绑定；与 <see cref="IMVS_SetModuleParamBinding"/> 同一张表。</summary>
	public static int IMVS_BindGlobalVarParam(IntPtr handle, IntPtr pGlobalVarInfo)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (pGlobalVarInfo == IntPtr.Zero)
		{
			return ImvsSdkDefine.IMVS_EC_NULL_PTR;
		}
		ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO_LIST list = Marshal.PtrToStructure<ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO_LIST>(pGlobalVarInfo);
		lock (Sync)
		{
			for (int i = 0; i < list.nNum; i++)
			{
				ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO item = list.astBindGlobalVarList[i];
				ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO record = new ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO
				{
					nModuleId = item.nModuleId,
					eVarType = item.eGlobalVarType,
					strParamName = item.strParamName,
					stBindValue = item.stBindValue
				};
				int index = ParamBindings.FindIndex(existing => SameBinding(existing, record));
				if (index >= 0)
				{
					ParamBindings[index] = record;
				}
				else
				{
					ParamBindings.Add(record);
				}
			}
		}
		return IMVS_OK;
	}

	/// <summary>按模块参数删除绑定。</summary>
	public static int IMVS_DelModuleParamBinding(IntPtr handle, ref ImvsSdkDefine.IMVS_UNBIND_MODULE_PARAM_INFO_LIST pstModuParamInfo)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		lock (Sync)
		{
			for (int i = 0; i < pstModuParamInfo.nNum; i++)
			{
				ImvsSdkDefine.IMVS_UNBIND_MODULE_PARAM_INFO item = pstModuParamInfo.astBindModuVarList[i];
				ParamBindings.RemoveAll(existing => existing.nModuleId == item.nModuleId && SameText(existing.strParamName, item.strParamName));
			}
		}
		return IMVS_OK;
	}

	/// <summary>按全局变量侧删除绑定。</summary>
	public static int IMVS_UnBindGlobalVarParam(IntPtr handle, IntPtr pstGlobalVarInfo)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (pstGlobalVarInfo == IntPtr.Zero)
		{
			return ImvsSdkDefine.IMVS_EC_NULL_PTR;
		}
		ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO_LIST list = Marshal.PtrToStructure<ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO_LIST>(pstGlobalVarInfo);
		lock (Sync)
		{
			for (int i = 0; i < list.nNum; i++)
			{
				ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO item = list.astBindGlobalVarList[i];
				ParamBindings.RemoveAll(existing => existing.nModuleId == item.nModuleId && SameText(existing.strParamName, item.strParamName));
			}
		}
		return IMVS_OK;
	}

	/// <summary>分页查询某模块作为绑定来源的记录，以全局变量侧列表结构返回。</summary>
	public static int IMVS_GetBindGlobalVarParam(IntPtr handle, uint nModuleId, int nIndex, int nQueNum, IntPtr pGlobalVarInfo)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (pGlobalVarInfo == IntPtr.Zero)
		{
			return ImvsSdkDefine.IMVS_EC_NULL_PTR;
		}
		if (nIndex < 0 || nQueNum <= 0)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO[] page;
		uint total;
		lock (Sync)
		{
			List<ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO> matches = ParamBindings.Where(binding => binding.nModuleId == nModuleId).ToList();
			total = (uint)matches.Count;
			page = matches.Skip(nIndex).Take(Math.Min(nQueNum, BindingPageSize)).ToArray();
		}
		ImvsSdkDefine.IMVS_GET_BIND_GLOBALVAR_PARAM_INFO_LIST result = AllocateWithArrays<ImvsSdkDefine.IMVS_GET_BIND_GLOBALVAR_PARAM_INFO_LIST>();
		result.nTotalNum = total;
		result.nNum = (uint)page.Length;
		for (int i = 0; i < page.Length; i++)
		{
			result.astBindGlobalVarList[i] = new ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO
			{
				nModuleId = page[i].nModuleId,
				eGlobalVarType = page[i].eVarType,
				strParamName = page[i].strParamName,
				stBindValue = page[i].stBindValue
			};
		}
		Marshal.StructureToPtr(result, pGlobalVarInfo, false);
		return IMVS_OK;
	}

	/// <summary>分页查询某模块作为绑定来源的记录，以模块参数侧列表结构返回。</summary>
	public static int IMVS_GetModuleParamBindingList(IntPtr handle, uint nModuleId, int nIndex, int nQueNum, IntPtr pGlobalVarInfo)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (pGlobalVarInfo == IntPtr.Zero)
		{
			return ImvsSdkDefine.IMVS_EC_NULL_PTR;
		}
		if (nIndex < 0 || nQueNum <= 0)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO[] page;
		uint total;
		lock (Sync)
		{
			List<ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO> matches = ParamBindings.Where(binding => binding.nModuleId == nModuleId).ToList();
			total = (uint)matches.Count;
			page = matches.Skip(nIndex).Take(Math.Min(nQueNum, BindingPageSize)).ToArray();
		}
		ImvsSdkDefine.IMVS_GET_BIND_MODULE_PARAM_INFO_LIST result = AllocateWithArrays<ImvsSdkDefine.IMVS_GET_BIND_MODULE_PARAM_INFO_LIST>();
		result.nTotalNum = total;
		result.nNum = (uint)page.Length;
		for (int i = 0; i < page.Length; i++)
		{
			result.astBindModuVarList[i] = page[i];
		}
		Marshal.StructureToPtr(result, pGlobalVarInfo, false);
		return IMVS_OK;
	}

	private static bool SameBinding(ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO left, ImvsSdkDefine.IMVS_BIND_MODULE_PARAM_INFO right)
	{
		return left.nModuleId == right.nModuleId
			&& SameText(left.strParamName, right.strParamName)
			&& left.stBindValue.stVariableValue.stModuleParam.nModuleId == right.stBindValue.stVariableValue.stModuleParam.nModuleId
			&& SameText(left.stBindValue.stVariableValue.stModuleParam.byParamName, right.stBindValue.stVariableValue.stModuleParam.byParamName);
	}

	private static bool SameText(byte[] left, byte[] right)
	{
		return string.Equals(ReadFixedString(left), ReadFixedString(right), StringComparison.Ordinal);
	}

	/// <summary>
	/// 创建值类型实例并把其中所有定长封送数组（含嵌套结构体、结构体数组内的）分配为等长空数组，
	/// 使 <see cref="Marshal.StructureToPtr"/> 可写入。
	/// </summary>
	private static T AllocateWithArrays<T>() where T : struct
	{
		object boxed = Activator.CreateInstance<T>();
		AllocateArrays(boxed, typeof(T));
		return (T)boxed;
	}

	private static void AllocateArrays(object boxed, Type type)
	{
		foreach (System.Reflection.FieldInfo field in type.GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public))
		{
			Type fieldType = field.FieldType;
			if (fieldType.IsArray)
			{
				MarshalAsAttribute attribute = field.GetCustomAttributes(typeof(MarshalAsAttribute), false)
					.Cast<MarshalAsAttribute>()
					.FirstOrDefault();
				if (attribute == null || attribute.SizeConst <= 0)
				{
					continue;
				}
				Type elementType = fieldType.GetElementType();
				Array array = Array.CreateInstance(elementType, attribute.SizeConst);
				field.SetValue(boxed, array);
				if (IsComplexStruct(elementType))
				{
					for (int i = 0; i < array.Length; i++)
					{
						object element = array.GetValue(i);
						AllocateArrays(element, elementType);
						array.SetValue(element, i);
					}
				}
			}
			else if (IsComplexStruct(fieldType))
			{
				object nested = field.GetValue(boxed);
				AllocateArrays(nested, fieldType);
				field.SetValue(boxed, nested);
			}
		}
	}

	private static bool IsComplexStruct(Type type)
	{
		return type.IsValueType && !type.IsPrimitive && !type.IsEnum;
	}
}
