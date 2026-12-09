using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Xunit;

namespace SunEyeVision.Tool.EdgeFlawInsp.Tests;

/// <summary>模型容器（SEVEDG01）与训练轨迹解析的纯逻辑自测，不需要 HALCON 运行时。</summary>
public class EdgeFlawInspModelTests
{
	[Fact]
	public void Container_RoundTripsAllFields()
	{
		EdgeFlawInspModel model = BuildModel();
		byte[] bytes = model.Serialize();
		Assert.True(EdgeFlawInspModel.IsContainer(bytes));

		EdgeFlawInspModel parsed = EdgeFlawInspModel.Deserialize(bytes);
		Assert.Equal(256, parsed.TrainingWidth);
		Assert.Equal(128, parsed.TrainingHeight);
		Assert.Single(parsed.Trajectories);
		Assert.Equal(2, parsed.Trajectories[0].Elements.Count);
		Assert.Equal(EdgeFlawTrajectoryElement.TypeLine, parsed.Trajectories[0].Elements[0].ElementType);
		Assert.Equal(EdgeFlawTrajectoryElement.TypeArc, parsed.Trajectories[0].Elements[1].ElementType);
		Assert.Equal(4.5, parsed.Trajectories[0].Elements[1].Radius, 6);
		Assert.Equal(2, parsed.Calipers.Count);
		Assert.Equal(12.25, parsed.Calipers[1].CenterX, 6);
		Assert.Equal(1, parsed.Calipers[1].ReferenceStatus);
		Assert.Equal(4, parsed.Mask.Length);
		Assert.Equal(2, parsed.MaskWidth);
		Assert.Equal(2, parsed.MaskHeight);
	}

	[Fact]
	public void Container_RejectsForeignBytesAndTruncation()
	{
		Assert.False(EdgeFlawInspModel.IsContainer(new byte[32]));
		Assert.Throws<InvalidOperationException>(() => EdgeFlawInspModel.Deserialize(new byte[32]));

		byte[] bytes = BuildModel().Serialize();
		byte[] truncated = new byte[bytes.Length - 1];
		Array.Copy(bytes, truncated, truncated.Length);
		Assert.ThrowsAny<Exception>(() => EdgeFlawInspModel.Deserialize(truncated));
	}

	[Fact]
	public void Container_RejectsInvalidGeometry()
	{
		EdgeFlawInspModel model = BuildModel();
		model.Calipers[0].Width = double.NaN;
		Assert.Throws<InvalidOperationException>(() => model.Serialize());
	}

	[Fact]
	public void Trainer_ParsesOriginalTrajectoryListLayout()
	{
		byte[] data = BuildTrajectoryList();
		List<EdgeFlawTrajectory> trajectories = EdgeFlawInspTrainer.ParseTrajectoryList(data);
		Assert.Single(trajectories);
		Assert.Equal(2, trajectories[0].Elements.Count);
		Assert.Equal(10f, trajectories[0].Elements[0].StartX);
		Assert.Equal(20f, trajectories[0].Elements[0].StartY);
		Assert.Equal(110f, trajectories[0].Elements[0].EndX);
		Assert.Equal(20f, trajectories[0].Elements[0].EndY);
		Assert.Equal(220f, trajectories[0].Elements[1].EndX);
	}

	[Fact]
	public void Trainer_RejectsEmptyAndShortTrajectoryBytes()
	{
		Assert.Throws<InvalidOperationException>(() => EdgeFlawInspTrainer.ParseTrajectoryList(Array.Empty<byte>()));
		Assert.Throws<InvalidOperationException>(() => EdgeFlawInspTrainer.ParseTrajectoryList(new byte[16]));
	}

	[Fact]
	public void Trainer_ModelProcessResultUsesOriginalStructSizeAndCounts()
	{
		byte[] bytes = EdgeFlawInspTrainer.BuildModelProcessResult(BuildModel());
		Assert.Equal(5200016, bytes.Length);
		Assert.Equal(100000, BitConverter.ToInt32(bytes, 0));
		Assert.Equal(2, BitConverter.ToInt32(bytes, 4 + 100000 * 8 + 100000 * 4));
		// edge_pts 前两个点：参考状态 0 退回卡尺中心 (1,2)，状态 1 用参考点 (12.25,3.5)。
		Assert.Equal(1f, BitConverter.ToSingle(bytes, 4));
		Assert.Equal(2f, BitConverter.ToSingle(bytes, 8));
		Assert.Equal(12.25f, BitConverter.ToSingle(bytes, 12));
		Assert.Equal(3.5f, BitConverter.ToSingle(bytes, 16));
	}

	private static EdgeFlawInspModel BuildModel()
	{
		EdgeFlawInspModel model = new EdgeFlawInspModel
		{
			TrainingWidth = 256,
			TrainingHeight = 128,
			Mask = new byte[] { 0, 255, 255, 0 },
			MaskWidth = 2,
			MaskHeight = 2
		};
		EdgeFlawTrajectory trajectory = new EdgeFlawTrajectory();
		trajectory.Elements.Add(new EdgeFlawTrajectoryElement
		{
			ElementType = EdgeFlawTrajectoryElement.TypeLine,
			StartX = 0,
			StartY = 2,
			EndX = 10,
			EndY = 2
		});
		trajectory.Elements.Add(new EdgeFlawTrajectoryElement
		{
			ElementType = EdgeFlawTrajectoryElement.TypeArc,
			CenterX = 10,
			CenterY = 10,
			Radius = 4.5,
			StartAngleDeg = -90,
			ExtentAngleDeg = 90
		});
		model.Trajectories.Add(trajectory);
		model.Calipers.Add(new EdgeFlawCaliper
		{
			CenterX = 1,
			CenterY = 2,
			AngleDeg = 0,
			Width = 5,
			Height = 50,
			ReferenceX = 1.5,
			ReferenceY = 2.5,
			ReferenceStatus = 0
		});
		model.Calipers.Add(new EdgeFlawCaliper
		{
			CenterX = 12.25,
			CenterY = 3.5,
			AngleDeg = 45,
			Width = 5,
			Height = 50,
			ReferenceX = 12.25,
			ReferenceY = 3.5,
			ReferenceStatus = 1
		});
		return model;
	}

	/// <summary>
	/// 按原厂 EDGEINSP_TRAJ_LIST 托管布局造一条轨迹两条直线段：
	/// tran_num@0，轨迹 i 从 4+i×49156 开始，elem_num 在轨迹 +49152，段 24 字节（type@+20）。
	/// </summary>
	private static byte[] BuildTrajectoryList()
	{
		const int TrajectorySize = 4 + 2048 * 24;
		byte[] data = new byte[4 + 10 * TrajectorySize];
		using MemoryStream stream = new MemoryStream(data, writable: true);
		using BinaryWriter writer = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true);
		writer.Write(1);
		stream.Position = 4 + 2048 * 24;
		writer.Write(2);
		stream.Position = 4;
		WriteLine(writer, 10, 20, 110, 20);
		WriteLine(writer, 110, 20, 220, 20);
		return data;
	}

	private static void WriteLine(BinaryWriter writer, float startX, float startY, float endX, float endY)
	{
		writer.Write(startX);
		writer.Write(startY);
		writer.Write(endX);
		writer.Write(endY);
		writer.Write(0f);
		writer.Write(EdgeFlawTrajectoryElement.TypeLine);
	}
}
