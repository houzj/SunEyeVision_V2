namespace SunEyeVision.Tool.ShellModule.Scripting;

/// <summary>
/// 带角度矩形（原厂 <c>Conceal.RoiboxData</c>：CenterX / CenterY / Width / Height / Angle）。
/// 原厂属性生成对 <c>roibox</c> 用本类型标量，对 <c>roibox[]</c> 用本类型数组。
/// </summary>
public sealed class RoiboxData
{
	public float CenterX { get; set; }

	public float CenterY { get; set; }

	public float Width { get; set; }

	public float Height { get; set; }

	public float Angle { get; set; }
}

/// <summary>圆环（原厂 <c>Conceal.AnnulusData</c>）。</summary>
public sealed class AnnulusData
{
	public float CenterX { get; set; }

	public float CenterY { get; set; }

	public float InnerRadius { get; set; }

	public float OuterRadius { get; set; }

	public float StartAngle { get; set; }

	public float AngleExtend { get; set; }
}

/// <summary>多边形（原厂 <c>Conceal.PolygonData</c>：顶点数 + X/Y 顶点数组）。</summary>
public sealed class PolygonData
{
	public int PointNum { get; set; }

	public float[] PointXArray { get; set; } = new float[0];

	public float[] PointYArray { get; set; } = new float[0];
}

/// <summary>点（原厂 <c>Conceal.PointData</c>）。</summary>
public sealed class PointData
{
	public float PointX { get; set; }

	public float PointY { get; set; }
}

/// <summary>直线（原厂 <c>Conceal.LineData</c>）。</summary>
public sealed class LineData
{
	public float StartPointX { get; set; }

	public float StartPointY { get; set; }

	public float EndPointX { get; set; }

	public float EndPointY { get; set; }
}

/// <summary>位置修正（原厂 <c>Conceal.FixtureData</c>）。</summary>
public sealed class FixtureData
{
	public float InitPointX { get; set; }

	public float InitPointY { get; set; }

	public float InitAngle { get; set; }

	public float InitScaleX { get; set; }

	public float InitScaleY { get; set; }

	public float RunPointX { get; set; }

	public float RunPointY { get; set; }

	public float RunAngle { get; set; }

	public float RunScaleX { get; set; }

	public float RunScaleY { get; set; }
}

/// <summary>矩形（原厂 <c>Conceal.RectData</c>：中心 + 宽高）。</summary>
public sealed class RectData
{
	public float CenterX { get; set; }

	public float CenterY { get; set; }

	public float Width { get; set; }

	public float Height { get; set; }
}

/// <summary>椭圆（原厂 <c>Conceal.EllipseData</c>）。</summary>
public sealed class EllipseData
{
	public float CenterX { get; set; }

	public float CenterY { get; set; }

	public float MajorRadius { get; set; }

	public float MinorRadius { get; set; }

	public float Angle { get; set; }
}
