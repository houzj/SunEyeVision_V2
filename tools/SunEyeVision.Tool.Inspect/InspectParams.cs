using System;

namespace SunEyeVision.Tool.Inspect;

/// <summary>特征类型（原厂 <c>FeatureType</c>）：1 灰度 / 2 边缘 / 3 两者。</summary>
/// <remarks>枚举值证据：IMVSInspectModuAlgorithmTab.xml:157-184（FeatureGray=0x1:165-170、
/// FeatureEdge=0x2:171-176、Both=0x3:177-182）；默认 2 见 IMVSInspectModuAlgorithm.xml:15-18。</remarks>
internal enum InspectFeatureType
{
	Gray = 1,
	Edge = 2,
	Both = 3
}

/// <summary>
/// 参数快照（一次执行内不变）。键名与默认值口径：
/// IMVSInspectModuAlgorithm.xml 是模块参数表真源（本方宿主按该文件初始化参数），
/// IMVSInspectModuAlgorithmTab.xml 只是页签 UI 初值；两者冲突处按 Algorithm.xml 取值，
/// 页签差异登记在 <see cref="InspectParamConflicts"/>。
/// </summary>
internal sealed class InspectOptions
{
	/// <summary>自动分块（0 手动 / 1 自动）。Algorithm.xml:3-6 = 1；页签 :36-83 = 0（冲突，见登记表）。</summary>
	public int AutoBlockFlag = 1;

	/// <summary>最小缺陷尺寸（像素，1..20），页签 :84-93。自动分块时按页签 :42-57 归一到 6。</summary>
	public int BlockNum = 6;

	/// <summary>分数阈值（0.01..0.99），Algorithm.xml:11-14 = 0.5；页签 :323-333 = 0.5（一致）。</summary>
	public double InspectScore = 0.5;

	/// <summary>特征类型，Algorithm.xml:15-18 = 2（边缘）。</summary>
	public InspectFeatureType FeatureType = InspectFeatureType.Edge;

	/// <summary>定位最小匹配分数（0.1..1.0）。Algorithm.xml:19-22 = 0.5；页签 :189-199 / :377-388 = 0.4（冲突）。</summary>
	public double MatchMinScore = 0.5;

	/// <summary>匹配极性（0 不考虑 / 1 考虑），Algorithm.xml:23-26 = 1；页签 :200-221 一致。</summary>
	public int MatchPolarity = 1;

	public double MatchAngleStart = -180;

	public double MatchAngleEnd = 180;

	public double MatchScaleStart = 1;

	public double MatchScaleEnd = 1;

	/// <summary>阈值类型（0 自动 / 1 模板阈值 / 2 手动），页签 :256-302。</summary>
	public int MatchThresholdFlag;

	/// <summary>边缘阈值（1..255），Algorithm.xml:47-50 = 40；页签 :303-314 一致。</summary>
	public int MatchThreshold = 40;

	/// <summary>下采样率（10..100，%），Algorithm.xml:51-54 = 100；页签 :146-156 一致。</summary>
	public int DownSampleRate = 100;

	/// <summary>尺度范围类型（0 单值 / 1 XY），Algorithm.xml:55-58 = 0；页签 :447-506 一致。</summary>
	public int RangeScaleType;

	public double ScaleStart = 1;
	public double ScaleEnd = 1;
	public double ScaleXStart = 1;
	public double ScaleXEnd = 1;
	public double ScaleYStart = 1;
	public double ScaleYEnd = 1;

	/// <summary>延拓阈值（0..90，%），Algorithm.xml:83-86 = 0；页签 :674-688 一致。</summary>
	public double MatchExtentRate;

	/// <summary>背景噪声抑制类型（0 手动 / 1 自动），Algorithm.xml:87-90 = 0；页签 :94-126 一致。</summary>
	public int BGNoiseRestrainType;

	/// <summary>背景噪声抑制阈值（0.01..1）。Algorithm.xml:91-94 = 0.01；页签 :136-145 = 0.1（冲突）。</summary>
	public double RestrainThreshold = 0.01;

	/// <summary>自动分块时页签把 BlockNum 归一到 6（IMVSInspectModuAlgorithmTab.xml:42-57）。</summary>
	public const int AutoBlockNum = 6;

	public const int BlockNumMin = 1;

	public const int BlockNumMax = 20;

	/// <summary>本次执行实际使用的分块尺寸：自动分块固定 6，手动取 BlockNum（1..20 截断）。</summary>
	public int EffectiveBlockSize => AutoBlockFlag == 1
		? AutoBlockNum
		: Math.Min(BlockNumMax, Math.Max(BlockNumMin, BlockNum));

	/// <summary>下采样系数（1.0 = 不下采样）。</summary>
	public double DownSampleFactor =>
		Math.Min(1.0, Math.Max(0.1, DownSampleRate / 100.0));

	/// <summary>未在页签声明的抑制模式保持 0/1 两态（其它值显式报错，不静默当成手动）。</summary>
	public void Validate()
	{
		if (InspectScore < 0.01 || InspectScore > 0.99)
		{
			throw new InvalidOperationException($"InspectScore 超出范围 [0.01,0.99]：{InspectScore}");
		}
		if (MatchMinScore < 0.1 || MatchMinScore > 1.0)
		{
			throw new InvalidOperationException($"MatchMinScore 超出范围 [0.1,1.0]：{MatchMinScore}");
		}
		if (MatchPolarity != 0 && MatchPolarity != 1)
		{
			throw new InvalidOperationException($"MatchPolarity 只接受 0（不考虑）/1（考虑）：{MatchPolarity}");
		}
		if (AutoBlockFlag != 0 && AutoBlockFlag != 1)
		{
			throw new InvalidOperationException($"AutoBlockFlag 只接受 0（手动）/1（自动）：{AutoBlockFlag}");
		}
		if (BGNoiseRestrainType != 0 && BGNoiseRestrainType != 1)
		{
			throw new InvalidOperationException($"BGNoiseRestrainType 只接受 0（手动）/1（自动）：{BGNoiseRestrainType}");
		}
		if (RestrainThreshold < 0.01 || RestrainThreshold > 1)
		{
			throw new InvalidOperationException($"RestrainThreshold 超出范围 [0.01,1]：{RestrainThreshold}");
		}
		if (DownSampleRate < 10 || DownSampleRate > 100)
		{
			throw new InvalidOperationException($"DownSampleRate 超出范围 [10,100]：{DownSampleRate}");
		}
		if (MatchThreshold < 1 || MatchThreshold > 255)
		{
			throw new InvalidOperationException($"MatchThreshold 超出范围 [1,255]：{MatchThreshold}");
		}
		if (MatchAngleStart < -180 || MatchAngleEnd > 180 || MatchAngleEnd <= MatchAngleStart)
		{
			throw new InvalidOperationException(
				$"匹配角度范围无效：{MatchAngleStart}–{MatchAngleEnd}（要求 -180 ≤ 起点 < 终点 ≤ 180）");
		}
		if (!Enum.IsDefined(typeof(InspectFeatureType), (int)FeatureType))
		{
			throw new InvalidOperationException($"FeatureType 只接受 1（灰度）/2（边缘）/3（两者）：{(int)FeatureType}");
		}
	}
}

/// <summary>
/// 声明包默认值冲突登记表（只登记、不掩盖）：Algorithm.xml 为真源，页签为 UI 初值。
/// 每项都以测试钉住两处取值，避免后续把页签值当成模块默认值。
/// </summary>
internal static class InspectParamConflicts
{
	public const string AutoBlockFlag = "AutoBlockFlag：Algorithm.xml:5=1（自动） vs AlgorithmTab.xml:40-41/CurValue:0（手动）";

	public const string MatchMinScore = "MatchMinScore：Algorithm.xml:21=0.5 vs AlgorithmTab.xml:194-195、382-383=0.4";

	public const string RestrainThreshold = "RestrainThreshold：Algorithm.xml:93=0.01 vs AlgorithmTab.xml:140-141=0.1";

	/// <summary>核对过但**不冲突**的一项（防止按旧结论误改）：InspectScore 两处都是 0.5。</summary>
	public const string InspectScoreNotAConflict = "InspectScore：Algorithm.xml:13=0.5 与 AlgorithmTab.xml:328-329=0.5 一致";
}
