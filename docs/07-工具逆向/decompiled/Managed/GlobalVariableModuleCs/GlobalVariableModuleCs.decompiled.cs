using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using Apps.XmlParser.ParamTab;
using Apps.XmlParser.Variable;
using VM.Core;
using VM.PlatformSDKCS;
using VMControls.Interface;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.Default | DebuggableAttribute.DebuggingModes.DisableOptimizations | DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints | DebuggableAttribute.DebuggingModes.EnableEditAndContinue)]
[assembly: AssemblyTitle("GlobalVariableModuleCs")]
[assembly: AssemblyDescription("")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("Microsoft")]
[assembly: AssemblyProduct("GlobalVariableModuleCs")]
[assembly: AssemblyCopyright("Copyright © Microsoft 2020")]
[assembly: AssemblyTrademark("")]
[assembly: ComVisible(false)]
[assembly: Guid("a2951f76-5b59-45e7-947f-e4e8c0bc401a")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: TargetFramework(".NETFramework,Version=v4.6.1", FrameworkDisplayName = ".NET Framework 4.6.1")]
[assembly: AssemblyVersion("1.0.0.0")]
namespace GlobalVariableModuleCs;

public class GlobalVariableModuleTool : VmModule, IVarModule
{
	private VariableManager varManager = null;

	private uint VarValueReportUseCount = 0u;

	public override bool IsGlobalModu => true;

	bool IVarModule.VarValueReportEnable
	{
		set
		{
			if (value)
			{
				if (VarValueReportUseCount == 0)
				{
					ServerSDKManager.serverSDKManager.mModuleManager.SetVarReportState(ID, 1);
				}
				VarValueReportUseCount++;
			}
			else if (VarValueReportUseCount != 0)
			{
				VarValueReportUseCount--;
				if (VarValueReportUseCount == 0)
				{
					ServerSDKManager.serverSDKManager.mModuleManager.SetVarReportState(ID, 0);
				}
			}
		}
	}

	private event EventHandler VarValueReport;

	event EventHandler IVarModule.VarValueReportEvent
	{
		add
		{
			VarValueReport += value;
		}
		remove
		{
			VarValueReport -= value;
		}
	}

	/// <summary>
	/// CH: 构造函数 | EN: Constructor
	/// </summary>
	public GlobalVariableModuleTool()
	{
	}

	/// <summary>
	/// CH: 构造函数 | EN: Constructor
	/// </summary>
	public GlobalVariableModuleTool(object param)
		: base(param, "GlobalVariableModule")
	{
		varManager = new VariableManager(this);
	}

	public GlobalVariableModuleTool(ISubjectModel proxyModule)
		: base(proxyModule)
	{
	}

	public override void InitGlobalIo()
	{
		base.InitGlobalIo();
		GlobalVarHelper.InitGlobalVarOutputIO(IsParastic ? HostModule : this);
	}

	protected override void ReloadModuleData()
	{
		try
		{
			for (int num = ((Collection<VmIO>)(object)Outputs).Count - 1; num >= 0; num--)
			{
				((Collection<VmIO>)(object)Outputs)[num].Dispose();
			}
			InitDynamicIO();
		}
		catch
		{
		}
	}

	/// <summary>
	/// CH: 设置全局变量 | EN：Set global var
	/// </summary>
	public void SetGlobalVar(string strParam, string strVal)
	{
		if (string.IsNullOrEmpty(strParam) || strVal == null)
		{
			throw new VmException(-536870911);
		}
		string text = "GlobalScipt-" + strParam;
		int num = 0;
		num = ((Encoding.UTF8.GetByteCount(strVal) <= 256) ? ServerSDKAPI.IMVS_SetParamValue(CVmObjectBase.mhandle, 13000u, text, strVal) : ServerSDKManager.serverSDKManager.mModuleManager.SetBinaryData(13000u, text, StringUtil.UTF8GetBytesPadZero(strVal)));
		if (num != 0)
		{
			VmException ex = new VmException(num);
			throw ex;
		}
	}

	/// <summary>
	/// CH: 获取全局变量 | EN：Get global var
	/// </summary>
	public string GetGlobalVar(string strParam)
	{
		if (string.IsNullOrEmpty(strParam))
		{
			throw new VmException(-536870911);
		}
		string text = "";
		string paramName = "GlobalScipt-" + strParam;
		byte[] data = new byte[0];
		int binaryData = GetBinaryData(13000u, paramName, ref data);
		if (binaryData != 0)
		{
			VmException ex = new VmException(binaryData);
			throw ex;
		}
		return StringUtil.UTF8GetString(data);
	}

	/// <summary>
	/// CH: 获取所有全局变量 | EN：Get all global var
	/// </summary>
	/// <returns></returns>
	public List<GlobalVarInfo> GetAllGlobalVar()
	{
		List<GlobalVarInfo> list = new List<GlobalVarInfo>();
		try
		{
			List<VarItem> varList = new List<VarItem>();
			varManager?.GetAllVar(ref varList);
			if (varList != null && varList.Count > 0)
			{
				for (int i = 0; i < varList.Count; i++)
				{
					list.Add(new GlobalVarInfo
					{
						strValueName = RealName(varList[i].Name),
						strValue = varList[i].Value,
						bCommEnable = varList[i].IsCommInit,
						strValueType = varList[i].Type,
						strRemark = varList[i].RemarkInfo
					});
				}
			}
		}
		catch (Exception ex)
		{
			throw ex;
		}
		return list;
	}

	/// <summary>
	/// 设置变量int类型数据
	/// @~english Set int value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="intList">数据</param>
	public void SetVarInt(string varName, int[] intList)
	{
		varManager?.SetVarIntValue(varName, intList);
	}

	/// <summary>
	/// 设置变量float类型数据
	/// @~english Set float value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="floatList">数据</param>
	public void SetVarFloat(string varName, float[] floatList)
	{
		varManager?.SetVarFloatValue(varName, floatList);
	}

	/// <summary>
	/// 设置变量string类型数据
	/// @~english Set string value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stringList">数据</param>
	public void SetVarString(string varName, string[] stringList)
	{
		varManager?.SetVarStringValue(varName, stringList);
	}

	/// <summary>
	/// 设置变量byte类型数据
	/// @~english Set byte value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stBytesData">数据</param>
	public void SetVarByte(string varName, ByteArrayData stBytesData)
	{
		if (stBytesData.pData != null && stBytesData.nDataLen != 0)
		{
			varManager?.SetVarByteValue(varName, stBytesData.pData);
		}
	}

	/// <summary>
	/// 设置变量图像类型数据
	/// @~english Set IMAGE value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stImageData">数据</param>
	public void SetVarImage(string varName, ImageBaseData stImageData)
	{
		varManager?.SetVarImageValue(varName, stImageData);
	}

	/// <summary>
	/// 设置变量点类型数据
	/// @~english Set Point value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="pointList">数据</param>
	public void SetVarPoint(string varName, List<VM.PlatformSDKCS.PointF> pointList)
	{
		varManager?.SetVarPointValue(varName, pointList);
	}

	/// <summary>
	/// 设置变量RectBox类型数据
	/// @~english Set RectBox value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stRoiBox">数据</param>
	public void SetVarBox(string varName, List<RectBox> stRoiBox)
	{
		varManager?.SetVarBox(varName, stRoiBox);
	}

	/// <summary>
	/// 设置变量圆环类型数据
	/// @~english Set Annulus value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stAnnulus">数据</param>
	public void SetVarAnnulus(string varName, List<Annulus> stAnnulus)
	{
		varManager?.SetVarAnnulus(varName, stAnnulus);
	}

	/// <summary>
	/// 设置变量椭圆数据
	/// @~english Set Ellipse value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stEllipse">数据</param>
	public void SetVarEllipse(string varName, List<Ellipse> stEllipse)
	{
		varManager?.SetVarEllipse(varName, stEllipse);
	}

	/// <summary>
	/// 设置变量直线数据
	/// @~english Set Line value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stLine">数据</param>
	public void SetVarLine(string varName, List<Line> stLine)
	{
		varManager?.SetVarLine(varName, stLine);
	}

	/// <summary>
	/// 设置变量矩形数据
	/// @~english Set Rect value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stRectF">数据</param>
	public void SetVarRect(string varName, List<RectF> stRectF)
	{
		varManager?.SetVarRect(varName, stRectF);
	}

	/// <summary>
	/// 设置变量位置修正数据
	/// @~english Set Rect value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stFixture">数据</param>
	public void SetVarFixture(string varName, List<Fixture> stFixture)
	{
		varManager?.SetVarFixture(varName, stFixture);
	}

	/// <summary>
	/// 设置变量多边形数据
	/// @~english Set Rect value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stRectF">数据</param>
	public void SetVarPolygon(string varName, List<Polygon> stPolygon)
	{
		varManager?.SetVarPolygon(varName, stPolygon);
	}

	/// <summary>
	/// 获取变量int类型数据
	/// @~english Get int value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	public IntDataArray GetVarInt(string varName)
	{
		if (varManager == null)
		{
			return default;
		}
		return varManager.GetVarIntValue(varName);
	}

	/// <summary>
	/// 获取变量float类型数据
	/// @~english Get float value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	public FloatDataArray GetVarFloat(string varName)
	{
		if (varManager == null)
		{
			return default;
		}
		return varManager.GetVarFloatValue(varName);
	}

	/// <summary>
	/// 获取变量string类型数据
	/// @~english Get string value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	public string[] GetVarString(string varName)
	{
		return varManager?.GetVarStringValue(varName);
	}

	/// <summary>
	/// 获取变量byte类型数据
	/// @~english Get byte value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	public ByteArrayData GetVarByte(string varName)
	{
		if (varManager == null)
		{
			return default;
		}
		return varManager.GetVarByteStringValue(varName);
	}

	/// <summary>
	/// 获取变量图像类型数据
	/// @~english Get image value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	public ImageBaseData GetVarImage(string varName)
	{
		return varManager?.GetVarImageData(varName);
	}

	/// <summary>
	/// 获取变量点类型数据
	/// @~english Get point value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	public List<VM.PlatformSDKCS.PointF> GetVarPoint(string varName)
	{
		return varManager?.GetVarPointArray(varName);
	}

	/// <summary>
	/// 获取变量直线类型数据
	/// @~english Get line value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	public List<Line> GetVarLine(string varName)
	{
		return varManager?.GetVarLineArray(varName);
	}

	/// <summary>
	/// 获取变量椭圆类型数据
	/// @~english Get Ellipse value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	public List<Ellipse> GetVarEllipse(string varName)
	{
		return varManager?.GetVarEllipseArray(varName);
	}

	/// <summary>
	/// 获取变量Rectbox类型数据
	/// @~english Get RectBox value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	public List<RectBox> GetVarBox(string varName)
	{
		return varManager?.GetVarRectBoxArray(varName);
	}

	/// <summary>
	/// 获取变量矩形类型数据
	/// @~english Get rect value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	public List<RectF> GetVarRect(string varName)
	{
		return varManager?.GetVarRectFArray(varName);
	}

	/// <summary>
	/// 获取变量圆环类型数据
	/// @~english Get Annulus value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	public List<Annulus> GetVarAnnulus(string varName)
	{
		return varManager?.GetVarAnnulusArray(varName);
	}

	/// <summary>
	/// 获取变量修正位置类型数据
	/// @~english Get Fixture value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	public List<Fixture> GetVarFixture(string varName)
	{
		return varManager?.GetVarFixtureArray(varName);
	}

	/// <summary>
	/// 获取变量多边形类型数据
	/// @~english Get Fixture value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	public List<Polygon> GetVarPolygon(string varName)
	{
		return varManager?.GetVarPolygonArray(varName);
	}

	private int GetBinaryData(uint moduleId, string paramName, ref byte[] data, uint recvTimeOut = 3000u)
	{
		ImvsSdkDefine.IMVS_GET_BINARY_LENGTH_INFO strValue = new ImvsSdkDefine.IMVS_GET_BINARY_LENGTH_INFO
		{
			strName = StringUtil.UTF8GetFixLenBytes(paramName, 256)
		};
		int num = ServerSDKAPI.IMVS_GetBinaryLength(CVmObjectBase.mhandle, moduleId, ref strValue, recvTimeOut);
		if (num != 0)
		{
			return num;
		}
		if (strValue.nBinaryLength == 0)
		{
			return 0;
		}
		ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO strValue2 = new ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO
		{
			strName = StringUtil.UTF8GetFixLenBytes(paramName, 256),
			nBinaryDataMallocSize = strValue.nBinaryLength,
			nBinaryLength = strValue.nBinaryLength
		};
		data = new byte[strValue.nBinaryLength];
		GCHandle gCHandle = GCHandle.Alloc(data, GCHandleType.Pinned);
		try
		{
			strValue2.pBinaryData = gCHandle.AddrOfPinnedObject();
			if (!gCHandle.IsAllocated)
			{
				return -536870911;
			}
			num = ServerSDKAPI.IMVS_GetBinaryData(CVmObjectBase.mhandle, moduleId, ref strValue2, recvTimeOut);
			if (num != 0)
			{
				data = null;
				return num;
			}
			gCHandle.Free();
		}
		catch (Exception)
		{
			throw;
		}
		finally
		{
			if (gCHandle.IsAllocated)
			{
				gCHandle.Free();
			}
		}
		return 0;
	}

	private string RealName(string name)
	{
		try
		{
			if (string.IsNullOrEmpty(name))
			{
				return null;
			}
			if (name.First() == '%' && name.Last() == '%' && name.Length > 1)
			{
				return name.Substring(1, name.Length - 2);
			}
			return name;
		}
		catch
		{
			return "";
		}
	}

	private string GetSplitValue(string paramValue, char splitChar)
	{
		if (string.IsNullOrEmpty(paramValue))
		{
			return null;
		}
		string[] array = paramValue.Split(splitChar);
		return (array.Length > 1) ? array[1] : null;
	}

	void IVarModule.VarValueReport(object obj)
	{
		if (obj == null || !(obj is List<VmIO> list))
		{
			return;
		}
		list.ForEach((VmIO p) =>
		{
			VarItem varitem = new VarItem();
			varitem.Type = p.TypeName;
			varitem.Name = p.Name;
			object value = p.Value;
			if (p.IsLeafNode && value != null)
			{
				string[] valueArray = null;
				if (varitem.Type == "int")
				{
					valueArray = Array.ConvertAll(value as int?[], (int? s) => s.ToString());
				}
				else if (varitem.Type == "float")
				{
					valueArray = Array.ConvertAll(value as float?[], (float? s) => s.ToString());
				}
				else if (varitem.Type == "string")
				{
					valueArray = Array.ConvertAll(value as ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX[], (ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX s) => s.strValue);
				}
				varitem.ValueArray = valueArray;
			}
			VarValueReport?.Invoke(this, new ValueEventArgs
			{
				Value = varitem
			});
			((IVmIO)((IEnumerable<VmIO>)Outputs).FirstOrDefault((VmIO x) => x.Name == varitem.Name))?.OnVarIOChanged(new ValueEventArgs
			{
				Value = varitem
			});
		});
	}
}
public struct GlobalVarInfo
{
	/// <summary>
	/// 通信初始化 标志位
	/// </summary>
	public bool bCommEnable;

	/// <summary>
	/// 全局变量名称
	/// </summary>
	public string strValueName;

	/// <summary>
	/// 变量类型 string, int, float
	/// </summary>
	public string strValueType;

	/// <summary>
	/// 全局变量值
	/// </summary>
	public string strValue;

	/// <summary>
	/// 全局变量注释信息
	/// </summary>
	public string strRemark;
}
