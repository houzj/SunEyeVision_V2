namespace SunEyeVision.SourceCommon.PlatformSDKCS;

internal class MvdSdkResultCommon
{
	public struct PointFCommon
	{
		public float X;

		public float Y;
	}

	public struct PointICommon
	{
		public int X;

		public int Y;
	}

	public struct RectICommon
	{
		public PointICommon RectPoint;

		public int RectWidth;

		public int RectHeight;
	}

	public struct RectFCommon
	{
		public PointFCommon RectPoint;

		public float RectWidth;

		public float RectHeight;
	}

	public struct RectBoxCommon
	{
		public PointFCommon CenterPoint;

		public float BoxWidth;

		public float BoxHeight;

		public float Angle;
	}

	public struct LineCommon
	{
		public PointFCommon StartPoint;

		public PointFCommon EndPoint;

		public float Angle;
	}

	public struct CircleCommon
	{
		public PointFCommon CenterPoint;

		public float Radius;
	}

	public struct AnnulusCommon
	{
		public PointFCommon CenterPoint;

		public float InnerRadius;

		public float OuterRadius;

		public float StartAngle;

		public float AngleExtend;
	}

	public struct PolygonCommon
	{
		public int PointNum;

		public PointFCommon[] VertexPoints;
	}

	public struct DefectFixtureCommon
	{
		public float MinWidth;

		public float MaxWidth;

		public float AverageWidth;

		public float ApproximateArea;
	}

	public struct FixtureCommon
	{
		public PointFCommon InitPoint;

		public float InitAngle;

		public float InitScaleX;

		public float InitScaleY;

		public PointFCommon RunPoint;

		public float RunAngle;

		public float RunScaleX;

		public float RunScaleY;
	}

	public struct EllipseCommon
	{
		public PointFCommon CenterPoint;

		public float MajorRadius;

		public float MinorRadius;

		public float Angle;
	}

	/// <summary>
	/// 图像像素格式
	/// </summary>
	public enum PixelFormatCommon
	{
		COMM_PIXEL_NULL = 0,
		COMM_PIXEL_MONO_08 = 17301505,
		COMM_PIXEL_RGB24_C3 = 35127316,
		COMM_PIXEL_RGB24_P3 = 35127329
	}

	public struct ImageHeadComm
	{
		public uint DataLen;

		public int Width;

		public int Height;

		public PixelFormatCommon Pixelformat;
	}

	public struct ImageCommon
	{
		public ImageHeadComm ImageHead;

		public byte[] ImageData;
	}

	/// <summary>
	/// 版本信息
	/// </summary>
	public enum COMM_DATA_VERSION_INFO
	{
		/// <summary>
		/// CH: Vm4.4.0 | EN: Vm4.4.0
		/// </summary>
		COMM_DATA_VERSION_440
	}

	/// <summary>
	/// 数据来源
	/// </summary>
	public enum COMM_DATA_SOURCE_INFO
	{
		/// <summary>
		/// CH: MvdSDK数据 | EN: MvdSDK data
		/// </summary>
		COMM_DATA_SOURCE_MVDSDK,
		/// <summary>
		/// CH: VmSDK数据 | EN: VmSDK data
		/// </summary>
		COMM_DATA_SOURCE_VMSDK
	}

	/// <summary>
	/// 图像图形数据类型
	/// </summary>
	public enum COMM_BASE_DATA_TYPE
	{
		/// <summary>
		/// CH: 无效数据 | EN: Invalid Data
		/// NULL
		/// </summary>
		COMM_BASE_TYPE_UNDEFINED,
		/// <summary>
		/// CH: 图像数据 | EN: Image data
		/// ImageBaseData
		/// </summary>
		COMM_BASE_TYPE_IMAGE_DATA,
		/// <summary>
		/// CH: 整型点 | EN: Point_I
		/// Point
		/// </summary>
		COMM_GRAP_TYPE_POINT_I,
		/// <summary>
		/// CH: 浮点型点 | EN: Float Point
		/// PointF
		/// </summary>
		COMM_GRAP_TYPE_POINT_F,
		/// <summary>
		/// CH: 不带角度的矩形 | EN: RectI
		/// RectBox
		/// </summary>
		COMM_GRAP_TYPE_RECT_I,
		/// <summary>
		/// CH: 不带角度的矩形 | EN: RectF
		/// RectBox
		/// </summary>
		COMM_GRAP_TYPE_RECT_F,
		COMM_GRAP_TYPE_RECT_BOX,
		/// <summary>
		/// CH: 圆形 | EN: Circle
		/// Circle
		/// </summary>
		COMM_GRAP_TYPE_CIRCLE,
		/// <summary>
		/// CH: 圆弧 | EN: Annulus
		/// Annulus
		/// </summary>
		COMM_GRAP_TYPE_ANNULUS,
		/// <summary>
		/// CH: 多边形 | EN: Polygon
		/// Polygon
		/// </summary>
		COMM_GRAP_TYPE_POLYGON,
		/// <summary>
		/// CH: 椭圆 | EN: Ellipse
		/// Ellipse
		/// </summary>
		COMM_GRAP_TYPE_ELLIPSE,
		/// <summary>
		/// CH: 直线 | EN: Line
		/// Ellipse
		/// </summary>
		COMM_GRAP_TYPE_LINE
	}

	/// <summary>
	/// CH: 像素格式 MONO8 | EN: MONO8 pixel format
	/// </summary>
	public const int COMM_IMG_FORMAT_MONO8 = 17301505;

	/// <summary>
	/// CH: 像素格式 RGB24 C3 | EN: RGB24 C3 pixel format
	/// </summary>
	public const int COMM_IMG_FORMAT_RGB24_C3 = 35127316;

	/// <summary>
	/// CH: 像素格式 RGB24 P3 | EN: RGB24 P3 pixel format
	/// </summary>
	public const int COMM_IMG_FORMAT_RGB24_P3 = 35127329;
}
