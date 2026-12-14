using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.MarkInsp;

/// <summary>
/// 旧版字符/标记缺陷检测模块（原厂 DefectDetection/IMVSMarkInspModu）。
///
/// 端口来自 modules/DefectDetection/IMVSMarkInspModu/IMVSMarkInspModu.xml:29-145：
/// 输入 InputImage / InputROI / Position Correction Info；输出 MatchStatus、MarkStatus[]、MarkBoxNum、
/// MarkBox[]、ROI、MatchRect、FlawNum、FlawBox[]、MarkFlawImage。
/// 参数来自 IMVSMarkInspModuAlgorithm.xml（50 项）与 AlgorithmTab 的枚举值域。
/// 训练命令（TrainCurImage / CharExtract / ExactMatchTrain / DeleteMarkInspModel）在本类消费，
/// 模型容器写 MarkInspModel 参数；无模型时 ExecuteModule 显式报错。
/// </summary>
public class MarkInspModule : SevModule
{
	private const string ModelKey = "MarkInspModel";

	private const string ModelDataKey = "ModelData";

	public MarkInspModule(object param)
		: base(param, "IMVSMarkInspModu")
	{
	}

	/// <summary>
	/// 新建节点时补屏蔽区（ExternRoiType）空默认头 <c>[0][0]</c>（0 = 无 ROI）。
	/// 取证：本工具参数页 modules/DefectDetection/IMVSMarkInspModu/IMVSMarkInspModuAlgorithmTab.xml:26
	/// 的 ExternROITypeGroup 引入 Group.xml 的 ROISelecter_Extern Name="ExternRoiType"（Blind Region /
	/// Polygon）；框架读取见 ROISelecter.cs:1393 GetBinaryData 与 ROISelecter_Fix.cs:21。键缺失时控件读取失败，
	/// 参数页「屏蔽区」行黄框。照同族 IMVSBlobFindModu（BlobFindModule.cs:41-46）/ IMVSMarkFindModu
	/// （MarkFindModule.cs:47-51）/ IMVSColorExtractModu 的 OnModuleCreated 口径写空条目头。
	/// 仅键不存在时写，重开方案不覆盖用户已保存的屏蔽区。
	/// </summary>
	protected override void OnModuleCreated()
	{
		const string externRoiKey = "ExternRoiType";
		if (!HasBinaryParam(externRoiKey))
		{
			SetBinaryParamDefault(externRoiKey, new byte[2] { 0, 0 });
		}
	}

	public override bool IsContainsModel => true;

	protected override void OnParamChanged(string key, string value)
	{
		HandleCommand(key);
	}

	protected override void OnBinaryParamChanged(string key)
	{
		if (key == "SetTrainImage" || key == "SetTrainRoiData" || key == "SetRoughRoiData"
			|| key == "SetMarkInspMask" || key == "SetInputImage")
		{
			return;
		}
		HandleCommand(key);
	}

	private void HandleCommand(string key)
	{
		switch (key)
		{
			case "TrainCurImage":
			case "CharExtract":
			case "ExactMatchTrain":
				TrainAndStoreModel();
				break;
			case "DeleteMarkInspModel":
			case "DeleteModel":
			case "DeleteExactMatchModel":
				RemoveParam(ModelKey);
				RemoveParam(ModelDataKey);
				SetParamValue("ModelExist", "False");
				SetBinaryParamValue("GetModelImage", Array.Empty<byte>());
				SetBinaryParamValue("GetMarkStatus", Array.Empty<byte>());
				break;
			case "SaveModelData":
				SaveModelToFile();
				break;
			case "LoadModelData":
				LoadModelFromFile();
				break;
			case "AdjustMarkBox":
				break;
			default:
				break;
		}
	}

	public override void ExecuteModule()
	{
		ImageData image = ReadInputImage();
		EnsureGray8(image, "字符缺陷检测");
		MarkInspGrayImage gray = MarkInspImage.FromBuffer(image.Width, image.Height, image.ImageBuffer);
		MarkInspRect roi = ReadInputRoi(image.Width, image.Height);
		MarkInspModel model = ReadModel();
		MarkInspOptions options = ReadOptions();
		StoreInputImage(image);
		StoreReferenceImage(model);
		Stopwatch stopwatch = Stopwatch.StartNew();
		MarkInspResult result = MarkInspAlgorithm.Run(gray, roi, model, options);
		stopwatch.Stop();
		PublishResult(result, image, stopwatch.Elapsed.TotalMilliseconds);
		PublishFixture();
	}

	/// <summary>输入格式校验：字符缺陷检测只接受 MONO8；其它格式显式拒绝。</summary>
	public static void EnsureGray8(ImageData image, string toolName)
	{
		if (image.PixelFormat != System.Windows.Media.PixelFormats.Gray8
			|| image.ImageBuffer == null || image.ImageBuffer.Length < image.Width * image.Height)
		{
			throw new NotSupportedException(
				$"{toolName}仅支持 MONO8 图像，输入像素格式={image.PixelFormat}（协议值 {image.DetailedPixelFormat}）。");
		}
	}

	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"] ?? throw new InvalidOperationException(
			"字符缺陷检测缺少输入端口 InputImage（检查 IMVSMarkInspModu.xml 声明）");
		SevIO leaf = port.Children["InImage"] ?? throw new InvalidOperationException(
			"字符缺陷检测缺少输入端口 InputImage/InImage（检查 IMVSMarkInspModu.xml 声明）");
		object raw = leaf.GetValue(ExecuteCount, 0);
		if (raw is ImageData image && image.ImageBuffer != null)
		{
			return image;
		}
		if (raw is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data chunk)
		{
			byte[] buffer = chunk.GetData();
			int width = ReadLeafInt("InputImage", "InImageWidth");
			int height = ReadLeafInt("InputImage", "InImageHeight");
			int pixelFormat = ReadLeafInt("InputImage", "InImagePixelFormat");
			if (buffer == null || buffer.Length == 0 || width <= 0 || height <= 0)
			{
				throw new InvalidOperationException(
					$"字符缺陷检测未取到输入图像（InputImage.InImage）：缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，尺寸={width}x{height}");
			}
			return new ImageData
			{
				ImageBuffer = buffer,
				Size = buffer.Length,
				Width = width,
				Height = height,
				PixelFormat = ImageData.GetPixelFormatByProtocol((uint)pixelFormat),
				DetailedPixelFormat = (uint)pixelFormat
			};
		}
		throw new InvalidOperationException(
			$"字符缺陷检测未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
	}

	private int ReadLeafInt(string portName, string leafName)
	{
		object value = Inputs[portName]?.Children[leafName]?.GetValue(ExecuteCount, 0);
		return value == null ? 0 : Convert.ToInt32(value, CultureInfo.InvariantCulture);
	}

	private double ReadInputDouble(string leafName, double fallback)
	{
		object value = Inputs[leafName]?.GetValue(ExecuteCount, 0);
		return value == null ? fallback : Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private MarkInspRect ReadInputRoi(int imageWidth, int imageHeight)
	{
		bool connected = Inputs["roicenterx"]?.RelateIO != null
			|| Inputs["roiwidth"]?.RelateIO != null
			|| Inputs["roiheight"]?.RelateIO != null;
		if (!connected)
		{
			return new MarkInspRect(0, 0, imageWidth, imageHeight);
		}
		double width = ReadInputDouble("roiwidth", 0);
		double height = ReadInputDouble("roiheight", 0);
		if (!(width > 0) || !(height > 0))
		{
			return new MarkInspRect(0, 0, imageWidth, imageHeight);
		}
		double centerX = ReadInputDouble("roicenterx", width / 2d);
		double centerY = ReadInputDouble("roicentery", height / 2d);
		double angle = ReadInputDouble("roiangle", 0);
		return new MarkInspRect(centerX - width / 2d, centerY - height / 2d, width, height, angle);
	}

	private MarkInspOptions ReadOptions()
	{
		return new MarkInspOptions
		{
			MarkAreaMin = ReadInt("MarkAreaMin", 5),
			GrayThresh = ReadInt("GrayThresh", 128),
			MarkPolar = ReadInt("MarkPolar", 2),
			MarkWidthMin = ReadInt("MarkWidthMin", 10),
			MarkWidthMax = ReadInt("MarkWidthMax", 100),
			MarkHeighthMin = ReadInt("MarkHeighthMin", 15),
			MarkHeighthMax = ReadInt("MarkHeighthMax", 150),
			MarkMergeFlag = ReadBool("MarkMergeFlag", false),
			WidthIncVal = ReadInt("WidthIncVal", 5),
			HeightIncVal = ReadInt("HeightIncVal", 5),
			PyramidscaleFlag = ReadInt("PyramidscaleFlag", 1),
			PyramidscaleFine = ReadInt("PyramidscaleFine", 1),
			PyramidscaleRough = ReadInt("PyramidscaleRough", 3),
			ModelThresholdFlag = ReadInt("ModelThresholdFlag", 1),
			ModelThreshold = ReadInt("ModelThreshold", 0),
			MatchPolarity = ReadInt("MatchPolarity", 1),
			MatchAngleStart = ReadDouble("MatchAngleStart", -180),
			MatchAngleEnd = ReadDouble("MatchAngleEnd", 180),
			MatchScaleStart = ReadDouble("MatchScaleStart", 1),
			MatchScaleEnd = ReadDouble("MatchScaleEnd", 1),
			MatchMinScore = ReadDouble("MatchMinScore", 0.4),
			MatchThresholdFlag = ReadInt("MatchThresholdFlag", 0),
			MatchThreshold = ReadDouble("MatchThreshold", 0),
			MatchRoughFlag = ReadBool("MatchRoughFlag", false),
			MatchRoughThresh = ReadDouble("MatchRoughThresh", 0.3),
			MarkModelType = ReadInt("MarkModelType", 1),
			CorreScore = ReadDouble("CorreScore", 90),
			BlockNumX = ReadInt("BlockNumX", 1),
			BlockNumY = ReadInt("BlockNumY", 1),
			HighScale = ReadDouble("HighScale", 3.5),
			HighOffset = ReadDouble("HighOffset", 50),
			LowScale = ReadDouble("LowScale", 3),
			LowOffset = ReadDouble("LowOffset", 30),
			AreaThresh = ReadDouble("AreaThresh", 12),
			FlawType = ReadInt("FlawType", 3),
			ToleranceFlag = ReadBool("ToleranceFlag", false),
			ToleranceValue = ReadDouble("ToleranceValue", 2),
			NormlizeType = ReadInt("NormlizeType", 3),
			NormLeftPercent = ReadDouble("NormLeftPercent", 0.1),
			NormRightPercent = ReadDouble("NormRightPercent", 0.1),
			MatchMarkMinScore = ReadDouble("MatchMarkMinScore", 0.5),
			MatchMarkAngleStart = ReadDouble("MatchMarkAngleStart", -10),
			MatchMarkAngleEnd = ReadDouble("MatchMarkAngleEnd", 10),
			MatchMarkRoughFlag = ReadBool("MatchMarkRoughFlag", false),
			MatchMarkRoughThresh = ReadDouble("MatchMarkRoughThresh", 0.3),
			MatchCorrectFlag = ReadBool("MatchCorrectFlag", false),
			MatchToleranceX = ReadDouble("MatchToleranceX", 10),
			MatchToleranceY = ReadDouble("MatchToleranceY", 10),
			ExactThresholdFlag = ReadInt("ExactThresholdFlag", 0),
			ExactThreshold = ReadInt("ExactThreshold", 30)
		};
	}

	private int ReadInt(string key, int fallback)
	{
		return TryGetParam(key, out string text) && int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
			? value
			: fallback;
	}

	private double ReadDouble(string key, double fallback)
	{
		return TryGetParam(key, out string text) && double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
			? value
			: fallback;
	}

	private bool ReadBool(string key, bool fallback)
	{
		return TryGetParam(key, out string text) && bool.TryParse(text, out bool value) ? value : fallback;
	}

	private MarkInspModel ReadModel()
	{
		if (TryGetBinaryParam(ModelKey, out byte[] data) && data != null && data.Length > 0)
		{
			return MarkInspModel.Deserialize(data, MarkInspKind.Legacy);
		}
		throw new InvalidOperationException(
			"字符缺陷检测没有模型：请先在训练页创建字符模型（IMVSMarkInspModu 的 TrainCurImage / CharExtract / ExactMatchTrain 未产生模型）");
	}

	/// <summary>训练命令：SetTrainImage + SetTrainRoiData → MarkInspTrainer，写模型与训练回读参数。</summary>
	private void TrainAndStoreModel()
	{
		if (!TryGetBinaryParam("SetTrainImage", out byte[] imageBytes) || imageBytes == null || imageBytes.Length < 8)
		{
			throw new InvalidOperationException("字符缺陷检测训练失败：SetTrainImage 为空（训练页未下发训练图）");
		}
		int width = BitConverter.ToInt32(imageBytes, 0);
		int height = BitConverter.ToInt32(imageBytes, 4);
		if (width <= 0 || height <= 0 || imageBytes.Length < 8 + width * height)
		{
			throw new InvalidOperationException($"字符缺陷检测训练失败：训练图尺寸/缓冲非法 {width}x{height}/{imageBytes.Length}");
		}
		byte[] pixels = new byte[width * height];
		Array.Copy(imageBytes, 8, pixels, 0, pixels.Length);
		MarkInspGrayImage image = new MarkInspGrayImage(width, height, pixels);
		MarkInspRect roi = ReadTrainRoi(image);
		MarkInspModel model = MarkInspTrainer.Build(image, roi, ReadOptions());
		byte[] container = model.Serialize();
		SetBinaryParamValue(ModelKey, container);
		SetBinaryParamValue(ModelDataKey, container);
		SetParamValue("ModelExist", "True");
		SetBinaryParamValue("GetModelImage", PackTrainingImage(image));
		SetBinaryParamValue("GetRoughMatchImage", PackTrainingImage(new MarkInspGrayImage(model.ReferenceWidth, model.ReferenceHeight, model.ReferenceGray)));
		SetBinaryParamValue("GetTrainRoiData", PackRoi(model.RoiX, model.RoiY, model.RoiWidth, model.RoiHeight, model.RoiAngle));
		SetBinaryParamValue("GetRoughRoiData", PackRoi(model.RoiX, model.RoiY, model.RoiWidth, model.RoiHeight, model.RoiAngle));
		SetBinaryParamValue("GetFeatureModel", container);
		SetBinaryParamValue("GetMarkStatus", PackInts(model.Characters.Select(_ => 1).ToArray()));
		SetBinaryParamValue("GetModelBoxArr", PackBoxes(model.Characters.Select(c => new MarkInspRect(
			model.RoiX + c.CenterX - c.Width / 2d, model.RoiY + c.CenterY - c.Height / 2d, c.Width, c.Height)).ToList()));
	}

	private MarkInspRect ReadTrainRoi(MarkInspGrayImage image)
	{
		if (TryGetBinaryParam("SetTrainRoiData", out byte[] data) && data != null && data.Length >= 20)
		{
			float centerX = BitConverter.ToSingle(data, 0);
			float centerY = BitConverter.ToSingle(data, 4);
			float width = BitConverter.ToSingle(data, 8);
			float height = BitConverter.ToSingle(data, 12);
			float angle = BitConverter.ToSingle(data, 16);
			if (width > 0 && height > 0)
			{
				return new MarkInspRect(centerX - width / 2d, centerY - height / 2d, width, height, angle);
			}
		}
		return new MarkInspRect(0, 0, image.Width, image.Height);
	}

	private void SaveModelToFile()
	{
		if (!TryGetParam("SaveModelData", out string path) || string.IsNullOrWhiteSpace(path))
		{
			throw new InvalidOperationException("字符缺陷检测导出模型失败：SaveModelData 路径为空");
		}
		if (!TryGetBinaryParam(ModelKey, out byte[] data) || data == null || data.Length == 0)
		{
			throw new InvalidOperationException("字符缺陷检测导出模型失败：当前没有模型");
		}
		File.WriteAllBytes(path, data);
	}

	private void LoadModelFromFile()
	{
		if (!TryGetParam("LoadModelData", out string path) || string.IsNullOrWhiteSpace(path))
		{
			throw new InvalidOperationException("字符缺陷检测导入模型失败：LoadModelData 路径为空");
		}
		byte[] data = File.ReadAllBytes(path);
		MarkInspModel model = MarkInspModel.Deserialize(data, MarkInspKind.Legacy);
		SetBinaryParamValue(ModelKey, model.Serialize());
		SetBinaryParamValue(ModelDataKey, model.Serialize());
		SetParamValue("ModelExist", "True");
	}

	private void StoreInputImage(ImageData image)
	{
		SetBinaryParamValue("GetInputImage", PackTrainingImage(new MarkInspGrayImage(image.Width, image.Height,
			image.ImageBuffer.Take(image.Width * image.Height).ToArray())));
	}

	private void StoreReferenceImage(MarkInspModel model)
	{
		if (model.ReferenceGray != null && model.ReferenceGray.Length == model.ReferenceWidth * model.ReferenceHeight)
		{
			SetBinaryParamValue("GetRoughMatchImage", PackTrainingImage(
				new MarkInspGrayImage(model.ReferenceWidth, model.ReferenceHeight, model.ReferenceGray)));
		}
	}

	private static byte[] PackTrainingImage(MarkInspGrayImage image)
	{
		byte[] data = new byte[8 + image.Pixels.Length];
		BitConverter.GetBytes(image.Width).CopyTo(data, 0);
		BitConverter.GetBytes(image.Height).CopyTo(data, 4);
		Array.Copy(image.Pixels, 0, data, 8, image.Pixels.Length);
		return data;
	}

	private static byte[] PackRoi(double x, double y, double width, double height, double angle)
	{
		byte[] data = new byte[20];
		BitConverter.GetBytes((float)Math.Round(x + width / 2d)).CopyTo(data, 0);
		BitConverter.GetBytes((float)Math.Round(y + height / 2d)).CopyTo(data, 4);
		BitConverter.GetBytes((float)width).CopyTo(data, 8);
		BitConverter.GetBytes((float)height).CopyTo(data, 12);
		BitConverter.GetBytes((float)angle).CopyTo(data, 16);
		return data;
	}

	private static byte[] PackInts(int[] values)
	{
		byte[] data = new byte[values.Length * 4];
		for (int i = 0; i < values.Length; i++)
		{
			BitConverter.GetBytes(values[i]).CopyTo(data, i * 4);
		}
		return data;
	}

	private static byte[] PackBoxes(List<MarkInspRect> boxes)
	{
		byte[] data = new byte[4 + boxes.Count * 20];
		BitConverter.GetBytes(boxes.Count).CopyTo(data, 0);
		for (int i = 0; i < boxes.Count; i++)
		{
			MarkInspRect box = boxes[i];
			int offset = 4 + i * 20;
			BitConverter.GetBytes((float)box.CenterX).CopyTo(data, offset);
			BitConverter.GetBytes((float)box.CenterY).CopyTo(data, offset + 4);
			BitConverter.GetBytes((float)box.Width).CopyTo(data, offset + 8);
			BitConverter.GetBytes((float)box.Height).CopyTo(data, offset + 12);
			BitConverter.GetBytes((float)box.Angle).CopyTo(data, offset + 16);
		}
		return data;
	}

	private void PublishResult(MarkInspResult result, ImageData image, double runTime)
	{
		PublishOutputValue(RequireOutputPort("ModuRunTime"), new object[] { (float)runTime });
		PublishOutputValue(RequireOutputPort("ModuStatus"), new object[] { result.ModuStatus });
		PublishOutputValue(RequireOutputPort("MatchStatus"), new object[] { result.MatchStatus });
		PublishOutputValue(RequireOutputPort("MarkStatus"), result.MarkStatus.Select(v => (object)v).ToArray());
		PublishOutputValue(RequireOutputPort("MarkBoxNum"), new object[] { result.MarkBoxes.Count });
		SevIO markBox = RequireOutputPort("MarkBox");
		PublishOutputValue(markBox.Children["MarkBoxCenterPoint"].Children["MarkBoxCenterX"], result.MarkBoxes.Select(b => (object)(float)b.CenterX).ToArray());
		PublishOutputValue(markBox.Children["MarkBoxCenterPoint"].Children["MarkBoxCenterY"], result.MarkBoxes.Select(b => (object)(float)b.CenterY).ToArray());
		PublishOutputValue(markBox.Children["MarkBoxWidth"], result.MarkBoxes.Select(b => (object)(float)b.Width).ToArray());
		PublishOutputValue(markBox.Children["MarkBoxHeight"], result.MarkBoxes.Select(b => (object)(float)b.Height).ToArray());
		PublishOutputValue(markBox.Children["MarkBoxAngle"], result.MarkBoxes.Select(b => (object)(float)b.Angle).ToArray());

		SevIO roi = RequireOutputPort("ROI");
		PublishOutputValue(roi.Children["DetectRectCenterPoint"].Children["DetectCenterX"], new object[] { (float)result.Roi.CenterX });
		PublishOutputValue(roi.Children["DetectRectCenterPoint"].Children["DetectCenterY"], new object[] { (float)result.Roi.CenterY });
		PublishOutputValue(roi.Children["DetectWidth"], new object[] { (float)result.Roi.Width });
		PublishOutputValue(roi.Children["DetectHeight"], new object[] { (float)result.Roi.Height });
		PublishOutputValue(roi.Children["DetectAngle"], new object[] { (float)result.Roi.Angle });

		SevIO match = RequireOutputPort("MatchRect");
		PublishOutputValue(match.Children["MatchRectCenter"].Children["MatchBoxCenterX"], new object[] { (float)result.MatchRect.CenterX });
		PublishOutputValue(match.Children["MatchRectCenter"].Children["MatchBoxCenterY"], new object[] { (float)result.MatchRect.CenterY });
		PublishOutputValue(match.Children["MatchBoxWidth"], new object[] { (float)result.MatchRect.Width });
		PublishOutputValue(match.Children["MatchBoxHeight"], new object[] { (float)result.MatchRect.Height });
		PublishOutputValue(match.Children["MatchBoxAngle"], new object[] { (float)result.MatchRect.Angle });

		PublishOutputValue(RequireOutputPort("FlawNum"), new object[] { result.FlawNum });
		SevIO flawBox = RequireOutputPort("FlawBox");
		PublishOutputValue(flawBox.Children["FlawRectCenterPoint"].Children["FlawBoxCenterX"], result.FlawBoxes.Select(b => (object)(float)b.CenterX).ToArray());
		PublishOutputValue(flawBox.Children["FlawRectCenterPoint"].Children["FlawBoxCenterY"], result.FlawBoxes.Select(b => (object)(float)b.CenterY).ToArray());
		PublishOutputValue(flawBox.Children["FlawBoxWidth"], result.FlawBoxes.Select(b => (object)(float)b.Width).ToArray());
		PublishOutputValue(flawBox.Children["FlawBoxHeight"], result.FlawBoxes.Select(b => (object)(float)b.Height).ToArray());
		PublishOutputValue(flawBox.Children["FlawBoxAngle"], result.FlawBoxes.Select(b => (object)(float)b.Angle).ToArray());

		SevIO flawImage = RequireOutputPort("MarkFlawImage");
		if (result.FlawImage == null || result.FlawImage.Length == 0)
		{
			PublishOutputValue(flawImage.Children["FlawImage"], Array.Empty<object>());
			PublishOutputValue(flawImage.Children["FlawImageWidth"], Array.Empty<object>());
			PublishOutputValue(flawImage.Children["FlawImageHeight"], Array.Empty<object>());
			PublishOutputValue(flawImage.Children["FlawImagePixelFormat"], Array.Empty<object>());
			return;
		}
		ImageData output = new ImageData
		{
			ImageBuffer = result.FlawImage,
			Size = result.FlawImage.Length,
			Width = result.FlawImageWidth,
			Height = result.FlawImageHeight,
			PixelFormat = System.Windows.Media.PixelFormats.Gray8,
			DetailedPixelFormat = 17301505u
		};
		PublishOutputValue(flawImage.Children["FlawImage"], new object[] { output });
		PublishOutputValue(flawImage.Children["FlawImageWidth"], new object[] { output.Width });
		PublishOutputValue(flawImage.Children["FlawImageHeight"], new object[] { output.Height });
		PublishOutputValue(flawImage.Children["FlawImagePixelFormat"], new object[] { (int)output.DetailedPixelFormat });
	}

	private SevIO RequireOutputPort(string name)
	{
		return Outputs[name] ?? throw new InvalidOperationException($"字符缺陷检测缺少输出端口 {name}（检查 IMVSMarkInspModu.xml 声明）");
	}

	private void PublishFixture()
	{
		SevIO port = Outputs["Output Position Correction Info"];
		if (port == null)
		{
			return;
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
		for (int i = 0; i < sources.Length; i++)
		{
			SevIO source = Inputs[sources[i]];
			if (source?.RelateIO == null)
			{
				return;
			}
			object value = source.GetValue(ExecuteCount, 0);
			if (value == null)
			{
				return;
			}
			PublishOutputValue(port.Children[targets[i]], new object[] { Convert.ToDouble(value, CultureInfo.InvariantCulture) });
		}
	}

	public override byte[] GetModel()
	{
		return TryGetBinaryParam(ModelKey, out byte[] data) && data != null ? data : Array.Empty<byte>();
	}

	public override void ImportModel(object model)
	{
		if (model == null)
		{
			RemoveParam(ModelKey);
			RemoveParam(ModelDataKey);
			SetParamValue("ModelExist", "False");
			return;
		}
		if (model is not byte[] data)
		{
			throw new ArgumentException($"字符缺陷检测模型快照必须是字节数组，实际 {model.GetType().Name}", nameof(model));
		}
		MarkInspModel parsed = MarkInspModel.Deserialize(data, MarkInspKind.Legacy);
		SetBinaryParamValue(ModelKey, parsed.Serialize());
		SetBinaryParamValue(ModelDataKey, parsed.Serialize());
		SetParamValue("ModelExist", "True");
	}

	public override bool ImportModelData(uint dataType, byte[] data)
	{
		if (dataType == 0)
		{
			ImportModel(data);
			return true;
		}
		if (dataType == 1)
		{
			string path = Encoding.UTF8.GetString(data ?? Array.Empty<byte>()).Trim();
			if (!File.Exists(path))
			{
				throw new InvalidOperationException($"字符缺陷检测导入模型失败：文件不存在 {path}");
			}
			ImportModel(File.ReadAllBytes(path));
			return true;
		}
		throw new NotSupportedException($"字符缺陷检测不支持模型导入类型 {dataType}");
	}
}
