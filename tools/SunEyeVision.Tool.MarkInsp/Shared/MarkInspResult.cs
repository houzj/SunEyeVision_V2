using System.Collections.Generic;

namespace SunEyeVision.Tool.MarkInsp;

/// <summary>字符/标记缺陷检测运行结果（两个变体共用）。</summary>
public sealed class MarkInspResult
{
	public int ModuStatus { get; set; } = 1;

	/// <summary>粗定位状态：1 匹配成功，0 未匹配（此时不做字符判定）。</summary>
	public int MatchStatus { get; set; }

	/// <summary>逐字符状态：1 合格，0 缺陷/缺失。</summary>
	public int[] MarkStatus { get; set; } = System.Array.Empty<int>();

	public List<MarkInspRect> MarkBoxes { get; } = new List<MarkInspRect>();

	public MarkInspRect Roi { get; set; }

	public MarkInspRect MatchRect { get; set; }

	public List<MarkInspRect> FlawBoxes { get; } = new List<MarkInspRect>();

	public byte[] FlawImage { get; set; } = System.Array.Empty<byte>();

	public int FlawImageWidth { get; set; }

	public int FlawImageHeight { get; set; }

	public int FlawNum => FlawBoxes.Count;

	/// <summary>粗定位得分（仅用于诊断/测试，不发布为端口）。</summary>
	public double MatchScore { get; set; }
}
