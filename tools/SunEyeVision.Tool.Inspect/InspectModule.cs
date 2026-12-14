using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using SunEyeVision.Core;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.Inspect;

/// <summary>
/// 缺陷检测 / 模板比对模块（原厂 DefectDetection/IMVSInspectModu，程序集名 IMVSInspectModuCs）。
///
/// 端口（IMVSInspectModu.xml）：输入 InputImage / InputROI(ROIBOX) / InputMask(:29-60)；
/// 输出 ModuRunTime / ModuStatus / InspectStatus / InspectLabel / InspectScore / DetectRoiNum /
/// InspROI(ROIBOX) / DefectBox(ROIBOX) / MatchStatus / MatchRect(ROIBOX)(:62-112)。
/// Display.xml:59-76 用 <c>InspRoiNum</c> 做条数映射，但端口只声明 <c>DetectRoiNum</c> —— 原厂冗余，
/// 本方**不**补幽灵端口，条数统一走 DetectRoiNum。
///
/// 模型：本方容器 <see cref="InspectModel"/>（SEVEINS01），训练面板写原厂键
/// <c>AddInspModelData</c>（本方化为训练图列表 SEVEITR1）/ <c>SetROIData</c> /
/// <c>AddMatchModelData</c> / <c>SetFixPoint</c>，模块在 <see cref="OnBinaryParamChanged"/> 接住后建模型；
/// 与原厂二进制不通（原厂检测模型格式未公开，见 <see cref="InspectModel"/> 注释）。
/// </summary>
public class InspectModule : SevModule
{
	private const string ModelContainerKey = "InspectModel";

	private const string ModelExistKey = "ModelExist";

	private const string TrainImagesKey = "AddInspModelData";

	private const string TrainRoiKey = "SetROIData";

	/// <summary>MVBI_BOX_F 的字节数（5×float=20），与原厂 ModuleDefine.RECT_ROI_SIZE 同口径。</summary>
	private const int RoiBoxSize = 20;

	private const string MatchModelKey = "AddMatchModelData";

	private const string FixPointKey = "SetFixPoint";

	private const string ClearModelKey = "ClearModelData";

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public InspectModule(object param)
		: base(param, "IMVSInspectModu")
	{
	}

	/// <summary>
	/// 新建节点时写 RoiType 原厂默认二进制。
	/// 取证：原厂 IMVSInspectModu.dll 反编译仅编译入基类 CVmAlgModuleBase::ResetDefaultRoi，无本工具的 CxxxModu::ResetDefaultRoi 覆写符号（已证明无覆写）；
	/// 基类实现 VmAlgModuBase.cpp:3347-3365 / VmAlgModuBase.h:49-66 设 iRoiTypeIndex=IMVS_ROI_TYPE_IMAGE(1)，
	/// GenerateMultipleROIMsg :3109-3115 对 IMAGE 序列化为 2 字节 [1][0]（字节级印证 moduleframe-pseudocode/01648:19-33）。
	/// 仅键不存在时写，重开方案不覆盖用户已保存值。
	/// </summary>
	protected override void OnModuleCreated()
	{
		SetBinaryParamDefault("BGNoiseRestrainRegion", new byte[] { 1, 0 });
	}

	/// <summary>原件带模型（IMVSInspectModuCs.xml:35-44 的 IsContainsModel / ImportModelData）。</summary>
	public override bool IsContainsModel => true;

	protected override void OnBinaryParamChanged(string key)
	{
		if (key == ClearModelKey)
		{
			ClearModel();
			return;
		}
		if (key == TrainImagesKey || key == TrainRoiKey || key == MatchModelKey || key == FixPointKey)
		{
			// 训练面板在建完模型后会一次性写齐这几个键；缺训练图时静默不建，
			// 由 ExecuteModule 的 ReadModel 给出「没有模型」的显式错误（保留逐键写入的中间态）。
			if (TryGetBinaryParam(TrainImagesKey, out byte[] images) && images != null && images.Length > 0)
			{
				BuildAndStoreModel();
			}
		}
	}

	public override void ExecuteModule()
	{
		ImageData image = ReadInputImage();
		InspectOptions options = ReadOptions();
		InspectModel model = ReadModel();
		InspectRect? inputRoi = TryReadInputRoi();
		byte[] mask = TryReadInputMask(out int maskWidth, out int maskHeight);

		InspectRunResult result = InspectAlgorithm.Run(image, model, options, inputRoi, mask, maskWidth, maskHeight);
		Publish(result);
		// 原厂「判 NG 但流程正常」：ModuStatus/InspectStatus 由模块自报，执行引擎只负责上报。
		ReportedResultOk = result.InspectStatus == 1;
	}

	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"]?.Children["InImage"] ?? Inputs["InImage"];
		object value = port?.GetValue(ExecuteCount, 0);
		if (value is not ImageData image || image.ImageBuffer == null)
		{
			throw new InvalidOperationException("缺陷检测未取到输入图像（InputImage.InImage）");
		}
		return image;
	}

	private InspectOptions ReadOptions()
	{
		return new InspectOptions
		{
			AutoBlockFlag = ReadInt("AutoBlockFlag", 1),
			BlockNum = ReadInt("BlockNum", 6),
			InspectScore = ReadDouble("InspectScore", 0.5),
			FeatureType = (InspectFeatureType)ReadInt("FeatureType", 2),
			MatchMinScore = ReadDouble("MatchMinScore", 0.5),
			MatchPolarity = ReadInt("MatchPolarity", 1),
			MatchAngleStart = ReadDouble("MatchAngleStart", -180),
			MatchAngleEnd = ReadDouble("MatchAngleEnd", 180),
			MatchScaleStart = ReadDouble("MatchScaleStart", 1),
			MatchScaleEnd = ReadDouble("MatchScaleEnd", 1),
			MatchThresholdFlag = ReadInt("MatchThresholdFlag", 0),
			MatchThreshold = ReadInt("MatchThreshold", 40),
			DownSampleRate = ReadInt("DownSampleRate", 100),
			RangeScaleType = ReadInt("RangeScaleType", 0),
			ScaleStart = ReadDouble("ScaleStart", 1),
			ScaleEnd = ReadDouble("ScaleEnd", 1),
			ScaleXStart = ReadDouble("ScaleXStart", 1),
			ScaleXEnd = ReadDouble("ScaleXEnd", 1),
			ScaleYStart = ReadDouble("ScaleYStart", 1),
			ScaleYEnd = ReadDouble("ScaleYEnd", 1),
			MatchExtentRate = ReadDouble("MatchExtentRate", 0),
			BGNoiseRestrainType = ReadInt("BGNoiseRestrainType", 0),
			RestrainThreshold = ReadDouble("RestrainThreshold", 0.01)
		};
	}

	private InspectRect? TryReadInputRoi()
	{
		double width = ReadInputDouble("roiwidth", 0);
		double height = ReadInputDouble("roiheight", 0);
		if (width <= 0 || height <= 0)
		{
			return null;
		}
		return new InspectRect(
			ReadInputDouble("roicenterx", 0),
			ReadInputDouble("roicentery", 0),
			width,
			height,
			ReadInputDouble("roiangle", 0));
	}

	private byte[] TryReadInputMask(out int width, out int height)
	{
		width = 0;
		height = 0;
		SevIO port = Inputs["InputMask"]?.Children["InMask"] ?? Inputs["InMask"];
		object value = port?.GetValue(ExecuteCount, 0);
		if (value is not ImageData image || image.ImageBuffer == null || image.ImageBuffer.Length == 0)
		{
			return null;
		}
		width = image.Width;
		height = image.Height;
		return image.ImageBuffer;
	}

	/// <summary>
	/// 读模型：优先本方容器；容器缺失时按当前训练键补建（训练页已建过模型但尚未落容器）。
	/// 两条路径都没有可执行数据时显式报错，不空跑成功。
	/// </summary>
	private InspectModel ReadModel()
	{
		if (TryGetBinaryParam(ModelContainerKey, out byte[] data) && data != null && data.Length > 0)
		{
			return InspectModel.Deserialize(data);
		}
		BuildAndStoreModel();
		if (TryGetBinaryParam(ModelContainerKey, out data) && data != null && data.Length > 0)
		{
			return InspectModel.Deserialize(data);
		}
		throw new InvalidOperationException("缺陷检测没有模型：请先在「缺陷模型」页签创建模型（新建模型或导入）");
	}

	/// <summary>
	/// 训练键 → 本方容器：训练图列表（AddInspModelData）+ 训练 ROI（SetROIData）
	/// + 可选定位模型（AddMatchModelData）/ 基准点（SetFixPoint）。
	/// </summary>
	private void BuildAndStoreModel()
	{
		if (!TryGetBinaryParam(TrainImagesKey, out byte[] imageBytes) || imageBytes == null || imageBytes.Length == 0)
		{
			throw new InvalidOperationException(
				"缺陷检测训练失败：AddInspModelData 为空（训练页未写入训练图）");
		}
		InspectTrainImages images = InspectTrainImages.Deserialize(imageBytes);
		InspectTrainImages.Frame first = images.Frames[0];
		InspectRect roi = ReadTrainRoi(first.Width, first.Height);

		byte[] matchModel = null;
		if (TryGetBinaryParam(MatchModelKey, out byte[] match) && match != null && match.Length > 0)
		{
			matchModel = match;
		}
		double fixX = roi.CenterX;
		double fixY = roi.CenterY;
		if (TryGetBinaryParam(FixPointKey, out byte[] fixData) && fixData != null && fixData.Length == 8)
		{
			fixX = BitConverter.ToSingle(fixData, 0);
			fixY = BitConverter.ToSingle(fixData, 4);
		}
		int polarity = ReadInt("MatchPolarity", 1);

		InspectModel model = InspectTrainer.Build(images.Frames, roi, null, 0, 0, matchModel, polarity, fixX, fixY);
		byte[] container = model.Serialize();
		SetBinaryParamValue(ModelContainerKey, container);
		SetParamValue(ModelExistKey, "True");
	}

	/// <summary>
	/// SetROIData 布局按原厂 <c>ModuleCommonMethodMgr.GetRoiBuffer</c>（ModuleCommonMethodMgr.cs:321-343）：
	/// <c>[int32 条数=1]</c> + <c>MVBI_BOX_F</c>（5×float：中心X、中心Y、宽、高、角度），共 24 字节。
	/// 键缺失/空载荷表示「全屏训练区域」（TrainRegionPage 全屏模式），此时按训练图整幅取参考块。
	/// </summary>
	private InspectRect ReadTrainRoi(int imageWidth, int imageHeight)
	{
		if (!TryGetBinaryParam(TrainRoiKey, out byte[] data) || data == null || data.Length == 0)
		{
			return new InspectRect(imageWidth / 2.0, imageHeight / 2.0, imageWidth, imageHeight, 0);
		}
		if (data.Length != 4 + RoiBoxSize)
		{
			throw new InvalidOperationException(
				$"缺陷检测训练失败：SetROIData 载荷长度 {data.Length} 不是原厂的 [条数4]+[框{RoiBoxSize}]=24 字节");
		}
		int count = BitConverter.ToInt32(data, 0);
		if (count < 1)
		{
			throw new InvalidOperationException($"缺陷检测训练失败：SetROIData 声明的 ROI 条数为 {count}");
		}
		float centerX = BitConverter.ToSingle(data, 4);
		float centerY = BitConverter.ToSingle(data, 8);
		float width = BitConverter.ToSingle(data, 12);
		float height = BitConverter.ToSingle(data, 16);
		float angle = BitConverter.ToSingle(data, 20);
		if (width <= 0 || height <= 0)
		{
			throw new InvalidOperationException($"缺陷检测训练失败：SetROIData 尺寸无效 {width}×{height}");
		}
		return new InspectRect(centerX, centerY, width, height, angle);
	}

	private void ClearModel()
	{
		RemoveParam(ModelContainerKey);
		SetParamValue(ModelExistKey, "False");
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
			ClearModel();
			return;
		}
		if (model is not byte[] data)
		{
			throw new ArgumentException($"模型快照必须是字节数组，实际为 {model.GetType().Name}", nameof(model));
		}
		StoreImportedModel(data);
	}

	/// <summary>原厂 <c>ImportModelData</c>：dataType 0=二进制容器，1=文件路径（UTF-8 字节）。</summary>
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
		InspectModel.Deserialize(payload);
		SetBinaryParamValue(ModelContainerKey, payload);
		SetParamValue(ModelExistKey, "True");
	}

	private void Publish(InspectRunResult result)
	{
		PublishOutputValue(Require("InspectStatus"), new object[] { result.InspectStatus });
		PublishOutputValue(Require("InspectLabel"), new object[] { result.Label });
		PublishOutputValue(Require("InspectScore"), new object[] { (float)result.Score });
		PublishOutputValue(Require("DetectRoiNum"), new object[] { result.DetectRoiNum });
		PublishOutputValue(Require("MatchStatus"), new object[] { result.MatchStatus });

		SevIO inspRoi = Require("InspROI");
		PublishOutputValue(inspRoi.Children["InspDetectCenterX"], new object[] { (float)result.InspRoi.CenterX });
		PublishOutputValue(inspRoi.Children["InspDetectCenterY"], new object[] { (float)result.InspRoi.CenterY });
		PublishOutputValue(inspRoi.Children["InspDetectWidth"], new object[] { (float)result.InspRoi.Width });
		PublishOutputValue(inspRoi.Children["InspDetectHeight"], new object[] { (float)result.InspRoi.Height });
		PublishOutputValue(inspRoi.Children["InspDetectAngle"], new object[] { (float)result.InspRoi.AngleDeg });

		// DefectBox：所有低于分数阈值的块框（数组）；全 OK 时为空数组（端口仍在，客户端按数组长度读）。
		List<InspectBlock> defects = new List<InspectBlock>();
		foreach (InspectBlock block in result.Blocks)
		{
			if (block.Score < result.NgThreshold)
			{
				defects.Add(block);
			}
		}
		SevIO defectBox = Require("DefectBox");
		PublishOutputValue(defectBox.Children["DefectCenterX"], Floats(defects, block => block.Rect.CenterX));
		PublishOutputValue(defectBox.Children["DefectCenterY"], Floats(defects, block => block.Rect.CenterY));
		PublishOutputValue(defectBox.Children["DefectWidth"], Floats(defects, block => block.Rect.Width));
		PublishOutputValue(defectBox.Children["DefectHeight"], Floats(defects, block => block.Rect.Height));
		PublishOutputValue(defectBox.Children["DefectAngle"], Floats(defects, block => block.Rect.AngleDeg));

		SevIO matchRect = Require("MatchRect");
		InspectRect box = result.MatchBox;
		PublishOutputValue(matchRect.Children["MatchBoxCenterX"], new object[] { (float)box.CenterX });
		PublishOutputValue(matchRect.Children["MatchBoxCenterY"], new object[] { (float)box.CenterY });
		PublishOutputValue(matchRect.Children["MatchBoxWidth"], new object[] { (float)box.Width });
		PublishOutputValue(matchRect.Children["MatchBoxHeight"], new object[] { (float)box.Height });
		PublishOutputValue(matchRect.Children["MatchBoxAngle"], new object[] { (float)box.AngleDeg });
	}

	private static object[] Floats(List<InspectBlock> blocks, Func<InspectBlock, double> selector)
	{
		object[] values = new object[blocks.Count];
		for (int index = 0; index < blocks.Count; index++)
		{
			values[index] = (float)selector(blocks[index]);
		}
		return values;
	}

	private SevIO Require(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"缺陷检测缺少输出端口 {portName}（检查 IMVSInspectModu.xml）");
	}

	private bool IsConnected(string portName)
	{
		return Inputs[portName]?.RelateIO != null;
	}

	private double ReadInputDouble(string portName, double fallback)
	{
		object value = Inputs[portName]?.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			if (IsConnected(portName))
			{
				throw new InvalidOperationException($"缺陷检测 ROI 输入 {portName} 已连接但本次执行无值");
			}
			return fallback;
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private double ReadDouble(string key, double fallback)
	{
		if (!TryGetParam(key, out string text) || string.IsNullOrWhiteSpace(text))
		{
			return fallback;
		}
		if (!double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
		{
			throw new InvalidOperationException($"缺陷检测参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	private int ReadInt(string key, int fallback)
	{
		return (int)Math.Round(ReadDouble(key, fallback), MidpointRounding.AwayFromZero);
	}
}
