using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Xunit;

namespace SunEyeVision.Tool.EdgePairFlawInsp.Tests;

/// <summary>模型容器（SEVEDG02）与训练轨迹解析的纯逻辑自测，不需要 HALCON 运行时。</summary>
public class EdgePairFlawInspModelTests
{
	[Fact]
	public void Container_RoundTripsAllFields()
	{
		EdgePairFlawInspModel model = BuildModel();
		byte[] bytes = model.Serialize();
		Assert.True(EdgePairFlawInspModel.IsContainer(bytes));

		EdgePairFlawInspModel parsed = EdgePairFlawInspModel.Deserialize(bytes);
		Assert.Equal(256, parsed.TrainingWidth);
		Assert.Equal(128, parsed.TrainingHeight);
		Assert.Single(parsed.Trajectories);
		Assert.Equal(2, parsed.Trajectories[0].Elements.Count);
		Assert.Equal(EdgePairFlawTrajectoryElement.TypeLine, parsed.Trajectories[0].Elements[0].ElementType);
		Assert.Equal(EdgePairFlawTrajectoryElement.TypeArc, parsed.Trajectories[0].Elements[1].ElementType);
		Assert.Equal(4.5, parsed.Trajectories[0].Elements[1].Radius, 6);
		Assert.Equal(2, parsed.Calipers.Count);
		Assert.Equal(12.25, parsed.Calipers[1].CenterX, 6);
		Assert.Equal(1, parsed.Calipers[1].Reference0Status);
		Assert.Equal(130, parsed.Calipers[1].Reference1Y, 6);
		Assert.Equal(29.5, parsed.IdealWidth, 6);
		Assert.Equal(40, parsed.WidthLowPercent);
		Assert.Equal(160, parsed.WidthHighPercent);
		Assert.Equal(140, parsed.BubbleHighOffset);
		Assert.Equal(70, parsed.BubbleLowOffset);
		Assert.Equal(20, parsed.BubbleChangeThresh);
		Assert.Equal(3, parsed.BubbleLen);
		Assert.Equal(2, parsed.BubbleGrayChangeNum);
		Assert.Equal(4, parsed.Mask.Length);
		Assert.Equal(2, parsed.MaskWidth);
		Assert.Equal(2, parsed.MaskHeight);
	}

	[Fact]
	public void Container_RejectsEdgeFlawContainerAndForeignBytes()
	{
		Assert.False(EdgePairFlawInspModel.IsContainer(Encoding.ASCII.GetBytes("SEVEDG01")));
		Assert.False(EdgePairFlawInspModel.IsContainer(new byte[32]));
		Assert.Throws<InvalidOperationException>(() =>
			EdgePairFlawInspModel.Deserialize(Encoding.ASCII.GetBytes("SEVEDG01\u0001\u0000\u0000\u0000")));
		Assert.Throws<InvalidOperationException>(() => EdgePairFlawInspModel.Deserialize(new byte[32]));

		byte[] bytes = BuildModel().Serialize();
		byte[] truncated = new byte[bytes.Length - 1];
		Array.Copy(bytes, truncated, truncated.Length);
		Assert.ThrowsAny<Exception>(() => EdgePairFlawInspModel.Deserialize(truncated));
	}

	[Fact]
	public void Container_RejectsInvalidGeometry()
	{
		EdgePairFlawInspModel model = BuildModel();
		model.Calipers[0].Width = double.NaN;
		Assert.Throws<InvalidOperationException>(() => model.Serialize());

		EdgePairFlawInspModel zero = BuildModel();
		zero.IdealWidth = 0;
		Assert.Throws<InvalidOperationException>(() => zero.Serialize());
	}

	[Fact]
	public void Trainer_ParsesOriginalTrajectoryListLayout()
	{
		byte[] data = BuildTrajectoryList();
		List<EdgePairFlawTrajectory> trajectories = EdgePairFlawInspTrainer.ParseTrajectoryList(data);
		Assert.Single(trajectories);
		Assert.Equal(2, trajectories[0].Elements.Count);
		Assert.Equal(10, trajectories[0].Elements[1].StartX, 6);
		Assert.Equal(60, trajectories[0].Elements[1].EndY, 6);
		Assert.Equal(EdgePairFlawTrajectoryElement.TypeLine, trajectories[0].Elements[1].ElementType);
	}

	[Fact]
	public void Trainer_RejectsShortTrajectoryBuffer()
	{
		Assert.Throws<InvalidOperationException>(() =>
			EdgePairFlawInspTrainer.ParseTrajectoryList(new byte[8]));
	}

	/// <summary>
	/// 训练面板读 ModelProcessResult 用原厂 EDGEINSP_EDGE_PAIR_PRC_RESULT
	/// （EdgeflawAlgorithmDef.cs:104-129，5,200,012 字节）：
	/// max_pts_num / edge0_pts / edge_pts_status / edge1_pts / edge1_pts_status /
	/// edge_pts_num / traj_center / caliper_box / center_box_num。
	/// </summary>
	[Fact]
	public void ModelProcessResult_UsesEdgePairLayout()
	{
		EdgePairFlawInspModel model = BuildModel();
		byte[] data = EdgePairFlawInspTrainer.BuildModelProcessResult(model);

		Assert.Equal(5200012, data.Length);
		Assert.Equal(100000, BitConverter.ToInt32(data, 0));
		Assert.Equal(10f, BitConverter.ToSingle(data, 4));
		Assert.Equal(100f, BitConverter.ToSingle(data, 8));
		Assert.Equal(1, BitConverter.ToInt32(data, 800004));
		Assert.Equal(10f, BitConverter.ToSingle(data, 1200004));
		// 第二个卡尺边1训练未找到（status=0），面板与结果端口按卡尺中心回填。
		Assert.Equal(12.25f, BitConverter.ToSingle(data, 1200012));
		Assert.Equal(21f, BitConverter.ToSingle(data, 1200016));
		Assert.Equal(1, BitConverter.ToInt32(data, 2000004));
		Assert.Equal(0, BitConverter.ToInt32(data, 2000008));
		Assert.Equal(2, BitConverter.ToInt32(data, 2400004));

		int boxOffset = 3200008;
		Assert.Equal(10f, BitConverter.ToSingle(data, boxOffset));
		Assert.Equal(12.25f, BitConverter.ToSingle(data, boxOffset + 20));
		Assert.Equal(2, BitConverter.ToInt32(data, 5200008));
	}

	private static EdgePairFlawInspModel BuildModel()
	{
		EdgePairFlawInspModel model = new EdgePairFlawInspModel
		{
			TrainingWidth = 256,
			TrainingHeight = 128,
			IdealWidth = 29.5,
			WidthLowPercent = 40,
			WidthHighPercent = 160,
			BubbleHighOffset = 140,
			BubbleLowOffset = 70,
			BubbleChangeThresh = 20,
			BubbleLen = 3,
			BubbleGrayChangeNum = 2,
			Mask = new byte[] { 1, 2, 3, 4 },
			MaskWidth = 2,
			MaskHeight = 2
		};
		EdgePairFlawTrajectory trajectory = new EdgePairFlawTrajectory();
		model.Trajectories.Add(trajectory);
		trajectory.Elements.Add(new EdgePairFlawTrajectoryElement
		{
			ElementType = EdgePairFlawTrajectoryElement.TypeLine,
			StartX = 1,
			StartY = 2,
			EndX = 3,
			EndY = 4
		});
		trajectory.Elements.Add(new EdgePairFlawTrajectoryElement
		{
			ElementType = EdgePairFlawTrajectoryElement.TypeArc,
			CenterX = 5,
			CenterY = 6,
			Radius = 4.5,
			StartAngleDeg = 7,
			ExtentAngleDeg = 8
		});
		model.Calipers.Add(new EdgePairFlawCaliper
		{
			CenterX = 10,
			CenterY = 20,
			AngleDeg = 0,
			Width = 5,
			Height = 50,
			Reference0X = 10,
			Reference0Y = 100,
			Reference0Status = 1,
			Reference1X = 10,
			Reference1Y = 130,
			Reference1Status = 1
		});
		model.Calipers.Add(new EdgePairFlawCaliper
		{
			CenterX = 12.25,
			CenterY = 21,
			AngleDeg = 3,
			Width = 5,
			Height = 50,
			Reference0X = 12,
			Reference0Y = 100,
			Reference0Status = 1,
			Reference1X = 12,
			Reference1Y = 130,
			Reference1Status = 0
		});
		return model;
	}

	/// <summary>原厂 EDGEINSP_TRAJ_LIST：单条轨迹、两段直线，段长 24 字节（联合体 20 + elem_type 4）。</summary>
	private static byte[] BuildTrajectoryList()
	{
		byte[] data = new byte[EdgePairFlawInspTrainer.TrajectoryListLength];
		using MemoryStream stream = new MemoryStream(data, writable: true);
		using BinaryWriter writer = new BinaryWriter(stream);
		writer.Write(1);
		writer.Write(new byte[EdgePairFlawInspModel.MaxElementCount * 24]);
		writer.Write(2);
		stream.Position = 4;
		writer.Write(1f);
		writer.Write(2f);
		writer.Write(3f);
		writer.Write(4f);
		writer.Write(0f);
		writer.Write(1);
		stream.Position = 4 + 24;
		writer.Write(10f);
		writer.Write(20f);
		writer.Write(50f);
		writer.Write(60f);
		writer.Write(0f);
		writer.Write(1);
		return data;
	}
}
