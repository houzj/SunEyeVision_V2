using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.MarkFind;

/// <summary>
/// 图形定位模块（原厂 Location/IMVSMarkFindModu，查找固定形状 Mark 点；≠ DefectDetection/IMVSMarkInspModu）。
///
/// 端口来自 modules/Location/IMVSMarkFindModu/IMVSMarkFindModu.xml（逐字复制）：
///   输入 InputImage/InImage(+宽/高/格式)、InputROI、InputMask、Position Correction Info、InputBlindPolygonString；
///   输出 ModuRunTime、ModuStatus、MatchStatus[]、LineStatus[]、MatchNum、MatchRect[]、Match Point[]、
///        OutputLine[]、LineAngle[]、MatchScaleX/Y[]、MatchScore[]、ROI、MatchOutline、BlindPolygon、
///        BlindPolygonString、OutputMask、Output Position Correction Info。
/// 参数来自 IMVSMarkFindModuAlgorithm.xml（47 项）+ AlgorithmTab.xml，运行期从 <c>Params</c> 逐字按键读取。
/// 模板（原厂 ImportModelData :585）经二进制参数承载，随 GetModel/ImportModel 持久化（IsContainsModel=true）。
/// 采图层不自研：图像由 MVS 适配层经 InputImage 端口喂入。
/// </summary>
public class MarkFindModule : SevModule
{
	private const string ModelKey = "MarkFindPattern";

	public MarkFindModule(object param)
		: base(param, "IMVSMarkFindModu")
	{
	}

	/// <summary>
	/// 新建节点时写 RoiType 原厂默认二进制。
	/// 取证：原厂 IMVSMarkFindModu.dll 反编译仅编译入基类 CVmAlgModuleBase::ResetDefaultRoi，无本工具的 CxxxModu::ResetDefaultRoi 覆写符号（已证明无覆写）；
	/// 基类实现 VmAlgModuBase.cpp:3347-3365 / VmAlgModuBase.h:49-66 设 iRoiTypeIndex=IMVS_ROI_TYPE_IMAGE(1)，
	/// GenerateMultipleROIMsg :3109-3115 对 IMAGE 序列化为 2 字节 [1][0]（字节级印证 moduleframe-pseudocode/01648:19-33）。
	/// 仅键不存在时写，重开方案不覆盖用户已保存值。
	/// </summary>
	protected override void OnModuleCreated()
	{
		SetBinaryParamDefault("RoiType", new byte[] { 1, 0 });
		// 屏蔽区（ExternRoiType）空默认值：照同族 IMVSBlobFindModu 的 OnModuleCreated 写法
		// （BlobFindModule.cs:41-46），本类 EnsureEmptyExternRoi（MarkFindParam.cs:30-37）写空条目头 [0][0]，
		// 与 GeometryCreateParam.WriteEmptyRoi / 颜色抽取屏蔽区默认同源。仅键不存在时写。
		MarkFindParam toolParam = new MarkFindParam(ID);
		if (!HasBinaryParam("ExternRoiType"))
		{
			toolParam.EnsureEmptyExternRoi();
		}
	}

	public override bool IsContainsModel => true;

	protected override void OnParamChanged(string key, string value)
	{
		HandleCommand(key);
	}

	protected override void OnBinaryParamChanged(string key)
	{
		if (key == "SetTrainImage" || key == "SetMaskImage" || key == "SetInputImage")
		{
			return;
		}
		HandleCommand(key);
	}

	private void HandleCommand(string key)
	{
		switch (key)
		{
			case "Train":
			case "TrainCurImage":
			case "TrainPattern":
				TrainPattern();
				break;
			case "DeleteModel":
			case "DeletePattern":
			case "DeleteMarkFindModel":
				RemoveParam(ModelKey);
				SetParamValue("ModelExist", "False");
				break;
			case "ImportPattern":
			case "LoadModelData":
				LoadPatternFromFile();
				break;
			case "SaveModelData":
				SavePatternToFile();
				break;
			default:
				break;
		}
	}

	public override void ExecuteModule()
	{
		ImageData image = ReadInputImage();
		MarkFindOptions options = ReadOptions();
		MarkFindPattern pattern = ReadPattern();
		ReadRoi((uint)image.Width, (uint)image.Height, out double roiX, out double roiY, out double roiWidth, out double roiHeight);

		long started = Stopwatch.GetTimestamp();
		MarkFindResult result = MarkFindAlgorithm.Run(image, pattern, options, roiX, roiY, roiWidth, roiHeight);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;
		PublishResult(result, runTime);
		PublishFixture();
	}

	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"] ?? throw new InvalidOperationException(
			"图形定位缺少输入端口 InputImage（检查 IMVSMarkFindModu.xml 声明）");
		SevIO leaf = port.Children["InImage"] ?? throw new InvalidOperationException(
			"图形定位缺少输入端口 InputImage/InImage（检查 IMVSMarkFindModu.xml 声明）");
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
					$"图形定位未取到输入图像（InputImage.InImage）：缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，尺寸={width}x{height}");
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
			$"图形定位未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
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

	private void ReadRoi(uint imageWidth, uint imageHeight, out double x, out double y, out double width, out double height)
	{
		bool connected = Inputs["roicenterx"]?.RelateIO != null || Inputs["roiwidth"]?.RelateIO != null
			|| Inputs["roiheight"]?.RelateIO != null;
		if (!connected)
		{
			x = 0; y = 0; width = imageWidth; height = imageHeight;
			return;
		}
		double w = ReadInputDouble("roiwidth", 0);
		double h = ReadInputDouble("roiheight", 0);
		if (!(w > 0) || !(h > 0))
		{
			x = 0; y = 0; width = imageWidth; height = imageHeight;
			return;
		}
		double cx = ReadInputDouble("roicenterx", w / 2d);
		double cy = ReadInputDouble("roicentery", h / 2d);
		x = cx - w / 2d; y = cy - h / 2d; width = w; height = h;
	}

	private MarkFindOptions ReadOptions()
	{
		return new MarkFindOptions
		{
			MinScore = ReadDouble("MinScore", 0.5),
			MaxMatchNum = ReadInt("MaxMatchNum", 1),
			Polarity = (PolarityEnum)ReadInt("Polarity", 1),
			AngleStart = ReadInt("AngleStart", -45),
			AngleEnd = ReadInt("AngleEnd", 45),
			ScaleStart = ReadDouble("ScaleStart", 1),
			ScaleEnd = ReadDouble("ScaleEnd", 1),
			ScaleXStart = ReadDouble("ScaleXStart", 1),
			ScaleXEnd = ReadDouble("ScaleXEnd", 1),
			ScaleYStart = ReadDouble("ScaleYStart", 1),
			ScaleYEnd = ReadDouble("ScaleYEnd", 1),
			MarkLocationType = (MarkLocationTypeEnum)ReadInt("MarkLocationType", 0),
			MaxOverlap = ReadInt("MaxOverlap", 80),
			SortType = (SortTypeEnum)ReadInt("SortType", 2),
			MatchThresholdFlag = (MatchThresholdFlagEnum)ReadInt("MatchThresholdFlag", 0),
			MatchThresholdHigh = ReadInt("MatchThresholdHigh", 40),
			SpotterFlag = ReadBool("SpotterFlag", false),
			MatchExtentRate = ReadInt("MatchExtentRate", 0),
			TimeOut = ReadInt("TimeOut", 0),
			OutLineEnable = ReadBool("OutLineEnable", true),
			NumLimitEnable = ReadBool("NumLimitEnable", false),
			NumLimitLow = ReadInt("NumLimitLow", 0),
			NumLimitHigh = ReadInt("NumLimitHigh", 99999),
			AngleLimitEnable = ReadBool("AngleLimitEnable", false),
			AngleLimitLow = ReadDouble("AngleLimitLow", -180),
			AngleLimitHigh = ReadDouble("AngleLimitHigh", 180),
			ScaleXLimitEnable = ReadBool("ScaleXLimitEnable", false),
			ScaleXLimitLow = ReadDouble("ScaleXLimitLow", 0.1),
			ScaleXLimitHigh = ReadDouble("ScaleXLimitHigh", 10),
			ScaleYLimitEnable = ReadBool("ScaleYLimitEnable", false),
			ScaleYLimitLow = ReadDouble("ScaleYLimitLow", 0.1),
			ScaleYLimitHigh = ReadDouble("ScaleYLimitHigh", 10),
			ScoreLimitEnable = ReadBool("ScoreLimitEnable", false),
			ScoreLimitLow = ReadDouble("ScoreLimitLow", 0),
			ScoreLimitHigh = ReadDouble("ScoreLimitHigh", 1),
			MatchPointXLimitEnable = ReadBool("MatchPointXLimitEnable", false),
			MatchPointXLimitLow = ReadDouble("MatchPointXLimitLow", -99999),
			MatchPointXLimitHigh = ReadDouble("MatchPointXLimitHigh", 99999),
			MatchPointYLimitEnable = ReadBool("MatchPointYLimitEnable", false),
			MatchPointYLimitLow = ReadDouble("MatchPointYLimitLow", -99999),
			MatchPointYLimitHigh = ReadDouble("MatchPointYLimitHigh", 99999),
			BoxPointXLimitEnable = ReadBool("BoxPointXLimitEnable", false),
			BoxPointXLimitLow = ReadDouble("BoxPointXLimitLow", -99999),
			BoxPointXLimitHigh = ReadDouble("BoxPointXLimitHigh", 99999),
			BoxPointYLimitEnable = ReadBool("BoxPointYLimitEnable", false),
			BoxPointYLimitLow = ReadDouble("BoxPointYLimitLow", -99999),
			BoxPointYLimitHigh = ReadDouble("BoxPointYLimitHigh", 99999)
		};
	}

	private int ReadInt(string key, int fallback)
	{
		return TryGetParam(key, out string text) && int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
			? value : fallback;
	}

	private double ReadDouble(string key, double fallback)
	{
		return TryGetParam(key, out string text) && double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
			? value : fallback;
	}

	private bool ReadBool(string key, bool fallback)
	{
		return TryGetParam(key, out string text) && bool.TryParse(text, out bool value) ? value : fallback;
	}

	private MarkFindPattern ReadPattern()
	{
		if (TryGetBinaryParam(ModelKey, out byte[] data) && data != null && data.Length > 0)
		{
			return MarkFindPattern.Deserialize(data);
		}
		throw new InvalidOperationException("图形定位没有模板：请先在训练页生成图形定位模板（原厂 Train/ImportModelData，MarkFindCpp.h:362/585）");
	}

	private void TrainPattern()
	{
		if (!TryGetBinaryParam("SetTrainImage", out byte[] imageBytes) || imageBytes == null || imageBytes.Length < 8)
		{
			throw new InvalidOperationException("图形定位训练失败：SetTrainImage 为空（训练页未下发训练图）");
		}
		int width = BitConverter.ToInt32(imageBytes, 0);
		int height = BitConverter.ToInt32(imageBytes, 4);
		if (width <= 0 || height <= 0 || imageBytes.Length < 8 + width * height)
		{
			throw new InvalidOperationException($"图形定位训练失败：训练图尺寸/缓冲非法 {width}x{height}/{imageBytes.Length}");
		}
		byte[] pixels = new byte[width * height];
		Array.Copy(imageBytes, 8, pixels, 0, pixels.Length);
		PolarityEnum polarity = (PolarityEnum)ReadInt("Polarity", 1);
		MarkFindPattern pattern = MarkFindAlgorithm.Train(new ImageData
		{
			ImageBuffer = pixels,
			Size = pixels.Length,
			Width = width,
			Height = height,
			PixelFormat = System.Windows.Media.PixelFormats.Gray8,
			DetailedPixelFormat = MarkFindAlgorithm.Mono8PixelFormat
		}, polarity);
		byte[] container = pattern.Serialize();
		SetBinaryParamValue(ModelKey, container);
		SetParamValue("ModelExist", "True");
	}

	private void SavePatternToFile()
	{
		if (!TryGetParam("SaveModelData", out string path) || string.IsNullOrWhiteSpace(path))
		{
			throw new InvalidOperationException("图形定位导出模板失败：SaveModelData 路径为空");
		}
		if (!TryGetBinaryParam(ModelKey, out byte[] data) || data == null || data.Length == 0)
		{
			throw new InvalidOperationException("图形定位导出模板失败：当前没有模板");
		}
		File.WriteAllBytes(path, data);
	}

	private void LoadPatternFromFile()
	{
		if (!TryGetParam("LoadModelData", out string path) || string.IsNullOrWhiteSpace(path) || !File.Exists(path))
		{
			throw new InvalidOperationException("图形定位导入模板失败：LoadModelData 路径为空或文件不存在");
		}
		MarkFindPattern pattern = MarkFindPattern.Deserialize(File.ReadAllBytes(path));
		SetBinaryParamValue(ModelKey, pattern.Serialize());
		SetParamValue("ModelExist", "True");
	}

	private void PublishResult(MarkFindResult result, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		PublishOutputValue(RequireOutput("ModuStatus"), new object[] { result.ModuStatus });
		ReportedResultOk = result.ModuStatus == 1;
		PublishOutputValue(RequireOutput("MatchNum"), new object[] { result.MatchNum });

		int n = result.Matches.Count;
		PublishOutputValue(RequireOutput("MatchStatus"), result.Matches.Select(m => (object)m.Status).ToArray());
		PublishOutputValue(RequireOutput("LineStatus"), result.Matches.Select(m => (object)m.Status).ToArray());
		PublishOutputValue(RequireOutput("MatchScore"), result.Matches.Select(m => (object)m.Score).ToArray());
		PublishOutputValue(RequireOutput("MatchScaleX"), result.Matches.Select(m => (object)m.ScaleX).ToArray());
		PublishOutputValue(RequireOutput("MatchScaleY"), result.Matches.Select(m => (object)m.ScaleY).ToArray());
		PublishOutputValue(RequireOutput("LineAngle"), result.Matches.Select(m => (object)m.LineAngle).ToArray());

		SevIO matchRect = RequireOutput("MatchRect");
		PublishOutputValue(matchRect.Children["MatchRectCenter"].Children["MatchBoxCenterX"], result.Matches.Select(m => (object)m.CenterX).ToArray());
		PublishOutputValue(matchRect.Children["MatchRectCenter"].Children["MatchBoxCenterY"], result.Matches.Select(m => (object)m.CenterY).ToArray());
		PublishOutputValue(matchRect.Children["MatchBoxWidth"], result.Matches.Select(m => (object)m.Width).ToArray());
		PublishOutputValue(matchRect.Children["MatchBoxHeight"], result.Matches.Select(m => (object)m.Height).ToArray());
		PublishOutputValue(matchRect.Children["MatchBoxAngle"], result.Matches.Select(m => (object)m.Angle).ToArray());

		SevIO point = RequireOutput("Match Point");
		PublishOutputValue(point.Children["MatchPointX"], result.Matches.Select(m => (object)m.MatchPointX).ToArray());
		PublishOutputValue(point.Children["MatchPointY"], result.Matches.Select(m => (object)m.MatchPointY).ToArray());

		SevIO line = RequireOutput("OutputLine");
		PublishOutputValue(line.Children["LineStartPoint"].Children["LineStartPointX"], result.Matches.Select(m => (object)m.LineStartX).ToArray());
		PublishOutputValue(line.Children["LineStartPoint"].Children["LineStartPointY"], result.Matches.Select(m => (object)m.LineStartY).ToArray());
		PublishOutputValue(line.Children["LineEndPoint"].Children["LineEndPointX"], result.Matches.Select(m => (object)m.LineEndX).ToArray());
		PublishOutputValue(line.Children["LineEndPoint"].Children["LineEndPointY"], result.Matches.Select(m => (object)m.LineEndY).ToArray());

		SevIO roi = RequireOutput("ROI");
		PublishOutputValue(roi.Children["DetectRectCenterPoint"].Children["DetectCenterX"], new object[] { result.RoiCenterX });
		PublishOutputValue(roi.Children["DetectRectCenterPoint"].Children["DetectCenterY"], new object[] { result.RoiCenterY });
		PublishOutputValue(roi.Children["DetectWidth"], new object[] { result.RoiWidth });
		PublishOutputValue(roi.Children["DetectHeight"], new object[] { result.RoiHeight });
		PublishOutputValue(roi.Children["DetectAngle"], new object[] { result.RoiAngle });

		PublishOutputValue(RequireOutput("MatchOutline"), Array.Empty<object>());
		PublishOutputValue(RequireOutput("MatchOutlineNum"), new object[] { 0 });
		PublishOutputValue(RequireOutput("BlindPolygonString"), Array.Empty<object>());
		PublishOptionalImageOutput("OutputMask", "OutMask", "OutMaskWidth", "OutMaskHeight", "OutMaskPixelFormat");
		_ = n;
	}

	private void PublishOptionalImageOutput(string port, string img, string w, string h, string f)
	{
		SevIO mask = Outputs[port];
		if (mask == null)
		{
			return;
		}
		PublishOutputValue(mask.Children[img], Array.Empty<object>());
		PublishOutputValue(mask.Children[w], Array.Empty<object>());
		PublishOutputValue(mask.Children[h], Array.Empty<object>());
		PublishOutputValue(mask.Children[f], Array.Empty<object>());
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"图形定位缺少输出端口 {portName}（检查 IMVSMarkFindModu.xml 声明）");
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
			SetParamValue("ModelExist", "False");
			return;
		}
		if (model is not byte[] data)
		{
			throw new ArgumentException($"图形定位模板必须是字节数组，实际 {model.GetType().Name}", nameof(model));
		}
		MarkFindPattern pattern = MarkFindPattern.Deserialize(data);
		SetBinaryParamValue(ModelKey, pattern.Serialize());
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
			string path = System.Text.Encoding.UTF8.GetString(data ?? Array.Empty<byte>()).Trim();
			if (!File.Exists(path))
			{
				throw new InvalidOperationException($"图形定位导入模板失败：文件不存在 {path}");
			}
			ImportModel(File.ReadAllBytes(path));
			return true;
		}
		throw new NotSupportedException($"图形定位不支持模型导入类型 {dataType}");
	}
}
