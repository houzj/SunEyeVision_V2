using System.Collections.Generic;
using SunEyeVision.Tool.TargetTrack;
using Xunit;

namespace SunEyeVision.Tool.TargetTrack.Tests;

/// <summary>
/// 跨帧状态机用例：初始化 / 常速预测与重叠关联 / 越线计数与去重 / 缺帧 / 清零 / 限值。
/// 语义来源见 TargetTrackStateMachine 类注释（原生 FUN_18147e620 / FUN_181481c20 取证行号）。
/// </summary>
public class TargetTrackStateMachineTests
{
	private static TargetTrackOptions Options(int frameNum = 0, int overlap = 30)
	{
		return new TargetTrackOptions
		{
			SpeedX = 1d,
			SpeedY = 1d,
			FrameNum = frameNum,
			TrackOverlap = overlap,
			RoiCenterX = 320d,
			RoiCenterY = 240d,
			RoiWidth = 640d,
			RoiHeight = 480d
		};
	}

	private static TargetTrackDetection Box(double x, double y, double size = 40d)
	{
		return new TargetTrackDetection(x, y, size, size, 0d);
	}

	[Fact]
	public void FirstFrameBuildsTracksWithoutCounting()
	{
		TargetTrackStateMachine machine = new TargetTrackStateMachine();
		TargetTrackStepResult result = machine.Step(new[] { Box(100, 100), Box(300, 100) }, Options());

		Assert.True(machine.Initialized);
		Assert.Equal(2, result.ObjNumOut);
		Assert.Equal(0, result.CountTotalNum);
		Assert.Equal(0, result.SingleNum);
		Assert.All(result.Objects, item => Assert.False(item.Counted));
		Assert.All(result.Objects, item => Assert.Equal(4, item.Corners.Length));
	}

	[Fact]
	public void ConstantVelocityPredictionKeepsSameIdentity()
	{
		TargetTrackStateMachine machine = new TargetTrackStateMachine();
		TargetTrackOptions options = Options();
		TargetTrackStepResult first = machine.Step(new[] { Box(100, 100) }, options);
		int id = first.Objects[0].Id;

		double y = 100;
		for (int frame = 0; frame < 4; frame++)
		{
			y += 15;
			TargetTrackStepResult result = machine.Step(new[] { Box(100, y) }, options);
			Assert.Single(result.Objects);
			Assert.Equal(id, result.Objects[0].Id);
			Assert.Equal(0, result.Objects[0].LostFrames);
		}
	}

	[Fact]
	public void CrossingCountLineCountsExactlyOnce()
	{
		TargetTrackStateMachine machine = new TargetTrackStateMachine();
		TargetTrackOptions options = Options();
		machine.Step(new[] { Box(100, 200) }, options);
		machine.Step(new[] { Box(100, 215) }, options);
		machine.Step(new[] { Box(100, 230) }, options);

		// 230 -> 245 跨过检测区中线 y=240：本帧计 1。
		TargetTrackStepResult cross = machine.Step(new[] { Box(100, 245) }, options);
		Assert.Equal(1, cross.CountTotalNum);
		Assert.Equal(1, cross.SingleNum);
		Assert.True(cross.Objects[0].Counted);

		// 继续前进不得重复计数。
		TargetTrackStepResult after = machine.Step(new[] { Box(100, 260) }, options);
		Assert.Equal(1, after.CountTotalNum);
		Assert.Equal(0, after.SingleNum);
	}

	[Fact]
	public void TrackSurvivesUpToAllowedLostFrames()
	{
		TargetTrackStateMachine machine = new TargetTrackStateMachine();
		TargetTrackOptions options = Options(frameNum: 2);
		TargetTrackStepResult first = machine.Step(new[] { Box(100, 100) }, options);
		int id = first.Objects[0].Id;

		Assert.Single(machine.Step(new List<TargetTrackDetection>(), options).Objects);
		TargetTrackStepResult secondLost = machine.Step(new List<TargetTrackDetection>(), options);
		Assert.Single(secondLost.Objects);
		Assert.Equal(id, secondLost.Objects[0].Id);

		TargetTrackStepResult thirdLost = machine.Step(new List<TargetTrackDetection>(), options);
		Assert.Empty(thirdLost.Objects);
		Assert.Equal(0, thirdLost.ObjNumOut);
	}

	[Fact]
	public void ReassociatedTrackContinuesAfterShortLoss()
	{
		TargetTrackStateMachine machine = new TargetTrackStateMachine();
		TargetTrackOptions options = Options(frameNum: 2);
		int id = machine.Step(new[] { Box(100, 100) }, options).Objects[0].Id;

		machine.Step(new List<TargetTrackDetection>(), options);
		TargetTrackStepResult again = machine.Step(new[] { Box(101, 100) }, options);

		Assert.Single(again.Objects);
		Assert.Equal(id, again.Objects[0].Id);
		Assert.Equal(0, again.Objects[0].LostFrames);
	}

	[Fact]
	public void NonOverlappingDetectionBecomesNewTrack()
	{
		TargetTrackStateMachine machine = new TargetTrackStateMachine();
		TargetTrackOptions options = Options();
		int id = machine.Step(new[] { Box(100, 100) }, options).Objects[0].Id;

		TargetTrackStepResult result = machine.Step(new[] { Box(300, 100) }, options);

		Assert.Single(result.Objects);
		Assert.NotEqual(id, result.Objects[0].Id);
		Assert.Equal(0, result.CountTotalNum);
	}

	[Fact]
	public void OverlapThresholdIsPercentOfSmallerBox()
	{
		// 40x40 框平移 30px：交集 10x40=400，较小框 1600，重叠率 25% < 30 → 不关联。
		Assert.Equal(0.25d, TrackOverlap.Compute(
			new TrackBox(100, 100, 40, 40, 0),
			new TrackBox(130, 100, 40, 40, 0)), 6);

		// 平移 20px：交集 800/1600 = 50% ≥ 30 → 关联。
		Assert.Equal(0.5d, TrackOverlap.Compute(
			new TrackBox(100, 100, 40, 40, 0),
			new TrackBox(120, 100, 40, 40, 0)), 6);
	}

	[Fact]
	public void ClearResetsTracksAndTotalCount()
	{
		TargetTrackStateMachine machine = new TargetTrackStateMachine();
		TargetTrackOptions options = Options();
		machine.Step(new[] { Box(100, 200) }, options);
		machine.Step(new[] { Box(100, 215) }, options);
		machine.Step(new[] { Box(100, 230) }, options);
		machine.Step(new[] { Box(100, 245) }, options);
		Assert.Equal(1, machine.CountTotalNum);

		machine.Reset();

		Assert.False(machine.Initialized);
		Assert.Equal(0, machine.CountTotalNum);
		TargetTrackStepResult afterClear = machine.Step(new[] { Box(100, 245) }, options);
		Assert.Equal(0, afterClear.CountTotalNum);
		Assert.Equal(0, afterClear.SingleNum);
		Assert.Equal(1, afterClear.ObjNumOut);
	}

	[Fact]
	public void LimitsProduceNgStatusWhenEnabledAndOutOfRange()
	{
		TargetTrackStepResult result = new TargetTrackStepResult { CountTotalNum = 3, ObjNumOut = 2, SingleNum = 1 };

		TargetTrackOptions disabled = Options();
		TargetTrackLimits.Apply(result, disabled);
		Assert.Equal(1, result.Status);

		TargetTrackOptions outOfRange = Options();
		outOfRange.CountNumLimitEnable = true;
		outOfRange.CountNumLimitLow = 5;
		outOfRange.CountNumLimitHigh = 10;
		TargetTrackLimits.Apply(result, outOfRange);
		Assert.Equal(0, result.Status);

		TargetTrackOptions inRange = Options();
		inRange.CountNumLimitEnable = true;
		inRange.CountNumLimitLow = 0;
		inRange.CountNumLimitHigh = 3;
		inRange.ObjNumLimitEnable = true;
		inRange.ObjNumLimitLow = 2;
		inRange.ObjNumLimitHigh = 2;
		TargetTrackLimits.Apply(result, inRange);
		Assert.Equal(1, result.Status);
	}

	[Fact]
	public void TooManyDetectionsIsRejected()
	{
		TargetTrackStateMachine machine = new TargetTrackStateMachine();
		List<TargetTrackDetection> detections = new List<TargetTrackDetection>();
		for (int i = 0; i < 201; i++)
		{
			detections.Add(Box(10 + i, 10));
		}
		Assert.Throws<System.InvalidOperationException>(() => machine.Step(detections, Options()));
	}
}
