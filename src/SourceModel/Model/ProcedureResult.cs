using System.Collections.Generic;
using SunEyeVision.SourceCommon.PlatformSDKCS;

namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// CH: 流程结果类 | EN: Procedure Result Class
/// </summary>
public class ProcedureResult : CModuleResultBase
{
	/// <summary>
	/// 流程ID
	/// </summary>
	private uint m_nModuleId;

	private VmModule moduTool;

	private DynamicOutput dynamicOutput;

	/// <summary>
	/// CH: 错误码 | EN: Error Code
	/// </summary>
	public override uint ErrorCode
	{
		get
		{
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX? iMVS_MODULE_RESULT_INFO_LIST_EX = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleOneResult(m_nModuleId);
			if (iMVS_MODULE_RESULT_INFO_LIST_EX.HasValue)
			{
				return iMVS_MODULE_RESULT_INFO_LIST_EX.Value.nErrorCode;
			}
			return 0u;
		}
	}

	/// <summary>
	/// CH: 模块执行耗时 | EN: Module Run Time
	/// </summary>
	public override float ModuRunTime
	{
		get
		{
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX? iMVS_MODULE_RESULT_INFO_LIST_EX = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleOneResult(m_nModuleId);
			if (iMVS_MODULE_RESULT_INFO_LIST_EX.HasValue)
			{
				return iMVS_MODULE_RESULT_INFO_LIST_EX.Value.fModuleTime;
			}
			return 0f;
		}
	}

	/// <summary>
	/// 获取深度图像结果（整个图像）
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns> 图像型结果</returns> 
	public RangeImageBaseData_V2 GetOutputRangeImage(string strParam)
	{
		return dynamicOutput?.GetOutputRangeImage(strParam);
	}

	/// <summary>
	/// 获取深度图像结果（整个图像）
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns> 图像型结果</returns> 
	public ImageBaseData3D_V2 GetOutputImageBaseData3D(string strParam)
	{
		return dynamicOutput?.GetOutputImageBaseData3D(strParam);
	}

	/// <summary>
	/// CH: 构造函数 | EN: Constructor
	/// </summary>
	public ProcedureResult()
	{
		m_nModuleId = 0u;
		moduTool = null;
	}

	/// <summary>
	/// CH: 构造函数 | EN: Constructor
	/// </summary>
	public ProcedureResult(uint nModuId)
	{
		m_nModuleId = nModuId;
		moduTool = null;
	}

	/// <summary>
	/// CH: 构造函数 | EN: Constructor
	/// </summary>
	public ProcedureResult(uint nModuId, VmModule ModuTool)
	{
		m_nModuleId = nModuId;
		moduTool = ModuTool;
		dynamicOutput = new DynamicOutput(ModuTool);
	}

	/// <summary>
	/// 获取整型输出(结果为空时nValueNum为0且pIntVal和nReserved为null)
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public IntDataArray GetOutputInt(string strParam)
	{
		return (dynamicOutput != null) ? dynamicOutput.GetOutputInt(strParam) : default(IntDataArray);
	}

	/// <summary>
	/// 获取浮点型输出(结果为空时nValueNum为0且pFloatVal和nReserved为null)
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public FloatDataArray GetOutputFloat(string strParam)
	{
		return (dynamicOutput != null) ? dynamicOutput.GetOutputFloat(strParam) : default(FloatDataArray);
	}

	public StringDataArray GetOutputString(string strParam)
	{
		return (dynamicOutput != null) ? dynamicOutput.GetOutputString(strParam) : default(StringDataArray);
	}

	/// <summary>
	/// 获取二进制数据型输出(结果为空时strValue为null)
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public StringData GetOutputByteArray(string strParam)
	{
		return (dynamicOutput != null) ? dynamicOutput.GetOutputByteArray(strParam) : default(StringData);
	}

	/// <summary>
	/// 获取图像结果（整个图像）
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns> 图像型结果</returns> 
	public ImageBaseData GetOutputImageV2(string strParam)
	{
		return dynamicOutput?.GetOutputImageV2(strParam);
	}

	/// <summary>
	/// 获取椭圆输出集合
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public List<Ellipse> GetOutputEllipseArray(string strParam)
	{
		return dynamicOutput?.GetOutputEllipseArray(strParam);
	}

	/// <summary>
	/// 获取点输出集合
	/// <param name="strParam">参数名称</param>
	/// </summary>
	public List<PointF> GetOutputPointArray(string strParam)
	{
		return dynamicOutput?.GetOutputPointArray(strParam);
	}

	/// <summary>
	/// 获取直线输出集合
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public List<Line> GetOutputLineArray(string strParam)
	{
		return dynamicOutput?.GetOutputLineArray(strParam);
	}

	/// <summary>
	/// 获取圆输出集合
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public List<Circle> GetOutputCircleArray(string strParam)
	{
		return dynamicOutput?.GetOutputCircleArray(strParam);
	}

	/// <summary>
	/// 获取带角度矩形输出集合
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public List<RectBox> GetOutputBoxArray(string strParam)
	{
		return dynamicOutput?.GetOutputRectBoxArray(strParam);
	}

	/// <summary>
	/// 获取无角度矩形(浮点型)输出集合
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public List<RectF> GetOutputRectArray(string strParam)
	{
		return dynamicOutput?.GetOutputRectFArray(strParam);
	}

	/// <summary>
	/// 获取位置修正输出集合
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public List<Fixture> GetOutputFixtureArray(string strParam)
	{
		return dynamicOutput?.GetOutputFixtureArray(strParam);
	}

	/// <summary>
	/// 获取圆环输出集合
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public List<Annulus> GetOutputAnnulusArray(string strParam)
	{
		return dynamicOutput?.GetOutputAnnulusArray(strParam);
	}

	/// <summary>
	/// 获取类别信息输出集合
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public List<ClassInfo> GetOutputClassInfoArray(string strParam)
	{
		return dynamicOutput?.GetOutputClassInfoArray(strParam);
	}

	/// <summary>
	/// 获取带类别信息的图(界面可根据类别信息将灰度图显示成彩图)
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public PixelImage GetOutputPixelImage(string strParam)
	{
		return dynamicOutput?.GetOutputPixelImage(strParam);
	}

	/// <summary>
	/// 获取位姿集合
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public List<Posture> GetOutputPostureArray(string strParam)
	{
		return dynamicOutput?.GetOutputIoPostureArray(strParam);
	}

	/// <summary>
	/// 获取多边形输出集合
	/// </summary>
	/// <param name="strParam">参数名称</param>
	/// <returns></returns>
	public List<Polygon> GetOutputPolygonArray(string strParam)
	{
		return dynamicOutput?.GetOutputPolygonArray(strParam);
	}

	/// <summary>
	/// 获取所有输出名称信息（CONTOURPOINTS、POINTSET、小写的image,这三种类型不支持）
	/// </summary>
	/// <returns></returns>
	public List<VmDynamicIODefine.IoNameInfo> GetAllOutputNameInfo()
	{
		return dynamicOutput?.GetAllOutputNameInfo();
	}
}
