using System;
using System.Collections.Generic;
using System.Reflection;
using SunEyeVision.Data;
using Xunit;

namespace SunEyeVision.Tool.EdgePairFlawInsp.Tests;

/// <summary>
/// 真实 HALCON 运行用例（本机许可走硬件加密狗）：
/// 合成亮带（两条边 = 一个边缘对）→ 固定卡尺模型 → 执行 measure_pairs 与判据，
/// 覆盖宽度合规、宽度超上限、遮挡断裂、阈值开关、非 Mono8 与无模型拒绝。
///
/// 判据证据：宽度样本/统计见 IMVSEdgePairFlawInspModuCs.xml:236-260；
/// 宽度区间取 CHM 运行参数表「最小/最大胶体宽度百分比」+ Cs.xml:121-130；
/// 缺陷类型 1/2/3/4/10 见 MVD_AlgoParamDefine.h:451-458。
/// </summary>
public class EdgePairFlawInspRuntimeTests
{
	private const int Width = 256;

	private const int Height = 256;

	private const int BandTop = 100;

	/// <summary>合规亮带：上边 y=100、下边 y=130，宽度 30 = 理想宽度。</summary>
	private const int BandBottom = 130;

	[Fact]
	public void WidthCompliantBand_ProducesNoFlawAndCorrectStatistics()
	{
		ImageData image = BuildImage(BandBottom, 0, 0);
		EdgePairFlawInspModel model = BuildModel();
		EdgePairFlawInspResultData result = EdgePairFlawInspAlgorithm.Run(image, model,
			NewOptions());

		Assert.Empty(result.Flaws);
		Assert.Equal(model.Calipers.Count, result.Hits.Count);
		Assert.Equal(model.Calipers.Count, result.WidthPairNum);
		Assert.Equal(model.Calipers.Count, result.Widths.Count);
		// 卡尺 x=40..200 步长 10，共 17 个；每个都应找到宽度约 30 的边缘对。
		Assert.All(result.Hits, hit => Assert.True(hit.Found));
		Assert.InRange(result.MaxWidth, 29.0, 31.0);
		Assert.InRange(result.MinWidth, 29.0, 31.0);
		Assert.InRange(result.AvgWidth, 29.0, 31.0);
		Assert.All(result.Hits, hit => Assert.Equal(0, hit.Edge0Status));
		Assert.All(result.Hits, hit => Assert.Equal(0, hit.Edge1Status));
		Assert.All(result.Hits, hit => Assert.InRange(hit.MidY, (BandTop + BandBottom) / 2.0 - 1, (BandTop + BandBottom) / 2.0 + 1));
	}

	[Fact]
	public void BandOverHighOffset_IsOneWidthFlawWithStatistics()
	{
		// 宽度 60 > 上限 30*150% = 45。
		ImageData image = BuildImage(160, 0, 0);
		EdgePairFlawInspResultData result = EdgePairFlawInspAlgorithm.Run(image, BuildModel(),
			NewOptions(options => options.OffsetThresh = 1000));

		Assert.Single(result.Flaws);
		EdgePairFlawRun flaw = result.Flaws[0];
		Assert.Equal(EdgePairFlawInspAlgorithm.DefectTypeWidth, flaw.DefectType);
		Assert.Equal(0, flaw.CaliperStart);
		Assert.Equal(model_CaliperCount - 1, flaw.CaliperEnd);
		Assert.InRange(result.MaxWidth, 59.0, 61.0);
		Assert.InRange(result.MinWidth, 59.0, 61.0);
		Assert.All(result.Widths, width => Assert.InRange(width, 59.0, 61.0));
		Assert.All(result.Hits, hit => Assert.Equal(1, hit.Edge0Status));
	}

	private const int model_CaliperCount = 17;

	[Fact]
	public void OccludedBand_IsCrackFlawAndStatusesAreDefect()
	{
		// x∈[130,170) 整列变暗：该区间卡尺找不到边缘对 → 断裂（类型 4）。
		ImageData image = BuildImage(BandBottom, 130, 170);
		EdgePairFlawInspResultData result = EdgePairFlawInspAlgorithm.Run(image, BuildModel(),
			NewOptions(options => options.CrackEnable = true));

		Assert.Single(result.Flaws);
		EdgePairFlawRun flaw = result.Flaws[0];
		Assert.Equal(EdgePairFlawInspAlgorithm.DefectTypeCrack, flaw.DefectType);
		Assert.True(flaw.CaliperEnd > flaw.CaliperStart);
		Assert.True(flaw.Length >= 2);
		Assert.Contains(result.Hits, hit => !hit.Found);
		Assert.Contains(result.Hits, hit => hit.Edge0Status == 1);
	}

	[Fact]
	public void CrackEnableOff_SuppressesCrackDefect()
	{
		ImageData image = BuildImage(BandBottom, 130, 170);
		EdgePairFlawInspResultData result = EdgePairFlawInspAlgorithm.Run(image, BuildModel(),
			NewOptions(options => options.CrackEnable = false));

		Assert.Empty(result.Flaws);
		Assert.Contains(result.Hits, hit => !hit.Found);
	}

	[Fact]
	public void WidthEnableOff_SuppressesWidthDefect()
	{
		ImageData image = BuildImage(160, 0, 0);
		EdgePairFlawInspResultData result = EdgePairFlawInspAlgorithm.Run(image, BuildModel(),
			NewOptions(options => options.WidthEnable = false));

		Assert.Empty(result.Flaws);
	}

	[Fact]
	public void OffsetBand_IsOffsetFlawWhenWidthInsideRange()
	{
		// 整段下移 20 像素：宽度仍 30（合规），中点偏移 20 > OffsetThresh=5 → 位置偏移（类型 2）。
		ImageData image = BuildImage(BandBottom, 0, 0, 20);
		EdgePairFlawInspResultData result = EdgePairFlawInspAlgorithm.Run(image, BuildModel(),
			NewOptions(options => options.OffsetThresh = 5));

		Assert.Single(result.Flaws);
		Assert.Equal(EdgePairFlawInspAlgorithm.DefectTypeOffset, result.Flaws[0].DefectType);
	}

	[Fact]
	public void EdgePolarityFilter_SelectsRequestedPairDirection()
	{
		ImageData image = BuildImage(BandBottom, 0, 0);
		EdgePairFlawInspModel model = BuildModel();

		// 亮带上边是「由黑到白」(1)、下边是「由白到黑」(2)。
		EdgePairFlawInspResultData correct = EdgePairFlawInspAlgorithm.Run(image, model,
			NewOptions(options =>
			{
				options.EdgePairEdge0Polarity = 1;
				options.EdgePairEdge1Polarity = 2;
			}));
		Assert.Equal(model.Calipers.Count, correct.WidthPairNum);

		// 反过来要求上边「由白到黑」：这对边不符合，任何卡尺都不应选到。
		EdgePairFlawInspResultData reversed = EdgePairFlawInspAlgorithm.Run(image, model,
			NewOptions(options =>
			{
				options.EdgePairEdge0Polarity = 2;
				options.EdgePairEdge1Polarity = 1;
				options.CrackEnable = false;
			}));
		Assert.Equal(0, reversed.WidthPairNum);
	}

	[Fact]
	public void FindMode_NearestPrefersIdealWidth()
	{
		// 多条亮带（宽度 10 / 30 / 60），Nearest 应选宽度 30 的那一对。
		ImageData image = BuildMultiBandImage();
		EdgePairFlawInspResultData result = EdgePairFlawInspAlgorithm.Run(image, BuildModel(115),
			NewOptions(options => { options.EdgePairFindMode = 2; options.EdgePairIdealWidth = 30; }));

		Assert.All(result.Widths, width => Assert.InRange(width, 29.0, 31.0));
	}

	[Fact]
	public void Trainer_BuildsPairReferencePointsAlongTrajectory()
	{
		ImageData image = BuildImage(BandBottom, 0, 0);
		List<EdgePairFlawTrajectory> trajectories = new List<EdgePairFlawTrajectory> { new EdgePairFlawTrajectory() };
		trajectories[0].Elements.Add(new EdgePairFlawTrajectoryElement
		{
			ElementType = EdgePairFlawTrajectoryElement.TypeLine,
			StartX = 20,
			StartY = (BandTop + BandBottom) / 2.0,
			EndX = 236,
			EndY = (BandTop + BandBottom) / 2.0
		});
		EdgePairFlawInspModel model = EdgePairFlawInspTrainer.Build(image.ImageBuffer, image.Width,
			image.Height, trajectories, null, 0, 0, new EdgePairFlawTrainOptions { CaliperDistance = 20 });

		Assert.True(model.Calipers.Count >= 10);
		Assert.All(model.Calipers, caliper =>
		{
			Assert.Equal(1, caliper.Reference0Status);
			Assert.Equal(1, caliper.Reference1Status);
			Assert.InRange(caliper.Reference0Y, BandTop - 1.0, BandTop + 1.0);
			Assert.InRange(caliper.Reference1Y, BandBottom - 1.0, BandBottom + 1.0);
		});
		Assert.True(EdgePairFlawInspModel.IsContainer(model.Serialize()));
	}

	[Fact]
	public void NonMono8Input_IsRejected()
	{
		ImageData image = new ImageData
		{
			Width = Width,
			Height = Height,
			ImageBuffer = new byte[Width * Height * 2],
			DetailedPixelFormat = ImageData.IMVS_PIX_MONO16
		};
		Assert.Throws<NotSupportedException>(() =>
			EdgePairFlawInspAlgorithm.Run(image, BuildModel(), NewOptions()));
	}

	[Fact]
	public void EmptyModel_IsRejected()
	{
		ImageData image = BuildImage(BandBottom, 0, 0);
		EdgePairFlawInspModel model = new EdgePairFlawInspModel
		{
			TrainingWidth = Width,
			TrainingHeight = Height
		};
		model.Trajectories.Add(BuildModel().Trajectories[0]);
		Assert.Throws<InvalidOperationException>(() =>
			EdgePairFlawInspAlgorithm.Run(image, model, NewOptions()));
	}

	[Fact]
	public void BubbleEnable_ReportsGrayMutationRunAsType10AndLengthGatesIt()
	{
		// x∈[130,170) 的亮带内部按行交替 30/200：连线灰度均值 115（57.5%<75%），
		// 相邻采样差 170>25 → 4 个连续候选卡尺；BubbleLen=0 命中，BubbleLen=10 不命中。
		ImageData image = BuildBubbleImage();
		EdgePairFlawInspModel model = BuildModel();

		EdgePairFlawInspOptions off = NewOptions();
		Assert.Empty(EdgePairFlawInspAlgorithm.Run(image, model, off).Flaws);

		EdgePairFlawInspOptions on = NewOptions(options => options.BubbleEnable = true);
		EdgePairFlawInspResultData result = EdgePairFlawInspAlgorithm.Run(image, model, on);
		Assert.Single(result.Flaws);
		Assert.Equal(10, result.Flaws[0].DefectType);
		Assert.InRange(result.Flaws[0].CaliperStart, 8, 11);

		EdgePairFlawInspOptions strict = NewOptions(options =>
		{
			options.BubbleEnable = true;
			options.BubbleLen = 10;
		});
		Assert.Empty(EdgePairFlawInspAlgorithm.Run(image, model, strict).Flaws);
	}

	[Fact]
	public void BubbleEnable_IgnoresMutationsWhenGrayInsideRange()
	{
		// 同样的突变，但亮带灰度 200/240（均值 220 = 110%，在 [75,150]% 内）→ 不判气泡。
		ImageData image = BuildBubbleImage(baseGray: 200, stripeDelta: 40);
		EdgePairFlawInspResultData result = EdgePairFlawInspAlgorithm.Run(image, BuildModel(),
			NewOptions(options => options.BubbleEnable = true));
		Assert.Empty(result.Flaws);
	}

	[Fact]
	public void GrayTrackEnable_PicksGrayMatchingPairOverClosestWidth()
	{
		// 上带 y=100..132（宽 32，灰 200 = 模型灰度）；下带 y=170..200（宽 30，灰 255）。
		// 不开灰度按「最接近理想宽度」选 30 宽那条；开启后按模型灰度选 32 宽那条。
		ImageData image = BuildGrayTrackImage();
		EdgePairFlawInspModel model = BuildModel();

		EdgePairFlawInspResultData plain = EdgePairFlawInspAlgorithm.Run(image, model, NewOptions());
		Assert.All(plain.Hits, hit => Assert.InRange(hit.Width, 29.0, 31.0));

		EdgePairFlawInspResultData gray = EdgePairFlawInspAlgorithm.Run(image, model,
			NewOptions(options => options.GrayTrackEnable = true));
		Assert.All(gray.Hits, hit => Assert.InRange(hit.Width, 31.0, 33.0));
	}

	[Fact]
	public void GrayTrackDistol_CorrectsIsolatedPairOffset()
	{
		ImageData image = BuildImage(BandBottom, 0, 0, 20, 135, 145);
		EdgePairFlawInspModel model = BuildModel();

		EdgePairFlawInspResultData off = EdgePairFlawInspAlgorithm.Run(image, model,
			NewOptions(options => options.OffsetThresh = 5));
		Assert.Contains(off.Hits, hit => hit.Found && Math.Abs(hit.Deviation) > 15);

		EdgePairFlawInspResultData corrected = EdgePairFlawInspAlgorithm.Run(image, model,
			NewOptions(options =>
			{
				options.OffsetThresh = 5;
				options.GrayTrackDistol = 10;
			}));
		Assert.Empty(corrected.Flaws);
		Assert.All(corrected.Hits, hit => Assert.InRange(hit.Deviation, -1.0, 1.0));
	}

	[Fact]
	public void Trainer_FineEdgeReSeedsCalipersAlongSlantedBand()
	{
		ImageData image = BuildSlantBandImage();
		List<EdgePairFlawTrajectory> trajectories = new List<EdgePairFlawTrajectory>
		{
			new EdgePairFlawTrajectory()
		};
		trajectories[0].Elements.Add(new EdgePairFlawTrajectoryElement
		{
			ElementType = EdgePairFlawTrajectoryElement.TypeLine,
			StartX = 20,
			StartY = 115,
			EndX = 236,
			EndY = 115
		});
		EdgePairFlawTrainOptions coarseOptions = new EdgePairFlawTrainOptions
		{
			CaliperDistance = 20,
			IdealWidth = 30,
			CaliperHeight = 80
		};
		EdgePairFlawInspModel coarse = EdgePairFlawInspTrainer.Build(image.ImageBuffer, image.Width, image.Height,
			trajectories, null, 0, 0, coarseOptions);
		EdgePairFlawInspModel fine = EdgePairFlawInspTrainer.Build(image.ImageBuffer, image.Width, image.Height,
			trajectories, null, 0, 0, new EdgePairFlawTrainOptions
			{
				CaliperDistance = 20,
				IdealWidth = 30,
				CaliperHeight = 80,
				FineEdgeEnable = true
			});
		Assert.All(coarse.Calipers, caliper => Assert.InRange(caliper.CenterY, 114.99, 115.01));
		Assert.Contains(fine.Calipers, caliper => Math.Abs(caliper.CenterY - 115) > 1);
		Assert.All(fine.Calipers, caliper => Assert.True(caliper.HasReferenceGray));
	}

	[Fact]
	public void CreateAutoTrajectory_TracesBandCenterlineAcrossImage()
	{
		ImageData image = BuildImage(BandBottom, 0, 0);
		List<EdgePairFlawTrajectory> trajectories = EdgePairFlawInspTrainer.CreateAutoTrajectory(
			image.ImageBuffer, image.Width, image.Height, 128, 115, 30,
			new EdgePairFlawInspTrainer.EdgePairAutoTrajOptions { StartIdealWidth = 30 });
		Assert.Single(trajectories);
		Assert.True(trajectories[0].Elements.Count >= 4);
		EdgePairFlawTrajectoryElement first = trajectories[0].Elements[0];
		EdgePairFlawTrajectoryElement last = trajectories[0].Elements[trajectories[0].Elements.Count - 1];
		Assert.InRange(first.StartY, 114.0, 116.0);
		Assert.InRange(last.EndY, 114.0, 116.0);
		Assert.True(Math.Abs(last.EndX - first.StartX) > 200);
	}

	[Fact]
	public void CreateAutoTrajectory_FollowsCurvedBand()
	{
		// 圆环带：圆心 (128,128)，半径 60..90（宽 30）；起始点取环上 (128,188)。
		byte[] buffer = new byte[Width * Height];
		for (int y = 0; y < Height; y++)
		{
			for (int x = 0; x < Width; x++)
			{
				double dx = x - 128;
				double dy = y - 128;
				double r = Math.Sqrt(dx * dx + dy * dy);
				buffer[y * Width + x] = (byte)(r >= 60 && r < 90 ? 200 : 30);
			}
		}
		ImageData image = new ImageData(Width, Height, buffer, "gray8");
		List<EdgePairFlawTrajectory> trajectories = EdgePairFlawInspTrainer.CreateAutoTrajectory(
			image.ImageBuffer, image.Width, image.Height, 128, 203, 20,
			new EdgePairFlawInspTrainer.EdgePairAutoTrajOptions { StartIdealWidth = 30 });
		Assert.Single(trajectories);
		Assert.True(trajectories[0].Elements.Count >= 8);
		Assert.All(trajectories[0].Elements, element =>
		{
			double r = Math.Sqrt(Math.Pow(element.StartX - 128, 2) + Math.Pow(element.StartY - 128, 2));
			Assert.InRange(r, 70.0, 80.0);
		});
	}

	[Fact]
	public void CreateAutoTrajectory_ReturnsEmptyWithoutEdgePair()
	{
		byte[] buffer = new byte[Width * Height];
		for (int y = 0; y < Height; y++)
		{
			for (int x = 0; x < Width; x++)
			{
				buffer[y * Width + x] = (byte)(y < 100 ? 30 : 200);
			}
		}
		ImageData image = new ImageData(Width, Height, buffer, "gray8");
		List<EdgePairFlawTrajectory> trajectories = EdgePairFlawInspTrainer.CreateAutoTrajectory(
			image.ImageBuffer, image.Width, image.Height, 128, 100, 30,
			new EdgePairFlawInspTrainer.EdgePairAutoTrajOptions { StartIdealWidth = 30 });
		Assert.Empty(trajectories);
	}

	/// <summary>斜亮带：上边 y=100+(x-128)*0.2，宽 30。</summary>
	private static ImageData BuildSlantBandImage()
	{
		byte[] buffer = new byte[Width * Height];
		for (int y = 0; y < Height; y++)
		{
			for (int x = 0; x < Width; x++)
			{
				double top = 100 + (x - 128) * 0.2;
				buffer[y * Width + x] = (byte)(y >= top && y < top + 30 ? 200 : 30);
			}
		}
		return new ImageData(Width, Height, buffer, "gray8");
	}

	[Fact]
	public void NonFiniteCaliper_IsRejectedByModelValidation()
	{
		EdgePairFlawInspModel model = BuildModel();
		model.Calipers[0].Reference0X = double.PositiveInfinity;
		Assert.Throws<InvalidOperationException>(() => model.Serialize());
	}

	[Fact]
	public void InvalidIdealWidth_IsRejected()
	{
		ImageData image = BuildImage(BandBottom, 0, 0);
		Assert.Throws<InvalidOperationException>(() =>
			EdgePairFlawInspAlgorithm.Run(image, BuildModel(),
				NewOptions(options => options.EdgePairIdealWidth = 0)));
	}

	/// <summary>
	/// 缺陷类型值域锚定原厂枚举 _MVD_EDGEINSP_EDGE_PAIR_FLAW_TYPE__（MVD_AlgoParamDefine.h:451-458），
	/// 与边缘模型缺陷检测的 6/7/8/9 不是同一套值域。
	/// </summary>
	[Fact]
	public void DefectTypeValues_MatchOriginalEdgePairEnum()
	{
		Assert.Equal(1, EdgePairFlawInspAlgorithm.DefectTypeWidth);
		Assert.Equal(2, EdgePairFlawInspAlgorithm.DefectTypeOffset);
		Assert.Equal(3, EdgePairFlawInspAlgorithm.DefectTypeGrad);
		Assert.Equal(4, EdgePairFlawInspAlgorithm.DefectTypeCrack);
		Assert.Equal(10, EdgePairFlawInspAlgorithm.DefectTypeBubble);
	}

	/// <summary>卡尺高度取 200，保证长亮带（宽度 60）的两条边都在搜索范围里。</summary>
	private static EdgePairFlawInspOptions NewOptions(Action<EdgePairFlawInspOptions> configure = null)
	{
		EdgePairFlawInspOptions options = new EdgePairFlawInspOptions { CaliperHeight = 200 };
		configure?.Invoke(options);
		return options;
	}

	/// <summary>
	/// 合成图：深色底 30，亮带 200。
	/// 亮带上下边由 <paramref name="bandBottom"/> 决定；<paramref name="occludeStart"/>..<paramref name="occludeEnd"/>
	/// 区间整列变暗（制造断裂）；<paramref name="shift"/> 使整段亮带下移（制造位置偏移）。
	/// </summary>
	private static ImageData BuildImage(int bandBottom, int occludeStart, int occludeEnd, int shift = 0,
		int shiftXStart = -1, int shiftXEnd = -1)
	{
		byte[] buffer = new byte[Width * Height];
		for (int y = 0; y < Height; y++)
		{
			for (int x = 0; x < Width; x++)
			{
				bool occluded = occludeStart < occludeEnd && x >= occludeStart && x < occludeEnd;
				int applied = shift;
				if (shiftXStart >= 0 && shiftXEnd > shiftXStart && (x < shiftXStart || x >= shiftXEnd))
				{
					applied = 0;
				}
				bool bright = !occluded && y >= BandTop + applied && y < bandBottom + applied;
				buffer[y * Width + x] = (byte)(bright ? 200 : 30);
			}
		}
		return new ImageData(Width, Height, buffer, "gray8");
	}

	/// <summary>
	/// 气泡用例：x∈[130,170) 的亮带内部按行交替 baseGray / baseGray+delta（制造灰度突变），
	/// 其余列仍为 30/200 的合规亮带。
	/// </summary>
	private static ImageData BuildBubbleImage(int baseGray = 30, int stripeDelta = 170)
	{
		byte[] buffer = new byte[Width * Height];
		for (int y = 0; y < Height; y++)
		{
			for (int x = 0; x < Width; x++)
			{
				bool bright = y >= BandTop && y < BandBottom;
				byte value = (byte)(bright ? 200 : 30);
				if (x >= 130 && x < 170 && bright)
				{
					value = (byte)((y % 2 == 0) ? baseGray : Math.Min(255, baseGray + stripeDelta));
				}
				buffer[y * Width + x] = value;
			}
		}
		return new ImageData(Width, Height, buffer, "gray8");
	}

	/// <summary>
	/// 灰度辅助检测用例：上带 100..132（宽 32，灰 200 = 模型灰度）、
	/// 下带 170..200（宽 30 = 理想宽度，灰 255）。
	/// </summary>
	private static ImageData BuildGrayTrackImage()
	{
		byte[] buffer = new byte[Width * Height];
		for (int y = 0; y < Height; y++)
		{
			for (int x = 0; x < Width; x++)
			{
				byte value = 30;
				if (y >= 100 && y < 132)
				{
					value = 200;
				}
				else if (y >= 170 && y < 200)
				{
					value = 255;
				}
				buffer[y * Width + x] = value;
			}
		}
		return new ImageData(Width, Height, buffer, "gray8");
	}

	/// <summary>三条亮带（宽 10 / 30 / 60），卡尺扫描整个 256 高。</summary>
	private static ImageData BuildMultiBandImage()
	{
		byte[] buffer = new byte[Width * Height];
		int[][] bands =
		{
			new[] { 60, 70 },
			new[] { 100, 130 },
			new[] { 150, 210 }
		};
		for (int y = 0; y < Height; y++)
		{
			for (int x = 0; x < Width; x++)
			{
				bool bright = false;
				foreach (int[] band in bands)
				{
					if (y >= band[0] && y < band[1])
					{
						bright = true;
						break;
					}
				}
				buffer[y * Width + x] = (byte)(bright ? 200 : 30);
			}
		}
		return new ImageData(Width, Height, buffer, "gray8");
	}

	/// <summary>固定 17 个卡尺（x=40..200，步长 10），轨迹沿亮带中线，参考边在 y=100 / y=130。</summary>
	private static EdgePairFlawInspModel BuildModel(int centerY = 0)
	{
		int midY = centerY == 0 ? (BandTop + BandBottom) / 2 : centerY;
		EdgePairFlawInspModel model = new EdgePairFlawInspModel
		{
			TrainingWidth = Width,
			TrainingHeight = Height,
			IdealWidth = 30
		};
		EdgePairFlawTrajectory trajectory = new EdgePairFlawTrajectory();
		trajectory.Elements.Add(new EdgePairFlawTrajectoryElement
		{
			ElementType = EdgePairFlawTrajectoryElement.TypeLine,
			StartX = 0,
			StartY = midY,
			EndX = Width - 1,
			EndY = midY
		});
		model.Trajectories.Add(trajectory);
		for (int x = 40; x <= 200; x += 10)
		{
			model.Calipers.Add(new EdgePairFlawCaliper
			{
				CenterX = x,
				CenterY = midY,
				AngleDeg = 0,
				Width = 5,
				Height = 200,
				Reference0X = x,
				Reference0Y = BandTop,
				Reference0Status = 1,
				Reference1X = x,
				Reference1Y = BandBottom,
				Reference1Status = 1,
				// 模型边缘对连线灰度：亮带 200（BuildImage）。
				ReferenceGray = 200,
				ReferenceGraySamples = new[] { 200d, 200d, 200d, 200d, 200d },
				HasReferenceGray = true
			});
		}
		return model;
	}
}
