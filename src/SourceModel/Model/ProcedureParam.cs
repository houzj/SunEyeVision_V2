using System.Collections.Generic;
using SunEyeVision.SourceCommon.PlatformSDKCS;

namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// VmProcedure3D
/// </summary>
/// <summary>
/// CH: 流程参数类 | EN: Procedure Param Class
/// </summary>
public class ProcedureParam : CModuleParamBase
{
	private DynamicInput dynamicInput;

	private VmModule moduTool;

	/// <summary>
	/// 设置动态输入深度图像数据
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stImageData3D"></param>
	public void SetRangeImageData(string strParamName, RangeImageBaseData_V2 stImageData3D)
	{
		dynamicInput?.SetRangeImageData("%" + strParamName + "%", stImageData3D);
	}

	/// <summary>
	/// 设置动态输入3D图像数据
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stImageData3D"></param>
	public void SetImageData3D(string strParamName, ImageBaseData3D_V2 stImageData3D)
	{
		dynamicInput?.SetImageData3D("%" + strParamName + "%", stImageData3D);
	}

	/// <summary>
	/// CH: 构造函数 | EN: Constructor
	/// </summary>
	public ProcedureParam(uint moduleID)
		: base(moduleID)
	{
		dynamicInput = new DynamicInput(moduleID);
		moduTool = null;
	}

	/// <summary>
	/// CH: 构造函数 | EN: Constructor
	/// </summary>
	public ProcedureParam(uint moduleID, VmModule ModuTool)
		: base(moduleID)
	{
		if (ModuTool != null)
		{
			moduTool = ModuTool;
			dynamicInput = new DynamicInput(moduleID);
		}
	}

	/// <summary>
	/// 设置动态输入图像数据(仅当次执行起效)
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stImageData"></param>
	public void SetInputImage_V2(string strParamName, ImageBaseData stImageData)
	{
		dynamicInput?.SetInputImage_V2(strParamName, stImageData);
	}

	/// <summary>
	/// 设置动态输入矩形框数据(仅当次执行起效)
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stRoiBox"></param>
	public void SetInputBox(string strParamName, List<RectBox> stRoiBox)
	{
		dynamicInput?.SetInputBox(strParamName, stRoiBox);
	}

	/// <summary>
	/// 设置动态输入圆环ROI数据(仅当次执行起效)
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stAnnulus"></param>
	public void SetInputAnnulus(string strParamName, List<Annulus> stAnnulus)
	{
		dynamicInput?.SetInputAnnulus(strParamName, stAnnulus);
	}

	/// <summary>
	/// 设置动态输入圆形数据(仅当次执行起效)
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stCircle"></param>
	public void SetInputCircle(string strParamName, List<Circle> stCircle)
	{
		dynamicInput?.SetInputCircle(strParamName, stCircle);
	}

	/// <summary>
	/// 设置动态输入椭圆形数据(仅当次执行起效)
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stEllipse"></param>
	public void SetInputEllipse(string strParamName, List<Ellipse> stEllipse)
	{
		dynamicInput?.SetInputEllipse(strParamName, stEllipse);
	}

	/// <summary>
	/// 设置动态输入线型数据(仅当次执行起效)
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stLine"></param>
	public void SetInputLine(string strParamName, List<Line> stLine)
	{
		dynamicInput?.SetInputLine(strParamName, stLine);
	}

	/// <summary>
	/// 设置动态输入点型数据(仅当次执行起效)
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stPointF"></param>
	public void SetInputPoint(string strParamName, List<PointF> stPointF)
	{
		dynamicInput?.SetInputPoint(strParamName, stPointF);
	}

	/// <summary>
	/// 设置动态输入位置修正数据(仅当次执行起效)
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stFixture"></param>
	public void SetInputFixture(string strParamName, Fixture stFixture)
	{
		dynamicInput?.SetInputFixture(strParamName, stFixture);
	}

	/// <summary>
	/// 设置动态输入矩形数据(仅当次执行起效)
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stRectF"></param>
	public void SetInputRect(string strParamName, List<RectF> stRectF)
	{
		dynamicInput?.SetInputRect(strParamName, stRectF);
	}

	/// <summary>
	/// 设置动态输入类别信息数据(仅当次执行起效)
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stClassInfo"></param>
	public void SetInputClassInfo(string strParamName, List<ClassInfo> stClassInfo)
	{
		dynamicInput?.SetInputClassInfo(strParamName, stClassInfo);
	}

	/// <summary>
	/// 设置动态输入像素图像数据(仅当次执行起效)
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stPixelImage"></param>
	public void SetInputPixelImage(string strParamName, PixelImage stPixelImage)
	{
		dynamicInput?.SetInputPixelImage(strParamName, stPixelImage);
	}

	/// <summary>
	/// 设置动态输入多边形数据(仅当次执行起效)
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stPolygon"></param>
	public void SetInputPolygon(string strParamName, List<Polygon> stPolygon)
	{
		dynamicInput?.SetInputPolygon(strParamName, stPolygon);
	}

	/// <summary>
	/// 设置动态输入位姿数据(仅当次执行起效)
	/// </summary>
	/// <param name="strParamName"></param>
	/// <param name="stPosture"></param>
	public void SetInputPosture(string strParamName, List<Posture> stPosture)
	{
		dynamicInput?.SetInputPosture(strParamName, stPosture);
	}

	/// <summary>
	/// 获取所有输入名称信息（CONTOURPOINTS、POINTSET、小写的image,这三种类型不支持）
	/// </summary>
	public List<VmDynamicIODefine.IoNameInfo> GetAllInputNameInfo()
	{
		return dynamicInput?.GetAllInputNameInfo();
	}
}
