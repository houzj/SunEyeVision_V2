using System;
using System.Collections.Generic;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 变量模块基类 | Variable Module base class
/// </summary>
public interface IVarModule
{
	/// <summary>
	/// 内部接口，变量修改上报使能
	/// </summary>
	bool VarValueReportEnable { set; }

	/// <summary>
	/// 内部接口，变量修改上报
	/// </summary>
	event EventHandler VarValueReportEvent;

	/// <summary>
	/// 内部接口
	/// </summary>
	/// <param name="obj"></param>
	void VarValueReport(object obj);

	/// <summary>
	/// 设置变量int类型数据
	/// @~english Set int value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="intList">数据</param>
	void SetVarInt(string varName, int[] intList);

	/// <summary>
	/// 设置变量float类型数据
	/// @~english Set float value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="floatList">数据</param>
	void SetVarFloat(string varName, float[] floatList);

	/// <summary>
	/// 设置变量string类型数据
	/// @~english Set string value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stringList">数据</param>
	void SetVarString(string varName, string[] stringList);

	/// <summary>
	/// 设置变量byte类型数据
	/// @~english Set byte value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stBytesData">数据</param>
	void SetVarByte(string varName, ByteArrayData stBytesData);

	/// <summary>
	/// 设置变量图像类型数据
	/// @~english Set IMAGE value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stImageData">数据</param>
	void SetVarImage(string varName, ImageBaseData stImageData);

	/// <summary>
	/// 设置变量点类型数据
	/// @~english Set Point value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="pointList">数据</param>
	void SetVarPoint(string varName, List<PointF> pointList);

	/// <summary>
	/// 设置变量RectBox类型数据
	/// @~english Set RectBox value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stRoiBox">数据</param>
	void SetVarBox(string varName, List<RectBox> stRoiBox);

	/// <summary>
	/// 设置变量圆环类型数据
	/// @~english Set Annulus value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stAnnulus">数据</param>
	void SetVarAnnulus(string varName, List<Annulus> stAnnulus);

	/// <summary>
	/// 设置变量椭圆数据
	/// @~english Set Ellipse value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stEllipse">数据</param>
	void SetVarEllipse(string varName, List<Ellipse> stEllipse);

	/// <summary>
	/// 设置变量直线数据
	/// @~english Set Line value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stLine">数据</param>
	void SetVarLine(string varName, List<Line> stLine);

	/// <summary>
	/// 设置变量矩形数据
	/// @~english Set Rect value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stRectF">数据</param>
	void SetVarRect(string varName, List<RectF> stRectF);

	/// <summary>
	/// 设置变量位置修正数据
	/// @~english Set Rect value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stFixture">数据</param>
	void SetVarFixture(string varName, List<Fixture> stFixture);

	/// <summary>
	/// 设置变量多边形数据
	/// @~english Set Rect value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <param name="stRectF">数据</param>
	void SetVarPolygon(string varName, List<Polygon> stPolygon);

	/// <summary>
	/// 获取变量int类型数据
	/// @~english Get int value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	IntDataArray GetVarInt(string varName);

	/// <summary>
	/// 获取变量float类型数据
	/// @~english Get float value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	FloatDataArray GetVarFloat(string varName);

	/// <summary>
	/// 获取变量string类型数据
	/// @~english Get string value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	string[] GetVarString(string varName);

	/// <summary>
	/// 获取变量byte类型数据
	/// @~english Get byte value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	ByteArrayData GetVarByte(string varName);

	/// <summary>
	/// 获取变量图像类型数据
	/// @~english Get image value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	ImageBaseData GetVarImage(string varName);

	/// <summary>
	/// 获取变量点类型数据
	/// @~english Get point value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	List<PointF> GetVarPoint(string varName);

	/// <summary>
	/// 获取变量直线类型数据
	/// @~english Get line value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	List<Line> GetVarLine(string varName);

	/// <summary>
	/// 获取变量椭圆类型数据
	/// @~english Get Ellipse value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	List<Ellipse> GetVarEllipse(string varName);

	/// <summary>
	/// 获取变量Rectbox类型数据
	/// @~english Get RectBox value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	List<RectBox> GetVarBox(string varName);

	/// <summary>
	/// 获取变量矩形类型数据
	/// @~english Get rect value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	List<RectF> GetVarRect(string varName);

	/// <summary>
	/// 获取变量圆环类型数据
	/// @~english Get Annulus value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	List<Annulus> GetVarAnnulus(string varName);

	/// <summary>
	/// 获取变量修正位置类型数据
	/// @~english Get Fixture value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	List<Fixture> GetVarFixture(string varName);

	/// <summary>
	/// 获取变量多边形类型数据
	/// @~english Get Fixture value
	/// </summary>
	/// <param name="varName">变量名称</param>
	/// <returns></returns>
	List<Polygon> GetVarPolygon(string varName);
}
