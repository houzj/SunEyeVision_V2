namespace SunEyeVision.Tool.ShellModule.Scripting;

/// <summary>
/// 图形颜色（原厂 <c>Script.Methods.ShapeColor</c>，<c>Script.Methods.decompiled.cs:3105-3258</c>）。
/// 成员与顺序逐项照原厂（含 <c>None</c> 与 <c>Transparent</c>），脚本按整数值传递时才不会错位。
/// </summary>
public enum ShapeColor
{
	None,
	AliceBlue,
	PaleGoldenrod,
	Orchid,
	OrangeRed,
	Orange,
	OliveDrab,
	Olive,
	OldLace,
	Navy,
	NavajoWhite,
	Moccasin,
	MistyRose,
	MintCream,
	MidnightBlue,
	MediumVioletRed,
	MediumTurquoise,
	MediumSpringGreen,
	MediumSlateBlue,
	LightSkyBlue,
	LightSlateGray,
	LightSteelBlue,
	LightYellow,
	Lime,
	LimeGreen,
	PaleGreen,
	Linen,
	Maroon,
	MediumAquamarine,
	MediumBlue,
	MediumOrchid,
	MediumPurple,
	MediumSeaGreen,
	Magenta,
	PaleTurquoise,
	PaleVioletRed,
	PapayaWhip,
	SlateGray,
	Snow,
	SpringGreen,
	SteelBlue,
	Tan,
	Teal,
	SlateBlue,
	Thistle,
	Transparent,
	Turquoise,
	Violet,
	Wheat,
	White,
	WhiteSmoke,
	Tomato,
	LightSeaGreen,
	SkyBlue,
	Sienna,
	PeachPuff,
	Peru,
	Pink,
	Plum,
	PowderBlue,
	Purple,
	Silver,
	Red,
	RoyalBlue,
	SaddleBrown,
	Salmon,
	SandyBrown,
	SeaGreen,
	SeaShell,
	RosyBrown,
	Yellow,
	LightSalmon,
	LightGreen,
	DarkRed,
	DarkOrchid,
	DarkOrange,
	DarkOliveGreen,
	DarkMagenta,
	DarkKhaki,
	DarkGreen,
	DarkGray,
	DarkGoldenrod,
	DarkCyan,
	DarkBlue,
	Cyan,
	Crimson,
	Cornsilk,
	CornflowerBlue,
	Coral,
	Chocolate,
	AntiqueWhite,
	Aqua,
	Aquamarine,
	Azure,
	Beige,
	Bisque,
	DarkSalmon,
	Black,
	Blue,
	BlueViolet,
	Brown,
	BurlyWood,
	CadetBlue,
	Chartreuse,
	BlanchedAlmond,
	DarkSeaGreen,
	DarkSlateBlue,
	DarkSlateGray,
	HotPink,
	IndianRed,
	Indigo,
	Ivory,
	Khaki,
	Lavender,
	Honeydew,
	LavenderBlush,
	LemonChiffon,
	LightBlue,
	LightCoral,
	LightCyan,
	LightGoldenrodYellow,
	LightGray,
	LawnGreen,
	LightPink,
	GreenYellow,
	Gray,
	DarkTurquoise,
	DarkViolet,
	DeepPink,
	DeepSkyBlue,
	DimGray,
	DodgerBlue,
	Green,
	Firebrick,
	ForestGreen,
	Fuchsia,
	Gainsboro,
	GhostWhite,
	Gold,
	Goldenrod,
	FloralWhite,
	YellowGreen
}

/// <summary>圆（原厂 <c>Script.Methods.CircleData</c>，<c>Script.Methods.decompiled.cs:3332-3339</c>）。</summary>
public sealed class CircleData
{
	public float Radius { get; set; }

	public float CenterX { get; set; }

	public float CenterY { get; set; }
}

/// <summary>
/// 图形样式（原厂 <c>Script.Methods.ShapeConfig</c>，<c>Script.Methods.decompiled.cs:3380-3449</c>）。
/// 默认值与原件一致：Color/FillColor = None、Thickness = 2.0、Opacity = 100。
/// </summary>
public class ShapeConfig
{
	public ShapeColor Color { get; set; }

	public ShapeColor FillColor { get; set; }

	public double Thickness { get; set; } = 2.0;

	public int Opacity { get; set; } = 100;
}

/// <summary>直线样式（原厂 <c>Script.Methods.LineConfig</c>，<c>Script.Methods.decompiled.cs:3450-3468</c>）。</summary>
public class LineConfig : ShapeConfig
{
	public bool IsThroughLine { get; set; }
}

/// <summary>
/// 位置修正样式（原厂 <c>Script.Methods.FixtureConfig</c>，<c>Script.Methods.decompiled.cs:3469-3504</c>）。
/// 默认 InitColor=LightGreen、RunColor=Red。
/// </summary>
public class FixtureConfig : ShapeConfig
{
	public ShapeColor InitColor { get; set; } = ShapeColor.LightGreen;

	public ShapeColor RunColor { get; set; } = ShapeColor.Red;
}

/// <summary>
/// 文本样式（原厂 <c>Script.Methods.TextConfig</c>，<c>Script.Methods.decompiled.cs:3505-3558</c>）。
/// 默认 PositionX/PositionY = 0、FontSize = 10。
/// </summary>
public class TextConfig : ShapeConfig
{
	public float PositionX { get; set; }

	public float PositionY { get; set; }

	public int FontSize { get; set; } = 10;
}
