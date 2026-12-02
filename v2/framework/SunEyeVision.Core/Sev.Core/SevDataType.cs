using System;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Core;

/// <summary>
/// Vm数据类型集合
/// </summary>
public static class SevDataType
{
	/// <summary>
	/// 深度图像
	/// </summary>
	public class SevRangeImageData : ISevRangeImageData
	{
		/// <summary>
		/// 深度图像数据
		/// </summary>
		public IntPtr rangeData;

		/// <summary>
		/// 深度图像数据长度
		/// </summary>
		public int rangeDataLenth;

		/// <summary>
		/// 亮度图像数据
		/// </summary>
		public SevImageData intensityImageData;

		/// <summary>
		/// 深度图像宽度
		/// </summary>
		public int rangeWidth;

		/// <summary>
		/// 深度图像高度
		/// </summary>
		public int rangeHeight;

		/// <summary>
		/// 深度图像像素格式
		/// </summary>
		public int rangeImageFormat;

		/// <summary>
		/// X偏移量
		/// </summary>
		public int xoffset;

		/// <summary>
		/// Y偏移量
		/// </summary>
		public int yoffset;

		/// <summary>
		/// Z偏移量
		/// </summary>
		public int zoffset;

		/// <summary>
		/// X比例
		/// </summary>
		public float xscale;

		/// <summary>
		/// Y比例
		/// </summary>
		public float yscale;

		/// <summary>
		/// Z比例
		/// </summary>
		public float zscale;

		IntPtr ISevRangeImageData.RangeData => rangeData;

		int ISevRangeImageData.RangeDataLenth => rangeDataLenth;

		ISevImageData ISevRangeImageData.IntensityImageData => intensityImageData;

		int ISevRangeImageData.RangeWidth => rangeWidth;

		int ISevRangeImageData.RangeHeight => rangeHeight;

		int ISevRangeImageData.RangeImageFormat => rangeImageFormat;

		int ISevRangeImageData.Xoffset => xoffset;

		int ISevRangeImageData.Yoffset => yoffset;

		int ISevRangeImageData.Zoffset => zoffset;

		float ISevRangeImageData.Xscale => xscale;

		float ISevRangeImageData.Yscale => yscale;

		float ISevRangeImageData.Zscale => zscale;
	}

	/// <summary>
	/// 3D图像
	/// </summary>
	public class Sev3DImageData : ISev3DImageData
	{
		/// <summary>
		/// 图像类型（1:原始图 4:轮廓图 7:深度图）
		/// </summary>
		public int imageMode;

		/// <summary>
		/// 深度图数据
		/// </summary>
		public SevRangeImageData rangeImageData;

		int ISev3DImageData.ImageMode => imageMode;

		ISevRangeImageData ISev3DImageData.RangeImageData => rangeImageData;
	}

	public class RgbdImageData : ISevRangeImageData
	{
		/// <summary>
		/// 深度图像数据
		/// </summary>
		public IntPtr RangeData { get; set; }

		/// <summary>
		/// 深度图像数据长度
		/// </summary>
		public int RangeDataLenth { get; set; }

		/// <summary>
		/// Rgb图像数据
		/// </summary>
		public ISevImageData RgbImageData { get; set; }

		/// <summary>
		/// 深度图像宽度
		/// </summary>
		public int RangeWidth { get; set; }

		/// <summary>
		/// 深度图像高度
		/// </summary>
		public int RangeHeight { get; set; }

		/// <summary>
		/// 深度图像像素格式
		/// </summary>
		public int RangeImageFormat { get; set; }

		/// <summary>
		/// X偏移量
		/// </summary>
		public int Xoffset { get; set; }

		/// <summary>
		/// Y偏移量
		/// </summary>
		public int Yoffset { get; set; }

		/// <summary>
		/// Z偏移量
		/// </summary>
		public int Zoffset { get; set; }

		/// <summary>
		/// X比例
		/// </summary>
		public float Xscale { get; set; }

		/// <summary>
		/// Y比例
		/// </summary>
		public float Yscale { get; set; }

		/// <summary>
		/// Z比例
		/// </summary>
		public float Zscale { get; set; }

		/// <summary>
		/// RGBD图像属性
		/// </summary>
		public CameraIntrinsicParam CameraIntrinsicParam { get; set; }

		public ISevImageData IntensityImageData => null;
	}

	/// <summary>
	/// RGBD图像属性
	/// </summary>
	public class CameraIntrinsicParam
	{
		/// <summary>
		/// 深度图像到rgb的外参4*4
		/// </summary>
		public double[] Depth2rgbMatrix { get; set; }

		/// <summary>
		/// rbgd相机内参矩阵3*3
		/// </summary>
		public double[] RgbCamMatrix { get; set; }

		/// <summary>
		/// rbgd相机畸变系数
		/// </summary>
		public double[] RgbDisCoeffs { get; set; }

		/// <summary>
		/// depth相机畸变系数
		/// </summary>
		public double[] DepthDisCoeffs { get; set; }

		public byte[] ToRangeIntrinsicByte()
		{
			RangeIntrinsic rangeIntrinsic = new RangeIntrinsic
			{
				Depth2rgbMatrix = Depth2rgbMatrix,
				RgbCamMatrix = RgbCamMatrix,
				RgbDisCoeffs = RgbDisCoeffs,
				DepthDisCoeffs = DepthDisCoeffs
			};
			return DataTransf.Structure2Bytes(rangeIntrinsic);
		}
	}

	public struct RangeIntrinsic
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public double[] Depth2rgbMatrix;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 9)]
		public double[] RgbCamMatrix;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 5)]
		public double[] RgbDisCoeffs;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 5)]
		public double[] DepthDisCoeffs;
	}

	/// <summary>
	/// 图像数据
	/// </summary>
	public class SevImageData : ISevImageData
	{
		/// <summary>
		/// 图像宽度
		/// </summary>
		public int width;

		/// <summary>
		/// 图像高度
		/// </summary>
		public int height;

		/// <summary>
		/// 图像数据
		/// </summary>
		public IntPtr data;

		/// <summary>
		/// 图像数据长度
		/// </summary>
		public int dataLenth;

		/// <summary>
		/// 图像像素格式
		/// </summary>
		public int imageFormat;

		int ISevImageData.Width => width;

		int ISevImageData.Height => height;

		IntPtr ISevImageData.Data => data;

		int ISevImageData.DataLenth => dataLenth;

		int ISevImageData.ImageFormat => imageFormat;
	}

	/// <summary>
	/// 类别信息
	/// </summary>
	public class SevClassInfo : ISevClassInfo
	{
		/// <summary>
		/// 分类名称
		/// </summary>
		public string className;

		/// <summary>
		/// 灰度值
		/// </summary>
		public int grayValue;

		string ISevClassInfo.ClassName => className;

		int ISevClassInfo.GrayValue => grayValue;
	}

	/// <summary>
	/// 像素分类信息
	/// </summary>
	public class SevPixelImageData : ISevPixelImageData
	{
		/// <summary>
		/// 像素图数据
		/// </summary>
		public SevImageData imageData;

		/// <summary>
		/// 分类数据
		/// </summary>
		public SevClassInfo[] classInfo;

		ISevImageData ISevPixelImageData.ImageData => imageData;

		ISevClassInfo[] ISevPixelImageData.ClassInfo => classInfo;
	}

	/// <summary>
	/// 点信息
	/// </summary>
	public class SevPointData : ISevPointData
	{
		/// <summary>
		/// 点x值
		/// </summary>
		public float x;

		/// <summary>
		/// 点y值
		/// </summary>
		public float y;

		float ISevPointData.X => x;

		float ISevPointData.Y => y;
	}

	/// <summary>
	/// 线信息
	/// </summary>
	public class SevLineData : ISevLineData
	{
		/// <summary>
		/// 起点
		/// </summary>
		public ISevPointData startPoint;

		/// <summary>
		/// 终点
		/// </summary>
		public ISevPointData endPoint;

		ISevPointData ISevLineData.StartPoint => startPoint;

		ISevPointData ISevLineData.EndPoint => endPoint;
	}

	/// <summary>
	/// ROI信息
	/// </summary>
	public class SevROIBox : ISevROIBox
	{
		/// <summary>
		/// 坐标信息
		/// </summary>
		public ISevPointData centerPoint;

		/// <summary>
		/// ROI宽度
		/// </summary>
		public float width;

		/// <summary>
		/// ROI高度
		/// </summary>
		public float height;

		/// <summary>
		/// ROI角度
		/// </summary>
		public float angle;

		ISevPointData ISevROIBox.CenterPoint => centerPoint;

		float ISevROIBox.Width => width;

		float ISevROIBox.Height => height;

		float ISevROIBox.Angle => angle;
	}

	/// <summary>
	/// 圆信息
	/// </summary>
	public class SevCircle : ISevCircle
	{
		/// <summary>
		/// 圆心坐标信息
		/// </summary>
		public ISevPointData centerPoint;

		/// <summary>
		/// 半径
		/// </summary>
		public float radius;

		ISevPointData ISevCircle.CenterPoint => centerPoint;

		float ISevCircle.Radius => radius;
	}

	/// <summary>
	/// 椭圆信息
	/// </summary>
	public class SevEllipse : ISevEllipse
	{
		/// <summary>
		/// 圆心坐标信息
		/// </summary>
		public ISevPointData centerPoint;

		/// <summary>
		/// 长半轴
		/// </summary>
		public float majorradius;

		/// <summary>
		/// 短半轴
		/// </summary>
		public float minorradius;

		/// <summary>
		/// 角度
		/// </summary>
		public float angle;

		ISevPointData ISevEllipse.CenterPoint => centerPoint;

		float ISevEllipse.MajorRadius => majorradius;

		float ISevEllipse.MinorRadius => minorradius;

		float ISevEllipse.Angle => angle;
	}

	/// <summary>
	/// 基准点信息
	/// </summary>
	public class SevFixturePointInfo : ISevFixturePointInfo
	{
		/// <summary>
		/// 点
		/// </summary>
		public ISevPointData point;

		/// <summary>
		/// 角度
		/// </summary>
		public float angle;

		/// <summary>
		/// 尺度X
		/// </summary>
		public float scaleX;

		/// <summary>
		/// 尺度Y
		/// </summary>
		public float scaleY;

		ISevPointData ISevFixturePointInfo.Point => point;

		float ISevFixturePointInfo.Angle => angle;

		float ISevFixturePointInfo.ScaleX => scaleX;

		float ISevFixturePointInfo.ScaleY => scaleY;
	}

	/// <summary>
	/// 位置修正信息
	/// </summary>
	public class SevFixture : ISevFixture
	{
		/// <summary>
		/// 基准点信息
		/// </summary>
		public ISevFixturePointInfo fixtureInfo;

		/// <summary>
		/// 运行点信息
		/// </summary>
		public ISevFixturePointInfo unFixtureInfo;

		ISevFixturePointInfo ISevFixture.FixtureInfo => fixtureInfo;

		ISevFixturePointInfo ISevFixture.UnFixtureInfo => unFixtureInfo;
	}

	/// <summary>
	/// 圆环信息
	/// </summary>
	public class SevROIAnnulus : ISevROIAnnulus
	{
		/// <summary>
		/// 中心坐标
		/// </summary>
		public ISevPointData centerPoint;

		/// <summary>
		/// 内圆半径
		/// </summary>
		public float innerRadius;

		/// <summary>
		/// 外圆半径
		/// </summary>
		public float outerRadius;

		/// <summary>
		/// 起始角度
		/// </summary>
		public float startAngle;

		/// <summary>
		/// 角度范围
		/// </summary>
		public float angleExtend;

		ISevPointData ISevROIAnnulus.CenterPoint => centerPoint;

		float ISevROIAnnulus.InnerRadius => innerRadius;

		float ISevROIAnnulus.OuterRadius => outerRadius;

		float ISevROIAnnulus.StartAngle => startAngle;

		float ISevROIAnnulus.AngleExtend => angleExtend;
	}

	/// <summary>
	/// 矩形数据
	/// </summary>
	public class SevRect : ISevRect
	{
		/// <summary>
		/// 坐标信息
		/// </summary>
		public ISevPointData centerPoint;

		/// <summary>
		/// 宽度
		/// </summary>
		public float width;

		/// <summary>
		/// 高度
		/// </summary>
		public float height;

		ISevPointData ISevRect.CenterPoint => centerPoint;

		float ISevRect.Width => width;

		float ISevRect.Height => height;
	}

	/// <summary>
	/// 多边形ROI信息
	/// </summary>
	public class SevROIPolygon : ISevROIPolygon
	{
		/// <summary>
		/// 数量
		/// </summary>
		public int num;

		/// <summary>
		/// 点集
		/// </summary>
		public ISevPointData[] points;

		int ISevROIPolygon.Num => num;

		ISevPointData[] ISevROIPolygon.Points => points;
	}

	/// <summary>
	/// 姿态位置信息
	/// </summary>
	public class SevPosture : ISevPosture
	{
		/// <summary>
		/// 平面坐标
		/// </summary>
		public ISevPointData point;

		/// <summary>
		/// R坐标
		/// </summary>
		public float r;

		ISevPointData ISevPosture.Point => point;

		float ISevPosture.R => r;
	}

	/// <summary>
	/// 等级点
	/// </summary>
	public class SevLevelPoint : ISevLevelPoint
	{
		/// <summary>
		/// 位置
		/// </summary>
		public ISevPointData point;

		/// <summary>
		/// 等级
		/// </summary>
		public SevLevelEnum sevLevelEnum;

		ISevPointData ISevLevelPoint.Point => point;

		SevLevelEnum ISevLevelPoint.SevLevelEnum => sevLevelEnum;
	}

	/// <summary>
	/// 轮廓点集接口
	/// </summary>
	public class SevContourPoints : ISevContourPoints
	{
		/// <summary>
		/// 等级点集
		/// </summary>
		public ISevLevelPoint[] levelPoint;

		/// <summary>
		/// 数量
		/// </summary>
		public int num;

		ISevLevelPoint[] ISevContourPoints.LevelPoint => levelPoint;

		int ISevContourPoints.Num => num;
	}
}
