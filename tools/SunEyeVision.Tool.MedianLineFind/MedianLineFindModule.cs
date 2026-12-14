using System;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.MedianLineFind;

/// <summary>
/// 中线查找模块（原厂 Location/IMVSMedianLineFindModu）。
/// 职责：读两条输入直线 → 求中线 → 发布输出端口；参数页与结果显示由声明包驱动，本类不建 UI。
/// </summary>
public class MedianLineFindModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public MedianLineFindModule(object param)
		: base(param, "IMVSMedianLineFindModu")
	{
	}

	/// <summary>执行：两条输入直线 → 中线（角平分方向 + 交点锚定）→ 发布结果。</summary>
	public override void ExecuteModule()
	{
		ValidateImageInputIntegrity(); // 原厂 GetInputImage 输入完整性校验（图像不参与几何计算）
		long started = Stopwatch.GetTimestamp();

		(double x, double y) l1s = ReadPoint("Input Line 1", "Line1StartPoint", "Line1PointStartX", "Line1PointStartY");
		(double x, double y) l1e = ReadPoint("Input Line 1", "Line1EndPoint", "Line1PointEndX", "Line1PointEndY");
		(double x, double y) l2s = ReadPoint("Input Line 2", "Line2StartPoint", "Line2PointStartX", "Line2PointStartY");
		(double x, double y) l2e = ReadPoint("Input Line 2", "Line2EndPoint", "Line2PointEndX", "Line2PointEndY");

		double angle1 = Math.Atan2(l1e.y - l1s.y, l1e.x - l1s.x) * 180d / Math.PI;
		double angle2 = Math.Atan2(l2e.y - l2s.y, l2e.x - l2s.x) * 180d / Math.PI;

		// 中线方向 = 两线方向的角平分：把角度差归到 (-180,180] 后取半（原厂算法细节未取证，重建口径，登记差异清单）。
		double delta = (angle1 - angle2) % 360d;
		if (delta > 180d)
		{
			delta -= 360d;
		}
		if (delta <= -180d)
		{
			delta += 360d;
		}
		double medianAngle = angle2 + delta / 2d;
		double radians = medianAngle * Math.PI / 180d;
		double dirX = Math.Cos(radians);
		double dirY = Math.Sin(radians);

		// 锚点 = 两线交点；近平行（|sin差|<1e-6）取两线中点连线中点。
		double determinant = (l1e.x - l1s.x) * (l2e.y - l2s.y) - (l1e.y - l1s.y) * (l2e.x - l2s.x);
		double anchorX, anchorY;
		if (Math.Abs(determinant) > 1e-9)
		{
			double t = ((l2s.x - l1s.x) * (l2e.y - l2s.y) - (l2s.y - l1s.y) * (l2e.x - l2s.x)) / determinant;
			anchorX = l1s.x + (l1e.x - l1s.x) * t;
			anchorY = l1s.y + (l1e.y - l1s.y) * t;
		}
		else
		{
			anchorX = ((l1s.x + l1e.x) / 2d + (l2s.x + l2e.x) / 2d) / 2d;
			anchorY = ((l1s.y + l1e.y) / 2d + (l2s.y + l2e.y) / 2d) / 2d;
		}

		// 中线端点 = 四个输入端点在中线方向上的投影范围（保持与输入线等长覆盖）。
		double minT = double.PositiveInfinity;
		double maxT = double.NegativeInfinity;
		foreach ((double x, double y) point in new[] { l1s, l1e, l2s, l2e })
		{
			double projection = (point.x - anchorX) * dirX + (point.y - anchorY) * dirY;
			minT = Math.Min(minT, projection);
			maxT = Math.Max(maxT, projection);
		}
		if (double.IsInfinity(minT))
		{
			throw new InvalidOperationException("中线查找输入直线端点无效。");
		}

		double startX = anchorX + dirX * minT;
		double startY = anchorY + dirY * minT;
		double endX = anchorX + dirX * maxT;
		double endY = anchorY + dirY * maxT;

		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;
		PublishResult(startX, startY, endX, endY, medianAngle, l1s, l1e, angle1, l2s, l2e, angle2, runTime);
	}

	private (double x, double y) ReadPoint(string comboName, string pointName, string xLeaf, string yLeaf)
	{
		SevIO point = Inputs[comboName]?.Children[pointName];
		object x = point?.Children[xLeaf]?.GetValue(ExecuteCount, 0);
		object y = point?.Children[yLeaf]?.GetValue(ExecuteCount, 0);
		if (x == null || y == null)
		{
			throw new InvalidOperationException(
				$"中线查找输入直线未连接或不完整（{comboName}.{pointName}）：两条测量直线均为必选输入。");
		}
		return (Convert.ToDouble(x, CultureInfo.InvariantCulture), Convert.ToDouble(y, CultureInfo.InvariantCulture));
	}

	private void PublishResult(double startX, double startY, double endX, double endY, double medianAngle,
		(double x, double y) l1s, (double x, double y) l1e, double angle1,
		(double x, double y) l2s, (double x, double y) l2e, double angle2, double runTime)
	{
		PublishOutputValue(Outputs["ModuRunTime"], new object[] { runTime });
		// ModuStatus 同 LineFind 口径：成功 1（中线计算无失败判据）。
		PublishOutputValue(Outputs["ModuStatus"], new object[] { 1 });

		SevIO median = Outputs["MedianLine"];
		PublishOutputValue(median.Children["MidLineStartPoint"].Children["LineMidStartPointX"], new object[] { startX });
		PublishOutputValue(median.Children["MidLineStartPoint"].Children["LineMidStartPointY"], new object[] { startY });
		PublishOutputValue(median.Children["MidLineEndPoint"].Children["LineMidEndPointX"], new object[] { endX });
		PublishOutputValue(median.Children["MidLineEndPoint"].Children["LineMidEndPointY"], new object[] { endY });
		PublishOutputValue(Outputs["LineAngle"], new object[] { medianAngle });

		PublishLine(Outputs["MeasureLine1"], "MeasureLine1StartPoint", "InputLine1StartPointX", "InputLine1StartPointY",
			"MeasureLine1EndPoint", "InputLine1EndPointX", "InputLine1EndPointY", l1s.x, l1s.y, l1e.x, l1e.y);
		PublishOutputValue(Outputs["InputLine1Angle"], new object[] { angle1 });
		PublishLine(Outputs["MeasureLine2"], "MeasureLine2StartPoint", "InputLine2StartPointX", "InputLine2StartPointY",
			"MeasureLine2EndPoint", "InputLine2EndPointX", "InputLine2EndPointY", l2s.x, l2s.y, l2e.x, l2e.y);
		PublishOutputValue(Outputs["InputLine2Angle"], new object[] { angle2 });
	}

	private void PublishLine(SevIO port, string startName, string startXName, string startYName,
		string endName, string endXName, string endYName, double sx, double sy, double ex, double ey)
	{
		PublishOutputValue(port.Children[startName].Children[startXName], new object[] { sx });
		PublishOutputValue(port.Children[startName].Children[startYName], new object[] { sy });
		PublishOutputValue(port.Children[endName].Children[endXName], new object[] { ex });
		PublishOutputValue(port.Children[endName].Children[endYName], new object[] { ey });
	}
}
