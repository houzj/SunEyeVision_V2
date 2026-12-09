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
	public void GrayTrackEnable_PicksGrayMatchingEdgeInsteadOfStrongerMismatch()
	{
		// x∈[130,170) 内人为加一条更强但灰度不符的边（200→0，对比 200），
		// 正确边在 y=100（30→200，对比 170）。不开灰度辅助时取最强边（y=115）。
		ImageData image = BuildGrayTrackImage();
		EdgeFlawInspModel model = BuildModel();

		EdgeFlawInspOptions plain = new EdgeFlawInspOptions { OffsetThresh = 5 };
		EdgeFlawInspResultData plainResult = EdgeFlawInspAlgorithm.Run(image, model, plain);
		Assert.Contains(plainResult.Edges, hit => hit.Found && hit.Y > EdgeY + 10);

		EdgeFlawInspOptions gray = new EdgeFlawInspOptions { OffsetThresh = 5, GrayTrackEnable = true };
		EdgeFlawInspResultData grayResult = EdgeFlawInspAlgorithm.Run(image, model, gray);
		Assert.Empty(grayResult.Flaws);
		Assert.All(grayResult.Edges, hit => Assert.InRange(hit.Y, EdgeY - 1.0, EdgeY + 1.0));
	}

	[Fact]
	public void GrayTrackDistol_CorrectsIsolatedOutlierWithinTolerance()
	{
		// 只有一个卡尺（x=140）的边缘偏 20 像素：Distol=0 不修正，Distol=10 拉回邻域趋势。
		ImageData image = BuildSingleOutlierImage();
		EdgeFlawInspModel model = BuildModel();

		EdgeFlawInspOptions off = new EdgeFlawInspOptions { OffsetThresh = 5, GrayTrackDistol = 0 };
		EdgeFlawInspResultData offResult = EdgeFlawInspAlgorithm.Run(image, model, off);
		Assert.Contains(offResult.Edges, hit => hit.Found && hit.Y > EdgeY + 15);

		EdgeFlawInspOptions corrected = new EdgeFlawInspOptions { OffsetThresh = 5, GrayTrackDistol = 10 };
		EdgeFlawInspResultData correctedResult = EdgeFlawInspAlgorithm.Run(image, model, corrected);
		Assert.Empty(correctedResult.Flaws);
		Assert.All(correctedResult.Edges, hit => Assert.InRange(hit.Y, EdgeY - 1.0, EdgeY + 1.0));
	}

	[Fact]
	public void Trainer_FineEdgeReSeedsCalipersAlongFoundPoints()
	{
		// 斜边：y = 100 + (x-128)*0.25。第一遍按手绘水平轨迹布卡尺；
		// 精细检测用第一遍边缘点重新布卡尺，卡尺中心应偏离原始 y=100。
		ImageData image = BuildSlantImage();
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
		EdgeFlawInspModel coarse = EdgeFlawInspTrainer.Build(image.ImageBuffer, image.Width, image.Height,
			trajectories, null, 0, 0, new EdgeFlawTrainOptions { CaliperDistance = 20 });
		EdgeFlawInspModel fine = EdgeFlawInspTrainer.Build(image.ImageBuffer, image.Width, image.Height,
			trajectories, null, 0, 0, new EdgeFlawTrainOptions { CaliperDistance = 20, FineEdgeEnable = true });

		Assert.All(coarse.Calipers, caliper => Assert.InRange(caliper.CenterY, EdgeY - 0.01, EdgeY + 0.01));
		Assert.Contains(fine.Calipers, caliper => Math.Abs(caliper.CenterY - EdgeY) > 3);
		Assert.All(fine.Calipers, caliper =>
		{
			Assert.Equal(1, caliper.ReferenceStatus);
			Assert.True(caliper.HasReferenceGray);
			double expected = 100 + (caliper.CenterX - 128) * 0.25;
			Assert.InRange(caliper.ReferenceY, expected - 2.0, expected + 2.0);
		});
	}

	/// <summary>y=100 为正确边（30→200），x∈[130,170) 的 y≥115 换成 0，制造更强错灰边。</summary>
	private static ImageData BuildGrayTrackImage()
	{
		byte[] buffer = new byte[Width * Height];
		for (int y = 0; y < Height; y++)
		{
			for (int x = 0; x < Width; x++)
			{
				byte value;
				if (x >= 130 && x < 170)
				{
					value = y < 100 ? (byte)30 : (y < 115 ? (byte)200 : (byte)0);
				}
				else
				{
					value = y < EdgeY ? (byte)30 : (byte)200;
				}
				buffer[y * Width + x] = value;
			}
		}
		return new ImageData(Width, Height, buffer, "gray8");
	}

	private static ImageData BuildSingleOutlierImage()
	{
		byte[] buffer = new byte[Width * Height];
		for (int y = 0; y < Height; y++)
		{
			for (int x = 0; x < Width; x++)
			{
				int edgeY = x >= 135 && x < 145 ? EdgeY + 20 : EdgeY;
				buffer[y * Width + x] = (byte)(y >= edgeY ? 200 : 30);
			}
		}
		return new ImageData(Width, Height, buffer, "gray8");
	}

	private static ImageData BuildSlantImage()
	{
		byte[] buffer = new byte[Width * Height];
		for (int y = 0; y < Height; y++)
		{
			for (int x = 0; x < Width; x++)
			{
				double edgeY = 100 + (x - 128) * 0.25;
				buffer[y * Width + x] = (byte)(y >= edgeY ? 200 : 30);
			}
		}
		return new ImageData(Width, Height, buffer, "gray8");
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
				ReferenceStatus = 1,
				// 参考边两侧灰度：上侧 -1/-2px = 30，下侧 +1/+2px = 200（BuildImage 的暗/亮）。
				ReferenceGray = new[] { 30d, 30d, 200d, 200d },
				HasReferenceGray = true
			});
		}
		return model;
	}
}
