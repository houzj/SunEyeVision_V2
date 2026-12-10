using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using SunEyeVision.Core;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 脚本变量表「运行结果回填」的原厂逐行迁移。仅替换类型名（VmIO→SevIO、VmIOManager→本类），
/// 取值规则与判据不变。
///
/// 来源：
/// - 打开参数页取当前值：ShellRun.xaml.cs:906-976（GetLatestResult），本类只迁输出段 :956-970；
/// - 运行中结果回调回填：ShellRun.xaml.cs:801-863（GetRealResult），本类只迁输出段 :843-857；
/// - ShellHelper.GetIOResult / GetIOResultByCallBack / GetLeafIOResult：
///   ShellCommonControl/ShellHelper.cs:243-301、404-448；
/// - VmIOManager.GetLeafIOResultByCallBack：
///   Apps.XmlParser/VmIOManager.cs:11-75。
/// 原厂反编译源位于 legacy/docs/07-工具逆向/decompiled/ModuleControls/ 与 Managed/Apps.XmlParser.Project/。
/// </summary>
public static class ShellVariableResultHelper
{
	/// <summary>原厂 ShellHelper.CurVarNullValues（ShellHelper.cs:19）。</summary>
	private static readonly ObservableCollection<string> CurVarNullValues =
		new ObservableCollection<string> { AppLocalizationService.GetLang("Lang_RstEpt") };

	/// <summary>
	/// 原厂 GetLatestResult 的输出段（ShellRun.xaml.cs:956-970）：打开参数页时用 IO 当前值回填。
	/// </summary>
	public static void RefreshOutputVars(IEnumerable<ShellDynamicIO> items)
	{
		if (items == null)
		{
			return;
		}
		foreach (ShellDynamicIO item2 in items)
		{
			if (item2.IoDataSource == null)
			{
				item2.ShellOutputVarA = CurVarNullValues;
			}
			else
			{
				item2.ShellOutputVarA = GetIOResult(item2.IoDataSource);
			}
		}
	}

	/// <summary>
	/// 原厂 GetRealResult 的输出段（ShellRun.xaml.cs:843-857）：结果回调到达时按模块 ID 回填。
	/// </summary>
	public static void RefreshOutputVars(
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data dataResult, IEnumerable<ShellDynamicIO> items)
	{
		if (items == null)
		{
			return;
		}
		foreach (ShellDynamicIO item2 in items)
		{
			if (item2.IoDataSource == null)
			{
				item2.ShellOutputVarA = CurVarNullValues;
			}
			else if (item2.IoDataSource.Root?.ID == dataResult.nModuleID)
			{
				item2.ShellOutputVarA = GetIOResultByCallBack(dataResult, item2.IoDataSource);
			}
		}
	}

	/// <summary>原厂 ShellHelper.GetIOResultByCallBack（ShellHelper.cs:243-271）。</summary>
	public static ObservableCollection<string> GetIOResultByCallBack(
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data resultInfo, SevIO filter)
	{
		if (filter == null)
		{
			LogHelper.moduleLog.Error("io is null");
			return CurVarNullValues;
		}
		List<string> list = new List<string>();
		if (filter.IsLeafNode)
		{
			list = GetLeafIOResultByCallBack(resultInfo, filter);
		}
		else
		{
			foreach (SevIO item in filter.GetAllLeafIO())
			{
				List<string> leafIOResultByCallBack = GetLeafIOResultByCallBack(resultInfo, item);
				if (leafIOResultByCallBack.Count > 0)
				{
					list.AddRange(leafIOResultByCallBack);
				}
			}
		}
		if (list.Count <= 0)
		{
			return CurVarNullValues;
		}
		return new ObservableCollection<string>(list);
	}

	/// <summary>原厂 ShellHelper.GetIOResult（ShellHelper.cs:273-301）。</summary>
	public static ObservableCollection<string> GetIOResult(SevIO filter)
	{
		if (filter == null)
		{
			LogHelper.moduleLog.Error("io is null");
			return CurVarNullValues;
		}
		List<string> list = new List<string>();
		if (filter.IsLeafNode)
		{
			list = GetLeafIOResult(filter.Value as Array, filter.TypeName);
		}
		else
		{
			foreach (SevIO item in filter.GetAllLeafIO())
			{
				List<string> leafIOResult = GetLeafIOResult(item.Value as Array, item.TypeName);
				if (leafIOResult.Count > 0)
				{
					list.AddRange(leafIOResult);
				}
			}
		}
		if (list.Count <= 0)
		{
			return CurVarNullValues;
		}
		return new ObservableCollection<string>(list);
	}

	/// <summary>原厂 VmIOManager.GetLeafIOResultByCallBack（VmIOManager.cs:11-75）。</summary>
	private static List<string> GetLeafIOResultByCallBack(
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data resultInfo, SevIO vmIO)
	{
		List<string> list = new List<string>();
		if (vmIO == null)
		{
			LogHelper.Error("leaf io is null");
			return list;
		}
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data? iMVS_MODULE_RESULT_INFO_EX_Data = null;
		iMVS_MODULE_RESULT_INFO_EX_Data = resultInfo.pInfo.FirstOrDefault(
			(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data p) => p.strParamName == vmIO.Name);
		if (!iMVS_MODULE_RESULT_INFO_EX_Data.HasValue)
		{
			LogHelper.Error("result is null");
			return list;
		}
		switch (vmIO.TypeName)
		{
			case "int":
				if (iMVS_MODULE_RESULT_INFO_EX_Data.Value.nParamType == 1
					&& iMVS_MODULE_RESULT_INFO_EX_Data.Value.nValueNum > 0)
				{
					list.AddRange(iMVS_MODULE_RESULT_INFO_EX_Data.Value.pIntValue.Select((int p) => p.ToString()));
				}
				break;
			case "float":
				if (iMVS_MODULE_RESULT_INFO_EX_Data.Value.nParamType == 2
					&& iMVS_MODULE_RESULT_INFO_EX_Data.Value.nValueNum > 0)
				{
					list.AddRange(iMVS_MODULE_RESULT_INFO_EX_Data.Value.pFloatValue.Select((float p) => p.ToString()));
				}
				break;
			case "string":
				{
					if (iMVS_MODULE_RESULT_INFO_EX_Data.Value.nParamType != 3
						|| iMVS_MODULE_RESULT_INFO_EX_Data.Value.nValueNum <= 0)
					{
						break;
					}
					for (int num2 = 0; num2 < iMVS_MODULE_RESULT_INFO_EX_Data.Value.nValueNum; num2++)
					{
						if (num2 < iMVS_MODULE_RESULT_INFO_EX_Data.Value.pStringValue.Length
							&& !string.IsNullOrWhiteSpace(iMVS_MODULE_RESULT_INFO_EX_Data.Value.pStringValue[num2].strValue))
						{
							list.Add(iMVS_MODULE_RESULT_INFO_EX_Data.Value.pStringValue[num2].strValue);
						}
					}
					break;
				}
			case "byte":
				{
					if (iMVS_MODULE_RESULT_INFO_EX_Data.Value.nParamType != 6
						|| iMVS_MODULE_RESULT_INFO_EX_Data.Value.nValueNum <= 0)
					{
						break;
					}
					for (int num = 0; num < iMVS_MODULE_RESULT_INFO_EX_Data.Value.nValueNum; num++)
					{
						if (num < iMVS_MODULE_RESULT_INFO_EX_Data.Value.pByteValue.Length
							&& !string.IsNullOrWhiteSpace(iMVS_MODULE_RESULT_INFO_EX_Data.Value.pByteValue[num].strValue))
						{
							list.Add(iMVS_MODULE_RESULT_INFO_EX_Data.Value.pByteValue[num].strValue);
						}
					}
					break;
				}
			default:
				LogHelper.Info("filter.ParamValueType is unknown");
				break;
		}
		return list;
	}

	/// <summary>原厂 ShellHelper.GetLeafIOResult（ShellHelper.cs:404-448）。</summary>
	private static List<string> GetLeafIOResult(Array array, string typeName)
	{
		List<string> list = new List<string>();
		if (array != null && !string.IsNullOrEmpty(typeName))
		{
			foreach (object item in array)
			{
				if (item == null)
				{
					continue;
				}
				switch (typeName)
				{
					case "int":
					case "float":
						list.Add(item.ToString());
						break;
					case "string":
						{
							string text = "";
							if (item is ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX)
							{
								text = ((ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX)item).strValue;
							}
							else if (item is string text2)
							{
								text = text2;
							}
							if (!string.IsNullOrWhiteSpace(text))
							{
								list.Add(text);
							}
							break;
						}
					case "byte":
						if (item is ImvsSdkDefine.IMVS_MODULE_BYTEDATA_VALUE_EX_Data iMVS_MODULE_BYTEDATA_VALUE_EX_Data
							&& !string.IsNullOrWhiteSpace(iMVS_MODULE_BYTEDATA_VALUE_EX_Data.strValue))
						{
							list.Add(iMVS_MODULE_BYTEDATA_VALUE_EX_Data.strValue);
						}
						break;
				}
			}
		}
		return list;
	}
}
