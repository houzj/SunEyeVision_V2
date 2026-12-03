namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 图像数据类型
/// </summary>
public enum IMVS_MODULE_BASE_DATA_TYPE
{
	/// <summary>
	/// CH: 无效数据 | EN: Invalid Data
	/// NULL
	/// </summary>
	IMVS_BASE_TYPE_UNDEFINED,
	/// <summary>
	/// CH: 图像数据 | EN: Image data
	/// ImageBaseData
	/// </summary>
	IMVS_BASE_TYPE_IMAGE_DATA,
	/// <summary>
	/// CH: 浮点型点 | EN: Float Point
	/// PointF
	/// </summary>
	IMVS_GRAP_TYPE_POINT_F,
	/// <summary>
	/// CH: 矩形 | EN: Rect
	/// RectBox
	/// </summary>
	IMVS_GRAP_TYPE_RECT_I,
	IMVS_GRAP_TYPE_RECT_BOX,
	/// <summary>
	/// CH: 直线 | EN: Line
	/// Line
	/// </summary>
	IMVS_GRAP_TYPE_LINE,
	/// <summary>
	/// CH: 圆形 | EN: Circle
	/// Circle
	/// </summary>
	IMVS_GRAP_TYPE_CIRCLE,
	/// <summary>
	/// CH: 圆弧 | EN: Annulus
	/// Annulus
	/// </summary>
	IMVS_GRAP_TYPE_ANNULUS,
	/// <summary>
	/// CH: 缺陷检测修正信息 | EN: Defect fixture info
	/// DefectFixture
	/// </summary>
	IMVS_GRAP_TYPE_DEFECT_FIXTURE,
	/// <summary>
	/// CH: 轮廓点 | EN: Outline
	/// MatchOutline
	/// </summary>
	IMVS_GRAP_TYPE_MATCHOUTLINE,
	/// <summary>
	/// CH: 不带角度的矩形 | EN: Rect
	/// RectBox
	/// </summary>
	IMVS_GRAP_TYPE_RECT_F,
	/// <summary>
	/// CH: 位置修正 | EN: Fixture
	/// Fixture
	/// </summary>
	IMVS_GRAP_TYPE_FIXTURE,
	/// <summary>
	/// CH: 多边形 | EN: Polygon
	/// Polygon
	/// </summary>
	IMVS_GRAP_TYPE_POLYGON,
	/// <summary>
	/// CH: 整型 | EN: Int
	/// Int
	/// </summary>
	IMVS_GRAP_TYPE_INT,
	/// <summary>
	/// CH: 浮点型 | EN: Float
	/// Float
	/// </summary>
	IMVS_GRAP_TYPE_FLOAT,
	/// <summary>
	/// CH: 字符串型 | EN: String
	/// String
	/// </summary>
	IMVS_GRAP_TYPE_STRING,
	/// <summary>
	/// CH: 点集 | EN: Pointset
	/// Pointset
	/// </summary>
	IMVS_GRAP_TYPE_POINTSET,
	/// <summary>
	/// CH: 二进制 | EN: Byte
	/// Byte
	/// </summary>
	IMVS_GRAP_TYPE_BYTE,
	/// <summary>
	/// CH: 点 | EN: Point_I
	/// Point
	/// </summary>
	IMVS_GRAP_TYPE_POINT_I,
	/// <summary>
	///
	/// </summary>
	IMVS_GRAP_TYPE_CONTOURPOINTS,
	/// <summary>
	/// CH: 类别信息 | EN: Class Info
	/// Class Info
	/// </summary>
	IMVS_GRAP_TYPE_CLASSINFO,
	/// <summary>
	/// CH: 带有类别信息的图像 | EN: Image with class information
	/// Image with class information
	/// </summary>
	IMVS_GRAP_TYPE_PIXELIMAGE,
	/// <summary>
	/// CH: 位姿 | EN: Posture
	/// Posture
	/// </summary>
	IMVS_GRAP_TYPE_POSTURE,
	/// <summary>
	/// CH: 椭圆 | EN: Ellipse
	/// Ellipse
	/// </summary>
	IMVS_GRAP_TYPE_ELLIPSE,
	/// <summary>
	/// CH: 3D图像数据 | EN: Image data
	/// ImageBaseData
	/// </summary>
	IMVS_BASE_TYPE_IMAGE3D_DATA,
	/// <summary>
	/// CH: double | EN: Int
	/// Int
	/// </summary>
	IMVS_GRAP_TYPE_DOUBLE
}
