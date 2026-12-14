using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using VM.Core;
using VM.PlatformSDKCS;

namespace ShellModuleCs;

/// \addtogroup 脚本
/// @{
/// <summary>
/// @~chinese 脚本参数 @~english Shell Param
/// </summary>
public class ShellParam : CModuleParamBase
{
	/// @cond
	private DynamicInput dynamicInput;

	/// @cond
	/// <summary>
	/// @~chinese 构造函数 @~english Constructor
	/// </summary>
	public ShellParam(uint moduleID)
		: base(moduleID)
	{
		dynamicInput = new DynamicInput(moduleID);
	}

	public void SetInputImage_V2(string strParamName, ImageBaseData stImageData)
	{
		dynamicInput?.SetInputImage_V2(strParamName, stImageData);
	}

	public new void SetInputBytes(string strName, BytesData stBytesData)
	{
		ImvsSdkDefine.IMVS_MODULE_INPUT_DATA_INFO pstBytesInfo = default;
		string text = strName;
		text = "%" + strName + "%";
		pstBytesInfo.strParamName = StringUtil.UTF8GetFixLenBytes(text, 128);
		pstBytesInfo.nDataLen = stBytesData.nDataLen;
		pstBytesInfo.pData = stBytesData.pData;
		int num = ServerSDKAPI.IMVS_SetInputBytes(CVmObjectBase.mhandle, ModuleID, ref pstBytesInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public new void SetInputString(string strName, InputStringData[] astStrData)
	{
		if (astStrData == null)
		{
			throw new VmException(-536870911);
		}
		ImvsSdkDefine.IMVS_INPUT_STRING_LIST_INFO pstStringListInfo = new ImvsSdkDefine.IMVS_INPUT_STRING_LIST_INFO
		{
			nNum = 1
		};
		string text = strName;
		text = "%" + strName + "%";
		ImvsSdkDefine.IMVS_INPUT_STRING_INFO structure = new ImvsSdkDefine.IMVS_INPUT_STRING_INFO
		{
			strParamName = StringUtil.UTF8GetFixLenBytes(text, 128)
		};
		if (astStrData.Length != 0)
		{
			structure.nValueNum = astStrData.Length;
			ImvsSdkDefine.IMVS_STRING_DATA_INFO[] array = new ImvsSdkDefine.IMVS_STRING_DATA_INFO[structure.nValueNum];
			for (int i = 0; i < astStrData.Length; i++)
			{
				array[i].strValue = StringUtil.UTF8GetFixLenBytes(astStrData[i].strValue, 4096);
			}
			Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_STRING_DATA_INFO));
			_ = astStrData.Length;
			structure.pstStringValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_STRING_DATA_INFO)) * astStrData.Length);
			List<byte> list = new List<byte>();
			ImvsSdkDefine.IMVS_STRING_DATA_INFO[] array2 = array;
			foreach (ImvsSdkDefine.IMVS_STRING_DATA_INFO iMVS_STRING_DATA_INFO in array2)
			{
				list.AddRange(DataTransf.Structure2Bytes(iMVS_STRING_DATA_INFO));
			}
			_ = list.Count;
			Marshal.Copy(list.ToArray(), 0, structure.pstStringValue, list.Count);
			pstStringListInfo.pstStringValueList = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_STRING_INFO)) * pstStringListInfo.nNum);
			Marshal.StructureToPtr(structure, pstStringListInfo.pstStringValueList, fDeleteOld: true);
		}
		int num = ServerSDKAPI.IMVS_SetInputString(CVmObjectBase.mhandle, ModuleID, ref pstStringListInfo);
		if (IntPtr.Zero != structure.pstStringValue)
		{
			Marshal.FreeHGlobal(structure.pstStringValue);
			structure.pstStringValue = IntPtr.Zero;
		}
		if (IntPtr.Zero != pstStringListInfo.pstStringValueList)
		{
			Marshal.FreeHGlobal(pstStringListInfo.pstStringValueList);
			pstStringListInfo.pstStringValueList = IntPtr.Zero;
		}
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public new void SetInputInt(string strName, int[] anIntVal)
	{
		if (anIntVal == null)
		{
			throw new VmException(-536870911);
		}
		ImvsSdkDefine.IMVS_INPUT_INT_LIST_INFO pstIntListInfo = new ImvsSdkDefine.IMVS_INPUT_INT_LIST_INFO
		{
			nNum = 1
		};
		string text = strName;
		text = "%" + strName + "%";
		ImvsSdkDefine.IMVS_INPUT_INT_INFO structure = new ImvsSdkDefine.IMVS_INPUT_INT_INFO
		{
			strParamName = StringUtil.UTF8GetFixLenBytes(text, 128)
		};
		if (anIntVal.Length != 0)
		{
			structure.nValueNum = anIntVal.Length;
			structure.pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * anIntVal.Length);
			List<byte> list = new List<byte>();
			foreach (int val in anIntVal)
			{
				list.AddRange(DataTransf.IntToByte(val));
			}
			Marshal.Copy(list.ToArray(), 0, structure.pIntValue, list.Count);
			pstIntListInfo.pstIntValueList = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_INT_INFO)) * pstIntListInfo.nNum);
			Marshal.StructureToPtr(structure, pstIntListInfo.pstIntValueList, fDeleteOld: true);
		}
		int num = ServerSDKAPI.IMVS_SetInputInt(CVmObjectBase.mhandle, ModuleID, ref pstIntListInfo);
		if (IntPtr.Zero != structure.pIntValue)
		{
			Marshal.FreeHGlobal(structure.pIntValue);
			structure.pIntValue = IntPtr.Zero;
		}
		if (IntPtr.Zero != pstIntListInfo.pstIntValueList)
		{
			Marshal.FreeHGlobal(pstIntListInfo.pstIntValueList);
			pstIntListInfo.pstIntValueList = IntPtr.Zero;
		}
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public new void SetInputFloat(string strName, float[] anFloatVal)
	{
		if (anFloatVal == null)
		{
			throw new VmException(-536870911);
		}
		ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO pstFloatListInfo = new ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO
		{
			nNum = 1
		};
		string text = strName;
		text = "%" + strName + "%";
		ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO structure = new ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO
		{
			strParamName = StringUtil.UTF8GetFixLenBytes(text, 128)
		};
		if (anFloatVal.Length != 0)
		{
			structure.nValueNum = anFloatVal.Length;
			structure.pFloatValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(float)) * anFloatVal.Length);
			List<byte> list = new List<byte>();
			foreach (float val in anFloatVal)
			{
				list.AddRange(DataTransf.FloatToByte(val));
			}
			Marshal.Copy(list.ToArray(), 0, structure.pFloatValue, list.Count);
			pstFloatListInfo.pstFloatValueList = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO)) * pstFloatListInfo.nNum);
			Marshal.StructureToPtr(structure, pstFloatListInfo.pstFloatValueList, fDeleteOld: true);
		}
		int num = ServerSDKAPI.IMVS_SetInputFloat(CVmObjectBase.mhandle, ModuleID, ref pstFloatListInfo);
		if (IntPtr.Zero != structure.pFloatValue)
		{
			Marshal.FreeHGlobal(structure.pFloatValue);
			structure.pFloatValue = IntPtr.Zero;
		}
		if (IntPtr.Zero != pstFloatListInfo.pstFloatValueList)
		{
			Marshal.FreeHGlobal(pstFloatListInfo.pstFloatValueList);
			pstFloatListInfo.pstFloatValueList = IntPtr.Zero;
		}
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	/// <summary>
	/// 设置动态输入矩形框数据
	/// </summary>
	/// <param name="strParamName">输入名称</param>
	/// <param name="stRoiBox">输入数据</param>
	/// <remarks><b>备注</b></remarks>
	/// <remarks> 仅当次执行起效 </remarks>
	public void SetInputBox(string strParamName, List<RectBox> stRoiBox)
	{
		dynamicInput?.SetInputBox(strParamName, stRoiBox);
	}

	/// <summary>
	/// 设置动态输入圆环ROI数据
	/// </summary>
	/// <param name="strParamName">输入名称</param>
	/// <param name="stAnnulus">输入数据</param>
	/// <remarks><b>备注</b></remarks>
	/// <remarks> 仅当次执行起效 </remarks>
	public void SetInputAnnulus(string strParamName, List<Annulus> stAnnulus)
	{
		dynamicInput?.SetInputAnnulus(strParamName, stAnnulus);
	}

	/// <summary>
	/// 设置动态输入圆形数据(弃用)
	/// </summary>
	/// <param name="strParamName">输入名称</param>
	/// <param name="stCircle">输入数据</param>
	/// <remarks><b>备注</b></remarks>
	/// <remarks> 仅当次执行起效 </remarks>
	public void SetInputCircle(string strParamName, List<Circle> stCircle)
	{
		dynamicInput?.SetInputCircle(strParamName, stCircle);
	}

	/// <summary>
	/// 设置动态输入椭圆形数据
	/// </summary>
	/// <param name="strParamName">输入名称</param>
	/// <param name="stEllipse">输入数据</param>
	/// <remarks><b>备注</b></remarks>
	/// <remarks> 仅当次执行起效 </remarks>
	public void SetInputEllipse(string strParamName, List<Ellipse> stEllipse)
	{
		dynamicInput?.SetInputEllipse(strParamName, stEllipse);
	}

	/// <summary>
	/// 设置动态输入线型数据
	/// </summary>
	/// <param name="strParamName">输入名称</param>
	/// <param name="stLine">输入数据</param>
	/// <remarks><b>备注</b></remarks>
	/// <remarks> 仅当次执行起效 </remarks>
	public void SetInputLine(string strParamName, List<Line> stLine)
	{
		dynamicInput?.SetInputLine(strParamName, stLine);
	}

	/// <summary>
	/// 设置动态输入点型数据
	/// </summary>
	/// <param name="strParamName">输入名称</param>
	/// <param name="stPointF">输入数据</param>
	/// <remarks><b>备注</b></remarks>
	/// <remarks> 仅当次执行起效 </remarks>
	public void SetInputPoint(string strParamName, List<PointF> stPointF)
	{
		dynamicInput?.SetInputPoint(strParamName, stPointF);
	}

	/// <summary>
	/// 设置动态输入位置修正数据
	/// </summary>
	/// <param name="strParamName">输入名称</param>
	/// <param name="stFixture">输入数据</param>
	/// <remarks><b>备注</b></remarks>
	/// <remarks> 仅当次执行起效 </remarks>
	public void SetInputFixture(string strParamName, Fixture stFixture)
	{
		dynamicInput?.SetInputFixture(strParamName, stFixture);
	}

	/// <summary>
	/// 设置动态输入矩形数据
	/// </summary>
	/// <param name="strParamName">输入名称</param>
	/// <param name="stRectF">输入数据</param>
	/// <remarks><b>备注</b></remarks>
	/// <remarks> 仅当次执行起效 </remarks>
	public void SetInputRect(string strParamName, List<RectF> stRectF)
	{
		dynamicInput?.SetInputRect(strParamName, stRectF);
	}

	/// <summary>
	/// 设置动态输入多边形数据
	/// </summary>
	/// <param name="strParamName">输入名称</param>
	/// <param name="stPolygon">输入数据</param>
	/// <remarks><b>备注</b></remarks>
	/// <remarks> 仅当次执行起效 </remarks>
	public void SetInputPolygon(string strParamName, List<Polygon> stPolygon)
	{
		dynamicInput?.SetInputPolygon(strParamName, stPolygon);
	}
}
