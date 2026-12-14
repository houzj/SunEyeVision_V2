using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using SunEyeVision.Core;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.XmlParser.Variable;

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
	/// 原厂 ShellHelper.GetVarResult（ShellHelper.cs:21-241）：读全局变量/本地变量模块的当前值。
	/// 逐行迁移，仅类型改名（VmIO→SevIO、VmException→SevCoreException、
	/// Hik.Util.StringUtil→SunEyeVision.Util.StringUtil、VariableManager 同名）。
	/// </summary>
	public static ObservableCollection<string> GetVarResult(SevIO filter)
	{
		List<string> listResult = new List<string>();
		if (filter != null && filter.Root != null && !string.IsNullOrEmpty(filter.Name))
		{
			try
			{
				VariableManager variableManager = new VariableManager(filter.Root);
				switch (filter.TypeName)
				{
				case "int":
				{
					IntDataArray varIntValue = variableManager.GetVarIntValue(filter.Name);
					if (varIntValue.nValueNum > 0)
					{
						listResult.AddRange(varIntValue.pIntVal.Select((int p) => p.ToString()));
					}
					break;
				}
				case "float":
				{
					FloatDataArray varFloatValue = variableManager.GetVarFloatValue(filter.Name);
					if (varFloatValue.nValueNum > 0)
					{
						listResult.AddRange(varFloatValue.pFloatVal.Select((float p) => p.ToString()));
					}
					break;
				}
				case "string":
				{
					string[] varStringValue = variableManager.GetVarStringValue(filter.Name);
					if (varStringValue == null || varStringValue.Length == 0)
					{
						break;
					}
					string[] array = varStringValue;
					foreach (string text2 in array)
					{
						if (!string.IsNullOrWhiteSpace(text2))
						{
							listResult.Add(text2);
						}
					}
					break;
				}
				case "byte":
				{
					ByteArrayData varByteStringValue = variableManager.GetVarByteStringValue(filter.Name);
					if (varByteStringValue.pData != null && varByteStringValue.nDataLen != 0)
					{
						string text = SunEyeVision.Util.StringUtil.BytesToString(varByteStringValue.pData);
						if (!string.IsNullOrWhiteSpace(text))
						{
							listResult.Add(text);
						}
					}
					break;
				}
				case "IMAGE":
				{
					ImageBaseData varImageData = variableManager.GetVarImageData(filter.Name, isMemoryCopy: false, isGetImage: false);
					if (varImageData.Width > 0 && varImageData.Height > 0)
					{
						listResult.Add(varImageData.Width.ToString());
						listResult.Add(varImageData.Height.ToString());
						listResult.Add(varImageData.Pixelformat.ToString());
					}
					break;
				}
				case "ROIBOX":
				{
					List<RectBox> varRectBoxArray = variableManager.GetVarRectBoxArray(filter.Name);
					if (varRectBoxArray != null && varRectBoxArray.Count > 0)
					{
						varRectBoxArray.ForEach((RectBox q) =>
						{
							listResult.Add(q.CenterPoint.X.ToString());
							listResult.Add(q.CenterPoint.Y.ToString());
							listResult.Add(q.BoxWidth.ToString());
							listResult.Add(q.BoxHeight.ToString());
							listResult.Add(q.Angle.ToString());
						});
					}
					break;
				}
				case "ROIANNULUS":
				{
					List<Annulus> varAnnulusArray = variableManager.GetVarAnnulusArray(filter.Name);
					if (varAnnulusArray != null && varAnnulusArray.Count > 0)
					{
						varAnnulusArray.ForEach((Annulus q) =>
						{
							listResult.Add(q.CenterPoint.X.ToString());
							listResult.Add(q.CenterPoint.Y.ToString());
							listResult.Add(q.InnerRadius.ToString());
							listResult.Add(q.OuterRadius.ToString());
							listResult.Add(q.StartAngle.ToString());
							listResult.Add(q.AngleExtend.ToString());
						});
					}
					break;
				}
				case "ROIPOLYGON":
				{
					List<Polygon> varPolygonArray = variableManager.GetVarPolygonArray(filter.Name);
					if (varPolygonArray == null || varPolygonArray.Count <= 0)
					{
						break;
					}
					varPolygonArray.ForEach((Polygon q) =>
					{
						if (q.VertexPoints != null && q.VertexPoints.Length != 0)
						{
							SunEyeVision.PlatformSDKCS.PointF[] vertexPoints = q.VertexPoints;
							foreach (SunEyeVision.PlatformSDKCS.PointF pointF in vertexPoints)
							{
								listResult.Add(pointF.X.ToString());
								listResult.Add(pointF.Y.ToString());
							}
						}
					});
					break;
				}
				case "POINT":
				{
					List<SunEyeVision.PlatformSDKCS.PointF> varPointArray = variableManager.GetVarPointArray(filter.Name);
					if (varPointArray != null && varPointArray.Count > 0)
					{
						varPointArray.ForEach((SunEyeVision.PlatformSDKCS.PointF q) =>
						{
							listResult.Add(q.X.ToString());
							listResult.Add(q.Y.ToString());
						});
					}
					break;
				}
				case "LINE":
				{
					List<Line> varLineArray = variableManager.GetVarLineArray(filter.Name);
					if (varLineArray != null && varLineArray.Count > 0)
					{
						varLineArray.ForEach((Line q) =>
						{
							listResult.Add(q.StartPoint.X.ToString());
							listResult.Add(q.StartPoint.Y.ToString());
							listResult.Add(q.EndPoint.X.ToString());
							listResult.Add(q.EndPoint.Y.ToString());
						});
					}
					break;
				}
				case "FIXTURE":
				{
					List<Fixture> varFixtureArray = variableManager.GetVarFixtureArray(filter.Name);
					if (varFixtureArray != null && varFixtureArray.Count > 0)
					{
						varFixtureArray.ForEach((Fixture q) =>
						{
							listResult.Add(q.stInitPoint.X.ToString());
							listResult.Add(q.stInitPoint.Y.ToString());
							listResult.Add(q.fInitAngle.ToString());
							listResult.Add(q.fInitScaleX.ToString());
							listResult.Add(q.fInitScaleY.ToString());
							listResult.Add(q.stRunPoint.X.ToString());
							listResult.Add(q.stRunPoint.Y.ToString());
							listResult.Add(q.fRunAngle.ToString());
							listResult.Add(q.fRunScaleX.ToString());
							listResult.Add(q.fRunScaleY.ToString());
						});
					}
					break;
				}
				case "Rect":
				{
					List<RectF> varRectFArray = variableManager.GetVarRectFArray(filter.Name);
					if (varRectFArray != null && varRectFArray.Count > 0)
					{
						varRectFArray.ForEach((RectF q) =>
						{
							listResult.Add(q.RectPoint.X.ToString());
							listResult.Add(q.RectPoint.Y.ToString());
							listResult.Add(q.RectWidth.ToString());
							listResult.Add(q.RectHeight.ToString());
						});
					}
					break;
				}
				case "ELLIPSE":
				{
					List<Ellipse> varEllipseArray = variableManager.GetVarEllipseArray(filter.Name);
					if (varEllipseArray != null && varEllipseArray.Count > 0)
					{
						varEllipseArray.ForEach((Ellipse q) =>
						{
							listResult.Add(q.CenterPoint.X.ToString());
							listResult.Add(q.CenterPoint.Y.ToString());
							listResult.Add(q.MajorRadius.ToString());
							listResult.Add(q.MinorRadius.ToString());
							listResult.Add(q.Angle.ToString());
						});
					}
					break;
				}
				}
			}
			catch (SevCoreException ex)
			{
				string message = string.Format("GetVarResult error, {0}{1}", AppLocalizationService.GetLang("errCode:"), ex.errorCode.ToString("X"));
				LogHelper.moduleLog.Error(message);
			}
		}
		else
		{
			LogHelper.moduleLog.Error("GetVarResult error.");
		}
		if (listResult.Count <= 0)
		{
			return CurVarNullValues;
		}
		return new ObservableCollection<string>(listResult);
	}

	/// <summary>
	/// 原厂 GetLatestResult 的输出段（ShellRun.xaml.cs:956-970）：打开参数页时用 IO 当前值回填。
	/// </summary>
	/// <summary>
	/// 原厂 GetLatestResult 的输入段（ShellRun.xaml.cs:905-955，PyShellRun 同构 407-445）：
	/// 回调到达/打开页时回填输入行。分支：无源=无结果占位；TRIGGER_STRING=置空；
	/// 全局变量(13000)/本地变量模块=GetVarResult；本模块结果=GetIOResultByCallBack；
	/// 常量=GetIOResult；其余（上游 IO 现值）=GetIOResult。dataResult 为 null（打开页无本轮结果）
	/// 时跳过结果分支，只回填变量/常量现值。
	/// </summary>
	public static void RefreshInputVars(
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data? dataResult, IEnumerable<ShellDynamicIO> items)
	{
		foreach (ShellDynamicIO item in items)
		{
			if (item.IoDataSource == null)
			{
				item.ShellInputVarA = CurVarNullValues;
				continue;
			}
			SevIO relateIO = item.IoDataSource.RelateIO;
			if (relateIO == null)
			{
				continue;
			}
			if (relateIO.FullName.Contains("TRIGGER_STRING"))
			{
				item.ShellInputVarA = null;
				continue;
			}
			uint rootId = relateIO.Root?.ID ?? 0u;
			if (rootId == 13000 || ServerSDKManager.serverSDKManager.mModuleManager.CheckLocalVariableModule((int)rootId))
			{
				item.ShellInputVarA = GetVarResult(relateIO);
				continue;
			}
			uint? ioRoot = relateIO.Root?.ID;
			uint resultModuleId = dataResult?.nModuleID ?? uint.MaxValue;
			if (dataResult != null && ioRoot.HasValue && ioRoot.GetValueOrDefault() == resultModuleId && relateIO is not SevConstantIO)
			{
				item.ShellInputVarA = GetIOResultByCallBack(dataResult.Value, relateIO);
			}
			else if (relateIO is SevConstantIO)
			{
				item.ShellInputVarA = GetIOResult(relateIO);
			}
			else
			{
				item.ShellInputVarA = GetIOResult(relateIO);
			}
		}
	}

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
