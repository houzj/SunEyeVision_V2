using System;
using System.Collections.Generic;
using VM.Core;
using VM.PlatformSDKCS;

namespace ShellModuleCs;

/// \addtogroup 脚本
/// @{
/// <summary>
/// @~chinese 脚本结果 @~english Shell Result
/// </summary>
public class ShellResult : CModuleResultBase
{
	private DynamicOutput dynamicOutput;

	/// <summary>
	/// 模块ID
	/// </summary>
	private uint m_nModuleId;

	private VmModule moduTool;

	/// @endcond
	/// <summary>
	/// @~chinese 结果显示 @~english Result Show
	/// </summary>
	public string ResultShow { get; internal set; }

	/// <summary>
	/// @~chinese 模块状态 @~english ModuStatus
	/// </summary>
	public int ModuStatus { get; internal set; }

	/// @cond
	/// <summary>
	/// 结果缓存 加速获取
	/// </summary>
	internal ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX? ModuleResult { get; set; }

	/// @cond
	/// <summary>
	/// @~chinese 构造函数 @~english Constructor
	/// </summary>
	public ShellResult()
	{
		ResultShow = "";
		ModuStatus = 0;
	}

	/// <summary>
	/// @~chinese 构造函数 @~english Constructor
	/// </summary>
	public ShellResult(uint nModuId, VmModule aModuTool)
	{
		m_nModuleId = nModuId;
		ResultShow = "";
		ModuStatus = 0;
		moduTool = aModuTool;
		dynamicOutput = new DynamicOutput(aModuTool);
	}

	/// <summary>
	/// 剔除指定字符
	/// </summary>
	private string DeleteSpecifyChar(string strInput, string strFlag)
	{
		string text = strInput;
		if (strInput.Length > 0)
		{
			string text2 = strInput.Substring(0, 1);
			if (strFlag == text2)
			{
				text = strInput.Substring(1, strInput.Length - 1);
			}
			if (text.Length > 0)
			{
				string text3 = text.Substring(text.Length - 1, 1);
				if (strFlag == text3)
				{
					text = text.Remove(text.Length - 1, 1);
				}
			}
		}
		return text;
	}

	/// @endcond
	/// <summary>
	/// 获取整型结果
	/// </summary>
	/// <param name="strParam">结果名称</param>
	/// <returns>结果数据</returns>
	public IntDataArray GetOutputInt(string strParam)
	{
		IntDataArray result = default;
		if (ModuleResult.HasValue)
		{
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data iMVS_MODULE_RESULT_INFO_LIST_EX_Data = ServerSDKManager.serverSDKManager.mModuleManager.PreProData(ModuleResult.Value);
			for (int i = 0; i < iMVS_MODULE_RESULT_INFO_LIST_EX_Data.nResultNum; i++)
			{
				if (iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nParamType != 1)
				{
					continue;
				}
				string text = DeleteSpecifyChar(iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName, "%");
				if (strParam == text)
				{
					result.nValueNum = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueNum;
					result.pIntVal = new int[result.nValueNum];
					for (int j = 0; j < result.nValueNum; j++)
					{
						result.pIntVal[j] = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].pIntValue[j];
					}
					break;
				}
			}
		}
		return result;
	}

	/// <summary>
	/// 获取浮点型结果
	/// </summary>
	/// <param name="strParam">结果名称</param>
	/// <returns>结果数据</returns>
	public FloatDataArray GetOutputFloat(string strParam)
	{
		FloatDataArray result = default;
		if (ModuleResult.HasValue)
		{
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data iMVS_MODULE_RESULT_INFO_LIST_EX_Data = ServerSDKManager.serverSDKManager.mModuleManager.PreProData(ModuleResult.Value);
			for (int i = 0; i < iMVS_MODULE_RESULT_INFO_LIST_EX_Data.nResultNum; i++)
			{
				if (iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nParamType != 2)
				{
					continue;
				}
				string text = DeleteSpecifyChar(iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName, "%");
				if (strParam == text)
				{
					result.nValueNum = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueNum;
					result.pFloatVal = new float[result.nValueNum];
					for (int j = 0; j < result.nValueNum; j++)
					{
						result.pFloatVal[j] = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].pFloatValue[j];
					}
					break;
				}
			}
		}
		return result;
	}

	/// <summary>
	/// 获取字符串型结果
	/// </summary>
	/// <param name="strParam">结果名称</param>
	/// <returns>结果数据</returns>
	public StringDataArray GetOutputString(string strParam)
	{
		StringDataArray result = default;
		if (ModuleResult.HasValue)
		{
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data iMVS_MODULE_RESULT_INFO_LIST_EX_Data = ServerSDKManager.serverSDKManager.mModuleManager.PreProData(ModuleResult.Value);
			for (int i = 0; i < iMVS_MODULE_RESULT_INFO_LIST_EX_Data.nResultNum; i++)
			{
				if (iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nParamType != 3)
				{
					continue;
				}
				string text = DeleteSpecifyChar(iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName, "%");
				if (strParam == text)
				{
					result.nValueNum = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueNum;
					result.astStringVal = new StringData[result.nValueNum];
					for (int j = 0; j < result.nValueNum; j++)
					{
						result.astStringVal[j].strValue = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].pStringValue[j].strValue;
					}
					break;
				}
			}
		}
		return result;
	}

	/// <summary>
	/// 获取二进制数据型输出
	/// </summary>
	/// <param name="strParam">结果名称</param>
	/// <returns>结果数据</returns>
	public StringDataArray GetOutputByteArray(string strParam)
	{
		StringDataArray result = default;
		if (ModuleResult.HasValue)
		{
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data iMVS_MODULE_RESULT_INFO_LIST_EX_Data = ServerSDKManager.serverSDKManager.mModuleManager.PreProData(ModuleResult.Value);
			for (int i = 0; i < iMVS_MODULE_RESULT_INFO_LIST_EX_Data.nResultNum; i++)
			{
				if (iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nParamType != 6)
				{
					continue;
				}
				string text = DeleteSpecifyChar(iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName, "%");
				if (strParam == text)
				{
					result.nValueNum = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueNum;
					result.astStringVal = new StringData[result.nValueNum];
					for (int j = 0; j < result.nValueNum; j++)
					{
						result.astStringVal[j].strValue = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].pByteValue[j].strValue;
					}
					break;
				}
			}
		}
		return result;
	}

	/// <summary>
	/// 获取图像型结果
	/// </summary>
	/// <param name="strParam">结果名称</param>
	/// <returns>结果数据</returns>
	[Obsolete("CH: 弃用,推荐(GetOutputImageV2(string strParam) | EN: Obsolete,recommend(GetOutputImageV2(string strParam)", false)]
	public ImageDataArray GetOutputImage(string strParam)
	{
		ImageDataArray result = default;
		if (ModuleResult.HasValue)
		{
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data iMVS_MODULE_RESULT_INFO_LIST_EX_Data = ServerSDKManager.serverSDKManager.mModuleManager.PreProData(ModuleResult.Value);
			for (int i = 0; i < iMVS_MODULE_RESULT_INFO_LIST_EX_Data.nResultNum; i++)
			{
				if (iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nParamType != 4)
				{
					continue;
				}
				string text = DeleteSpecifyChar(iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName, "%");
				if (strParam == text)
				{
					result.nValueNum = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueNum;
					result.aImageVal = new ByteArrayData[result.nValueNum];
					for (int j = 0; j < result.nValueNum; j++)
					{
						byte[] data = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].pImageValue[j].GetData(bUseMemPool: false);
						result.aImageVal[j].nDataLen = (uint)(data?.Length ?? 0);
						result.aImageVal[j].pData = data;
					}
					break;
				}
			}
		}
		return result;
	}

	/// <summary>
	/// 获取图像型结果
	/// </summary>
	/// <param name="strParam">结果名称</param>
	/// <returns>结果数据</returns>
	public ImageBaseData GetOutputImageV2(string strParam)
	{
		return dynamicOutput?.GetOutputImageV2(strParam);
	}

	/// <summary>
	/// 获取点输出集合
	/// </summary>
	/// <param name="strParam">结果名称</param>
	/// <returns>结果数据</returns>
	public List<PointF> GetOutputPointArray(string strParam)
	{
		return dynamicOutput?.GetOutputPointArray(strParam);
	}

	/// <summary>
	/// 获取直线输出集合
	/// </summary>
	/// <param name="strParam">结果名称</param>
	/// <returns>结果数据</returns>
	public List<Line> GetOutputLineArray(string strParam)
	{
		return dynamicOutput?.GetOutputLineArray(strParam);
	}

	/// <summary>
	/// 获取圆输出集合(弃用)
	/// </summary>
	/// <param name="strParam">结果名称</param>
	/// <returns>结果数据</returns>
	public List<Circle> GetOutputCircleArray(string strParam)
	{
		return dynamicOutput?.GetOutputCircleArray(strParam);
	}

	/// <summary>
	/// 获取带角度矩形输出集合
	/// </summary>
	/// <param name="strParam">结果名称</param>
	/// <returns>结果数据</returns>
	public List<RectBox> GetOutputBoxArray(string strParam)
	{
		return dynamicOutput?.GetOutputRectBoxArray(strParam);
	}

	/// <summary>
	/// 获取无角度矩形(浮点型)输出集合
	/// </summary>
	/// <param name="strParam">结果名称</param>
	/// <returns>结果数据</returns>
	public List<RectF> GetOutputRectArray(string strParam)
	{
		return dynamicOutput?.GetOutputRectFArray(strParam);
	}

	/// <summary>
	/// 获取位置修正输出集合
	/// </summary>
	/// <param name="strParam">结果名称</param>
	/// <returns>结果数据</returns>
	public List<Fixture> GetOutputFixtureArray(string strParam)
	{
		return dynamicOutput?.GetOutputFixtureArray(strParam);
	}

	/// <summary>
	/// 获取圆环输出集合
	/// </summary>
	/// <param name="strParam">结果名称</param>
	/// <returns>结果数据</returns>
	public List<Annulus> GetOutputAnnulusArray(string strParam)
	{
		return dynamicOutput?.GetOutputAnnulusArray(strParam);
	}

	/// <summary>
	/// 获取多边形输出集合
	/// </summary>
	/// <param name="strParam">结果名称</param>
	/// <returns>结果数据</returns>
	public List<Polygon> GetOutputPolygonArray(string strParam)
	{
		return dynamicOutput?.GetOutputPolygonArray(strParam);
	}

	/// <summary>
	/// 获取椭圆输出集合
	/// </summary>
	/// <param name="strParam">结果名称</param>
	/// <returns>结果数据</returns>
	public List<Ellipse> GetOutputEllipseArray(string strParam)
	{
		return dynamicOutput?.GetOutputEllipseArray(strParam);
	}
}
