using System;
using System.Collections.Generic;

namespace SunEyeVision.Tool.GeometryCreate;

/// <summary>点几何（像素坐标）。</summary>
public struct GeometryPoint
{
	public double X;

	public double Y;
}

/// <summary>直线几何（像素坐标，两端点）。</summary>
public struct GeometryLine
{
	public double StartX;

	public double StartY;

	public double EndX;

	public double EndY;
}

/// <summary>圆几何（像素坐标，圆心 + 半径）。</summary>
public struct GeometryCircle
{
	public double CenterX;

	public double CenterY;

	public double Radius;
}

/// <summary>矩形几何（像素坐标，中心 + 宽高 + 角度，角度单位度）。</summary>
public struct GeometryBox
{
	public double CenterX;

	public double CenterY;

	public double Width;

	public double Height;

	public double Angle;
}

/// <summary>几何创建的待处理输入。</summary>
public sealed class GeometryCreateInput
{
	/// <summary>点输入（端口 InputPointX/InputPointY）。</summary>
	public List<GeometryPoint> Points = new List<GeometryPoint>();

	/// <summary>直线输入（端口 LinePointStartX/Y、LinePointEndX/Y）。</summary>
	public List<GeometryLine> Lines = new List<GeometryLine>();

	/// <summary>圆输入（端口 InputCircleCenterX/Y、CircleRadius）。</summary>
	public List<GeometryCircle> Circles = new List<GeometryCircle>();

	/// <summary>矩形输入（端口 InputBoxCenterX/Y、InputBoxWidth/Height/Angle）。</summary>
	public List<GeometryBox> Boxes = new List<GeometryBox>();

	/// <summary>图像宽度，绘制通道按归一化坐标换算像素时使用。</summary>
	public int ImageWidth;

	/// <summary>图像高度。</summary>
	public int ImageHeight;

	/// <summary>
	/// 输入来自参数页 <c>GeometryType</c> 二进制（绘制通道）：坐标是图像尺寸归一化值，
	/// 需按当前输入图像尺寸换算成像素（GeometryCreate.dll:0x18000a9c0 的缩放段）。
	/// </summary>
	public bool IsNormalized;
}

/// <summary>几何创建结果。</summary>
public sealed class GeometryCreateOutcome
{
	/// <summary>输出点。</summary>
	public List<GeometryPoint> Points = new List<GeometryPoint>();

	/// <summary>输出直线。</summary>
	public List<GeometryLine> Lines = new List<GeometryLine>();

	/// <summary>逐条直线角度（度，atan2(EndY-StartY, EndX-StartX)）。</summary>
	public List<double> LineAngles = new List<double>();

	/// <summary>输出圆：内半径恒 0、起始角 0、角度跨度 360（原厂输出只回填圆心与半径）。</summary>
	public List<GeometryCircle> Circles = new List<GeometryCircle>();

	/// <summary>输出矩形。</summary>
	public List<GeometryBox> Boxes = new List<GeometryBox>();

	/// <summary>
	/// 模块状态：本模块创建到任一图形为 1(OK)，一个都没有为 0(NG)
	/// （GeometryCreate.dll:0x18000a9c0 在四类几何全空时按矩形是否为空取 0/1）。
	/// </summary>
	public int Status;
}

/// <summary>
/// 几何创建（原厂 ImageGeneration/GeometryCreate）。
///
/// 语义按原厂帮助页 GUID-640D4DD5：模块「自由创建或继承相关的点、线、圆和矩形」，
/// 输出是输入几何（绘制值或订阅值）经位置修正后的结果；位置修正未迁移，连接即报错。
/// 输入读取与输出回填顺序按原生模块 GeometryCreate.dll：
///   读端口阵列 0x1800097c0；端口全空时回落到参数页绘制值并缩放 0x18000a9c0；
///   输出回填 0x18000a9c0 的 List*/单值/计数/ModuStatus 段。
/// 原厂上限：每类几何最多 128 个（0x1800097c0 各类型循环前的 0x80 截断）。
/// </summary>
public static class GeometryCreateAlgorithm
{
	/// <summary>每类几何的条数上限（原厂 0x80）。</summary>
	public const int MaxGeometryCount = 128;

	/// <summary>条目头长度：bRoiType + bVersion。</summary>
	public const int EntryHeaderLength = 2;

	/// <summary>绘制条目 ROI 类型字节（ROIType：1=FullScreen、2=Box、7=Point、8=Line、9=CircleMes）。</summary>
	public const byte RoiTypeFullScreen = 1;

	public const byte RoiTypeBox = 2;

	public const byte RoiTypePoint = 7;

	public const byte RoiTypeLine = 8;

	public const byte RoiTypeCircle = 9;

	/// <summary>原厂角度归一化用 3.1415925f 换算度，这里沿用同一常量。</summary>
	private const double PiApprox = 3.1415925;

	/// <summary>运行几何创建：拷贝/换算输入几何，并按原厂口径输出计数、直线角度与模块状态。</summary>
	public static GeometryCreateOutcome Run(GeometryCreateInput input)
	{
		if (input == null)
		{
			throw new ArgumentNullException(nameof(input));
		}

		GeometryCreateOutcome outcome = new GeometryCreateOutcome();

		double scaleX = 1.0;
		double scaleY = 1.0;
		if (input.IsNormalized)
		{
			if (input.ImageWidth <= 0 || input.ImageHeight <= 0)
			{
				throw new InvalidOperationException(
					$"几何创建绘制模式需要输入图像尺寸，当前为 {input.ImageWidth}x{input.ImageHeight}");
			}
			scaleX = input.ImageWidth;
			scaleY = input.ImageHeight;
		}

		int pointCount = Math.Min(input.Points.Count, MaxGeometryCount);
		for (int i = 0; i < pointCount; i++)
		{
			GeometryPoint point = input.Points[i];
			outcome.Points.Add(new GeometryPoint
			{
				X = point.X * scaleX,
				Y = point.Y * scaleY
			});
		}

		int lineCount = Math.Min(input.Lines.Count, MaxGeometryCount);
		for (int i = 0; i < lineCount; i++)
		{
			GeometryLine line = input.Lines[i];
			GeometryLine scaled = new GeometryLine
			{
				StartX = line.StartX * scaleX,
				StartY = line.StartY * scaleY,
				EndX = line.EndX * scaleX,
				EndY = line.EndY * scaleY
			};
			outcome.Lines.Add(scaled);
			outcome.LineAngles.Add(Math.Atan2(scaled.EndY - scaled.StartY, scaled.EndX - scaled.StartX) / PiApprox * 180.0);
		}

		int circleCount = Math.Min(input.Circles.Count, MaxGeometryCount);
		for (int i = 0; i < circleCount; i++)
		{
			GeometryCircle circle = input.Circles[i];
			RequireNonNegative(circle.Radius, "圆半径", i);
			outcome.Circles.Add(new GeometryCircle
			{
				CenterX = circle.CenterX * scaleX,
				CenterY = circle.CenterY * scaleY,
				Radius = circle.Radius * scaleX
			});
		}

		int boxCount = Math.Min(input.Boxes.Count, MaxGeometryCount);
		for (int i = 0; i < boxCount; i++)
		{
			GeometryBox box = input.Boxes[i];
			RequireNonNegative(box.Width, "矩形宽", i);
			RequireNonNegative(box.Height, "矩形高", i);
			if (Math.Abs(box.Angle) > 10000.0)
			{
				throw new ArgumentException($"几何创建矩形角度超出 ±10000：第 {i} 个值 {box.Angle}", nameof(input));
			}
			GeometryBox scaled = new GeometryBox
			{
				CenterX = box.CenterX * scaleX,
				CenterY = box.CenterY * scaleY,
				Width = box.Width * scaleX,
				Height = box.Height * scaleY,
				Angle = input.IsNormalized ? box.Angle : NormalizeAngle(box.Angle)
			};
			outcome.Boxes.Add(scaled);
		}

		outcome.Status = outcome.Points.Count + outcome.Lines.Count + outcome.Circles.Count + outcome.Boxes.Count > 0 ? 1 : 0;
		return outcome;
	}

	/// <summary>
	/// 解析参数页绘制值（<c>GeometryType</c> 条目流）：条目 = [bRoiType][bVersion] + 载荷，
	/// 载荷按类型定长（点 8 / 线 16 / 圆 12 / 矩形 20 字节，坐标是图像尺寸归一化值）。
	/// 首字节为 0（ROIType.Avoid）表示未绘制任何几何；原厂解析在 GeometryCreate.dll:0x180010950
	/// 的 GeometryType 分支，条目总数上限 0x80。解析结果写入 <paramref name="input"/>。
	/// </summary>
	public static void ParseDrawEntries(byte[] data, GeometryCreateInput input)
	{
		if (data == null || data.Length < EntryHeaderLength)
		{
			return;
		}
		if (data[0] == 0)
		{
			return;
		}

		int offset = 0;
		int entries = 0;
		while (offset + EntryHeaderLength <= data.Length && entries < MaxGeometryCount)
		{
			byte type = data[offset];
			if (type == 0)
			{
				break;
			}
			offset += EntryHeaderLength;
			switch (type)
			{
				case RoiTypeFullScreen:
					break;
				case RoiTypePoint:
					RequirePayload(data, offset, 8);
					input.Points.Add(new GeometryPoint { X = ReadFloat(data, offset), Y = ReadFloat(data, offset + 4) });
					offset += 8;
					break;
				case RoiTypeLine:
					RequirePayload(data, offset, 16);
					input.Lines.Add(new GeometryLine
					{
						StartX = ReadFloat(data, offset),
						StartY = ReadFloat(data, offset + 4),
						EndX = ReadFloat(data, offset + 8),
						EndY = ReadFloat(data, offset + 12)
					});
					offset += 16;
					break;
				case RoiTypeCircle:
					RequirePayload(data, offset, 12);
					input.Circles.Add(new GeometryCircle
					{
						CenterX = ReadFloat(data, offset),
						CenterY = ReadFloat(data, offset + 4),
						Radius = ReadFloat(data, offset + 8)
					});
					offset += 12;
					break;
				case RoiTypeBox:
					RequirePayload(data, offset, 20);
					input.Boxes.Add(new GeometryBox
					{
						CenterX = ReadFloat(data, offset),
						CenterY = ReadFloat(data, offset + 4),
						Width = ReadFloat(data, offset + 8),
						Height = ReadFloat(data, offset + 12),
						Angle = ReadFloat(data, offset + 16)
					});
					offset += 20;
					break;
				default:
					throw new NotSupportedException($"几何创建不支持绘制 ROI 类型 {type}（点/线/圆/矩形以外）");
			}
			entries++;
		}
	}

	private static void RequirePayload(byte[] data, int offset, int length)
	{
		if (offset + length > data.Length)
		{
			throw new InvalidOperationException($"几何创建绘制参数条目被截断：需要 {length} 字节，剩余 {data.Length - offset} 字节");
		}
	}

	private static double ReadFloat(byte[] data, int offset)
	{
		return BitConverter.ToSingle(data, offset);
	}

	/// <summary>
	/// 原厂角度归一：大于 180 每次减 360、小于 -180 每次加 360，结果落在 (-180, 180]
	/// （GeometryCreate.dll:0x1800097c0 矩形循环末尾）。
	/// </summary>
	public static double NormalizeAngle(double angle)
	{
		double value = angle;
		if (value > 180.0)
		{
			do
			{
				value -= 360.0;
			}
			while (value > 180.0);
		}
		if (value < -180.0)
		{
			do
			{
				value += 360.0;
			}
			while (value < -180.0);
		}
		return value;
	}

	private static void RequireNonNegative(double value, string name, int index)
	{
		if (value < 0.0)
		{
			throw new ArgumentException($"几何创建{name}不能为负：第 {index} 个值 {value}");
		}
	}
}
