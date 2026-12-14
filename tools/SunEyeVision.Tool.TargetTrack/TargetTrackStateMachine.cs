using System;
using System.Collections.Generic;

namespace SunEyeVision.Tool.TargetTrack;

/*
 * =============================================================================
 * 来源声明（本文件全部算法均为【本方实现】，请连同下方段落一起保留）
 *
 *   本方实现，依据公开算法原理（Tracking-by-Detection / Kalman / IoU 关联 /
 *   轨迹生命周期）+ 原厂 ToolItemInfo 与 AlgorithmTab 开放参数反推，非原厂算法体迁移。
 *
 * 原理来源（市场公开范式，出处 URL 见 .tmp/track-public-rebuild.md）：
 *   Tracking-by-Detection 标准四段式：预测 → 评分 → 一对一分配 → 轨迹生命周期管理。
 *   多目标常用 SORT/DeepSORT 7 维匀速状态 [x,y,s,r,vx,vy,vs]；本方按现有公开 API
 *   （检测只有 center/width/height/angle，尺寸角度随检测直接给出）采用其 4 维匀速
 *   等价形式 [cx,cy,vx,vy]，不改变对外输入输出契约。
 *
 * 原厂开放参数反推映射（只依据 AlgorithmTab.xml 暴露的字段，非原厂内部实现）：
 *   TrackSpeedX / TrackSpeedY → 两个运动轴的过程噪声强度（期望运动越快，跟随越快）；
 *   TrackOverlap              → 关联门控阈值（重叠率 = 交集 / 较小框面积）；
 *   FrameNum                  → 轨迹 max_age（丢失帧容忍）；
 *   InputBoxSelecter / RoiType → 检测框输入与检测区（在 TargetTrackModule.cs 读取）；
 *   越线计数                   → ROI 中心 Y 水平线，本轨迹只计一次。
 *
 * 反编译证据仅用于【辅助函数语义】参考（不是本方算法来源，也不是原厂算法体迁移）：
 *   · 鞋带公式多边形面积 0x1814850C0 → .tmp/track-ghidra-helpers.txt:75-110
 *   · Sutherland-Hodgman 多边形裁剪求交、交集率封顶 1.0 0x181485130 → :118-516
 *   · 代价矩阵写入 / 可行性 0x18147F790 → :602-…、0x1814809B0 → :1340-…
 *   原厂协方差矩阵 A/P/Q 初值是运行时缓冲、DLL 内无静态数值
 *   （.tmp/track-equation-rebuild.md:51-55），故本方 Q/R/P0 一律取公开文献常用值，
 *   见 ConstantVelocityKalman 构造注释；绝不冒充原厂常量。
 * =============================================================================
 */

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
/// 【本方实现】依据公开算法原理（Tracking-by-Detection / Kalman / IoU 关联 /
/// 轨迹生命周期）+ 原厂 ToolItemInfo 与 AlgorithmTab 开放参数反推，非原厂算法体迁移。
/// 每帧流水：
///   1. predict —— 标准匀速卡尔曼（状态 [cx,cy,vx,vy]，dt=1），P 随帧扩散；
///   2. score   —— 预测框与检测框 IoU → 代价 (1 - IoU)，TrackOverlap 门控；
///                  交集面积用鞋带公式 + Sutherland-Hodgman 裁剪（辅助函数语义见文件头）；
///   3. assign  —— 代价升序一对一贪心分配（公开范式允许贪心或匈牙利）；
///   4. manage  —— 匹配更新；未匹配检测开新轨迹；未匹配轨迹 coast，
///                  LostFrames &gt; FrameNum(max_age) 删除；越线计数保留。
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
			throw new InvalidOperationException($"目标跟踪单帧目标数 {detections.Count} 超过开放参数上限 200");
		}
		if (options == null)
		{
			throw new ArgumentNullException(nameof(options));
		}

		double line = options.RoiCenterY;

		if (!Initialized)
		{
			// 轨迹生命周期：首帧检测直接建轨迹；卡尔曼初速 0，初速由后续观测估计。
			foreach (TargetTrackDetection detection in detections)
			{
				_tracks.Add(NewTrack(detection, options));
			}
			Initialized = true;
			return BuildResult(0);
		}

		// 1) 预测：本方标准匀速卡尔曼 predict（非原厂常速外推公式）。
		//    TrackSpeedX/Y 映射为两轴过程噪声强度，含义见文件头与 ConstantVelocityKalman。
		foreach (Track track in _tracks)
		{
			track.Predict();
		}

		// 2) 评分 + 3) 分配：IoU 代价矩阵 + TrackOverlap 门控 + 一对一贪心。
		double overlapThreshold = Math.Max(1, Math.Min(100, options.TrackOverlap)) / 100d;
		List<Match> matches = BuildMatches(detections, overlapThreshold);

		bool[] detectionUsed = new bool[detections.Count];
		foreach (Match match in matches)
		{
			detectionUsed[match.DetectionIndex] = true;
		}

		// 4) 轨迹生命周期管理：匹配更新 / 未匹配 coast + 越线计数 / 超龄删除。
		int singleNum = 0;
		for (int i = 0; i < _tracks.Count; i++)
		{
			Track track = _tracks[i];
			Match match = matches.Find(m => m.TrackIndex == i);
			double observedY;
			if (match != null)
			{
				TargetTrackDetection detection = detections[match.DetectionIndex];
				track.Update(detection);                 // 卡尔曼 update + 尺寸/角度取观测
				observedY = detection.CenterY;           // 越线用观测中心，避免平滑造成漏计
				track.LostFrames = 0;
			}
			else
			{
				observedY = track.PredictedCenterY;      // coast：无观测，用预测中心
				track.Coast();                           // 输出位置推进到预测中心
				track.LostFrames++;
			}
			if (TryCount(track, line, observedY))
			{
				singleNum++;
			}
		}

		// max_age：未匹配轨迹允许 coast 到 FrameNum 帧，超过即移除。
		int frameNum = Math.Max(0, Math.Min(5, options.FrameNum));
		_tracks.RemoveAll(track => track.LostFrames > frameNum);

		// 未匹配检测开新轨迹（不参与本帧计数）。
		for (int i = 0; i < detections.Count; i++)
		{
			if (!detectionUsed[i])
			{
				_tracks.Add(NewTrack(detections[i], options));
			}
		}

		return BuildResult(singleNum);
	}

	/// <summary>
	/// 【本方实现】代价矩阵 + 一对一贪心分配。
	/// 代价 = 1 - IoU；重叠率（交集/较小框面积）&lt; TrackOverlap 的条目视为不可行。
	/// 集合 IntersectionArea 用鞋带公式 + 多边形裁剪（辅助函数语义见文件头；
	/// .tmp/track-ghidra-helpers.txt:75-110、:118-516、:602）。
	/// </summary>
	private List<Match> BuildMatches(IReadOnlyList<TargetTrackDetection> detections, double overlapThreshold)
	{
		List<Candidate> candidates = new List<Candidate>();
		for (int t = 0; t < _tracks.Count; t++)
		{
			Track track = _tracks[t];
			TrackBox predicted = new TrackBox(
				track.PredictedCenterX, track.PredictedCenterY,
				track.Width, track.Height, track.AngleDeg);

			for (int d = 0; d < detections.Count; d++)
			{
				TargetTrackDetection detection = detections[d];
				TrackBox box = new TrackBox(detection.CenterX, detection.CenterY,
					detection.Width, detection.Height, detection.AngleDeg);
				double overlap = TrackOverlap.Compute(predicted, box);
				if (overlap < overlapThreshold)
				{
					continue;   // 门控：代价矩阵该条目不可行
				}
				candidates.Add(new Candidate(t, d, TrackOverlap.IoU(predicted, box)));
			}
		}

		// 代价升序（IoU 降序）排序后一对一贪心取用，保证分配唯一。
		candidates.Sort((left, right) => right.Iou.CompareTo(left.Iou));
		bool[] trackUsed = new bool[_tracks.Count];
		bool[] detectionUsed = new bool[detections.Count];
		List<Match> result = new List<Match>();
		foreach (Candidate candidate in candidates)
		{
			if (trackUsed[candidate.TrackIndex] || detectionUsed[candidate.DetectionIndex])
			{
				continue;
			}
			trackUsed[candidate.TrackIndex] = true;
			detectionUsed[candidate.DetectionIndex] = true;
			result.Add(new Match(candidate.TrackIndex, candidate.DetectionIndex, candidate.Iou));
		}
		return result;
	}

	/// <summary>越线判定：上一观测（或 coast 预测）中心与本帧观测中心分居线两侧且都不在线上，单轨迹只计一次。</summary>
	private bool TryCount(Track track, double line, double observedY)
	{
		if (track.Counted)
		{
			return false;
		}
		double previous = track.LastCountY;
		bool crossed = (previous > line && observedY < line) || (previous < line && observedY > line);
		track.LastCountY = observedY;
		if (!crossed)
		{
			return false;
		}
		track.Counted = true;
		_totalCount++;
		return true;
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

	private Track NewTrack(TargetTrackDetection detection, TargetTrackOptions options)
	{
		return new Track(detection, _nextId++, options);
	}

	private sealed class Track
	{
		private readonly ConstantVelocityKalman _filter;

		public Track(TargetTrackDetection detection, int id, TargetTrackOptions options)
		{
			Id = id;
			Width = detection.Width;
			Height = detection.Height;
			AngleDeg = detection.AngleDeg;
			CenterX = detection.CenterX;
			CenterY = detection.CenterY;
			PredictedCenterX = detection.CenterX;
			PredictedCenterY = detection.CenterY;
			LastCountY = detection.CenterY;
			_filter = new ConstantVelocityKalman(
				detection.CenterX, detection.CenterY,
				options.SpeedX, options.SpeedY);
		}

		public int Id;
		public double CenterX;
		public double CenterY;
		public double PredictedCenterX;
		public double PredictedCenterY;
		public double Width;
		public double Height;
		public double AngleDeg;
		public double LastCountY;
		public bool Counted;
		public int LostFrames;

		/// <summary>【本方实现】匀速卡尔曼 predict，预测中心供 IoU 关联使用。</summary>
		public void Predict()
		{
			_filter.Predict();
			PredictedCenterX = _filter.X;
			PredictedCenterY = _filter.Y;
		}

		/// <summary>【本方实现】匀速卡尔曼 update：中心取滤波后状态，尺寸/角度取本次检测观测。</summary>
		public void Update(TargetTrackDetection detection)
		{
			_filter.Update(detection.CenterX, detection.CenterY);
			CenterX = _filter.X;
			CenterY = _filter.Y;
			PredictedCenterX = _filter.X;
			PredictedCenterY = _filter.Y;
			Width = detection.Width;
			Height = detection.Height;
			AngleDeg = detection.AngleDeg;
		}

		/// <summary>coast：无检测帧时把输出位置推进到本帧卡尔曼预测中心。</summary>
		public void Coast()
		{
			CenterX = PredictedCenterX;
			CenterY = PredictedCenterY;
		}

		public TargetTrackObject ToObject()
		{
			TrackBox box = new TrackBox(CenterX, CenterY, Width, Height, AngleDeg);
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
				Corners = box.Corners()
			};
		}
	}

	private sealed class Match
	{
		public Match(int trackIndex, int detectionIndex, double iou)
		{
			TrackIndex = trackIndex;
			DetectionIndex = detectionIndex;
			Iou = iou;
		}

		public int TrackIndex { get; }
		public int DetectionIndex { get; }
		public double Iou { get; }
	}

	private readonly struct Candidate
	{
		public Candidate(int trackIndex, int detectionIndex, double iou)
		{
			TrackIndex = trackIndex;
			DetectionIndex = detectionIndex;
			Iou = iou;
		}

		public int TrackIndex { get; }
		public int DetectionIndex { get; }
		public double Iou { get; }
	}
}

/// <summary>
/// 【本方实现】标准匀速卡尔曼滤波，状态 [cx, cy, vx, vy]，dt = 1 帧。
/// F = [[1,0,1,0],[0,1,0,1],[0,0,1,0],[0,0,0,1]]，H 取前两维为观测。
/// Q/R/P0 均为公开文献常用值（不是原厂常量，原厂 A/P/Q 无静态值，见文件头）：
///   · Q = a · [[.25,0,.5,0],[0,.25,0,.5],[.5,0,1,0],[0,.5,0,1]]，a = Q_BASE × TrackSpeed*；
///   · R = 1 px² 对角（观测噪声），P0 = diag(1,1,100,100)（位置确定、速度不确定）。
/// TrackSpeedX/Y 在本方实现中映射为两轴过程噪声强度：开放式参数，非原厂增益语义。
/// </summary>
internal sealed class ConstantVelocityKalman
{
	private const int StateDim = 4;
	private const int MeasureDim = 2;
	private const double QBase = 0.1d;   // 公开常用量级：按帧加速噪声方差基值

	private readonly double[] _x = new double[StateDim];
	private readonly double[] _f = new double[StateDim * StateDim];
	private readonly double[] _h = new double[MeasureDim * StateDim];
	private readonly double[] _q = new double[StateDim * StateDim];
	private readonly double[] _r = new double[MeasureDim * MeasureDim];
	private readonly double[] _p = new double[StateDim * StateDim];

	public ConstantVelocityKalman(double centerX, double centerY, double speedX, double speedY)
	{
		_x[0] = centerX;
		_x[1] = centerY;

		_f[0] = 1; _f[2] = 1;   // cx' = cx + vx
		_f[5] = 1; _f[7] = 1;   // cy' = cy + vy
		_f[10] = 1;             // vx' = vx
		_f[15] = 1;             // vy' = vy

		_h[0] = 1;              // z.x = cx
		_h[5] = 1;              // z.y = cy

		double ax = ClampSpeed(speedX) * QBase;
		double ay = ClampSpeed(speedY) * QBase;
		_q[0] = 0.25d * ax; _q[2] = 0.5d * ax; _q[8] = 0.5d * ax; _q[10] = ax;
		_q[5] = 0.25d * ay; _q[7] = 0.5d * ay; _q[13] = 0.5d * ay; _q[15] = ay;

		_r[0] = 1d;
		_r[3] = 1d;

		_p[0] = 1d;
		_p[5] = 1d;
		_p[10] = 100d;
		_p[15] = 100d;
	}

	public double X => _x[0];
	public double Y => _x[1];

	/// <summary>【本方实现】predict：x=F·x，P=F·P·Fᵀ+Q；dt=1，速度项使预测中心按估计速度前进。</summary>
	public void Predict()
	{
		double[] nextX = MultiplyVector(_f, StateDim, StateDim, _x);
		Array.Copy(nextX, _x, StateDim);

		double[] fp = Multiply(_f, StateDim, StateDim, _p, StateDim, StateDim);
		double[] ft = Transpose(_f, StateDim, StateDim);
		double[] cov = Multiply(fp, StateDim, StateDim, ft, StateDim, StateDim);
		for (int i = 0; i < _p.Length; i++)
		{
			_p[i] = cov[i] + _q[i];
		}
	}

	/// <summary>【本方实现】update：标准卡尔曼增益 K=P·Hᵀ·(H·P·Hᵀ+R)⁻¹，x+=K·(z−H·x)，P=(I−K·H)·P。</summary>
	public void Update(double measuredX, double measuredY)
	{
		double[] hx = MultiplyVector(_h, MeasureDim, StateDim, _x);
		double innovationX = measuredX - hx[0];
		double innovationY = measuredY - hx[1];

		double[] hp = Multiply(_h, MeasureDim, StateDim, _p, StateDim, StateDim);
		double[] ht = Transpose(_h, MeasureDim, StateDim);
		double[] s = Multiply(hp, MeasureDim, StateDim, ht, StateDim, MeasureDim);
		double s00 = s[0] + _r[0];
		double s01 = s[1] + _r[1];
		double s10 = s[2] + _r[2];
		double s11 = s[3] + _r[3];
		double det = s00 * s11 - s01 * s10;
		if (Math.Abs(det) < 1e-12)
		{
			return;
		}
		double inv00 = s11 / det;
		double inv01 = -s01 / det;
		double inv10 = -s10 / det;
		double inv11 = s00 / det;

		double[] pht = Multiply(_p, StateDim, StateDim, ht, StateDim, MeasureDim);
		double[] k = new double[StateDim * MeasureDim];
		for (int i = 0; i < StateDim; i++)
		{
			k[i * MeasureDim] = pht[i * MeasureDim] * inv00 + pht[i * MeasureDim + 1] * inv10;
			k[i * MeasureDim + 1] = pht[i * MeasureDim] * inv01 + pht[i * MeasureDim + 1] * inv11;
		}

		for (int i = 0; i < StateDim; i++)
		{
			_x[i] += k[i * MeasureDim] * innovationX + k[i * MeasureDim + 1] * innovationY;
		}

		double[] ikh = new double[StateDim * StateDim];
		for (int i = 0; i < StateDim; i++)
		{
			for (int j = 0; j < StateDim; j++)
			{
				double value = i == j ? 1d : 0d;
				for (int m = 0; m < MeasureDim; m++)
				{
					value -= k[i * MeasureDim + m] * _h[m * StateDim + j];
				}
				ikh[i * StateDim + j] = value;
			}
		}
		double[] nextP = Multiply(ikh, StateDim, StateDim, _p, StateDim, StateDim);
		Array.Copy(nextP, _p, StateDim * StateDim);
	}

	private static double ClampSpeed(double speed)
	{
		return speed < 0.01d ? 0.01d : speed > 2d ? 2d : speed;
	}

	private static double[] Multiply(double[] a, int rowsA, int colsA, double[] b, int rowsB, int colsB)
	{
		double[] result = new double[rowsA * colsB];
		for (int i = 0; i < rowsA; i++)
		{
			for (int j = 0; j < colsB; j++)
			{
				double sum = 0d;
				for (int m = 0; m < colsA; m++)
				{
					sum += a[i * colsA + m] * b[m * colsB + j];
				}
				result[i * colsB + j] = sum;
			}
		}
		return result;
	}

	private static double[] MultiplyVector(double[] matrix, int rows, int cols, double[] vector)
	{
		double[] result = new double[rows];
		for (int i = 0; i < rows; i++)
		{
			double sum = 0d;
			for (int j = 0; j < cols; j++)
			{
				sum += matrix[i * cols + j] * vector[j];
			}
			result[i] = sum;
		}
		return result;
	}

	private static double[] Transpose(double[] matrix, int rows, int cols)
	{
		double[] result = new double[cols * rows];
		for (int i = 0; i < cols; i++)
		{
			for (int j = 0; j < rows; j++)
			{
				result[i * rows + j] = matrix[j * cols + i];
			}
		}
		return result;
	}
}

/// <summary>旋转矩形与 IoU / 重叠率（辅助函数语义见文件头：鞋带面积 + 多边形裁剪求交）。</summary>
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

/// <summary>
/// 【辅助函数语义】多边形面积与交集：鞋带公式（.tmp/track-ghidra-helpers.txt:75-110）
/// + Sutherland-Hodgman 裁剪（同文件 :118-516，交集率封顶 1.0）。
/// Compute = 交集 / 较小框面积（TrackOverlap 门控口径，公开 API 保持）；
/// IoU     = 交集 / 并集（代价矩阵排序口径，公开原理）。
/// </summary>
internal static class TrackOverlap
{
	public static double Compute(TrackBox first, TrackBox second)
	{
		double intersectionArea = IntersectionArea(first, second);
		double minArea = Math.Min(first.Area, second.Area);
		if (minArea <= 0d)
		{
			return 0d;
		}
		double ratio = intersectionArea / minArea;
		if (ratio < 0d)
		{
			return 0d;
		}
		return ratio > 1d ? 1d : ratio;
	}

	public static double IoU(TrackBox first, TrackBox second)
	{
		double intersectionArea = IntersectionArea(first, second);
		double unionArea = first.Area + second.Area - intersectionArea;
		if (unionArea <= 0d)
		{
			return 0d;
		}
		double ratio = intersectionArea / unionArea;
		if (ratio < 0d)
		{
			return 0d;
		}
		return ratio > 1d ? 1d : ratio;
	}

	private static double IntersectionArea(TrackBox first, TrackBox second)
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
		return Math.Abs(SignedArea(subject.ToArray()));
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
