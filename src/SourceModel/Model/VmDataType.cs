using System;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.PlatformSDKCS;

namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// Vm数据类型集合
/// </summary>
public static class VmDataType
{
	/// <summary>
	/// 深度图像
	/// </summary>
	public class VmRangeImageData : IVmRangeImageData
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
		public VmImageData intensityImageData;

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

		IntPtr IVmRangeImageData.RangeData => rangeData;

		int IVmRangeImageData.RangeDataLenth => rangeDataLenth;

		IVmImageData IVmRangeImageData.IntensityImageData => intensityImageData;

		int IVmRangeImageData.RangeWidth => rangeWidth;

		int IVmRangeImageData.RangeHeight => rangeHeight;

		int IVmRangeImageData.RangeImageFormat => rangeImageFormat;

		int IVmRangeImageData.Xoffset => xoffset;

		int IVmRangeImageData.Yoffset => yoffset;

		int IVmRangeImageData.Zoffset => zoffset;

		float IVmRangeImageData.Xscale => xscale;

		float IVmRangeImageData.Yscale => yscale;

		float IVmRangeImageData.Zscale => zscale;
	}

	/// <summary>
	/// 3D图像
	/// </summary>
	public class Vm3DImageData : IVm3DImageData
	{
		/// <summary>
		/// 图像类型（1:原始图 4:轮廓图 7:深度图）
		/// </summary>
		public int imageMode;

		/// <summary>
		/// 深度图数据
		/// </summary>
		public VmRangeImageData rangeImageData;

		int IVm3DImageData.ImageMode => imageMode;

		IVmRangeImageData IVm3DImageData.RangeImageData => rangeImageData;
	}

	public class RgbdImageData : IVmRangeImageData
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
		public IVmImageData RgbImageData { get; set; }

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

		public IVmImageData IntensityImageData => null;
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
	public class VmImageData : IVmImageData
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

		int IVmImageData.Width => width;

		int IVmImageData.Height => height;

		IntPtr IVmImageData.Data => data;

		int IVmImageData.DataLenth => dataLenth;

		int IVmImageData.ImageFormat => imageFormat;
	}

	/// <summary>
	/// 类别信息
	/// </summary>
	public class VmClassInfo : IVmClassInfo
	{
		/// <summary>
		/// 分类名称
		/// </summary>
		public string className;

		/// <summary>
		/// 灰度值
		/// </summary>
		public int grayValue;

		string IVmClassInfo.ClassName => className;

		int IVmClassInfo.GrayValue => grayValue;
	}

	/// <summary>
	/// 像素分类信息
	/// </summary>
	public class VmPixelImageData : IVmPixelImageData
	{
		/// <summary>
		/// 像素图数据
		/// </summary>
		public VmImageData imageData;

		/// <summary>
		/// 分类数据
		/// </summary>
		public VmClassInfo[] classInfo;

		IVmImageData IVmPixelImageData.ImageData => imageData;

		IVmClassInfo[] IVmPixelImageData.ClassInfo => classInfo;
	}

	/// <summary>
	/// 点信息
	/// </summary>
	public class VmPoint : IVmPoint
	{
		/// <summary>
		/// 点x值
		/// </summary>
		public float x;

		/// <summary>
		/// 点y值
		/// </summary>
		public float y;

		float IVmPoint.X => x;

		float IVmPoint.Y => y;
	}

	/// <summary>
	/// 线信息
	/// </summary>
	public class VmLine : IVmLine
	{
		/// <summary>
		/// 起点
		/// </summary>
		public IVmPoint startPoint;

		/// <summary>
		/// 终点
		/// </summary>
		public IVmPoint endPoint;

		IVmPoint IVmLine.StartPoint => startPoint;

		IVmPoint IVmLine.EndPoint => endPoint;
	}

	/// <summary>
	/// ROI信息
	/// </summary>
	public class VmROIBox : IVmROIBox
	{
		/// <summary>
		/// 坐标信息
		/// </summary>
		public IVmPoint centerPoint;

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

		IVmPoint IVmROIBox.CenterPoint => centerPoint;

		float IVmROIBox.Width => width;

		float IVmROIBox.Height => height;

		float IVmROIBox.Angle => angle;
	}

	/// <summary>
	/// 圆信息
	/// </summary>
	public class VmCircle : IVmCircle
	{
		/// <summary>
		/// 圆心坐标信息
		/// </summary>
		public IVmPoint centerPoint;

		/// <summary>
		/// 半径
		/// </summary>
		public float radius;

		IVmPoint IVmCircle.CenterPoint => centerPoint;

		float IVmCircle.Radius => radius;
	}

	/// <summary>
	/// 椭圆信息
	/// </summary>
	public class VmEllipse : IVmEllipse
	{
		/// <summary>
		/// 圆心坐标信息
		/// </summary>
		public IVmPoint centerPoint;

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

		IVmPoint IVmEllipse.CenterPoint => centerPoint;

		float IVmEllipse.MajorRadius => majorradius;

		float IVmEllipse.MinorRadius => minorradius;

		float IVmEllipse.Angle => angle;
	}

	/// <summary>
	/// 基准点信息
	/// </summary>
	public class VmFixturePointInfo : IVmFixturePointInfo
	{
		/// <summary>
		/// 点
		/// </summary>
		public IVmPoint point;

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

		IVmPoint IVmFixturePointInfo.Point => point;

		float IVmFixturePointInfo.Angle => angle;

		float IVmFixturePointInfo.ScaleX => scaleX;

		float IVmFixturePointInfo.ScaleY => scaleY;
	}

	/// <summary>
	/// 位置修正信息
	/// </summary>
	public class VmFixture : IVmFixture
	{
		/// <summary>
		/// 基准点信息
		/// </summary>
		public IVmFixturePointInfo fixtureInfo;

		/// <summary>
		/// 运行点信息
		/// </summary>
		public IVmFixturePointInfo unFixtureInfo;

		IVmFixturePointInfo IVmFixture.FixtureInfo => fixtureInfo;

		IVmFixturePointInfo IVmFixture.UnFixtureInfo => unFixtureInfo;
	}

	/// <summary>
	/// 圆环信息
	/// </summary>
	public class VmROIAnnulus : IVmROIAnnulus
	{
		/// <summary>
		/// 中心坐标
		/// </summary>
		public IVmPoint centerPoint;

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

		IVmPoint IVmROIAnnulus.CenterPoint => centerPoint;

		float IVmROIAnnulus.InnerRadius => innerRadius;

		float IVmROIAnnulus.OuterRadius => outerRadius;

		float IVmROIAnnulus.StartAngle => startAngle;

		float IVmROIAnnulus.AngleExtend => angleExtend;
	}

	/// <summary>
	/// 矩形数据
	/// </summary>
	public class VmRect : IVmRect
	{
		/// <summary>
		/// 坐标信息
		/// </summary>
		public IVmPoint centerPoint;

		/// <summary>
		/// 宽度
		/// </summary>
		public float width;

		/// <summary>
		/// 高度
		/// </summary>
		public float height;

		IVmPoint IVmRect.CenterPoint => centerPoint;

		float IVmRect.Width => width;

		float IVmRect.Height => height;
	}

	/// <summary>
	/// 多边形ROI信息
	/// </summary>
	public class VmROIPolygon : IVmROIPolygon
	{
		/// <summary>
		/// 数量
		/// </summary>
		public int num;

		/// <summary>
		/// 点集
		/// </summary>
		public IVmPoint[] points;

		int IVmROIPolygon.Num => num;

		IVmPoint[] IVmROIPolygon.Points => points;
	}

	/// <summary>
	/// 姿态位置信息
	/// </summary>
	public class VmPosture : IVmPosture
	{
		/// <summary>
		/// 平面坐标
		/// </summary>
		public IVmPoint point;

		/// <summary>
		/// R坐标
		/// </summary>
		public float r;

		IVmPoint IVmPosture.Point => point;

		float IVmPosture.R => r;
	}

	/// <summary>
	/// 等级点
	/// </summary>
	public class VmLevelPoint : IVmLevelPoint
	{
		/// <summary>
		/// 位置
		/// </summary>
		public IVmPoint point;

		/// <summary>
		/// 等级
		/// </summary>
		public VmLevelEnum vmLevelEnum;

		IVmPoint IVmLevelPoint.Point => point;

		VmLevelEnum IVmLevelPoint.VmLevelEnum => vmLevelEnum;
	}

	/// <summary>
	/// 轮廓点集接口
	/// </summary>
	public class VmContourPoints : IVmContourPoints
	{
		/// <summary>
		/// 等级点集
		/// </summary>
		public IVmLevelPoint[] levelPoint;

		/// <summary>
		/// 数量
		/// </summary>
		public int num;

		IVmLevelPoint[] IVmContourPoints.LevelPoint => levelPoint;

		int IVmContourPoints.Num => num;
	}
}
