using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml.Linq;
using HalconDotNet;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.FeatureMatch.Ncc;
using SunEyeVision.Log;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Tool.FeatureMatch;

namespace SunEyeVision.Tool.GrayMatch;

/// <summary>
/// 灰度匹配模块（原厂 Location/IMVSGrayMatchModu，非 VA 版）。
///
/// 与原厂 VA 版的差别（逐项证据见报告）：
/// - 检测区域声明为 <c>"Box Polygon"</c>（反编译 IMVSGrayMatchModuCs/GrayMatchParam.cs:606
///   <c>new GrayMatchRoiManager(this, "RoiType", "Full Box Polygon")</c>；
///   AlgorithmTab.xml:26 <c>&lt;ROISelection&gt;Box Polygon&lt;/ROISelection&gt;</c>），
///   故执行侧支持 全屏 / 矩形 / 多边形；其余 ROI 类型显式拒绝。
/// - 参数 31 项：MaxOverlap=80（Algorithm.xml:41）、AngleStep=8（:53）、OKWhenNumIsZero=False（:125），
///   极向键名是 <c>Polarity</c>（:68，0 不考虑 / 1 考虑），没有 VA 的 MatchingPolarity /
///   UseMatchAllMode / EndPyramidLevel / Scale / OutLine。
/// - 端口与 VA 版逐字节同构（IMVSGrayMatchModu.xml:29-159）：无 MatchOutline / MatchScale / InputMask。
///
/// 运行默认以模块声明为准：MaxOverlap=80 / AngleStart=-45 / AngleEnd=45 均取
/// IMVSGrayMatchModuAlgorithm.xml（:40/:72/:48）。内核 802 的 MaxOverlap=40、Angle ∓180 是
/// 内核 AlgorithmRoot 默认，页签 CurValue 的 40/∓180 也不回写模块；服务端建参数表时按
/// Algorithm.xml 的 DefaultValue（ModuleFrame QueryAlgorithmDefaultConfig）。
///
/// 算法仍是 HALCON NCC（create_ncc_model / find_ncc_model），模型容器复用
/// <see cref="HalconNccMatchModel"/>（SEVNCC01），与原厂模型文件不互通。
///
/// 模型槽协议（键名）与原厂 IMVSGrayMatchModuCs 反编译一致（IMVSGrayMatchModuTool.cs:87-104、
/// :130-170）：<c>CandidateName{i}</c> / <c>CandidateData{i}</c> / <c>SelectedModule{i}</c> /
/// <c>SpareModelName</c> / <c>AddSpareModel</c> / <c>ChangeSpareModel</c> / <c>ChangeSpareModelName</c> /
/// <c>ChooseSpareModelIndex</c> / <c>SelectedModule</c> / <c>DeleteCandidateByIndex</c> /
/// <c>UpCandidate</c> / <c>DownCandidate</c> / <c>ClearCandidate</c>；槽位上限 36（:20 Max_Model_Count）。
/// </summary>
public class GrayMatchModule : SevModule
{
	private const string ModelNameKey = "CandidateName";

	private const string ModelDataKey = "CandidateData";

	private const string ModelSelectedKey = "SelectedModule";

	private const string NextModelIndexKey = "GetNextAddModelIndex";

	internal const int MaxModelCount = 36;

	private readonly string _moduleKey = "IMVSGrayMatchModu";

	private string _pendingModelName;

	private int _selectedModelIndex = -1;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public GrayMatchModule(object param)
		: base(param, "IMVSGrayMatchModu")
	{
	}

	/// <summary>原件带模型（反编译 IMVSGrayMatchModuTool.cs:46 IsContainsModel => true）。</summary>
	public override bool IsContainsModel => true;

	protected override void OnModuleCreated()
	{
		// ROI 管理器串 "Full Box Polygon" 是原厂构造实参（GrayMatchParam.cs:606）。
		FeatureMatchParam parameters = new FeatureMatchParam(ID, "Full Box Polygon");
		if (!HasBinaryParam("RoiType"))
		{
			parameters.RoiManager.SetDrawRoi();
		}
		if (!HasBinaryParam("ExternRoiType"))
		{
			parameters.EnsureEmptyExternRoi();
		}
		RefreshNextModelIndex();
	}

	protected override void OnParamChanged(string key, string value)
	{
		switch (key)
		{
			case "SpareModelName":
				_pendingModelName = value;
				break;
			case "ChooseSpareModelIndex":
				_selectedModelIndex = FeatureMatchSlotCommand.ParseIndex(value, key);
				break;
			case "SelectedModule":
				ApplySelectedCommand(value);
				break;
		}
	}

	protected override void OnBinaryParamChanged(string key)
	{
		switch (key)
		{
			case "AddSpareModel":
				AddModel(CommandBytes(key));
				break;
			case "ChangeSpareModel":
				ChangeModelData(CommandBytes(key));
				break;
			case "ChangeSpareModelName":
				RenameModel(CommandBytes(key));
				break;
			case "DeleteCandidateByIndex":
				DeleteModel(CommandIndex(key));
				break;
			case "UpCandidate":
				MoveModel(CommandIndex(key), -1);
				break;
			case "DownCandidate":
				MoveModel(CommandIndex(key), 1);
				break;
			case "ClearCandidate":
				ClearModels();
				break;
		}
	}

	/// <summary>
	/// 执行：输入图像 + 检测区域（矩形 / 多边形，扣屏蔽区）→ 勾选模板逐个 NCC 查找 → 发布全部已声明结果。
	/// 原厂执行期不现场建模，无可用模板直接报错。
	/// </summary>
	public override void ExecuteModule()
	{
		ImageData image = ReadInputImageValue();
		if (image?.ImageBuffer == null)
		{
			throw new InvalidOperationException($"{_moduleKey} 未取到输入图像（InputImage.InImage）");
		}

		List<List<(double X, double Y)>> blindPolygons = ReadBlindPolygonsPixels(image.Width, image.Height);
		List<List<(double X, double Y)>> roiPolygons = new List<List<(double X, double Y)>>();
		ResolveRoi((uint)image.Width, (uint)image.Height, roiPolygons,
			out double roiX, out double roiY, out double roiW, out double roiH, out double roiAngleDeg);
		PublishRoiOutput(roiX, roiY, roiW, roiH, roiAngleDeg);

		try
		{
			int polarity = ParseInt("Polarity", 1);
			int angleStep = ParseInt("AngleStep", 8);
			int timeOutMs = ParseInt("TimeOut", 0);
			double angleStart = ParseDouble("AngleStart", -45);
			double angleEnd = ParseDouble("AngleEnd", 45);
			double minScore = ParseDouble("MinScore", 0.5);
			int maxMatches = ParseInt("MaxMatchNum", 1);
			double maxOverlap = ToOverlap(ParseInt("MaxOverlap", 80));

			List<SelectedModel> models = CollectSelectedModels();
			HObject halconImage = FeatureMatchAlgorithm.ToHImage(image);
			HObject searchImage = null;
			List<FeatureMatchItem> results;
			try
			{
				searchImage = FeatureMatchAlgorithm.ApplyDetectRegion(
					halconImage, image.Width, image.Height, roiX, roiY, roiW, roiH, roiAngleDeg,
					roiPolygons, blindPolygons, null);
				HObject matchImage = searchImage ?? halconImage;
				results = MatchModels(matchImage, models, angleStart, angleEnd, angleStep, minScore, maxMatches,
					maxOverlap, timeOutMs, polarity);
			}
			finally
			{
				searchImage?.Dispose();
				halconImage.Dispose();
			}

			if (results.Count > maxMatches)
			{
				results.RemoveRange(maxMatches, results.Count - maxMatches);
			}
			FeatureMatchJudge.Sort(results, ParseInt("SortType", 2));

			PublishMatchResults(results);
			PublishBlindAreas(blindPolygons);
			PublishMask(image, roiX, roiY, roiW, roiH, roiAngleDeg, roiPolygons, blindPolygons);
		}
		catch
		{
			PublishMatchResults(new List<FeatureMatchItem>());
			PublishBlindAreas(blindPolygons);
			PublishMask(image, roiX, roiY, roiW, roiH, roiAngleDeg, roiPolygons, blindPolygons);
			throw;
		}

		PublishFixture();
	}

	private List<FeatureMatchItem> MatchModels(HObject image, List<SelectedModel> models,
		double angleStart, double angleEnd, int angleStep, double minScore, int maxMatches, double maxOverlap,
		int timeOutMs, int polarity)
	{
		List<FeatureMatchItem> merged = new List<FeatureMatchItem>();
		for (int i = 0; i < models.Count; i++)
		{
			SelectedModel model = models[i];
			HTuple modelId = HalconNccMatchModel.Deserialize(model.Data, out HalconNccMatchModel.NccPatternGeometry geometry);
			try
			{
				// 极性与角度步长都是建模期属性（create_ncc_model 形参），运行页改值不改变已训练模型：
				// 不一致时明确要求重新训练，不静默沿用。
				HalconNccMatchModel.ValidateMetric(modelId, polarity);
				HalconNccMatchModel.ValidateAngleStep(modelId, angleStep);
				List<HalconNccMatchModel.NccMatchResult> found = HalconNccMatchModel.Find(
					image, modelId, angleStart, angleEnd, minScore, maxMatches, maxOverlap, 0, timeOutMs);
				foreach (HalconNccMatchModel.NccMatchResult match in found)
				{
					FeatureMatchItem item = ToItem(match, geometry);
					item.ModelIndex = model.Slot;
					item.ModelName = model.Name;
					item.ModelListIndex = i;
					merged.Add(item);
				}
			}
			finally
			{
				HOperatorSet.ClearNccModel(modelId);
			}
		}
		return merged;
	}

	/// <summary>
	/// NCC 命中 → 统一结果：匹配点 = 参考点（HALCON 返回位置）；
	/// 匹配框 = 模板外接框按命中位姿旋转，框中心 = 匹配点 + 旋转后的偏移
	/// （偏移在建模时随模型容器保存，见 HalconNccMatchModel 容器布局）。
	/// </summary>
	private static FeatureMatchItem ToItem(HalconNccMatchModel.NccMatchResult match,
		HalconNccMatchModel.NccPatternGeometry geometry)
	{
		// HALCON 命中角为 Y 向下逆时针为正，渲染层框角为顺时针为正，符号相反（见轮廓匹配
		// MinimumAreaBox 注释）。框角与框中心旋转统一用取反角，避免「框转向反了」。
		double boxAngleDeg = -match.AngleDeg;
		double rad = boxAngleDeg * Math.PI / 180.0;
		double cos = Math.Cos(rad);
		double sin = Math.Sin(rad);
		return new FeatureMatchItem
		{
			CenterX = match.Column,
			CenterY = match.Row,
			AngleDeg = match.AngleDeg,
			Score = match.Score,
			Scale = 1.0,
			ScaleX = 1.0,
			ScaleY = 1.0,
			Width = geometry.BoxWidth,
			Height = geometry.BoxHeight,
			BoxCenterX = match.Column + geometry.OffsetColumn * cos - geometry.OffsetRow * sin,
			BoxCenterY = match.Row + geometry.OffsetColumn * sin + geometry.OffsetRow * cos,
			BoxAngleDeg = boxAngleDeg
		};
	}

	private void PublishMatchResults(List<FeatureMatchItem> results)
	{
		bool[] statuses = FeatureMatchJudge.Evaluate(results, BuildLimits());
		bool countWithin = FeatureMatchJudge.CountWithin(results.Count,
			ParseBool("NumLimitEnable", false), ParseInt("NumLimitLow", 0), ParseInt("NumLimitHigh", 99999));
		ReportedResultOk = FeatureMatchJudge.ModuleOk(results.Count, countWithin, statuses,
			ParseBool("OKWhenNumIsZero", false));

		PublishOutputValue(Outputs["MatchNum"], new object[] { results.Count });
		PublishOutputValue(Outputs["MatchStatus"], Array.ConvertAll(statuses, passed => (object)(passed ? 1 : 0)));

		SevIO matchRect = Outputs["MatchRect"];
		SevIO rectCenter = matchRect.Children["MatchRectCenter"];
		PublishOutputValue(rectCenter.Children["MatchBoxCenterX"],
			results.ConvertAll(p => (object)(float)p.BoxCenterX).ToArray());
		PublishOutputValue(rectCenter.Children["MatchBoxCenterY"],
			results.ConvertAll(p => (object)(float)p.BoxCenterY).ToArray());
		PublishOutputValue(matchRect.Children["MatchBoxWidth"], results.ConvertAll(p => (object)(float)p.Width).ToArray());
		PublishOutputValue(matchRect.Children["MatchBoxHeight"], results.ConvertAll(p => (object)(float)p.Height).ToArray());
		PublishOutputValue(matchRect.Children["MatchBoxAngle"], results.ConvertAll(p => (object)(float)p.BoxAngleDeg).ToArray());

		SevIO matchPoint = Outputs["Match Point"];
		PublishOutputValue(matchPoint.Children["MatchPointX"], results.ConvertAll(p => (object)(float)p.CenterX).ToArray());
		PublishOutputValue(matchPoint.Children["MatchPointY"], results.ConvertAll(p => (object)(float)p.CenterY).ToArray());

		PublishOutputValue(Outputs["MatchScore"], results.ConvertAll(p => (object)(float)p.Score).ToArray());
		PublishOutputValue(Outputs["MatchModelIndex"], results.ConvertAll(p => (object)p.ModelIndex).ToArray());
		PublishOutputValue(Outputs["MatchModelName"], results.ConvertAll(p => (object)p.ModelName).ToArray());

		if (results.Count > 0)
		{
			LogHelper.Debug($"{_moduleKey} 结果:第1条 匹配点=({results[0].CenterX:F3},{results[0].CenterY:F3})"
				+ $" 分数={results[0].Score:F6} 框={results[0].Width:F1}x{results[0].Height:F1}");
		}
	}

	private List<FeatureMatchLimit> BuildLimits()
	{
		return new List<FeatureMatchLimit>
		{
			Limit("Angle", "AngleLimit"),
			Limit("Score", "ScoreLimit"),
			Limit("MatchPointX", "MatchPointXLimit"),
			Limit("MatchPointY", "MatchPointYLimit"),
			Limit("BoxPointX", "BoxPointXLimit"),
			Limit("BoxPointY", "BoxPointYLimit")
		};
	}

	private FeatureMatchLimit Limit(string name, string keyPrefix)
	{
		return new FeatureMatchLimit(name,
			ParseBool(keyPrefix + "Enable", false),
			ParseDouble(keyPrefix + "Low", 0),
			ParseDouble(keyPrefix + "High", 0));
	}

	private void PublishRoiOutput(double roiX, double roiY, double roiW, double roiH, double roiAngleDeg)
	{
		// 本模块 ROI 输出是平铺子项（DetectCenterX/Y、DetectWidth/Height/Angle），
		// 见 IMVSGrayMatchModu.xml:104-116；没有 HP 的 DetectRectCenterPoint 组合层。
		SevIO roiPort = Outputs["ROI"];
		PublishOutputValue(roiPort.Children["DetectCenterX"], new object[] { roiX });
		PublishOutputValue(roiPort.Children["DetectCenterY"], new object[] { roiY });
		PublishOutputValue(roiPort.Children["DetectWidth"], new object[] { roiW });
		PublishOutputValue(roiPort.Children["DetectHeight"], new object[] { roiH });
		PublishOutputValue(roiPort.Children["DetectAngle"], new object[] { roiAngleDeg });
	}

	private void PublishMask(ImageData image, double centerX, double centerY, double roiWidth, double roiHeight,
		double angleDeg, List<List<(double X, double Y)>> roiPolygons, List<List<(double X, double Y)>> blindPolygons)
	{
		SevIO port = Outputs["OutputMask"];
		ImageData mask = FeatureMatchAlgorithm.BuildDetectMask(image.Width, image.Height, centerX, centerY,
			roiWidth, roiHeight, angleDeg, roiPolygons, blindPolygons);
		PublishOutputValue(port.Children["OutMask"], new object[] { mask });
		PublishOutputValue(port.Children["OutMaskWidth"], new object[] { mask.Width });
		PublishOutputValue(port.Children["OutMaskHeight"], new object[] { mask.Height });
		PublishOutputValue(port.Children["OutMaskPixelFormat"], new object[] { 17301505 });
	}

	private void PublishBlindAreas(List<List<(double X, double Y)>> areas)
	{
		// 屏蔽区输出是平铺子项：BlindPolygonPointNum / BlindPolygonPointsX / BlindPolygonPointsY
		// （IMVSGrayMatchModu.xml:117-127）。
		SevIO polygonPort = Outputs["BlindPolygon"];
		int count = areas?.Count ?? 0;
		object[] pointNums = new object[count];
		object[] xsByPolygon = new object[count];
		object[] ysByPolygon = new object[count];
		for (int i = 0; i < count; i++)
		{
			List<(double X, double Y)> points = areas[i];
			float[] xs = new float[points.Count];
			float[] ys = new float[points.Count];
			for (int j = 0; j < points.Count; j++)
			{
				xs[j] = (float)points[j].X;
				ys[j] = (float)points[j].Y;
			}
			pointNums[i] = xs.Length;
			xsByPolygon[i] = xs;
			ysByPolygon[i] = ys;
		}
		PublishOutputValue(polygonPort.Children["BlindPolygonPointNum"], pointNums);
		PublishOutputValue(polygonPort.Children["BlindPolygonPointsX"], xsByPolygon);
		PublishOutputValue(polygonPort.Children["BlindPolygonPointsY"], ysByPolygon);
	}

	private void PublishFixture()
	{
		SevIO port = Outputs["Output Position Correction Info"];
		string[] sources =
		{
			"FixtureInitPointX", "FixtureInitPointY", "FixtureInitAngle", "FixtureInitScaleX", "FixtureInitScaleY",
			"FixtureRunPointX", "FixtureRunPointY", "FixtureRunAngle", "FixtureRunScaleX", "FixtureRunScaleY"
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
		string[] targets =
		{
			"OutputFixtureInitPointX", "OutputFixtureInitPointY", "OutputFixtureInitAngle",
			"OutputFixtureInitScaleX", "OutputFixtureInitScaleY",
			"OutputFixtureRunPointX", "OutputFixtureRunPointY", "OutputFixtureRunAngle",
			"OutputFixtureRunScaleX", "OutputFixtureRunScaleY"
		};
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

	/// <summary>
	/// 检测区域：本模块 ROI 声明为 "Box Polygon"（AlgorithmTab.xml:26），
	/// 支持 全屏 / 矩形 / 多边形；环形、卡尺等未声明类型显式拒绝，不按外接框近似。
	/// 多边形同时产出像素顶点集（<paramref name="roiPolygons"/>）供检测域与输出掩膜使用；
	/// 其 ROI 输出（Detect*）取多边形外接框，口径与同族 HP 工具一致
	/// （tools/SunEyeVision.Tool.HPFeatureMatch/FeatureMatchModuleBase.cs:931-948）。
	/// </summary>
	private void ResolveRoi(uint imageWidth, uint imageHeight, List<List<(double X, double Y)>> roiPolygons,
		out double centerX, out double centerY, out double width, out double height, out double angleDeg)
	{
		centerX = imageWidth / 2.0;
		centerY = imageHeight / 2.0;
		width = imageWidth;
		height = imageHeight;
		angleDeg = 0.0;

		SevIO inputRoi = Inputs["InputROI"];
		if (inputRoi?.RelateIO != null)
		{
			double inputWidth = ParseInputDouble("InputROI", "roiwidth", width);
			double inputHeight = ParseInputDouble("InputROI", "roiheight", height);
			if (inputWidth > 0 && inputHeight > 0)
			{
				centerX = ParseInputDouble("InputROI", "roicenterx", centerX);
				centerY = ParseInputDouble("InputROI", "roicentery", centerY);
				width = inputWidth;
				height = inputHeight;
				angleDeg = ParseInputDouble("InputROI", "roiangle", 0.0);
			}
			return;
		}

		if (TryReadDrawPolygons(imageWidth, imageHeight, roiPolygons))
		{
			centerX = 0;
			centerY = 0;
			width = 0;
			height = 0;
			foreach ((double X, double Y) point in roiPolygons[0])
			{
				centerX += point.X;
				centerY += point.Y;
			}
			int count = roiPolygons[0].Count;
			centerX /= count;
			centerY /= count;
			double minX = double.MaxValue, minY = double.MaxValue, maxX = double.MinValue, maxY = double.MinValue;
			foreach ((double X, double Y) point in roiPolygons[0])
			{
				minX = Math.Min(minX, point.X);
				maxX = Math.Max(maxX, point.X);
				minY = Math.Min(minY, point.Y);
				maxY = Math.Max(maxY, point.Y);
			}
			width = maxX - minX;
			height = maxY - minY;
			return;
		}

		if (TryReadDrawBox(imageWidth, imageHeight, out RectBox box))
		{
			centerX = box.CenterPoint.X;
			centerY = box.CenterPoint.Y;
			width = box.BoxWidth;
			height = box.BoxHeight;
			angleDeg = box.Angle;
			return;
		}

		if (TryGetBinaryParam("RoiType", out byte[] data) && data != null && data.Length >= 2
			&& data[0] != (byte)RoiType.ROI_TYPE_IMAGE && data[0] != (byte)RoiType.ROI_TYPE_BOX
			&& data[0] != (byte)RoiType.ROI_TYPE_POLYGON)
		{
			throw new NotSupportedException(
				$"{_moduleKey} 检测区域：ROI 类型 {data[0]} 未在本模块声明（原厂只支持全屏 / 矩形 / 多边形）");
		}
	}

	/// <summary>
	/// 读多边形 ROI（RoiType 首字节 4）。顶点在参数里是归一化值（0–1），按图像宽高换算成像素，
	/// 与屏蔽区同一口径（SevRoiCodec.ParseBlindAreas；同族用法见
	/// tools/SunEyeVision.Tool.HPFeatureMatch/FeatureMatchModuleBase.cs:960-995）。
	/// </summary>
	private bool TryReadDrawPolygons(uint imageWidth, uint imageHeight, List<List<(double X, double Y)>> polygons)
	{
		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null || data.Length < 6
			|| data[0] != (byte)RoiType.ROI_TYPE_POLYGON)
		{
			return false;
		}
		foreach (RoiPolygon polygon in SevRoiCodec.ParseBlindAreas(data))
		{
			int count = Math.Min((int)polygon.nVertexNum, polygon.stVertexPoints?.Length ?? 0);
			if (count < 3)
			{
				continue;
			}
			List<(double X, double Y)> points = new List<(double X, double Y)>(count);
			for (int i = 0; i < count; i++)
			{
				points.Add((polygon.stVertexPoints[i].fX * imageWidth, polygon.stVertexPoints[i].fY * imageHeight));
			}
			polygons.Add(points);
		}
		if (polygons.Count == 0)
		{
			throw new InvalidOperationException($"{_moduleKey} 检测区域：多边形 ROI 解析结果为空");
		}
		return true;
	}

	private bool TryReadDrawBox(uint imageWidth, uint imageHeight, out RectBox box)
	{
		box = null;
		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null
			|| data.Length < Marshal.SizeOf(typeof(RoiBox))
			|| data[0] != (byte)RoiType.ROI_TYPE_BOX)
		{
			return false;
		}
		RoiBox raw = SevRoiCodec.ToStructure<RoiBox>(data);
		if (raw.fWidth <= 0 || raw.fHeight <= 0)
		{
			return false;
		}
		box = new RectBox
		{
			CenterPoint = new PointF { X = raw.fCenterX * imageWidth, Y = raw.fCenterY * imageHeight },
			BoxWidth = raw.fWidth * imageWidth,
			BoxHeight = raw.fHeight * imageHeight,
			Angle = raw.fAngle
		};
		return true;
	}

	private List<List<(double X, double Y)>> ReadBlindPolygonsPixels(int imageWidth, int imageHeight)
	{
		List<List<(double X, double Y)>> polygons = new List<List<(double X, double Y)>>();
		if (TryGetBinaryParam("ExternRoiType", out byte[] data) && data != null && data.Length >= 6)
		{
			foreach (RoiPolygon polygon in SevRoiCodec.ParseBlindAreas(data))
			{
				int count = Math.Min((int)polygon.nVertexNum, polygon.stVertexPoints?.Length ?? 0);
				if (count < 3)
				{
					continue;
				}
				List<(double X, double Y)> points = new List<(double X, double Y)>(count);
				for (int i = 0; i < count; i++)
				{
					points.Add((polygon.stVertexPoints[i].fX * imageWidth, polygon.stVertexPoints[i].fY * imageHeight));
				}
				polygons.Add(points);
			}
		}
		return polygons;
	}

	private double ParseInputDouble(string portName, string childName, double fallback)
	{
		SevIO port = Inputs[portName];
		object value = port?.Children[childName]?.GetValue(ExecuteCount, 0);
		return value == null ? fallback : Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private static double ToOverlap(int percent)
	{
		if (percent < 0 || percent > 100)
		{
			throw new InvalidOperationException($"MaxOverlap 必须在 0–100 之间（当前 {percent}）");
		}
		return percent / 100.0;
	}

	/// <summary>槽位快照（撤销重做用）；本方 XML 容器，不与原厂模型文件互通。</summary>
	public override byte[] GetModel()
	{
		XElement root = new XElement("GrayMatchModels");
		int count = ModelCount();
		for (int index = 0; index < count; index++)
		{
			TryGetBinaryParam(ModelDataKey + index, out byte[] data);
			root.Add(new XElement("Model",
				new XAttribute("name", ReadModelName(index) ?? string.Empty),
				new XAttribute("selected", IsModelSelected(index) ? "1" : "0"),
				new XAttribute("data", data == null ? string.Empty : Convert.ToBase64String(data))));
		}
		return Encoding.UTF8.GetBytes(root.ToString(SaveOptions.DisableFormatting));
	}

	public override void ImportModel(object model)
	{
		if (model == null)
		{
			ClearModels();
			return;
		}
		if (model is not byte[] data)
		{
			throw new ArgumentException($"模型快照必须是字节数组，实际为 {model.GetType().Name}", nameof(model));
		}
		XElement root = XDocument.Load(new MemoryStream(data, writable: false)).Root
			?? throw new InvalidOperationException("模型快照不是有效的 XML");
		ClearModels();
		int index = 0;
		foreach (XElement element in root.Elements("Model"))
		{
			if (index >= MaxModelCount)
			{
				throw new InvalidOperationException($"模型快照超过原厂槽位上限 {MaxModelCount}");
			}
			string name = (string)element.Attribute("name") ?? string.Empty;
			string payload = (string)element.Attribute("data") ?? string.Empty;
			SetParamValue(ModelNameKey + index, name);
			SetBinaryParamValue(ModelDataKey + index, payload.Length == 0 ? Array.Empty<byte>() : Convert.FromBase64String(payload));
			SetParamValue(ModelSelectedKey + index, (string)element.Attribute("selected") == "1" ? "1" : "0");
			index++;
		}
		RefreshNextModelIndex();
	}

	private void AddModel(byte[] data)
	{
		if (string.IsNullOrWhiteSpace(_pendingModelName))
		{
			throw new InvalidOperationException("新增模型缺少模板名：请先写 SpareModelName 再写 AddSpareModel");
		}
		int index = ModelCount();
		if (index >= MaxModelCount)
		{
			throw new InvalidOperationException($"模板数量已达原厂上限 {MaxModelCount}");
		}
		SetParamValue(ModelNameKey + index, _pendingModelName);
		SetBinaryParamValue(ModelDataKey + index, data);
		SetParamValue(ModelSelectedKey + index, "1");
		_pendingModelName = null;
		_selectedModelIndex = index;
		RefreshNextModelIndex();
	}

	private void ChangeModelData(byte[] data)
	{
		int index = RequireSelectedModel("ChangeSpareModel");
		SetBinaryParamValue(ModelDataKey + index, data);
	}

	private void RenameModel(byte[] data)
	{
		int index = RequireSelectedModel("ChangeSpareModelName");
		string name = Encoding.UTF8.GetString(data).Trim();
		if (string.IsNullOrEmpty(name))
		{
			throw new InvalidOperationException("模板名不能为空（ChangeSpareModelName）");
		}
		SetParamValue(ModelNameKey + index, name);
	}

	private void ApplySelectedCommand(string value)
	{
		(int index, bool selected) = FeatureMatchSlotCommand.ParseSelected(value, ModelCount());
		SetParamValue(ModelSelectedKey + index, selected ? "1" : "0");
	}

	private void DeleteModel(int index)
	{
		int count = ModelCount();
		if (index >= count)
		{
			throw new InvalidOperationException($"删除模型的索引 {index} 超出范围（当前 {count} 个模型）");
		}
		for (int move = index; move < count - 1; move++)
		{
			WriteSlot(move, ReadSlot(move + 1));
		}
		RemoveSlot(count - 1);
		if (_selectedModelIndex >= count - 1)
		{
			_selectedModelIndex = count - 2;
		}
		RefreshNextModelIndex();
	}

	private void MoveModel(int index, int offset)
	{
		int count = ModelCount();
		int target = index + offset;
		if (index >= count || target < 0 || target >= count)
		{
			throw new InvalidOperationException($"移动模型的索引无效：{index} → {target}（当前 {count} 个模型）");
		}
		ModelSlot current = ReadSlot(index);
		ModelSlot other = ReadSlot(target);
		WriteSlot(index, other);
		WriteSlot(target, current);
		if (_selectedModelIndex == index)
		{
			_selectedModelIndex = target;
		}
		else if (_selectedModelIndex == target)
		{
			_selectedModelIndex = index;
		}
	}

	private ModelSlot ReadSlot(int index)
	{
		TryGetParam(ModelNameKey + index, out string name);
		TryGetBinaryParam(ModelDataKey + index, out byte[] data);
		TryGetParam(ModelSelectedKey + index, out string selected);
		return new ModelSlot(name, data, selected);
	}

	private void WriteSlot(int index, ModelSlot slot)
	{
		SetParamValue(ModelNameKey + index, slot.Name ?? string.Empty);
		SetBinaryParamValue(ModelDataKey + index, slot.Data ?? Array.Empty<byte>());
		SetParamValue(ModelSelectedKey + index, slot.Selected ?? "0");
	}

	private readonly struct ModelSlot
	{
		public ModelSlot(string name, byte[] data, string selected)
		{
			Name = name;
			Data = data;
			Selected = selected;
		}

		public string Name { get; }

		public byte[] Data { get; }

		public string Selected { get; }
	}

	private void RemoveSlot(int index)
	{
		RemoveParam(ModelNameKey + index);
		RemoveParam(ModelDataKey + index);
		RemoveParam(ModelSelectedKey + index);
	}

	private void ClearModels()
	{
		for (int index = ModelCount() - 1; index >= 0; index--)
		{
			RemoveSlot(index);
		}
		_selectedModelIndex = -1;
		_pendingModelName = null;
		RefreshNextModelIndex();
	}

	private int RequireSelectedModel(string command)
	{
		int count = ModelCount();
		if (_selectedModelIndex < 0 || _selectedModelIndex >= count)
		{
			throw new InvalidOperationException(
				$"{command} 缺少可用的目标槽位：请先写 ChooseSpareModelIndex（当前选中 {_selectedModelIndex}，共 {count} 个模型）");
		}
		return _selectedModelIndex;
	}

	private string ReadModelName(int index)
	{
		return TryGetParam(ModelNameKey + index, out string name) ? name : string.Empty;
	}

	private bool IsModelSelected(int index)
	{
		return TryGetParam(ModelSelectedKey + index, out string selected) && selected == "1";
	}

	internal int ModelCount()
	{
		int count = 0;
		while (count < MaxModelCount && TryGetParam(ModelNameKey + count, out string name) && !string.IsNullOrEmpty(name))
		{
			count++;
		}
		return count;
	}

	private void RefreshNextModelIndex()
	{
		SetParamValue(NextModelIndexKey, ModelCount().ToString(CultureInfo.InvariantCulture));
	}

	private byte[] CommandBytes(string key)
	{
		if (!TryGetBinaryParam(key, out byte[] data) || data == null || data.Length == 0)
		{
			throw new InvalidOperationException($"模型命令 {key} 没有数据");
		}
		return data;
	}

	private int CommandIndex(string key)
	{
		return FeatureMatchSlotCommand.ParseIndex(Encoding.UTF8.GetString(CommandBytes(key)).Trim(), key);
	}

	private List<SelectedModel> CollectSelectedModels()
	{
		List<SelectedModel> models = new List<SelectedModel>();
		int count = ModelCount();
		for (int index = 0; index < count; index++)
		{
			if (!IsModelSelected(index))
			{
				continue;
			}
			TryGetBinaryParam(ModelDataKey + index, out byte[] data);
			if (data == null || data.Length == 0)
			{
				throw new InvalidOperationException($"模板「{ReadModelName(index)}」没有模型数据，请先在训练窗重新训练");
			}
			if (!HalconNccMatchModel.IsContainer(data))
			{
				throw new InvalidOperationException(
					$"模板「{ReadModelName(index)}」不是灰度匹配模型（NCC 容器头缺失），请重新训练");
			}
			models.Add(new SelectedModel(index, ReadModelName(index), data));
		}
		if (models.Count == 0)
		{
			throw new InvalidOperationException(
				$"{_moduleKey} 没有可参与匹配的模板：请先在「模板配置」中训练模板并勾选");
		}
		return models;
	}

	private int ParseInt(string key, int fallback)
	{
		string text = Params[key];
		return string.IsNullOrWhiteSpace(text) ? fallback : int.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture);
	}

	private bool ParseBool(string key, bool fallback)
	{
		string text = Params[key];
		return string.IsNullOrWhiteSpace(text) ? fallback : bool.Parse(text);
	}

	private double ParseDouble(string key, double fallback)
	{
		string text = Params[key];
		return string.IsNullOrWhiteSpace(text) ? fallback : double.Parse(text, CultureInfo.InvariantCulture);
	}

	private readonly struct SelectedModel
	{
		public SelectedModel(int slot, string name, byte[] data)
		{
			Slot = slot;
			Name = name;
			Data = data;
		}

		public int Slot { get; }

		public string Name { get; }

		public byte[] Data { get; }
	}
}
