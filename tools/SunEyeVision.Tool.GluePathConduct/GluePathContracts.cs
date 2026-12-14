using System.Collections.Generic;

namespace SunEyeVision.Tool.GluePathConduct;

/// <summary>
/// 边点状态，照搬 MVD_AlgoParamDefine.h:108-114 _MVD_EDGEPOINT_STATUS__。
/// </summary>
public enum EdgePointStatus
{
	Used = 0x0001,
	NoUsed = 0x0002,
	NoFind = 0x0003
}

/// <summary>
/// 边点极性，照搬 MVD_AlgoParamDefine.h:118-122 _MVD_EDGE_POLARITY__。
/// </summary>
public enum EdgePolarity
{
	DarkToBright = 0x0001,
	BrightToDark = 0x0002,
	Both = 0x0003
}

/// <summary>单个边点（坐标 + 状态 + 类型），对应 IBeadGuideEdgePointInfo + GetGluePointTypes。</summary>
internal sealed class GlueEdgePoint
{
	public double X { get; set; }
	public double Y { get; set; }
	public EdgePointStatus Status { get; set; }
	public int Type { get; set; }
}

/// <summary>
/// 一次路径提取结果（字段照搬 IVmGluePathConduct.h GluePathConductResults）：
/// GetEdgePointNum/GetEdgePointInfo/GetGluePointTypes + 10 条路径各自点数/边点。
/// </summary>
internal sealed class GluePathOutcome
{
	public int ModuStatus { get; set; }

	/// <summary>全部边点（GetEdgePointNum / GluePointNum）。</summary>
	public List<GlueEdgePoint> AllPoints { get; } = new List<GlueEdgePoint>();

	/// <summary>10 条路径各自的边点（GetEdgePoint1..10Num / GluePath1..10）。</summary>
	public List<GlueEdgePoint>[] Paths { get; } = BuildPaths();

	private static List<GlueEdgePoint>[] BuildPaths()
	{
		var paths = new List<GlueEdgePoint>[10];
		for (int i = 0; i < paths.Length; i++)
		{
			paths[i] = new List<GlueEdgePoint>();
		}
		return paths;
	}
}
