using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using SunEyeVision.Core;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.EdgeFlawInsp;

/// <summary>
/// 边缘模型缺陷检测模块（原厂 DefectDetection/IMVSEdgeFlawInspModu）。
///
/// 端口：输入只有 InputImage 与 Position Correction Info（IMVSEdgeFlawInspModu.xml:26-58），
/// 没有 InputROI / InputMask / InputBlindPolygonString；检测几何全部来自训练模型。
///
/// 模型落地（只做加法，不改训练面板既有行为）：
/// 训练面板 <c>Panel_EdgepatMatch.CreateModel</c>（:307-359）写原厂键 <c>ModelTranj</c> /
/// <c>CreateModel</c> / <c>ModelImageData</c> / <c>ModelImageMask</c>，并读回 <c>ModelData</c>。
/// 本模块在 <see cref="OnBinaryParamChanged"/> 接住 <c>CreateModel</c>：用训练图沿轨迹取参考边，
/// 生成 <c>SEVEDG01</c> 容器写入 <c>EdgeFlawModel</c>，同时按原厂结构回写 <c>ModelData</c> /
/// <c>ModelProcessResult</c>，让训练面板照旧显示参考点与卡尺框。
/// </summary>
public class EdgeFlawInspModule : SevModule
{
	private const string ModelContainerKey = "EdgeFlawModel";

	private const string ModelExistKey = "ModelExist";

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public EdgeFlawInspModule(object param)
		: base(param, "IMVSEdgeFlawInspModu")
	{
	}

	/// <summary>原件带模型（IMVSEdgeFlawInspModuCs.xml:238-247 的 IsContainsModel / ImportModelData）。</summary>
	public override bool IsContainsModel => true;

	protected override void OnBinaryParamChanged(string key)
	{
		if (key == "CreateModel")
		{
			BuildAndStoreModel();
		}
	}

	public override void ExecuteModule()
	{
		ImageData image = ReadInputImage();
		EdgeFlawInspModel model = ReadModel();
		EdgeFlawInspOptions options = ReadOptions();
		EdgeFlawInspResultData result = EdgeFlawInspAlgorithm.Run(image, model, options);
		Publish(result);
		PublishFixture();
	}

	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"]?.Children["InImage"] ?? Inputs["InImage"];
		object value = port?.GetValue(ExecuteCount, 0);
		if (value is not ImageData image || image.ImageBuffer == null)
		{
			throw new InvalidOperationException("边缘模型缺陷检测未取到输入图像（InputImage.InImage）");
		}
		return image;
	}

	private EdgeFlawInspOptions ReadOptions()
	{
		return new EdgeFlawInspOptions
		{
			MaxFlawNum = ReadInt("MaxFlawNum", 128),
			CaliperHeight = ReadInt("CaliperHeight", 50),
			CaliperWidth = ReadInt("CaliperWidth", 5),
			EdgeStrength = ReadInt("EdgeStrength", 25),
			LenThresh = ReadInt("LenThresh", 2),
			OffsetThresh = ReadInt("OffsetThresh", 50),
			EdgePointFindMode = ReadInt("EdgePointFindMode", 1),
			EdgePointPolarity = ReadInt("EdgePointPolarity", 3),
			HalfKernelSize = ReadInt("HalfKernelSize", 1),
			OffsetEnable = ReadBool("OffsetEnable", true),
			CrackEnable = ReadBool("CrackEnable", true),
			GradEnable = ReadBool("GradEnable", false),
			GradLen = ReadInt("GradLen", 2),
			GradThresh = ReadInt("GradThresh", 3),
			GrayTrackEnable = ReadBool("GrayTrackEnable", false),
			GrayTrackDistol = ReadInt("GrayTrackDistol", 0)
		};
	}

	/// <summary>
	/// 读模型：优先读本方容器；容器缺失时按当前训练参数补建（训练页已建过模型但尚未落容器）。
	/// 两条路径都没有可执行数据时显式报错，不空跑成功。
	/// </summary>
	private EdgeFlawInspModel ReadModel()
	{
		if (TryGetBinaryParam(ModelContainerKey, out byte[] data) && data != null && data.Length > 0)
		{
			return EdgeFlawInspModel.Deserialize(data);
		}
		BuildAndStoreModel();
		if (TryGetBinaryParam(ModelContainerKey, out data) && data != null && data.Length > 0)
		{
			return EdgeFlawInspModel.Deserialize(data);
		}
		throw new InvalidOperationException("边缘模型缺陷检测没有模型：请先在训练页创建边缘模型");
	}

	/// <summary>
	/// 训练结果 → 本方容器：读原厂训练键（ModelTranj / ModelImageData / ModelImageMask / Mod*），
	/// 沿轨迹取参考边，写 EdgeFlawModel + ModelData + ModelProcessResult + ModelExist。
	/// </summary>
	private void BuildAndStoreModel()
	{
		if (!TryGetBinaryParam("ModelTranj", out byte[] trajectoryData) ||
			trajectoryData == null || trajectoryData.Length == 0)
		{
			throw new InvalidOperationException("边缘模型缺陷检测训练失败：ModelTranj 为空（训练页未写检测轨迹）");
		}
		TryGetParam("ModelImageWidth", out string widthText);
		TryGetParam("ModelImageHeight", out string heightText);
		if (!int.TryParse(widthText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int width) ||
			!int.TryParse(heightText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int height))
		{
			throw new InvalidOperationException(
				$"边缘模型缺陷检测训练失败：训练图尺寸无法解析（{widthText}x{heightText}）");
		}
		if (!TryGetBinaryParam("ModelImageData", out byte[] imageData) || imageData == null || imageData.Length == 0)
		{
			throw new InvalidOperationException("边缘模型缺陷检测训练失败：训练图为空（ModelImageData）");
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
		if (modFineEdge)
		{
			throw new NotSupportedException(
				"边缘模型缺陷检测的「精细边缘」(ModFineEdgeEnable) 尚未迁移：原厂只声明布尔默认值" +
				"（IMVSEdgeFlawInspModuAlgorithm.xml:24-27），没有细化边缘的算法口径");
		}

		EdgeFlawTrainOptions trainOptions = new EdgeFlawTrainOptions
		{
			EdgePolarity = ReadInt("ModEdgePointEdgePolarity", 3),
			EdgeStrength = ReadInt("ModEdgeStrength", 25),
			CaliperHeight = ReadInt("ModCaliperHeight", 50),
			CaliperWidth = ReadInt("ModCaliperWidth", 5),
			CaliperDistance = ReadInt("ModCaliperDist", 3),
			HalfKernelSize = ReadInt("ModHalfKernelSize", 1),
			EdgePointFindMode = ReadInt("ModEdgePointFindMode", ReadInt("EdgePointFindMode", 1))
		};

		List<EdgeFlawTrajectory> trajectories = EdgeFlawInspTrainer.ParseTrajectoryList(trajectoryData);
		EdgeFlawInspModel model = EdgeFlawInspTrainer.Build(imageData, width, height, trajectories,
			mask, maskWidth, maskHeight, trainOptions);
		byte[] container = model.Serialize();
		byte[] processResult = EdgeFlawInspTrainer.BuildModelProcessResult(model);

		SetBinaryParamValue(ModelContainerKey, container);
		SetBinaryParamValue("ModelData", processResult);
		SetBinaryParamValue("ModelProcessResult", processResult);
		SetParamValue(ModelExistKey, "True");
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
		EdgeFlawInspModel model = EdgeFlawInspModel.Deserialize(payload);
		byte[] processResult = EdgeFlawInspTrainer.BuildModelProcessResult(model);
		SetBinaryParamValue(ModelContainerKey, payload);
		SetBinaryParamValue("ModelData", processResult);
		SetBinaryParamValue("ModelProcessResult", processResult);
		SetParamValue(ModelExistKey, "True");
	}

	private void Publish(EdgeFlawInspResultData result)
	{
		PublishIntScalar("FlawNum", result.Flaws.Count);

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

		SevIO edgePoint = Require("EdgePoint");
		PublishArray(edgePoint.Children["CaliperEdgePointX"], Floats(result.Edges, hit => hit.X));
		PublishArray(edgePoint.Children["CaliperEdgePointY"], Floats(result.Edges, hit => hit.Y));
		PublishIntArray("EdgePointStatus", result.EdgeStatus);
		PublishIntScalar("EdgePointNum", result.Edges.Count);

		SevIO ideaPoint = Require("CaliperIdeaPoint");
		PublishArray(ideaPoint.Children["CalipIdeaPointX"], Floats(result.Calipers, caliper => caliper.CenterX));
		PublishArray(ideaPoint.Children["CalipIdeaPointY"], Floats(result.Calipers, caliper => caliper.CenterY));
	}

	/// <summary>
	/// 位置修正（夹具）：原厂只在夹具有效时把输入 10 个值原样透传到 OutputFixture*。
	/// 证据与 LineEdgeInsp 一致：IMVSCircleFindModu.dll <c>FUN_18000bba0 @0x18000bba0</c>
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
			throw new InvalidOperationException($"边缘模型缺陷检测参数 {key} 取值无法解析：{text}");
		}
		return (int)Math.Round(value, MidpointRounding.AwayFromZero);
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
		throw new InvalidOperationException($"边缘模型缺陷检测参数 {key} 不是布尔值：{text}");
	}

	private static double[] Floats(List<EdgeFlawRun> runs, Func<EdgeFlawRun, double> selector)
	{
		double[] values = new double[runs.Count];
		for (int index = 0; index < runs.Count; index++)
		{
			values[index] = selector(runs[index]);
		}
		return values;
	}

	private static double[] Floats(List<EdgeFlawHit> edges, Func<EdgeFlawHit, double> selector)
	{
		double[] values = new double[edges.Count];
		for (int index = 0; index < edges.Count; index++)
		{
			values[index] = selector(edges[index]);
		}
		return values;
	}

	private static double[] Floats(List<EdgeFlawCaliper> calipers, Func<EdgeFlawCaliper, double> selector)
	{
		double[] values = new double[calipers.Count];
		for (int index = 0; index < calipers.Count; index++)
		{
			values[index] = selector(calipers[index]);
		}
		return values;
	}

	private static int[] Flaws(List<EdgeFlawRun> runs, Func<EdgeFlawRun, int> selector)
	{
		int[] values = new int[runs.Count];
		for (int index = 0; index < runs.Count; index++)
		{
			values[index] = selector(runs[index]);
		}
		return values;
	}

	private void PublishFloatArray(string portName, double[] values)
	{
		object[] payload = new object[values.Length];
		for (int index = 0; index < values.Length; index++)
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
				"边缘模型缺陷检测输出端口缺失（检查 IMVSEdgeFlawInspModu.xml 声明）");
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
			$"边缘模型缺陷检测缺少输出端口 {portName}（检查 IMVSEdgeFlawInspModu.xml 声明）");
	}
}
