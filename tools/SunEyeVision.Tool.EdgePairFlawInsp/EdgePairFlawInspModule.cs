using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using SunEyeVision.Core;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.EdgePairFlawInsp;

/// <summary>
/// 边缘对模型缺陷检测模块（原厂 DefectDetection/IMVSEdgePairFlawInspModu）。
///
/// 端口：输入只有 InputImage 与 Position Correction Info（IMVSEdgePairFlawInspModu.xml:26-58），
/// 没有 InputROI / InputMask / InputBlindPolygonString；检测几何全部来自训练模型。
///
/// 模型落地（只做加法，不改训练面板既有行为）：
/// 训练面板 <c>Panel_EdgePairpatMatch.CreateModel</c>（:355-411）写原厂键 <c>ModelTranj</c> /
/// <c>CreateModel</c> / <c>ModelImageData</c> / <c>ModelImageMask</c>，并读回 <c>ModelData</c> /
/// <c>ModelProcessResult</c>。本模块在 <see cref="OnBinaryParamChanged"/> 接住 <c>CreateModel</c>：
/// 用训练图沿轨迹求边缘对，生成 <c>SEVEDG02</c> 容器写入 <c>EdgePairFlawModel</c>，
/// 同时按原厂 <c>EDGEINSP_EDGE_PAIR_PRC_RESULT</c> 结构回写 <c>ModelData</c> /
/// <c>ModelProcessResult</c>，让训练面板照旧显示两侧参考点与卡尺框。
/// </summary>
public class EdgePairFlawInspModule : SevModule
{
	private const string ModelContainerKey = "EdgePairFlawModel";

	private const string ModelExistKey = "ModelExist";

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public EdgePairFlawInspModule(object param)
		: base(param, "IMVSEdgePairFlawInspModu")
	{
	}

	/// <summary>原件带模型（IMVSEdgePairFlawInspModuCs.xml:384-393 的 IsContainsModel / ImportModelData）。</summary>
	public override bool IsContainsModel => true;

	protected override void OnBinaryParamChanged(string key)
	{
		if (key == "CreateModel")
		{
			BuildAndStoreModel();
		}
		else if (key == "CreateAutoTraj")
		{
			BuildAutoTrajectory();
		}
	}

	public override void ExecuteModule()
	{
		ImageData image = ReadInputImage();
		EdgePairFlawInspModel model = ReadModel();
		EdgePairFlawInspOptions options = ReadOptions(model);
		EdgePairFlawInspResultData result = EdgePairFlawInspAlgorithm.Run(image, model, options);
		Publish(result, model, options);
		PublishFixture();
	}

	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"]?.Children["InImage"] ?? Inputs["InImage"];
		object value = port?.GetValue(ExecuteCount, 0);
		if (value is not ImageData image || image.ImageBuffer == null)
		{
			throw new InvalidOperationException("边缘对模型缺陷检测未取到输入图像（InputImage.InImage）");
		}
		return image;
	}

	private EdgePairFlawInspOptions ReadOptions(EdgePairFlawInspModel model)
	{
		return new EdgePairFlawInspOptions
		{
			MaxFlawNum = ReadInt("MaxFlawNum", 500),
			CaliperHeight = ReadInt("CaliperHeight", 50),
			CaliperWidth = ReadInt("CaliperWidth", 5),
			// 运行参数优先；参数表缺省时用训练期理想宽度（模型容器 SEVEDG02 快照）。
			EdgePairIdealWidth = ReadDouble("EdgePairIdealWidth", model.IdealWidth),
			EdgeStrength = ReadInt("EdgeStrength", 25),
			LenThresh = ReadInt("LenThresh", 2),
			OffsetThresh = ReadInt("OffsetThresh", 50),
			EdgePairEdge0Polarity = ReadInt("EdgePairEdge0Polarity", 3),
			EdgePairEdge1Polarity = ReadInt("EdgePairEdge1Polarity", 3),
			HalfKernelSize = ReadInt("HalfKernelSize", 1),
			WidthEnable = ReadBool("WidthEnable", true),
			WidthLowOffset = ReadInt("WidthLowOffset", 50),
			WidthHighOffset = ReadInt("WidthHighOffset", 150),
			OffsetEnable = ReadBool("OffsetEnable", true),
			CrackEnable = ReadBool("CrackEnable", true),
			TrackEnable = ReadBool("TrackEnable", true),
			GradEnable = ReadBool("GradEnable", false),
			GradLen = ReadInt("GradLen", 2),
			GradThresh = ReadInt("GradThresh", 3),
			GrayTrackEnable = ReadBool("GrayTrackEnable", false),
			EdgePairFindMode = ReadInt("EdgePairFindMode", 2),
			BubbleEnable = ReadBool("BubbleEnable", false),
			BubbleHighOffset = ReadInt("BubbleHighOffset", 150),
			BubbleLowOffset = ReadInt("BubbleLowOffset", 75),
			BubbleChangeThresh = ReadInt("BubbleChangeThresh", 25),
			BubbleLen = ReadInt("BubbleLen", 0),
			BubbleGrayChangeNum = ReadInt("BubbleGrayChangeNum", 0),
			GrayTrackDistol = ReadInt("GrayTrackDistol", 0),
			MidPointEnable = ReadBool("MidPointEnable", false)
		};
	}

	/// <summary>
	/// 读模型：优先读本方容器；容器缺失时按当前训练参数补建（训练页已建过模型但尚未落容器）。
	/// 两条路径都没有可执行数据时显式报错，不空跑成功。
	/// </summary>
	private EdgePairFlawInspModel ReadModel()
	{
		if (TryGetBinaryParam(ModelContainerKey, out byte[] data) && data != null && data.Length > 0)
		{
			return EdgePairFlawInspModel.Deserialize(data);
		}
		BuildAndStoreModel();
		if (TryGetBinaryParam(ModelContainerKey, out data) && data != null && data.Length > 0)
		{
			return EdgePairFlawInspModel.Deserialize(data);
		}
		throw new InvalidOperationException("边缘对模型缺陷检测没有模型：请先在训练页创建边缘对模型");
	}

	/// <summary>
	/// 训练结果 → 本方容器：读原厂训练键（ModelTranj / ModelImageData / ModelImageMask / Mod*），
	/// 沿轨迹求边缘对，写 EdgePairFlawModel + ModelData + ModelProcessResult + ModelExist。
	/// </summary>
	private void BuildAndStoreModel()
	{
		if (!TryGetBinaryParam("ModelTranj", out byte[] trajectoryData) ||
			trajectoryData == null || trajectoryData.Length == 0)
		{
			throw new InvalidOperationException("边缘对模型缺陷检测训练失败：ModelTranj 为空（训练页未写检测轨迹）");
		}
		TryGetParam("ModelImageWidth", out string widthText);
		TryGetParam("ModelImageHeight", out string heightText);
		if (!int.TryParse(widthText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int width) ||
			!int.TryParse(heightText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int height))
		{
			throw new InvalidOperationException(
				$"边缘对模型缺陷检测训练失败：训练图尺寸无法解析（{widthText}x{heightText}）");
		}
		if (!TryGetBinaryParam("ModelImageData", out byte[] imageData) || imageData == null ||
			imageData.Length == 0)
		{
			throw new InvalidOperationException("边缘对模型缺陷检测训练失败：训练图为空（ModelImageData）");
		}

		// 训练掩膜按原厂 ModelImageMask 原样入容器；原厂面板在无掩膜时只写 ClearModelImageMask，
		// 这里以二进制掩膜是否存在为准（掩膜本身在执行期不参与判据，只作为训练产物保存）。
		byte[] mask = null;
		int maskWidth = 0;
		int maskHeight = 0;
		if (TryGetBinaryParam("ModelImageMask", out byte[] maskData) && maskData != null && maskData.Length > 0)
		{
			mask = maskData;
			if (maskData.Length == width * height)
			{
				maskWidth = width;
				maskHeight = height;
			}
		}

		bool modFineEdge = ReadBool("ModFineEdgeEnable", false);

		EdgePairFlawTrainOptions trainOptions = new EdgePairFlawTrainOptions
		{
			Edge0Polarity = ReadInt("ModEdgePairEdge0Polarity", 3),
			Edge1Polarity = ReadInt("ModEdgePairEdge1Polarity", 3),
			EdgeStrength = ReadInt("ModEdgeStrength", 25),
			CaliperHeight = ReadInt("ModCaliperHeight", 50),
			CaliperWidth = ReadInt("ModCaliperWidth", 5),
			CaliperDistance = ReadInt("ModCaliperDistCourse", 5),
			HalfKernelSize = ReadInt("ModHalfKernelSize", 1),
			FindMode = ReadInt("ModEdgePairFindMode", 2),
			IdealWidth = ReadDouble("ModEdgePairIdealWidth", 30),
			FineEdgeEnable = modFineEdge
		};

		List<EdgePairFlawTrajectory> trajectories = EdgePairFlawInspTrainer.ParseTrajectoryList(trajectoryData);
		EdgePairFlawInspModel model = EdgePairFlawInspTrainer.Build(imageData, width, height, trajectories,
			mask, maskWidth, maskHeight, trainOptions);

		// 训练的宽度模型与气泡参数快照（气泡参数只保存不参与判据，见算法注释）。
		model.IdealWidth = trainOptions.IdealWidth;
		model.WidthLowPercent = ReadInt("WidthLowOffset", 50);
		model.WidthHighPercent = ReadInt("WidthHighOffset", 150);
		model.BubbleHighOffset = ReadInt("BubbleHighOffset", 150);
		model.BubbleLowOffset = ReadInt("BubbleLowOffset", 75);
		model.BubbleChangeThresh = ReadInt("BubbleChangeThresh", 25);
		model.BubbleLen = ReadInt("BubbleLen", 0);
		model.BubbleGrayChangeNum = ReadInt("BubbleGrayChangeNum", 0);

		byte[] container = model.Serialize();
		byte[] processResult = EdgePairFlawInspTrainer.BuildModelProcessResult(model);

		SetBinaryParamValue(ModelContainerKey, container);
		SetBinaryParamValue("ModelData", processResult);
		SetBinaryParamValue("ModelProcessResult", processResult);
		SetParamValue(ModelExistKey, "True");
	}

	/// <summary>
	/// 训练页「自动生成轨迹」：读 StartIndicate 圆域 + 训练图 + AutoTraj* 参数，
	/// 生成边缘对中心线轨迹并回写原厂 ModelTranj（Panel_EdgePairpatMatch.cs:413-418）。
	/// 轨迹生成口径见 <see cref="EdgePairFlawInspTrainer.CreateAutoTrajectory"/>。
	/// </summary>
	private void BuildAutoTrajectory()
	{
		if (!TryGetParam("StartIndicate", out string startText) || string.IsNullOrWhiteSpace(startText))
		{
			throw new InvalidOperationException("自动生成轨迹失败：请先在模型图上绘制起始范围（StartIndicate）");
		}
		string[] parts = startText.Split(new[] { ' ', ',', ';', '\t' }, StringSplitOptions.RemoveEmptyEntries);
		if (parts.Length < 3 ||
			!double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out double centerX) ||
			!double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double centerY) ||
			!double.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out double radius))
		{
			throw new InvalidOperationException($"自动生成轨迹失败：起始范围无法解析（{startText}）");
		}
		if (radius <= 0)
		{
			throw new InvalidOperationException("自动生成轨迹失败：起始范围半径为 0，请先绘制圆形起始范围");
		}
		if (!TryGetBinaryParam("ModelImageData", out byte[] imageData) || imageData == null || imageData.Length == 0)
		{
			throw new InvalidOperationException("自动生成轨迹失败：训练图为空（ModelImageData）");
		}
		TryGetParam("ModelImageWidth", out string widthText);
		TryGetParam("ModelImageHeight", out string heightText);
		if (!int.TryParse(widthText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int width) ||
			!int.TryParse(heightText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int height))
		{
			throw new InvalidOperationException(
				$"自动生成轨迹失败：训练图尺寸无法解析（{widthText}x{heightText}）");
		}

		EdgePairFlawInspTrainer.EdgePairAutoTrajOptions autoOptions = new EdgePairFlawInspTrainer.EdgePairAutoTrajOptions
		{
			StartIdealWidth = Math.Max(1d, ReadDouble("AutoTrajStartIdeaWidth", 40)),
			StartEdgeStrength = ReadInt("AutoTrajStartEdgeStrength", 25),
			Edge0Polarity = ReadInt("AutoTrajStartEdge0Polarity", 3),
			Edge1Polarity = ReadInt("AutoTrajStartEdge1Polarity", 3),
			MaxWidthBias = ReadInt("AutoTrajMaxWidthBias", 50),
			SmoCoef = ReadInt("AutoTrajSmoCoef", 0)
		};
		// AutoTrajAutoCfg=1 时原厂自动决定起始宽度；此处用参数表宽度（未取到自动配置的判定式，
		// 只做「按参数宽度搜索」，与探针 auto=0 的可复现口径一致）。
		List<EdgePairFlawTrajectory> trajectories = EdgePairFlawInspTrainer.CreateAutoTrajectory(
			imageData, width, height, centerX, centerY, radius, autoOptions);
		if (trajectories.Count == 0 || trajectories[0].Elements.Count == 0)
		{
			throw new InvalidOperationException(
				"自动生成轨迹失败：起始范围内未找到符合条件的边缘对（探针口径同 status=0）；" +
				"请检查起始宽度 AutoTrajStartIdeaWidth / 起始点搜索强度 / 起始点极性");
		}
		SetBinaryParamValue("ModelTranj", EdgePairFlawInspTrainer.SerializeTrajectoryList(trajectories));
	}

	/// <summary>模型快照（撤销重做用）：本方容器，不与原厂模型文件互通。</summary>
	public override byte[] GetModel()
	{
		return TryGetBinaryParam(ModelContainerKey, out byte[] data) && data != null
			? data
			: Array.Empty<byte>();
	}

	public override void ImportModel(object model)
	{
		if (model == null)
		{
			RemoveParam(ModelContainerKey);
			SetParamValue(ModelExistKey, "False");
			return;
		}
		if (model is not byte[] data)
		{
			throw new ArgumentException($"模型快照必须是字节数组，实际为 {model.GetType().Name}", nameof(model));
		}
		StoreImportedModel(data);
	}

	/// <summary>
	/// 原厂 <c>ImportModelData</c>：dataType 0=二进制容器，1=文件路径（UTF-8 字节）。
	/// 容器不合法直接抛，不落槽。
	/// </summary>
	public override bool ImportModelData(uint dataType, byte[] data)
	{
		byte[] payload;
		if (dataType == 0)
		{
			payload = data;
		}
		else if (dataType == 1)
		{
			if (data == null || data.Length == 0)
			{
				throw new InvalidOperationException("导入模型失败：文件路径为空");
			}
			string path = System.Text.Encoding.UTF8.GetString(data).Trim();
			if (!File.Exists(path))
			{
				throw new InvalidOperationException($"导入模型失败：文件不存在 {path}");
			}
			payload = File.ReadAllBytes(path);
		}
		else
		{
			throw new NotSupportedException($"导入模型的数据类型 {dataType} 不受支持（原厂 0=二进制 1=文件路径）");
		}
		StoreImportedModel(payload);
		return true;
	}

	private void StoreImportedModel(byte[] payload)
	{
		if (payload == null || payload.Length == 0)
		{
			throw new InvalidOperationException("导入模型失败：数据为空");
		}
		// 先反序列化校验，再落槽（坏模型不覆盖已有模型）。
		EdgePairFlawInspModel model = EdgePairFlawInspModel.Deserialize(payload);
		byte[] processResult = EdgePairFlawInspTrainer.BuildModelProcessResult(model);
		SetBinaryParamValue(ModelContainerKey, payload);
		SetBinaryParamValue("ModelData", processResult);
		SetBinaryParamValue("ModelProcessResult", processResult);
		SetParamValue(ModelExistKey, "True");
	}

	private void Publish(EdgePairFlawInspResultData result, EdgePairFlawInspModel model,
		EdgePairFlawInspOptions options)
	{
		PublishIntScalar("FlawNum", result.Flaws.Count);
		PublishIntScalar("WidthPairNum", result.WidthPairNum);
		PublishFloatScalar("MaxWidth", result.MaxWidth);
		PublishFloatScalar("MinWidth", result.MinWidth);
		PublishFloatScalar("AvgWidth", result.AvgWidth);
		PublishFloatArray("EdgePairWidth", result.Widths);

		SevIO defectBox = Require("DefectBox");
		PublishArray(defectBox.Children["DefectCenterX"], Floats(result.Flaws, run => run.CenterX));
		PublishArray(defectBox.Children["DefectCenterY"], Floats(result.Flaws, run => run.CenterY));
		PublishArray(defectBox.Children["DefectWidth"], Floats(result.Flaws, run => run.Width));
		PublishArray(defectBox.Children["DefectHeight"], Floats(result.Flaws, run => run.Height));
		PublishArray(defectBox.Children["DefectAngle"], Floats(result.Flaws, run => run.AngleDeg));

		SevIO caliperBox = Require("CaliperBox");
		PublishArray(caliperBox.Children["CaliperCenterX"], Floats(result.Calipers, caliper => caliper.CenterX));
		PublishArray(caliperBox.Children["CaliperCenterY"], Floats(result.Calipers, caliper => caliper.CenterY));
		PublishArray(caliperBox.Children["CaliperWidth"], Floats(result.Calipers, caliper => caliper.Width));
		PublishArray(caliperBox.Children["CaliperHeight"], Floats(result.Calipers, caliper => caliper.Height));
		PublishArray(caliperBox.Children["CaliperAngle"], Floats(result.Calipers, caliper => caliper.AngleDeg));

		PublishIntArray("DefectCaliperStart", Flaws(result.Flaws, run => run.CaliperStart));
		PublishIntArray("DefectCaliperEnd", Flaws(result.Flaws, run => run.CaliperEnd));
		PublishIntArray("DefectType", Flaws(result.Flaws, run => run.DefectType));
		PublishFloatArray("FlawLen", Floats(result.Flaws, run => run.Length));

		SevIO edge0Point = Require("Edge0Point");
		PublishArray(edge0Point.Children["Edge0PointX"], Floats(result.Hits, hit => hit.Edge0X));
		PublishArray(edge0Point.Children["Edge0PointY"], Floats(result.Hits, hit => hit.Edge0Y));
		SevIO edge1Point = Require("Edge1Point");
		PublishArray(edge1Point.Children["Edge1PointX"], Floats(result.Hits, hit => hit.Edge1X));
		PublishArray(edge1Point.Children["Edge1PointY"], Floats(result.Hits, hit => hit.Edge1Y));

		PublishIntArray("Edge0PointStatus", Ints(result.Hits, hit => hit.Edge0Status));
		PublishIntArray("Edge1PointStatus", Ints(result.Hits, hit => hit.Edge1Status));
		PublishIntScalar("EdgePointNum", result.Hits.Count);

		SevIO ideaEdge0 = Require("IdeaEdge0Point");
		PublishArray(ideaEdge0.Children["IdeaEdge0PointX"],
			Floats(result.Calipers, caliper => caliper.Reference0X));
		PublishArray(ideaEdge0.Children["IdeaEdge0PointY"],
			Floats(result.Calipers, caliper => caliper.Reference0Y));
		SevIO ideaEdge1 = Require("IdeaEdge1Point");
		PublishArray(ideaEdge1.Children["IdeaEdge1PointX"],
			Floats(result.Calipers, caliper => caliper.Reference1X));
		PublishArray(ideaEdge1.Children["IdeaEdge1PointY"],
			Floats(result.Calipers, caliper => caliper.Reference1Y));

		// 理想轨迹点/理想轨迹卡尺取训练模型（卡尺中心即轨迹采样点）。
		SevIO ideaTraj = Require("IdeaTrajPoint");
		PublishArray(ideaTraj.Children["IdeaTrajPointX"], Floats(result.Calipers, caliper => caliper.CenterX));
		PublishArray(ideaTraj.Children["IdeaTrajPointY"], Floats(result.Calipers, caliper => caliper.CenterY));
		SevIO ideaTrajCaliper = Require("IdeaTrajCaliper");
		PublishArray(ideaTrajCaliper.Children["IdeaTrajCaliperCenterX"],
			Floats(result.Calipers, caliper => caliper.CenterX));
		PublishArray(ideaTrajCaliper.Children["IdeaTrajCaliperCenterY"],
			Floats(result.Calipers, caliper => caliper.CenterY));
		PublishArray(ideaTrajCaliper.Children["IdeaTrajCaliperWidth"],
			Floats(result.Calipers, caliper => caliper.Width));
		PublishArray(ideaTrajCaliper.Children["IdeaTrajCaliperHeight"],
			Floats(result.Calipers, caliper => caliper.Height));
		PublishArray(ideaTrajCaliper.Children["IdeaTrajCaliperAngle"],
			Floats(result.Calipers, caliper => caliper.AngleDeg));

		// 优化轨迹：TrackEnable 打开时输出本次实测中点，CalTrajFlag=1 表示该点有效
		// （EdgePairFlawInspCpp.h:581-588「CalTrajFlag 为 1 时 stCalTraj 值有效」）；
		// 关闭时原厂不产出优化轨迹，这里输出空数组（信息在参数缺省与显隐上，不做假点）。
		SevIO calTraj = Require("CalTrajPoint");
		if (options.TrackEnable)
		{
			PublishArray(calTraj.Children["CalTrajPointX"], Floats(result.Hits, hit => hit.MidX));
			PublishArray(calTraj.Children["CalTrajPointY"], Floats(result.Hits, hit => hit.MidY));
			PublishIntArray("CalTrajFlag", Ints(result.Hits, hit => hit.Found ? 1 : 0));
		}
		else
		{
			PublishArray(calTraj.Children["CalTrajPointX"], Array.Empty<object>());
			PublishArray(calTraj.Children["CalTrajPointY"], Array.Empty<object>());
			PublishIntArray("CalTrajFlag", Array.Empty<int>());
		}

		SevIO middlePoint = Require("EdgeMiddlePoint");
		if (options.MidPointEnable)
		{
			PublishArray(middlePoint.Children["EdgeMiddlePointX"], Floats(result.Hits, hit => hit.MidX));
			PublishArray(middlePoint.Children["EdgeMiddlePointY"], Floats(result.Hits, hit => hit.MidY));
			PublishIntArray("EdgeMiddlePointStatus", Ints(result.Hits, hit => hit.Edge0Status));
		}
		else
		{
			// 原厂 SetShowEdgeMidPointStatus(false) 时边缘中点个数为 0（EdgePairFlawInspCpp.h:395-408）。
			PublishArray(middlePoint.Children["EdgeMiddlePointX"], Array.Empty<object>());
			PublishArray(middlePoint.Children["EdgeMiddlePointY"], Array.Empty<object>());
			PublishIntArray("EdgeMiddlePointStatus", Array.Empty<int>());
		}
	}

	/// <summary>
	/// 位置修正（夹具）：原厂只在夹具有效时把输入 10 个值原样透传到 OutputFixture*。
	/// 证据与 EdgeFlaw/LineEdgeInsp 一致：IMVSCircleFindModu.dll <c>FUN_18000bba0 @0x18000bba0</c>
	/// （仅当 moduleState+0xc == 1 时写 10 个 OutputFixture* 叶子，不做坐标换算）；
	/// 角度归一到 (-180,180]、缩放 0 按 1（IMVSImageFixtureModu.dll FUN_180008100）。
	/// </summary>
	private void PublishFixture()
	{
		SevIO port = Outputs["Output Position Correction Info"];
		if (port == null)
		{
			throw new InvalidOperationException("缺少输出端口 Output Position Correction Info（位置修正夹具）");
		}
		string[] sources =
		{
			"FixtureInitPointX", "FixtureInitPointY", "FixtureInitAngle", "FixtureInitScaleX", "FixtureInitScaleY",
			"FixtureRunPointX", "FixtureRunPointY", "FixtureRunAngle", "FixtureRunScaleX", "FixtureRunScaleY"
		};
		string[] targets =
		{
			"OutputFixtureInitPointX", "OutputFixtureInitPointY", "OutputFixtureInitAngle",
			"OutputFixtureInitScaleX", "OutputFixtureInitScaleY",
			"OutputFixtureRunPointX", "OutputFixtureRunPointY", "OutputFixtureRunAngle",
			"OutputFixtureRunScaleX", "OutputFixtureRunScaleY"
		};
		double[] values = new double[sources.Length];
		for (int i = 0; i < sources.Length; i++)
		{
			if (Inputs[sources[i]]?.RelateIO == null)
			{
				return;
			}
			object raw = Inputs[sources[i]].GetValue(ExecuteCount, 0);
			if (raw == null)
			{
				return;
			}
			values[i] = Convert.ToDouble(raw, CultureInfo.InvariantCulture);
		}
		values[2] = NormalizeAngle(values[2]);
		values[7] = NormalizeAngle(values[7]);
		for (int i = 0; i < values.Length; i++)
		{
			if ((i == 3 || i == 4 || i == 8 || i == 9) && values[i] == 0.0)
			{
				values[i] = 1.0;
			}
		}
		for (int i = 0; i < targets.Length; i++)
		{
			PublishOutputValue(port.Children[targets[i]], new object[] { (float)values[i] });
		}
	}

	private static double NormalizeAngle(double angle)
	{
		while (angle > 180.0)
		{
			angle -= 360.0;
		}
		while (angle < -180.0)
		{
			angle += 360.0;
		}
		return angle;
	}

	private int ReadInt(string key, int fallback)
	{
		if (!TryGetParam(key, out string text) || string.IsNullOrWhiteSpace(text))
		{
			return fallback;
		}
		if (!double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
		{
			throw new InvalidOperationException($"边缘对模型缺陷检测参数 {key} 取值无法解析：{text}");
		}
		return (int)Math.Round(value, MidpointRounding.AwayFromZero);
	}

	private double ReadDouble(string key, double fallback)
	{
		if (!TryGetParam(key, out string text) || string.IsNullOrWhiteSpace(text))
		{
			return fallback;
		}
		if (!double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
		{
			throw new InvalidOperationException($"边缘对模型缺陷检测参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	private bool ReadBool(string key, bool fallback)
	{
		if (!TryGetParam(key, out string text) || string.IsNullOrWhiteSpace(text))
		{
			return fallback;
		}
		text = text.Trim();
		if (bool.TryParse(text, out bool value))
		{
			return value;
		}
		if (text == "1")
		{
			return true;
		}
		if (text == "0")
		{
			return false;
		}
		throw new InvalidOperationException($"边缘对模型缺陷检测参数 {key} 不是布尔值：{text}");
	}

	private static double[] Floats(List<EdgePairFlawRun> runs, Func<EdgePairFlawRun, double> selector)
	{
		double[] values = new double[runs.Count];
		for (int index = 0; index < runs.Count; index++)
		{
			values[index] = selector(runs[index]);
		}
		return values;
	}

	private static double[] Floats(List<EdgePairHit> hits, Func<EdgePairHit, double> selector)
	{
		double[] values = new double[hits.Count];
		for (int index = 0; index < hits.Count; index++)
		{
			values[index] = selector(hits[index]);
		}
		return values;
	}

	private static double[] Floats(List<EdgePairFlawCaliper> calipers, Func<EdgePairFlawCaliper, double> selector)
	{
		double[] values = new double[calipers.Count];
		for (int index = 0; index < calipers.Count; index++)
		{
			values[index] = selector(calipers[index]);
		}
		return values;
	}

	private static int[] Flaws(List<EdgePairFlawRun> runs, Func<EdgePairFlawRun, int> selector)
	{
		int[] values = new int[runs.Count];
		for (int index = 0; index < runs.Count; index++)
		{
			values[index] = selector(runs[index]);
		}
		return values;
	}

	private static int[] Ints(List<EdgePairHit> hits, Func<EdgePairHit, int> selector)
	{
		int[] values = new int[hits.Count];
		for (int index = 0; index < hits.Count; index++)
		{
			values[index] = selector(hits[index]);
		}
		return values;
	}

	private void PublishFloatScalar(string portName, double value)
	{
		PublishArray(Require(portName), new object[] { (float)value });
	}

	private void PublishFloatArray(string portName, IReadOnlyList<double> values)
	{
		object[] payload = new object[values.Count];
		for (int index = 0; index < values.Count; index++)
		{
			payload[index] = (float)values[index];
		}
		PublishArray(Require(portName), payload);
	}

	private void PublishIntArray(string portName, IReadOnlyList<int> values)
	{
		object[] payload = new object[values.Count];
		for (int index = 0; index < values.Count; index++)
		{
			payload[index] = values[index];
		}
		PublishArray(Require(portName), payload);
	}

	private void PublishIntScalar(string portName, int value)
	{
		PublishArray(Require(portName), new object[] { value });
	}

	private void PublishArray(SevIO port, System.Collections.IEnumerable payload)
	{
		if (port == null)
		{
			throw new InvalidOperationException(
				"边缘对模型缺陷检测输出端口缺失（检查 IMVSEdgePairFlawInspModu.xml 声明）");
		}
		object[] values = payload as object[];
		if (values == null)
		{
			List<object> buffer = new List<object>();
			foreach (object value in payload)
			{
				buffer.Add(value);
			}
			values = buffer.ToArray();
		}
		PublishOutputValue(port, values);
	}

	private SevIO Require(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"边缘对模型缺陷检测缺少输出端口 {portName}（检查 IMVSEdgePairFlawInspModu.xml 声明）");
	}
}
