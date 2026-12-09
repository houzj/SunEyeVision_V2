using System;
using System.Collections.Generic;
using SunEyeVision.Data;
using Xunit;

namespace SunEyeVision.Tool.EdgeFlawInsp.Tests;

/// <summary>
/// 真实 HALCON 运行用例（本机许可走硬件加密狗）：
/// 合成水平边缘 → 固定卡尺模型 → 执行求边与判据，覆盖无缺陷、位置偏移、阶梯、断裂与阈值开关。
/// 判据证据：IMVSEdgeFlawInspModuCs.xml:80-114；缺陷类型 6/8/9 见 MVD_AlgoParamDefine.h:369-377。
/// </summary>
public class EdgeFlawInspRuntimeTests
{
	private const int Width = 256;

	private const int Height = 256;

	private const int EdgeY = 100;

	[Fact]
	public void CleanEdge_ProducesNoFlaw()
	{
		ImageData image = BuildImage(x => x, 0);
		EdgeFlawInspModel model = BuildModel();
		EdgeFlawInspResultData result = EdgeFlawInspAlgorithm.Run(image, model, new EdgeFlawInspOptions());

		Assert.Empty(result.Flaws);
		Assert.Equal(model.Calipers.Count, result.Edges.Count);
		Assert.All(result.EdgeStatus, status => Assert.Equal(1, status));
		Assert.All(result.Edges, hit => Assert.InRange(hit.Y, EdgeY - 1.0, EdgeY + 1.0));
	}

	[Fact]
	public void OffsetStep_IsOneOffsetFlawAndThresholdTogglesIt()
	{
		ImageData image = BuildImage(x => x, 10);
		EdgeFlawInspModel model = BuildModel();

		EdgeFlawInspOptions strict = new EdgeFlawInspOptions { OffsetThresh = 5 };
		EdgeFlawInspResultData strictResult = EdgeFlawInspAlgorithm.Run(image, model, strict);
		Assert.Single(strictResult.Flaws);
		EdgeFlawRun flaw = strictResult.Flaws[0];
		Assert.Equal(6, flaw.DefectType);
		Assert.InRange(flaw.CenterX, 120, 170);
		Assert.InRange(flaw.CenterY, EdgeY + 3, EdgeY + 12);
		Assert.InRange(flaw.CaliperStart, 8, 10);
		Assert.InRange(flaw.CaliperEnd, 10, 13);

		// 同一张图，阈值放宽到默认 50：缺陷应消失（证明判据确实消费 OffsetThresh，不是空跑）。
		EdgeFlawInspOptions loose = new EdgeFlawInspOptions { OffsetThresh = 50 };
		EdgeFlawInspResultData looseResult = EdgeFlawInspAlgorithm.Run(image, model, loose);
		Assert.Empty(looseResult.Flaws);
	}

	[Fact]
	public void OffsetStep_WithGradEnabled_IsReportedAsGradFlaw()
	{
		ImageData image = BuildImage(x => x, 10);
		EdgeFlawInspModel model = BuildModel();
		EdgeFlawInspResultData result = EdgeFlawInspAlgorithm.Run(image, model, new EdgeFlawInspOptions
		{
			GradEnable = true,
			GradThresh = 3,
			GradLen = 2,
			OffsetThresh = 100
		});

		Assert.Single(result.Flaws);
		Assert.Equal(9, result.Flaws[0].DefectType);
		Assert.InRange(result.Flaws[0].CenterX, 120, 170);
	}

	[Fact]
	public void MissingEdgeStrip_IsCrackFlawWithCaliperRange()
	{
		ImageData image = BuildImage(x => x < 130 || x >= 160 ? 0 : -1, 0);
		EdgeFlawInspModel model = BuildModel();
		EdgeFlawInspResultData result = EdgeFlawInspAlgorithm.Run(image, model, new EdgeFlawInspOptions
		{
			OffsetThresh = 50,
			CrackEnable = true
		});

		Assert.Single(result.Flaws);
		EdgeFlawRun flaw = result.Flaws[0];
		Assert.Equal(8, flaw.DefectType);
		Assert.InRange(flaw.CenterX, 120, 170);
		Assert.True(flaw.CaliperEnd > flaw.CaliperStart);
		Assert.True(flaw.Length >= 2);
		Assert.Contains(result.EdgeStatus, status => status == 0);
	}

	[Fact]
	public void Trainer_BuildsReferencePointsAlongTrajectory()
	{
		ImageData image = BuildImage(x => x, 0);
		List<EdgeFlawTrajectory> trajectories = new List<EdgeFlawTrajectory>
		{
			new EdgeFlawTrajectory()
		};
		trajectories[0].Elements.Add(new EdgeFlawTrajectoryElement
		{
			ElementType = EdgeFlawTrajectoryElement.TypeLine,
			StartX = 20,
			StartY = EdgeY,
			EndX = 236,
			EndY = EdgeY
		});
		EdgeFlawInspModel model = EdgeFlawInspTrainer.Build(image.ImageBuffer, image.Width, image.Height,
			trajectories, null, 0, 0, new EdgeFlawTrainOptions { CaliperDistance = 20 });

		Assert.True(model.Calipers.Count >= 10);
		Assert.All(model.Calipers, caliper =>
		{
			Assert.Equal(1, caliper.ReferenceStatus);
			Assert.InRange(caliper.ReferenceY, EdgeY - 1.0, EdgeY + 1.0);
		});
		Assert.True(EdgeFlawInspModel.IsContainer(model.Serialize()));
	}

	[Fact]
	public void NonMono8Input_IsRejected()
	{
		byte[] buffer = new byte[Width * Height * 2];
		ImageData image = new ImageData
		{
			Width = Width,
			Height = Height,
			ImageBuffer = buffer,
			DetailedPixelFormat = ImageData.IMVS_PIX_MONO16
		};
		Assert.Throws<NotSupportedException>(() =>
			EdgeFlawInspAlgorithm.Run(image, BuildModel(), new EdgeFlawInspOptions()));
	}

	[Fact]
	public void EmptyModel_IsRejected()
	{
		ImageData image = BuildImage(x => x, 0);
		EdgeFlawInspModel model = new EdgeFlawInspModel
		{
			TrainingWidth = Width,
			TrainingHeight = Height
		};
		model.Trajectories.Add(BuildModel().Trajectories[0]);
		Assert.Throws<InvalidOperationException>(() =>
			EdgeFlawInspAlgorithm.Run(image, model, new EdgeFlawInspOptions()));
	}

	[Fact]
	public void UnsupportedGrayTrackOptions_AreRejectedLoudly()
	{
		ImageData image = BuildImage(x => x, 0);
		Assert.Throws<NotSupportedException>(() =>
			EdgeFlawInspAlgorithm.Run(image, BuildModel(), new EdgeFlawInspOptions { GrayTrackEnable = true }));
		Assert.Throws<NotSupportedException>(() =>
			EdgeFlawInspAlgorithm.Run(image, BuildModel(), new EdgeFlawInspOptions { GrayTrackDistol = 5 }));
	}

	/// <summary>
	/// 合成图：y &lt; 边缘高度为暗(30)，反之为亮(200)。
	/// <paramref name="offset"/> 只对 x∈[130,170) 生效；<paramref name="mode"/>= -1 表示该列整列暗（制造断裂）。
	/// </summary>
	private static ImageData BuildImage(Func<int, int> mode, int offset)
	{
		byte[] buffer = new byte[Width * Height];
		for (int y = 0; y < Height; y++)
		{
			for (int x = 0; x < Width; x++)
			{
				int column = mode(x);
				if (column < 0)
				{
					buffer[y * Width + x] = 30;
					continue;
				}
				int edgeY = EdgeY + (x >= 130 && x < 170 ? offset : 0);
				buffer[y * Width + x] = (byte)(y >= edgeY ? 200 : 30);
			}
		}
		return new ImageData(Width, Height, buffer, "gray8");
	}

	/// <summary>固定 17 个卡尺（x=40..200，步长 10），参考边在 y=100。</summary>
	private static EdgeFlawInspModel BuildModel()
	{
		EdgeFlawInspModel model = new EdgeFlawInspModel
		{
			TrainingWidth = Width,
			TrainingHeight = Height
		};
		EdgeFlawTrajectory trajectory = new EdgeFlawTrajectory();
		trajectory.Elements.Add(new EdgeFlawTrajectoryElement
		{
			ElementType = EdgeFlawTrajectoryElement.TypeLine,
			StartX = 0,
			StartY = EdgeY,
			EndX = Width - 1,
			EndY = EdgeY
		});
		model.Trajectories.Add(trajectory);
		for (int x = 40; x <= 200; x += 10)
		{
			model.Calipers.Add(new EdgeFlawCaliper
			{
				CenterX = x,
				CenterY = EdgeY,
				AngleDeg = 0,
				Width = 5,
				Height = 50,
				ReferenceX = x,
				ReferenceY = EdgeY,
				ReferenceStatus = 1
			});
		}
		return model;
	}
}
