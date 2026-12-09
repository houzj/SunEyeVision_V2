using System;
using System.Collections.Generic;

namespace SunEyeVision.Tool.TargetTrack;

/// <summary>输入检测目标（原厂 InputBOX：像素中心 / 宽高 / 角度，角度按原厂口径顺时针为正）。</summary>
internal readonly struct TargetTrackDetection
{
	public TargetTrackDetection(double centerX, double centerY, double width, double height, double angleDeg)
	{
		CenterX = centerX;
		CenterY = centerY;
		Width = width;
		Height = height;
		AngleDeg = angleDeg;
	}

	public double CenterX { get; }
	public double CenterY { get; }
	public double Width { get; }
	public double Height { get; }
	public double AngleDeg { get; }
}

/// <summary>目标跟踪运行参数（默认值由声明包 IMVSTargetTrackModuAlgorithm.xml 提供）。</summary>
internal sealed class TargetTrackOptions
{
	public double SpeedX = 1d;
	public double SpeedY = 1d;
	public int FrameNum;
	public int TrackOverlap = 30;
	public double RoiCenterX;
	public double RoiCenterY;
	public double RoiWidth;
	public double RoiHeight;
	public double RoiAngleDeg;
	public bool CountNumLimitEnable;
	public int CountNumLimitLow;
	public int CountNumLimitHigh;
	public bool ObjNumLimitEnable;
	public int ObjNumLimitLow;
	public int ObjNumLimitHigh;
	public bool SingleCountLimitEnable;
	public int SingleCountLimitLow;
	public int SingleCountLimitHigh;
}

/// <summary>单帧输出的目标（原厂 ITrackObjectOutputInfo：Id / 轮廓 / Id 位置）。</summary>
internal sealed class TargetTrackObject
{
	public int Id;
	public double CenterX;
	public double CenterY;
	public double Width;
	public double Height;
	public double AngleDeg;
	public bool Counted;
	public int LostFrames;
	public TargetTrackPoint[] Corners;
}

internal readonly struct TargetTrackPoint
{
	public TargetTrackPoint(double x, double y)
	{
		X = x;
		Y = y;
	}

	public double X { get; }
	public double Y { get; }
}

/// <summary>单帧结果（原厂 TargetTrackResults：OutputNum / TotalNum / IncreasedNum / ModuStatus）。</summary>
internal sealed class TargetTrackStepResult
{
	public List<TargetTrackObject> Objects = new List<TargetTrackObject>();
	public int ObjNumOut;
	public int CountTotalNum;
	public int SingleNum;
	public int Status;
}

/// <summary>
/// 目标跟踪跨帧状态机（纯逻辑，无 HALCON / 无 UI）。
///
/// 原生证据（artifacts/decompile/Location-TargetTrack/native）：
///   · 初始化（MVD_Algorithm_exec/decomp_at.txt:141-181，FUN_18147e620 的 param_2==1 分支）：
///     只接受 0/1 两种计数轴，计数线必须落在检测区矩形内（Y 轴：rect.Y ≤ line ≤ rect.Y+rect.H）；
///     200 个目标上限；初帧按检测目标建轨迹。
///   · 预测（MVD_Algorithm_tracker/core.txt:244-256）：首个状态用速度参数作为初速度，
///     之后每帧 track.pos += track.vel；速度范围 0.01~2.00，默认 1.00（.tools/vm-manual.txt:8612-8614）。
///   · 关联（同文件 :218-270 + :343）：以轨迹重叠率与目标框匹配，阈值 = TrackOverlap/100；
///     重叠率定义取原厂 Box 重叠率口径「交集面积 / 较小框面积」（tools/SunEyeVision.Tool.BoxOverlapCalculation/
///     BoxOverlapAlgorithm.cs:59-96，原厂帮助 GUID-853E533B-BEDF-4DD9-AF0A-3CB9FEA1E758）。
///   · 计数（core.txt:1366-1414）：轨迹状态 >1（已确认）、本轨迹未计过数、上一帧中心与当前中心分居
///     计数线两侧（严格不等，恰好落在线上不计），则 counted 置 1、CountTotalNum++、SingleNum 为本帧计数增量。
///   · 缺帧（core.txt:1422）：轨迹丢失计数 ≤ FrameNum 时仍输出（位置按速度外推），超过后移除；
///     算法内嵌参数 XML 对该参数的描述是「跟踪输出跟踪帧数」，范围 0~5。
///   · 清零（MVDTrackCpp/0x180003aa0.c:68-118 + 托管 CTrackTool.cs:150-154/207-243）：
///     ClearFlag 使下一次执行重新走 INIT（重设检测区/速度/计数线并清空轨迹与累计计数）。
///
/// 与原生实现的已知差异（报告登记，不静默冒充）：
///   1. 原生轨迹滤波是矩阵卡尔曼（core.txt:227-265 调用 0x180822xxx 矩阵运算），本实现用
///      「上一帧实测位移 × 方向速度」的常速外推；原生初速种子是 (Speed-1.0)×检测区尺寸
///      （FUN_18147e620 的 fStack_120/fStack_118，常量 0x181c86200=1.0），速度增益、过程噪声
///      无法从闭源滤波器中取证。默认 Speed=1.0 时两者初速都为 0，常规跟拍场景一致。
///   2. 原生在一帧内按整体运动符号选择升序/降序单方向扫描（core.txt:1366/1387）；本实现按
///      上一帧中心与当前中心双向判越线。单目标/同向场景结果一致，双向混流场景可能多计反向目标。
/// </summary>
internal sealed class TargetTrackStateMachine
{
	private readonly List<Track> _tracks = new List<Track>();
	private int _totalCount;
	private int _nextId = 1;

	public bool Initialized { get; private set; }

	public int CountTotalNum => _totalCount;

	public void Reset()
	{
		_tracks.Clear();
		_totalCount = 0;
		_nextId = 1;
		Initialized = false;
	}

	public TargetTrackStepResult Step(IReadOnlyList<TargetTrackDetection> detections, TargetTrackOptions options)
	{
		if (detections == null)
		{
			detections = Array.Empty<TargetTrackDetection>();
		}
		if (detections.Count > 200)
		{
			throw new InvalidOperationException($"目标跟踪单帧目标数 {detections.Count} 超过原厂上限 200");
		}
		if (options == null)
		{
			throw new ArgumentNullException(nameof(options));
		}

		double line = options.RoiCenterY;

		if (!Initialized)
		{
			foreach (TargetTrackDetection detection in detections)
			{
				_tracks.Add(NewTrack(detection));
			}
			Initialized = true;
			return BuildResult(0);
		}

		// 1) 预测：pos += vel * speed（原生 core.txt:255-256 的 pos += vel；speed 为方向速度增益）。
		foreach (Track track in _tracks)
		{
			track.LastCenterX = track.CenterX;
			track.LastCenterY = track.CenterY;
			track.PredictedCenterX = track.CenterX + track.VelocityX * options.SpeedX;
			track.PredictedCenterY = track.CenterY + track.VelocityY * options.SpeedY;
		}

		// 2) 关联：预测框与检测框的重叠率 ≥ TrackOverlap%（交集 / 较小框面积）。
		double overlapThreshold = Math.Max(1, Math.Min(100, options.TrackOverlap)) / 100d;
		List<Match> matches = BuildMatches(detections, overlapThreshold);

		bool[] detectionUsed = new bool[detections.Count];
		foreach (Match match in matches)
		{
			detectionUsed[match.DetectionIndex] = true;
		}

		int singleNum = 0;
		for (int i = 0; i < _tracks.Count; i++)
		{
			Track track = _tracks[i];
			int detectionIndex = matches.FindIndex(m => m.Track == track);
			if (detectionIndex >= 0)
			{
				TargetTrackDetection detection = detections[matches[detectionIndex].DetectionIndex];
				track.Apply(detection.CenterX, detection.CenterY, detection.Width, detection.Height, detection.AngleDeg);
				track.LostFrames = 0;
				if (TryCount(track, line))
				{
					singleNum++;
				}
			}
			else
			{
				track.LostFrames++;
				track.CenterX = track.PredictedCenterX;
				track.CenterY = track.PredictedCenterY;
				if (TryCount(track, line))
				{
					singleNum++;
				}
			}
		}

		// 3) 缺帧：丢失帧数 ≤ FrameNum 仍输出，超过后移除。
		int frameNum = Math.Max(0, Math.Min(5, options.FrameNum));
		_tracks.RemoveAll(track => track.LostFrames > frameNum);

		// 4) 新目标：未匹配检测建新轨迹（初速 0，不参与本帧计数）。
		for (int i = 0; i < detections.Count; i++)
		{
			if (!detectionUsed[i])
			{
				_tracks.Add(NewTrack(detections[i]));
			}
		}

		return BuildResult(singleNum);
	}

	/// <summary>越线判定：上一帧中心与当前中心分居计数线两侧且都不在线上（原生 core.txt:1371-1375/1394-1398）。</summary>
	private bool TryCount(Track track, double line)
	{
		if (track.Counted)
		{
			return false;
		}
		double previous = track.LastCenterY;
		double current = track.CenterY;
		bool crossed = (previous > line && current < line) || (previous < line && current > line);
		if (!crossed)
		{
			return false;
		}
		track.Counted = true;
		_totalCount++;
		return true;
	}

	private List<Match> BuildMatches(IReadOnlyList<TargetTrackDetection> detections, double overlapThreshold)
	{
		List<Match> candidates = new List<Match>();
		for (int t = 0; t < _tracks.Count; t++)
		{
			Track track = _tracks[t];
			TrackBox predicted = new TrackBox(
				track.PredictedCenterX,
				track.PredictedCenterY,
				track.Width,
				track.Height,
				track.AngleDeg);
			for (int d = 0; d < detections.Count; d++)
			{
				TargetTrackDetection detection = detections[d];
				TrackBox box = new TrackBox(detection.CenterX, detection.CenterY, detection.Width, detection.Height, detection.AngleDeg);
				double ratio = TrackOverlap.Compute(predicted, box);
				if (ratio >= overlapThreshold)
				{
					candidates.Add(new Match(track, d, ratio));
				}
			}
		}
		candidates.Sort((left, right) => right.Ratio.CompareTo(left.Ratio));

		bool[] trackUsed = new bool[_tracks.Count];
		bool[] detectionUsed = new bool[detections.Count];
		List<Match> result = new List<Match>();
		foreach (Match candidate in candidates)
		{
			int trackIndex = _tracks.IndexOf(candidate.Track);
			if (trackUsed[trackIndex] || detectionUsed[candidate.DetectionIndex])
			{
				continue;
			}
			trackUsed[trackIndex] = true;
			detectionUsed[candidate.DetectionIndex] = true;
			result.Add(candidate);
		}
		return result;
	}

	private TargetTrackStepResult BuildResult(int singleNum)
	{
		TargetTrackStepResult result = new TargetTrackStepResult
		{
			CountTotalNum = _totalCount,
			SingleNum = singleNum,
			ObjNumOut = _tracks.Count
		};
		foreach (Track track in _tracks)
		{
			result.Objects.Add(track.ToObject());
		}
		return result;
	}

	private Track NewTrack(TargetTrackDetection detection)
	{
		Track track = new Track
		{
			Id = _nextId++,
			CenterX = detection.CenterX,
			CenterY = detection.CenterY,
			LastCenterX = detection.CenterX,
			LastCenterY = detection.CenterY,
			PredictedCenterX = detection.CenterX,
			PredictedCenterY = detection.CenterY,
			Width = detection.Width,
			Height = detection.Height,
			AngleDeg = detection.AngleDeg
		};
		return track;
	}

	private sealed class Track
	{
		public int Id;
		public double CenterX;
		public double CenterY;
		public double LastCenterX;
		public double LastCenterY;
		public double PredictedCenterX;
		public double PredictedCenterY;
		public double VelocityX;
		public double VelocityY;
		public double Width;
		public double Height;
		public double AngleDeg;
		public bool Counted;
		public int LostFrames;

		public void Apply(double centerX, double centerY, double width, double height, double angleDeg)
		{
			VelocityX = centerX - LastCenterX;
			VelocityY = centerY - LastCenterY;
			CenterX = centerX;
			CenterY = centerY;
			Width = width;
			Height = height;
			AngleDeg = angleDeg;
		}

		public TargetTrackObject ToObject()
		{
			TrackBox box = new TrackBox(CenterX, CenterY, Width, Height, AngleDeg);
			TargetTrackPoint[] corners = box.Corners();
			return new TargetTrackObject
			{
				Id = Id,
				CenterX = CenterX,
				CenterY = CenterY,
				Width = Width,
				Height = Height,
				AngleDeg = AngleDeg,
				Counted = Counted,
				LostFrames = LostFrames,
				Corners = corners
			};
		}
	}

	private readonly struct Match
	{
		public Match(Track track, int detectionIndex, double ratio)
		{
			Track = track;
			DetectionIndex = detectionIndex;
			Ratio = ratio;
		}

		public Track Track { get; }
		public int DetectionIndex { get; }
		public double Ratio { get; }
	}
}

/// <summary>旋转矩形与重叠率（原厂 Box 重叠率口径：交集面积 / 较小框面积）。</summary>
internal readonly struct TrackBox
{
	public TrackBox(double centerX, double centerY, double width, double height, double angleDeg)
	{
		CenterX = centerX;
		CenterY = centerY;
		Width = width;
		Height = height;
		AngleDeg = angleDeg;
	}

	public double CenterX { get; }
	public double CenterY { get; }
	public double Width { get; }
	public double Height { get; }
	public double AngleDeg { get; }

	public double Area => Width * Height;

	public TargetTrackPoint[] Corners()
	{
		double radians = AngleDeg * Math.PI / 180d;
		double cos = Math.Cos(radians);
		double sin = Math.Sin(radians);
		double halfW = Width / 2d;
		double halfH = Height / 2d;
		return new[]
		{
			Add(cos, sin, -halfW, -halfH),
			Add(cos, sin, halfW, -halfH),
			Add(cos, sin, halfW, halfH),
			Add(cos, sin, -halfW, halfH)
		};
	}

	private TargetTrackPoint Add(double cos, double sin, double u, double v)
	{
		return new TargetTrackPoint(CenterX + cos * u - sin * v, CenterY + sin * u + cos * v);
	}
}

/// <summary>三组限值判定（原生 LimitJudge；区间闭区间，启用且越界则 NG）。</summary>
internal static class TargetTrackLimits
{
	public static void Apply(TargetTrackStepResult result, TargetTrackOptions options)
	{
		bool ok = true;
		ok &= InRange(result.CountTotalNum, options.CountNumLimitEnable, options.CountNumLimitLow, options.CountNumLimitHigh);
		ok &= InRange(result.ObjNumOut, options.ObjNumLimitEnable, options.ObjNumLimitLow, options.ObjNumLimitHigh);
		ok &= InRange(result.SingleNum, options.SingleCountLimitEnable, options.SingleCountLimitLow, options.SingleCountLimitHigh);
		result.Status = ok ? 1 : 0;
	}

	private static bool InRange(int value, bool enabled, int low, int high)
	{
		return !enabled || (value >= low && value <= high);
	}
}

internal static class TrackOverlap
{	public static double Compute(TrackBox first, TrackBox second)
	{
		if (first.Width <= 0 || first.Height <= 0 || second.Width <= 0 || second.Height <= 0)
		{
			return 0d;
		}
		List<TargetTrackPoint> subject = new List<TargetTrackPoint>(second.Corners());
		TargetTrackPoint[] clip = first.Corners();
		if (SignedArea(clip) < 0)
		{
			Array.Reverse(clip);
		}
		for (int i = 0; i < clip.Length && subject.Count > 0; i++)
		{
			subject = Clip(subject, clip[i], clip[(i + 1) % clip.Length]);
		}
		double intersectionArea = Math.Abs(SignedArea(subject.ToArray()));
		double minArea = Math.Min(first.Area, second.Area);
		double ratio = intersectionArea / minArea;
		if (ratio < 0)
		{
			return 0d;
		}
		return ratio > 1 ? 1d : ratio;
	}

	private static List<TargetTrackPoint> Clip(List<TargetTrackPoint> subject, TargetTrackPoint from, TargetTrackPoint to)
	{
		List<TargetTrackPoint> output = new List<TargetTrackPoint>(subject.Count + 2);
		if (subject.Count == 0)
		{
			return output;
		}
		TargetTrackPoint previous = subject[subject.Count - 1];
		bool previousInside = IsInside(previous, from, to);
		foreach (TargetTrackPoint current in subject)
		{
			bool currentInside = IsInside(current, from, to);
			if (currentInside)
			{
				if (!previousInside)
				{
					output.Add(Intersect(previous, current, from, to));
				}
				output.Add(current);
			}
			else if (previousInside)
			{
				output.Add(Intersect(previous, current, from, to));
			}
			previous = current;
			previousInside = currentInside;
		}
		return output;
	}

	private static bool IsInside(TargetTrackPoint point, TargetTrackPoint from, TargetTrackPoint to)
	{
		return (to.X - from.X) * (point.Y - from.Y) - (to.Y - from.Y) * (point.X - from.X) >= 0;
	}

	private static TargetTrackPoint Intersect(TargetTrackPoint a, TargetTrackPoint b, TargetTrackPoint from, TargetTrackPoint to)
	{
		double dx1 = b.X - a.X;
		double dy1 = b.Y - a.Y;
		double dx2 = to.X - from.X;
		double dy2 = to.Y - from.Y;
		double denominator = dx1 * dy2 - dy1 * dx2;
		if (Math.Abs(denominator) < 1e-12)
		{
			return b;
		}
		double t = ((from.X - a.X) * dy2 - (from.Y - a.Y) * dx2) / denominator;
		return new TargetTrackPoint(a.X + t * dx1, a.Y + t * dy1);
	}

	private static double SignedArea(TargetTrackPoint[] points)
	{
		double sum = 0d;
		for (int i = 0; i < points.Length; i++)
		{
			TargetTrackPoint current = points[i];
			TargetTrackPoint next = points[(i + 1) % points.Length];
			sum += current.X * next.Y - next.X * current.Y;
		}
		return sum / 2d;
	}
}
