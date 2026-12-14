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
using SunEyeVision.Tool.MarkInsp;

namespace SunEyeVision.Tool.MarkInspVA;

/// <summary>
/// VA 字符缺陷检测模块（原厂 DefectDetection/IMVSMarkInspModuVA）。
///
/// 端口来自 modules/DefectDetection/IMVSMarkInspModuVA/IMVSMarkInspModuVA.xml:29-204：
/// 输入 InputImage / InputMask / InputROI / Position Correction Info / Inherit Run Point/Angle/ScaleX/Y /
/// InputBlindPolygonString；输出与旧版一致，并增加 BlindPolygon / BlindPolygonString / OutputMask /
/// Output Position Correction Info。参数 41 项来自 IMVSMarkInspModuVAAlgorithm.xml。
/// </summary>
public class MarkInspVAModule : SevModule
{
	private const string ModelKey = "MarkInspModel";

	private const string ModelDataKey = "ModelData";

	public MarkInspVAModule(object param)
		: base(param, "IMVSMarkInspModuVA")
	{
	}

	/// <summary>
	/// 新建节点时写 RoiType 原厂默认二进制。
	/// 取证：原厂 IMVSMarkInspModuVA.dll 反编译仅编译入基类 CVmAlgModuleBase::ResetDefaultRoi，无本工具的 CxxxModu::ResetDefaultRoi 覆写符号（已证明无覆写）；
	/// 基类实现 VmAlgModuBase.cpp:3347-3365 / VmAlgModuBase.h:49-66 设 iRoiTypeIndex=IMVS_ROI_TYPE_IMAGE(1)，
	/// GenerateMultipleROIMsg :3109-3115 对 IMAGE 序列化为 2 字节 [1][0]（字节级印证 moduleframe-pseudocode/01648:19-33）。
	/// 屏蔽区（ExternRoiType）空默认头 [0][0]（0 = 无 ROI）：本工具参数页
	/// IMVSMarkInspModuVAAlgorithmTab.xml:32 的 ExternROITypeGroup 引入 ROISelecter_Extern 读该键，
	/// 键缺失即「屏蔽区」行黄框；照同族 BlobFindModule.cs:41-46 / MarkFindModule.cs:47-51 口径补。
	/// 仅键不存在时写，重开方案不覆盖用户已保存值。
	/// </summary>
	protected override void OnModuleCreated()
	{
		SetBinaryParamDefault("RoiType", new byte[] { 1, 0 });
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
		if (key.StartsWith("Set", StringComparison.Ordinal) || key == "GetInputImage")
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
			case "RoughModelTrain":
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
			default:
				break;
		}
	}

	public override void ExecuteModule()
	{
		ImageData image = ReadInputImage();
		EnsureGray8(image, "VA 字符缺陷检测");
		MarkInspGrayImage gray = MarkInspImage.FromBuffer(image.Width, image.Height, image.ImageBuffer);
		MarkInspRect roi = ReadInputRoi(image.Width, image.Height);
		MarkInspGrayImage mask = ReadInputMask();
		List<(float[] Xs, float[] Ys)> blindAreas = ReadBlindAreas();
		List<(int X, int Y, int Width, int Height)> blindRects = ToRects(blindAreas, roi);
		MarkInspGrayImage croppedMask = mask == null ? null : CropMask(mask, roi);
		MarkInspModel model = ReadModel();
		MarkInspVAOptions options = ReadOptions();
		StoreInputImage(image);
		StoreReferenceImage(model);
		Stopwatch stopwatch = Stopwatch.StartNew();
		MarkInspResult result = MarkInspVAAlgorithm.Run(gray, roi, model, options, croppedMask, blindRects);
		stopwatch.Stop();
		PublishResult(result, image, stopwatch.Elapsed.TotalMilliseconds);
		PublishBlindAreas(blindAreas);
		PublishOutputMask(image, roi, mask, blindAreas);
		PublishFixture();
	}

	/// <summary>输入格式校验：VA 字符缺陷检测只接受 MONO8；其它格式显式拒绝。</summary>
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
			"VA 字符缺陷检测缺少输入端口 InputImage（检查 IMVSMarkInspModuVA.xml 声明）");
		SevIO leaf = port.Children["InImage"] ?? throw new InvalidOperationException(
			"VA 字符缺陷检测缺少输入端口 InputImage/InImage（检查 IMVSMarkInspModuVA.xml 声明）");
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
					$"VA 字符缺陷检测未取到输入图像（InputImage.InImage）：缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，尺寸={width}x{height}");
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
			$"VA 字符缺陷检测未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
	}

	private MarkInspGrayImage ReadInputMask()
	{
		SevIO leaf = Inputs["InputMask"]?.Children["InMask"];
		if (leaf == null || leaf.RelateIO == null)
		{
			return null;
		}
		object raw = leaf.GetValue(ExecuteCount, 0);
		if (raw is ImageData image && image.ImageBuffer != null)
		{
			if (image.PixelFormat != System.Windows.Media.PixelFormats.Gray8)
			{
				throw new NotSupportedException($"VA 字符缺陷检测输入掩膜仅支持 MONO8，实际={image.PixelFormat}");
			}
			return MarkInspImage.FromBuffer(image.Width, image.Height, image.ImageBuffer);
		}
		if (raw is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data chunk)
		{
			byte[] buffer = chunk.GetData();
			int width = ReadLeafInt("InputMask", "InMaskWidth");
			int height = ReadLeafInt("InputMask", "InMaskHeight");
			int pixelFormat = ReadLeafInt("InputMask", "InMaskPixelFormat");
			if (buffer == null || buffer.Length == 0 || width <= 0 || height <= 0)
			{
				throw new InvalidOperationException("VA 字符缺陷检测掩膜输入已连接但数据不全");
			}
			ImageData mask = new ImageData
			{
				ImageBuffer = buffer,
				Size = buffer.Length,
				Width = width,
				Height = height,
				PixelFormat = ImageData.GetPixelFormatByProtocol((uint)pixelFormat),
				DetailedPixelFormat = (uint)pixelFormat
			};
			if (mask.PixelFormat != System.Windows.Media.PixelFormats.Gray8)
			{
				throw new NotSupportedException($"VA 字符缺陷检测输入掩膜仅支持 MONO8，实际={mask.PixelFormat}");
			}
			return MarkInspImage.FromBuffer(width, height, buffer);
		}
		throw new InvalidOperationException("VA 字符缺陷检测掩膜输入已连接但本次执行无图像");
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

	private List<(float[] Xs, float[] Ys)> ReadBlindAreas()
	{
		List<(float[] Xs, float[] Ys)> areas = new List<(float[] Xs, float[] Ys)>();
		SevIO port = Inputs["InputBlindPolygonString"];
		if (port?.RelateIO == null)
		{
			return areas;
		}
		int count = port.GetCurValueCount();
		if (count == 0)
		{
			if (port.GetValue(ExecuteCount, 0) is string single && !string.IsNullOrWhiteSpace(single))
			{
				areas.Add(ParseBlindArea(single));
			}
			return areas;
		}
		if (count > 64)
		{
			throw new InvalidOperationException($"VA 字符缺陷检测上游屏蔽区数量 {count} 超过原厂上限 64");
		}
		for (int i = 0; i < count; i++)
		{
			if (port.GetValue(ExecuteCount, i) is string text && !string.IsNullOrWhiteSpace(text))
			{
				areas.Add(ParseBlindArea(text));
			}
		}
		return areas;
	}

	private static (float[] Xs, float[] Ys) ParseBlindArea(string text)
	{
		string[] tokens = text.Split(',');
		if (tokens.Length % 2 != 0)
		{
			throw new InvalidOperationException($"VA 字符缺陷检测上游屏蔽区坐标不成对：{text}");
		}
		int points = tokens.Length / 2;
		if (points < 3 || points > 32)
		{
			throw new InvalidOperationException($"VA 字符缺陷检测上游屏蔽区点数 {points} 不在 3..32：{text}");
		}
		float[] xs = new float[points];
		float[] ys = new float[points];
		for (int i = 0; i < points; i++)
		{
			if (!float.TryParse(tokens[i * 2].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out xs[i])
				|| !float.TryParse(tokens[i * 2 + 1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out ys[i]))
			{
				throw new InvalidOperationException($"VA 字符缺陷检测上游屏蔽区坐标无法解析：{text}");
			}
		}
		return (xs, ys);
	}

	private static List<(int X, int Y, int Width, int Height)> ToRects(List<(float[] Xs, float[] Ys)> areas, MarkInspRect roi)
	{
		List<(int X, int Y, int Width, int Height)> rects = new List<(int X, int Y, int Width, int Height)>();
		foreach ((float[] xs, float[] ys) in areas)
		{
			float minX = xs.Min();
			float maxX = xs.Max();
			float minY = ys.Min();
			float maxY = ys.Max();
			rects.Add(((int)Math.Round(minX - roi.X), (int)Math.Round(minY - roi.Y),
				Math.Max(1, (int)Math.Round(maxX - minX)), Math.Max(1, (int)Math.Round(maxY - minY))));
		}
		return rects;
	}

	private static MarkInspGrayImage CropMask(MarkInspGrayImage mask, MarkInspRect roi)
	{
		MarkInspRect actual = MarkInspImage.CropRect(mask, roi);
		return MarkInspImage.Crop(mask, actual);
	}

	private MarkInspVAOptions ReadOptions()
	{
		return new MarkInspVAOptions
		{
			MinCharArea = ReadInt("MinCharArea", 10),
			MinCharWidth = ReadInt("MinCharWidth", 10),
			BinarizeScale = ReadDouble("BinarizeScale", 0.4),
			BinarizeWinSize = ReadInt("BinarizeWinSize", 15),
			HardThreshold = ReadInt("HardThreshold", 128),
			TextPolarity = ReadInt("TextPolarity", 0),
			SegmentMode = ReadInt("SegmentMode", 0),
			PyramidScaleFlag = ReadInt("PyramidScaleFlag", 1),
			PyramidScaleFine = ReadInt("PyramidScaleFine", 1),
			PyramidScaleRough = ReadInt("PyramidScaleRough", 3),
			EdgeThresholdFlag = ReadInt("EdgeThresholdFlag", 1),
			EdgeThreshold = ReadInt("EdgeThreshold", 20),
			FlawType = ReadInt("FlawType", 3),
			BrightThreshold = ReadInt("BrightThreshold", 20),
			DarkThreshold = ReadInt("DarkThreshold", 20),
			BrightVarScale = ReadDouble("BrightVarScale", 0.1),
			DarkVarScale = ReadDouble("DarkVarScale", 0.1),
			EdgeTolerance = ReadDouble("EdgeTolerance", 0),
			BlobMinArea = ReadDouble("BlobMinArea", 12),
			ExactMatchMinScore = ReadDouble("ExactMatchMinScore", 0.5),
			ExactMatchAngleStart = ReadDouble("ExactMatchAngleStart", -180),
			ExactMatchAngleEnd = ReadDouble("ExactMatchAngleEnd", 180),
			ExactMatchScaleXStart = ReadDouble("ExactMatchScaleXStart", 1),
			ExactMatchScaleXEnd = ReadDouble("ExactMatchScaleXEnd", 1),
			ExactMatchScaleYStart = ReadDouble("ExactMatchScaleYStart", 1),
			ExactMatchScaleYEnd = ReadDouble("ExactMatchScaleYEnd", 1),
			ExactMatchMatchThresholdFlag = ReadInt("ExactMatchMatchThresholdFlag", 0),
			ExactMatchMatchThresholdHigh = ReadDouble("ExactMatchMatchThresholdHigh", 30),
			ExactMatchCorrectFlag = ReadBool("ExactMatchCorrectFlag", true),
			ExactMatchToleranceX = ReadDouble("ExactMatchToleranceX", 1.2),
			ExactMatchToleranceY = ReadDouble("ExactMatchToleranceY", 1.2),
			RoughMatchMinScore = ReadDouble("RoughMatchMinScore", 0.4),
			RoughMatchPolarity = ReadInt("RoughMatchPolarity", 1),
			RoughMatchAngleStart = ReadDouble("RoughMatchAngleStart", -180),
			RoughMatchAngleEnd = ReadDouble("RoughMatchAngleEnd", 180),
			RoughMatchScaleXStart = ReadDouble("RoughMatchScaleXStart", 1),
			RoughMatchScaleXEnd = ReadDouble("RoughMatchScaleXEnd", 1),
			RoughMatchScaleYStart = ReadDouble("RoughMatchScaleYStart", 1),
			RoughMatchScaleYEnd = ReadDouble("RoughMatchScaleYEnd", 1),
			RoughMatchMatchThresholdFlag = ReadInt("RoughMatchMatchThresholdFlag", 0),
			RoughMatchMatchThresholdHigh = ReadDouble("RoughMatchMatchThresholdHigh", 40)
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
			return MarkInspModel.Deserialize(data, MarkInspKind.VA);
		}
		throw new InvalidOperationException(
			"VA 字符缺陷检测没有模型：请先在训练页创建字符模型（IMVSMarkInspModuVA 的 TrainCurImage / CharExtract / ExactMatchTrain 未产生模型）");
	}

	private void TrainAndStoreModel()
	{
		if (!TryGetBinaryParam("SetTrainImage", out byte[] imageBytes) || imageBytes == null || imageBytes.Length < 8)
		{
			throw new InvalidOperationException("VA 字符缺陷检测训练失败：SetTrainImage 为空（训练页未下发训练图）");
		}
		int width = BitConverter.ToInt32(imageBytes, 0);
		int height = BitConverter.ToInt32(imageBytes, 4);
		if (width <= 0 || height <= 0 || imageBytes.Length < 8 + width * height)
		{
			throw new InvalidOperationException($"VA 字符缺陷检测训练失败：训练图尺寸/缓冲非法 {width}x{height}/{imageBytes.Length}");
		}
		byte[] pixels = new byte[width * height];
		Array.Copy(imageBytes, 8, pixels, 0, pixels.Length);
		MarkInspGrayImage image = new MarkInspGrayImage(width, height, pixels);
		MarkInspRect roi = ReadTrainRoi(image);
		MarkInspModel model = MarkInspVATrainer.Build(image, roi, ReadOptions(), null, null);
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
			throw new InvalidOperationException("VA 字符缺陷检测导出模型失败：SaveModelData 路径为空");
		}
		if (!TryGetBinaryParam(ModelKey, out byte[] data) || data == null || data.Length == 0)
		{
			throw new InvalidOperationException("VA 字符缺陷检测导出模型失败：当前没有模型");
		}
		File.WriteAllBytes(path, data);
	}

	private void LoadModelFromFile()
	{
		if (!TryGetParam("LoadModelData", out string path) || string.IsNullOrWhiteSpace(path))
		{
			throw new InvalidOperationException("VA 字符缺陷检测导入模型失败：LoadModelData 路径为空");
		}
		byte[] data = File.ReadAllBytes(path);
		MarkInspModel model = MarkInspModel.Deserialize(data, MarkInspKind.VA);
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
		ImageData output = new ImageData
		{
			ImageBuffer = result.FlawImage ?? Array.Empty<byte>(),
			Size = result.FlawImage?.Length ?? 0,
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

	private void PublishBlindAreas(List<(float[] Xs, float[] Ys)> areas)
	{
		SevIO polygon = RequireOutputPort("BlindPolygon");
		SevIO strings = RequireOutputPort("BlindPolygonString");
		object[] pointNums = new object[areas.Count];
		object[] xsByPolygon = new object[areas.Count];
		object[] ysByPolygon = new object[areas.Count];
		object[] texts = new object[areas.Count];
		for (int i = 0; i < areas.Count; i++)
		{
			(float[] xs, float[] ys) = areas[i];
			pointNums[i] = xs.Length;
			xsByPolygon[i] = xs;
			ysByPolygon[i] = ys;
			texts[i] = string.Join(",", xs.Select((x, index) => x.ToString("0.###", CultureInfo.InvariantCulture) + "," + ys[index].ToString("0.###", CultureInfo.InvariantCulture)));
		}
		PublishOutputValue(polygon.Children["BlindPolygonPointNum"], pointNums);
		PublishOutputValue(polygon.Children["BlindPolygonPoints"].Children["BlindPolygonPointsX"], xsByPolygon);
		PublishOutputValue(polygon.Children["BlindPolygonPoints"].Children["BlindPolygonPointsY"], ysByPolygon);
		PublishOutputValue(strings, texts);
	}

	private void PublishOutputMask(ImageData image, MarkInspRect roi, MarkInspGrayImage mask, List<(float[] Xs, float[] Ys)> areas)
	{
		SevIO port = RequireOutputPort("OutputMask");
		int width = Math.Max(1, (int)Math.Round(roi.Width));
		int height = Math.Max(1, (int)Math.Round(roi.Height));
		byte[] pixels;
		if (mask != null && mask.Width == width && mask.Height == height)
		{
			pixels = mask.Pixels.ToArray();
		}
		else
		{
			pixels = Enumerable.Repeat((byte)255, width * height).ToArray();
			for (int y = 0; y < height; y++)
			{
				for (int x = 0; x < width; x++)
				{
					double gx = roi.X + x;
					double gy = roi.Y + y;
					foreach ((float[] xs, float[] ys) in areas)
					{
						if (PointInPolygon(gx, gy, xs, ys))
						{
							pixels[y * width + x] = 0;
						}
					}
				}
			}
		}
		ImageData output = new ImageData
		{
			ImageBuffer = pixels,
			Size = pixels.Length,
			Width = width,
			Height = height,
			PixelFormat = System.Windows.Media.PixelFormats.Gray8,
			DetailedPixelFormat = 17301505u
		};
		PublishOutputValue(port.Children["OutMask"], new object[] { output });
		PublishOutputValue(port.Children["OutMaskWidth"], new object[] { width });
		PublishOutputValue(port.Children["OutMaskHeight"], new object[] { height });
		PublishOutputValue(port.Children["OutMaskPixelFormat"], new object[] { (int)output.DetailedPixelFormat });
	}

	private static bool PointInPolygon(double x, double y, float[] xs, float[] ys)
	{
		bool inside = false;
		for (int i = 0, j = xs.Length - 1; i < xs.Length; j = i++)
		{
			if ((ys[i] > y) != (ys[j] > y)
				&& x < (xs[j] - xs[i]) * (y - ys[i]) / (ys[j] - ys[i]) + xs[i])
			{
				inside = !inside;
			}
		}
		return inside;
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

	private SevIO RequireOutputPort(string name)
	{
		return Outputs[name] ?? throw new InvalidOperationException($"VA 字符缺陷检测缺少输出端口 {name}（检查 IMVSMarkInspModuVA.xml 声明）");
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
			throw new ArgumentException($"VA 字符缺陷检测模型快照必须是字节数组，实际 {model.GetType().Name}", nameof(model));
		}
		MarkInspModel parsed = MarkInspModel.Deserialize(data, MarkInspKind.VA);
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
				throw new InvalidOperationException($"VA 字符缺陷检测导入模型失败：文件不存在 {path}");
			}
			ImportModel(File.ReadAllBytes(path));
			return true;
		}
		throw new NotSupportedException($"VA 字符缺陷检测不支持模型导入类型 {dataType}");
	}
}
