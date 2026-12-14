using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Tool.CircleFind;

namespace SunEyeVision.Tool.MatrixCircleFind;

/// <summary>
/// 阵列圆查找模块（原厂 Location/IMVSMatrixCircleFindModu）。
/// 职责：读输入端口 → 解析阵列 ROI → 逐格复用圆查找 → 按格序发布输出端口。
/// 参数页与结果显示由声明包驱动，本类不建 UI。
///
/// 与原厂的对齐点：
///   · 「矩阵」是阵列不是标定：输入无标定矩阵，阵列几何全部来自 ROI 参数
///     （手册 .tools/vm-manual.txt:2725：横向个数 M、纵向个数 N + 矩形位置/大小/角度 + 圆内/外径）；
///   · 算法原理基于圆查找（手册 .tools/vm-manual.txt:7336），逐格调用共享的
///     <see cref="CircleFindAlgorithm"/>（本工程链接源码，见 csproj）；
///   · 输出顺序 = 格序，序号 <c>row*M + col</c>（MartrixCircleBackControl.xaml.cs:213/219/225 给每个圆标的编号）。
///
/// 显式拒绝（未取证，不猜）：
///   · RoiType 为空 / 只有全屏头：全屏形态下没有 M/N/内径/外径的来源，本实现报错要求先绘制阵列圆 ROI；
///   · 非 <c>ROI_TYPE_MATRIXCIRCLE</c> 条目（矩形/环形/卡尺/多边形）：原厂参数页 ROISelection=MatrixCircle 单选，
///     其余形状无法还原阵列几何。
///
/// 已登记但未消费的参数：RadWidth（圆查找同样不消费；本工具的卡尺投影宽度用 ProLength，
/// 与 CircleFindModule.ReadOptions 同一口径）。
/// 初定位（CoarseDetectFlag / CCDSampleScale / CCDCylinderThresh）只读入选项不参与阵列布点：
/// 格子本身就是扇环，无「先找圆再布卡尺」的语义（未取证项，测试与报告登记）。
/// </summary>
public class MatrixCircleFindModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public MatrixCircleFindModule(object param)
		: base(param, "IMVSMatrixCircleFindModu")
	{
	}

	/// <summary>
	/// 创建后钩子：与原厂一致地建两个二进制参数——
	///   · <c>RoiType</c>：原厂 ROI 管理器只允许「全屏」一种类型（反编译 :653 的 "Full"），
	///     新节点写全屏头 <c>[1][0]</c>，参数页「形状」区显示「全屏」选中（同 CircleFindModule）；
	///     全屏形态没有 M/N/内径/外径，执行期会显式报错要求绘制阵列圆 ROI——不代填出厂阵列几何
	///     （原厂 <c>MatrixCircleROI.Draw</c> 的 M=N=3、外径=min(宽,高)/4、内径=外径×2/3
	///     是「用户拖框绘制」时的一次性赋值，见 MatrixCircleROI.cs:96-114，不是节点创建默认值）；
	///   · <c>ExternRoiType</c>：公共分组 ExternROITypeGroup 的屏蔽区控件需要参数存在，写空头 <c>[0][0]</c>。
	/// </summary>
	protected override void OnModuleCreated()
	{
		MatrixCircleFindParam toolParam = new MatrixCircleFindParam(ID);
		if (!HasBinaryParam(toolParam.RoiManager.RoiName))
		{
			toolParam.RoiManager.SetDefaultRoi();
		}
		if (!HasBinaryParam("ExternRoiType"))
		{
			toolParam.EnsureEmptyExternRoi();
		}
	}

	/// <summary>执行：输入图像 + 阵列 ROI → 逐格圆查找 → 发布结果。</summary>
	public override void ExecuteModule()
	{
		ImageData image = ReadInputImage();
		MatrixCircleFindAlgorithm.EnsureMono8(image);
		MatrixCircleGrid grid = ReadGrid(image.Width, image.Height);
		CircleFindOptions options = ReadOptions();

		List<(float[] Xs, float[] Ys)> blindAreas = ReadBlindAreas(image.Width, image.Height);
		Func<double, double, bool> isBlindArea = blindAreas.Count == 0
			? null
			: (x, y) => IsInAnyPolygon(x, y, blindAreas);

		long started = Stopwatch.GetTimestamp();
		MatrixCircleFindResult result = MatrixCircleFindAlgorithm.Run(image, grid, options, ReadCountLimit(), isBlindArea);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(result, grid, options, runTime);
		PublishBlindAreas(blindAreas);
		PublishFixture();
	}

	/// <summary>
	/// 读输入图像：直连时端口值是 <see cref="ImageData"/>；模块结果回写后平台按原厂口径把
	/// image 端口承载为 chunk（同 CircleFindModule.ReadInputImage，
	/// framework/SunEyeVision.Core/Sev.Core/SevIO.cs:1322-1324）。
	/// </summary>
	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"] ?? throw new InvalidOperationException(
			"阵列圆查找工具缺少输入端口 InputImage（检查 IMVSMatrixCircleFindModu.xml 声明）");
		SevIO leaf = port.Children["InImage"] ?? throw new InvalidOperationException(
			"阵列圆查找工具缺少输入端口 InputImage/InImage（检查 IMVSMatrixCircleFindModu.xml 声明）");
		object raw = leaf.GetValue(ExecuteCount, 0);
		if (raw is ImageData direct && direct.ImageBuffer != null && direct.Width > 0 && direct.Height > 0)
		{
			return direct;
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
					$"阵列圆查找工具未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
					$"尺寸={width}x{height}，像素格式={pixelFormat}");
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
			$"阵列圆查找工具未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
	}

	private int ReadLeafInt(string portName, string leafName)
	{
		object value = Inputs[portName]?.Children[leafName]?.GetValue(ExecuteCount, 0);
		return value == null ? 0 : Convert.ToInt32(value, CultureInfo.InvariantCulture);
	}

	/// <summary>
	/// 参数页绘制的阵列 ROI：<c>RoiType</c> 条目流里必须是 1 条 <c>ROI_TYPE_MATRIXCIRCLE</c>（0x0b）。
	/// 归一化值按图像尺寸还原（ROIMatrixCircle.GetIROI 的口径：中心/宽/外径/内径 × 图宽，
	/// 中心 Y/高 × 图高，角度按度：framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/ROIMatrixCircle.cs:29-40）。
	/// </summary>
	private MatrixCircleGrid ReadGrid(int imageWidth, int imageHeight)
	{
		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null || data.Length < 2)
		{
			throw new InvalidOperationException(
				"阵列圆查找未取到检测区：请在参数页「形状」区绘制阵列圆 ROI（矩形 + 横向个数 M/纵向个数 N + 圆内/外径）。");
		}
		List<byte[]> entries;
		try
		{
			entries = SevRoiCodec.ParseEntries(data);
		}
		catch (SevCoreException exception)
		{
			throw new InvalidOperationException(
				$"阵列圆查找参数 RoiType 的 ROI 二进制无法解析（{exception.Message}）；请在参数页重画阵列圆 ROI", exception);
		}
		RoiMatrixCircle? matrix = null;
		foreach (byte[] entry in entries)
		{
			switch (entry[0])
			{
				case (byte)RoiType.ROI_TYPE_MATRIXCIRCLE:
					if (matrix.HasValue)
					{
						throw new InvalidOperationException("阵列圆查找的检测区参数里有多条阵列圆 ROI：原厂 ROISelection=MatrixCircle 单选，请只保留一条。");
					}
					matrix = SevRoiCodec.ToStructure<RoiMatrixCircle>(entry);
					break;
				case (byte)RoiType.ROI_TYPE_IMAGE:
					throw new InvalidOperationException(
						"阵列圆查找的检测区是「全屏」：全屏形态没有横向个数 M/纵向个数 N/圆内径/圆外径的来源，无法布阵列。" +
						"请在参数页绘制阵列圆 ROI 后再执行。");
				default:
					throw new NotSupportedException(
						$"阵列圆查找不支持 ROI 类型 {entry[0]}（原厂 ROISelection=MatrixCircle，仅阵列圆检测区）");
			}
		}
		if (!matrix.HasValue)
		{
			throw new InvalidOperationException(
				"阵列圆查找未取到阵列圆检测区（RoiType 里没有 MatrixCircle 条目）：请在参数页绘制阵列圆 ROI。");
		}
		RoiMatrixCircle roi = matrix.Value;
		return new MatrixCircleGrid
		{
			CenterX = roi.fCenterX * imageWidth,
			CenterY = roi.fCenterY * imageHeight,
			Width = roi.fWidth * imageWidth,
			Height = roi.fHeight * imageHeight,
			AngleDegrees = roi.fAngle,
			M = roi.nM,
			N = roi.nN,
			Radius = roi.fRadius * imageWidth,
			MinRadius = roi.fMinRadius * imageWidth
		};
	}

	private CircleFindOptions ReadOptions()
	{
		var options = new CircleFindOptions
		{
			FindMode = ParseInt(MatrixCircleFindParamKeys.FindMode),
			EdgePolarity = ParseInt(MatrixCircleFindParamKeys.EdgePolarity),
			EdgeThresh = ParseInt(MatrixCircleFindParamKeys.EdgeThresh),
			EdgeWidth = ParseInt(MatrixCircleFindParamKeys.EdgeWidth),
			RadNum = ParseInt(MatrixCircleFindParamKeys.RadNum),
			RejectNum = ParseInt(MatrixCircleFindParamKeys.RejectNum),
			CoarseDetectFlag = ParseBool(MatrixCircleFindParamKeys.CoarseDetectFlag),
			CCDSampleScale = ParseInt(MatrixCircleFindParamKeys.CCDSampleScale),
			CCDCircleThresh = ParseInt(MatrixCircleFindParamKeys.CCDCylinderThresh),
			RejectDist = ParseInt(MatrixCircleFindParamKeys.RejectDist),
			ProLength = ParseInt(MatrixCircleFindParamKeys.ProLength),
			InitType = ParseInt(MatrixCircleFindParamKeys.InitType),
			FitFun = ParseInt(MatrixCircleFindParamKeys.FitFun),
			RadiusLimitEnable = ParseBool(MatrixCircleFindParamKeys.RadiusLimitEnable),
			RadiusLimitLow = ParseDouble(MatrixCircleFindParamKeys.RadiusLimitLow),
			RadiusLimitHigh = ParseDouble(MatrixCircleFindParamKeys.RadiusLimitHigh),
			FitErrorLimitEnable = ParseBool(MatrixCircleFindParamKeys.FitErrorLimitEnable),
			FitErrorLimitLow = ParseDouble(MatrixCircleFindParamKeys.FitErrorLimitLow),
			FitErrorLimitHigh = ParseDouble(MatrixCircleFindParamKeys.FitErrorLimitHigh),
			FitPointsLimitEnable = ParseBool(MatrixCircleFindParamKeys.FitPointsLimitEnable),
			FitPointsLimitLow = ParseInt(MatrixCircleFindParamKeys.FitPointsLimitLow),
			FitPointsLimitHigh = ParseInt(MatrixCircleFindParamKeys.FitPointsLimitHigh)
		};
		// 原厂 Algorithm.xml 把 MinRadius/MaxRadius 注释掉（未声明默认值），默认链不消费这两项；
		// 只在参数页写入后才参与判据（同 CircleFindModule.ReadOptions 的口径）。
		if (TryGetParam(MatrixCircleFindParamKeys.MinRadius, out string minRadius)
			&& int.TryParse(minRadius, NumberStyles.Integer, CultureInfo.InvariantCulture, out int min))
		{
			options.MinRadius = min;
		}
		if (TryGetParam(MatrixCircleFindParamKeys.MaxRadius, out string maxRadius)
			&& int.TryParse(maxRadius, NumberStyles.Integer, CultureInfo.InvariantCulture, out int max))
		{
			options.MaxRadius = max;
		}
		return options;
	}

	private MatrixCircleCountLimit ReadCountLimit()
	{
		return new MatrixCircleCountLimit(
			ParseBool(MatrixCircleFindParamKeys.OutputCircleNumEnable),
			ParseInt(MatrixCircleFindParamKeys.OutputCircleNumLimitLow),
			ParseInt(MatrixCircleFindParamKeys.OutputCircleNumLimitHigh));
	}

	/// <summary>
	/// 回填输出（端口名照 IMVSMatrixCircleFindModu.xml Output 分类逐字对应，20 个顶层输出）。
	/// 按格数组的长度恒等于格数（失败格填 0），点集类输出把各格点按格序摊平。
	/// 轮廓点受参数 <c>OutputCoutourPoint</c> 控制（默认 False；同 AlgorithmTab.xml:363-371）。
	/// </summary>
	private void PublishResult(MatrixCircleFindResult result, MatrixCircleGrid grid, CircleFindOptions options, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		PublishOutputValue(RequireOutput("ModuStatus"), new object[] { result.Passed ? 1 : 0 });
		// 原厂状态 1 表示成功、0 表示失败（手册 .tools/vm-manual.txt:7520 附近「模块状态」）。
		ReportedResultOk = result.Passed;
		// 原厂拼写 CircleCoutourPoint / OutputCoutourPoint 沿用，不修正。
		bool outputContour = ParseBool(MatrixCircleFindParamKeys.OutputCoutourPoint);
		int cellCount = result.Cells.Count;

		PublishOutputValue(RequireOutput("MatrixCircleFindNum"), new object[] { result.FoundCount });

		var statuses = new object[cellCount];
		var fitErrors = new object[cellCount];
		var edgePointNums = new object[cellCount];
		var caliperBoxNums = new object[cellCount];
		var detectCaliperBoxNums = new object[cellCount];
		var caliperBoxStatuses = new object[cellCount];
		var detectCaliperBoxStatuses = new object[cellCount];
		var circleCenterXs = new object[cellCount];
		var circleCenterYs = new object[cellCount];
		var circleInnerRadii = new object[cellCount];
		var circleRadii = new object[cellCount];
		var circleStartAngles = new object[cellCount];
		var circleAngleExtends = new object[cellCount];
		var roiCenterXs = new object[cellCount];
		var roiCenterYs = new object[cellCount];
		var roiWidths = new object[cellCount];
		var roiHeights = new object[cellCount];
		var roiAngles = new object[cellCount];
		var detectAnnulusCenterXs = new object[cellCount];
		var detectAnnulusCenterYs = new object[cellCount];
		var detectAnnulusInnerRadii = new object[cellCount];
		var detectAnnulusOuterRadii = new object[cellCount];
		var detectAnnulusStartAngles = new object[cellCount];
		var detectAnnulusAngleExtends = new object[cellCount];
		var contourXs = new List<object>();
		var contourYs = new List<object>();
		var contourStatuses = new List<object>();
		var caliperCenterXs = new List<object>();
		var caliperCenterYs = new List<object>();
		var caliperWidths = new List<object>();
		var caliperHeights = new List<object>();
		var caliperAngles = new List<object>();
		var detectCaliperCenterXs = new List<object>();
		var detectCaliperCenterYs = new List<object>();
		var detectCaliperWidths = new List<object>();
		var detectCaliperHeights = new List<object>();
		var detectCaliperAngles = new List<object>();

		for (int at = 0; at < cellCount; at++)
		{
			MatrixCircleCellResult cell = result.Cells[at];
			CircleFindOutcome outcome = cell.Outcome;
			statuses[at] = cell.Status;
			fitErrors[at] = outcome == null ? 0f : (float)outcome.FitError;
			edgePointNums[at] = outputContour && outcome != null ? outcome.ContourPoints.Count : 0;
			caliperBoxNums[at] = outcome == null ? 0 : outcome.CaliperBoxes.Count;
			detectCaliperBoxNums[at] = outcome == null ? 0 : outcome.DetectCaliperBoxes.Count;
			caliperBoxStatuses[at] = cell.Status;
			detectCaliperBoxStatuses[at] = cell.Status;

			// 找到的圆（内径=圆半径=拟合半径；未找到的格填 0，不用格中心冒充结果）。
			circleCenterXs[at] = outcome == null ? 0f : (float)outcome.CircleCenterX;
			circleCenterYs[at] = outcome == null ? 0f : (float)outcome.CircleCenterY;
			circleInnerRadii[at] = outcome == null ? 0f : (float)outcome.CircleRadius;
			circleRadii[at] = outcome == null ? 0f : (float)outcome.CircleRadius;
			circleStartAngles[at] = 0f;
			circleAngleExtends[at] = 360f;

			// 单格的检测区域就是该格的搜索环，外接矩形即 2×外径（同 CircleFindModule.PublishResult 的 ROI 口径）。
			roiCenterXs[at] = (float)cell.CenterX;
			roiCenterYs[at] = (float)cell.CenterY;
			roiWidths[at] = (float)(grid.Radius * 2d);
			roiHeights[at] = (float)(grid.Radius * 2d);
			roiAngles[at] = 0f;

			detectAnnulusCenterXs[at] = (float)cell.CenterX;
			detectAnnulusCenterYs[at] = (float)cell.CenterY;
			detectAnnulusInnerRadii[at] = (float)grid.MinRadius;
			detectAnnulusOuterRadii[at] = (float)grid.Radius;
			detectAnnulusStartAngles[at] = 0f;
			detectAnnulusAngleExtends[at] = 360f;

			if (outcome == null)
			{
				continue;
			}
			if (outputContour)
			{
				for (int point = 0; point < outcome.ContourPoints.Count; point++)
				{
					contourXs.Add((float)outcome.ContourPoints[point].X);
					contourYs.Add((float)outcome.ContourPoints[point].Y);
					contourStatuses.Add(point < outcome.PointStatus.Count ? outcome.PointStatus[point] : 0);
				}
			}
			foreach (CaliperBox box in outcome.CaliperBoxes)
			{
				caliperCenterXs.Add((float)box.CenterX);
				caliperCenterYs.Add((float)box.CenterY);
				caliperWidths.Add((float)box.Width);
				caliperHeights.Add((float)box.Height);
				caliperAngles.Add((float)box.AngleDegrees);
			}
			foreach (CaliperBox box in outcome.DetectCaliperBoxes)
			{
				detectCaliperCenterXs.Add((float)box.CenterX);
				detectCaliperCenterYs.Add((float)box.CenterY);
				detectCaliperWidths.Add((float)box.Width);
				detectCaliperHeights.Add((float)box.Height);
				detectCaliperAngles.Add((float)box.AngleDegrees);
			}
		}

		PublishOutputValue(RequireOutput("OutputCircleAnnulusStatus"), statuses);

		SevIO outputAnnulus = RequireOutput("OutputCircleAnnulus");
		PublishOutputValue(outputAnnulus.Children["CircleCenterPoint"].Children["CircleCenterX"], circleCenterXs);
		PublishOutputValue(outputAnnulus.Children["CircleCenterPoint"].Children["CircleCenterY"], circleCenterYs);
		PublishOutputValue(outputAnnulus.Children["CircleInnerRadius"], circleInnerRadii);
		PublishOutputValue(outputAnnulus.Children["CircleRadius"], circleRadii);
		PublishOutputValue(outputAnnulus.Children["CircleStartAngle"], circleStartAngles);
		PublishOutputValue(outputAnnulus.Children["CircleAngleExtend"], circleAngleExtends);

		PublishOutputValue(RequireOutput("FitError"), fitErrors);

		SevIO contour = RequireOutput("CircleCoutourPoint");
		PublishOutputValue(contour.Children["EdgePointX"], contourXs.ToArray());
		PublishOutputValue(contour.Children["EdgePointY"], contourYs.ToArray());
		PublishOutputValue(RequireOutput("EdgePointStatus"), contourStatuses.ToArray());
		PublishOutputValue(RequireOutput("EdgePointNum"), edgePointNums);

		SevIO roiPort = RequireOutput("ROI");
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterX"], roiCenterXs);
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterY"], roiCenterYs);
		PublishOutputValue(roiPort.Children["DetectWidth"], roiWidths);
		PublishOutputValue(roiPort.Children["DetectHeight"], roiHeights);
		PublishOutputValue(roiPort.Children["DetectAngle"], roiAngles);

		SevIO roiAnnulus = RequireOutput("ROIAnnulus");
		PublishOutputValue(roiAnnulus.Children["DetectAnnulusCenterPoint"].Children["DetectAnnulusCenterX"], detectAnnulusCenterXs);
		PublishOutputValue(roiAnnulus.Children["DetectAnnulusCenterPoint"].Children["DetectAnnulusCenterY"], detectAnnulusCenterYs);
		PublishOutputValue(roiAnnulus.Children["DetectAnnulusInnerRadius"], detectAnnulusInnerRadii);
		PublishOutputValue(roiAnnulus.Children["DetectAnnulusOuterRadius"], detectAnnulusOuterRadii);
		PublishOutputValue(roiAnnulus.Children["DetectAnnulusStartAngle"], detectAnnulusStartAngles);
		PublishOutputValue(roiAnnulus.Children["DetectAnnulusAngleExtend"], detectAnnulusAngleExtends);

		PublishOutputValue(RequireOutput("CaliperBoxStatus"), caliperBoxStatuses);
		PublishOutputValue(RequireOutput("CaliperBoxNum"), caliperBoxNums);
		SevIO caliperBox = RequireOutput("CaliperBox");
		PublishOutputValue(caliperBox.Children["CaliperCenterPoint"].Children["CaliperCenterX"], caliperCenterXs.ToArray());
		PublishOutputValue(caliperBox.Children["CaliperCenterPoint"].Children["CaliperCenterY"], caliperCenterYs.ToArray());
		PublishOutputValue(caliperBox.Children["CaliperWidth"], caliperWidths.ToArray());
		PublishOutputValue(caliperBox.Children["CaliperHeight"], caliperHeights.ToArray());
		PublishOutputValue(caliperBox.Children["CaliperAngle"], caliperAngles.ToArray());

		PublishOutputValue(RequireOutput("DetectCaliperBoxStatus"), detectCaliperBoxStatuses);
		PublishOutputValue(RequireOutput("DetectCaliperBoxNum"), detectCaliperBoxNums);
		SevIO detectCaliperBox = RequireOutput("DetectCaliperBox");
		PublishOutputValue(detectCaliperBox.Children["DetectCaliperCenterPoint"].Children["DetectCaliperCenterX"],
			detectCaliperCenterXs.ToArray());
		PublishOutputValue(detectCaliperBox.Children["DetectCaliperCenterPoint"].Children["DetectCaliperCenterY"],
			detectCaliperCenterYs.ToArray());
		PublishOutputValue(detectCaliperBox.Children["DetectCaliperWidth"], detectCaliperWidths.ToArray());
		PublishOutputValue(detectCaliperBox.Children["DetectCaliperHeight"], detectCaliperHeights.ToArray());
		PublishOutputValue(detectCaliperBox.Children["DetectCaliperAngle"], detectCaliperAngles.ToArray());
	}

	/// <summary>
	/// 读屏蔽区多边形（<c>ExternRoiType</c>）：ROISelecter 写回归一化坐标
	/// （ROISelecter.cs:2585-2610 → <c>GetNormalizeParseBytes</c>），按图像尺寸换算为像素；
	/// 再叠加上游继承的 <c>InputBlindPolygonString</c>（口径同 CircleFindModule.ReadBlindAreas）。
	/// </summary>
	private List<(float[] Xs, float[] Ys)> ReadBlindAreas(int width, int height)
	{
		List<(float[] Xs, float[] Ys)> areas = new List<(float[] Xs, float[] Ys)>();
		if (TryGetBinaryParam("ExternRoiType", out byte[] data) && data != null && data.Length > 0)
		{
			foreach (RoiPolygon polygon in SevRoiCodec.ParseBlindAreas(data))
			{
				int count = (int)polygon.nVertexNum;
				if (count < 3)
				{
					continue;
				}
				float[] xs = new float[count];
				float[] ys = new float[count];
				for (int at = 0; at < count; at++)
				{
					xs[at] = polygon.stVertexPoints[at].fX * width;
					ys[at] = polygon.stVertexPoints[at].fY * height;
				}
				areas.Add((xs, ys));
			}
		}
		areas.AddRange(ReadInheritedBlindAreas());
		return areas;
	}

	/// <summary>
	/// 读上游屏蔽区（<c>InputBlindPolygonString</c>）：端口按索引取字符串数组，元素内是逗号分隔的
	/// 扁平坐标 X0,Y0,X1,Y1,...（像素值），单个多边形最多 32 点、最多 64 个多边形
	/// （证据同 CircleFindModule.ReadInheritedBlindAreas，源自 IMVSBinaryModu.dll 的解析函数）。
	/// </summary>
	private List<(float[] Xs, float[] Ys)> ReadInheritedBlindAreas()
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
				areas.Add(ParseInheritedBlindArea(single));
			}
			return areas;
		}
		if (count > 64)
		{
			throw new InvalidOperationException($"上游屏蔽区字符串数量 {count} 超过原厂上限 64");
		}
		for (int at = 0; at < count; at++)
		{
			if (port.GetValue(ExecuteCount, at) is string text && !string.IsNullOrWhiteSpace(text))
			{
				areas.Add(ParseInheritedBlindArea(text));
			}
		}
		return areas;
	}

	private static (float[] Xs, float[] Ys) ParseInheritedBlindArea(string text)
	{
		string[] tokens = text.Split(',');
		if (tokens.Length % 2 != 0)
		{
			throw new InvalidOperationException($"上游屏蔽区字符串坐标不成对（{tokens.Length} 个数值）：{text}");
		}
		int points = tokens.Length / 2;
		if (points < 3)
		{
			throw new InvalidOperationException($"上游屏蔽区字符串多边形点数不足 3（{points}）：{text}");
		}
		if (points > 32)
		{
			throw new InvalidOperationException($"上游屏蔽区字符串多边形点数超过原厂上限 32（{points}）：{text}");
		}
		float[] xs = new float[points];
		float[] ys = new float[points];
		for (int at = 0; at < points; at++)
		{
			xs[at] = ParseInheritedCoordinate(tokens[at * 2], text);
			ys[at] = ParseInheritedCoordinate(tokens[at * 2 + 1], text);
		}
		return (xs, ys);
	}

	private static float ParseInheritedCoordinate(string token, string source)
	{
		if (!float.TryParse(token.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
		{
			throw new InvalidOperationException($"上游屏蔽区字符串含无法解析的坐标 \"{token}\"：{source}");
		}
		return value;
	}

	private static bool IsInAnyPolygon(double x, double y, List<(float[] Xs, float[] Ys)> areas)
	{
		foreach ((float[] xs, float[] ys) in areas)
		{
			if (IsInPolygon(x, y, xs, ys))
			{
				return true;
			}
		}
		return false;
	}

	/// <summary>奇偶射线法（与 HALCON select_region_point 的闭合多边形口径一致）。</summary>
	private static bool IsInPolygon(double x, double y, float[] xs, float[] ys)
	{
		bool inside = false;
		for (int at = 0, previous = xs.Length - 1; at < xs.Length; previous = at++)
		{
			if ((ys[at] > y) != (ys[previous] > y) &&
				x < (xs[previous] - xs[at]) * (y - ys[at]) / (ys[previous] - ys[at]) + xs[at])
			{
				inside = !inside;
			}
		}
		return inside;
	}

	/// <summary>发布屏蔽区结果端口（多边形点数 / 顶点 X-Y / 字符串）。</summary>
	private void PublishBlindAreas(List<(float[] Xs, float[] Ys)> areas)
	{
		SevIO polygonPort = RequireOutput("BlindPolygon");
		SevIO stringPort = RequireOutput("BlindPolygonString");
		object[] pointNums = new object[areas.Count];
		object[] xsByPolygon = new object[areas.Count];
		object[] ysByPolygon = new object[areas.Count];
		object[] strings = new object[areas.Count];
		for (int at = 0; at < areas.Count; at++)
		{
			(float[] xs, float[] ys) = areas[at];
			pointNums[at] = xs.Length;
			xsByPolygon[at] = xs;
			ysByPolygon[at] = ys;
			strings[at] = FormatPolygonString(xs, ys);
		}
		PublishOutputValue(polygonPort.Children["BlindPolygonPointNum"], pointNums);
		PublishOutputValue(polygonPort.Children["BlindPolygonPoints"].Children["BlindPolygonPointsX"], xsByPolygon);
		PublishOutputValue(polygonPort.Children["BlindPolygonPoints"].Children["BlindPolygonPointsY"], ysByPolygon);
		PublishOutputValue(stringPort, strings);
	}

	private static string FormatPolygonString(float[] xs, float[] ys)
	{
		string[] pairs = new string[xs.Length];
		for (int at = 0; at < xs.Length; at++)
		{
			pairs[at] = xs[at].ToString("0.###", CultureInfo.InvariantCulture) + "," + ys[at].ToString("0.###", CultureInfo.InvariantCulture);
		}
		return string.Join(",", pairs);
	}

	/// <summary>
	/// 位置修正（夹具）：原厂只在夹具有效时把输入 10 个值原样透传到 OutputFixture*，不做坐标换算
	/// （口径同 CircleFindModule.PublishFixture：CVmAlgModuleBase::ProcessOutput 仅在状态为 1 时写 10 个叶子；
	/// 角度归一到 (-180,180]、缩放 0 按 1）。
	/// </summary>
	private void PublishFixture()
	{
		SevIO port = Outputs["Output Position Correction Info"];
		if (port == null)
		{
			throw new InvalidOperationException("阵列圆查找工具缺少输出端口 Output Position Correction Info（位置修正夹具）");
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
		for (int at = 0; at < sources.Length; at++)
		{
			if (Inputs[sources[at]]?.RelateIO == null)
			{
				return;
			}
			object raw = Inputs[sources[at]].GetValue(ExecuteCount, 0);
			if (raw == null)
			{
				return;
			}
			values[at] = Convert.ToDouble(raw, CultureInfo.InvariantCulture);
		}
		values[2] = FixtureNormalizeAngle(values[2]);
		values[7] = FixtureNormalizeAngle(values[7]);
		for (int at = 0; at < values.Length; at++)
		{
			if ((at == 3 || at == 4 || at == 8 || at == 9) && values[at] == 0.0)
			{
				values[at] = 1.0;
			}
		}
		for (int at = 0; at < targets.Length; at++)
		{
			PublishOutputValue(port.Children[targets[at]], new object[] { (float)values[at] });
		}
	}

	/// <summary>角度归一到 (-180,180]（原厂 IMVSImageFixtureModu 口径，同 CircleFindModule）。</summary>
	private static double FixtureNormalizeAngle(double angle)
	{
		double value = angle;
		while (value > 180.0)
		{
			value -= 360.0;
		}
		while (value < -180.0)
		{
			value += 360.0;
		}
		return value;
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"阵列圆查找工具缺少输出端口 {portName}（检查 IMVSMatrixCircleFindModu.xml 声明）");
	}

	private int ParseInt(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"阵列圆查找工具缺少参数 {key}（检查 IMVSMatrixCircleFindModuAlgorithm.xml 声明）");
		}
		return int.Parse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture);
	}

	private double ParseDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"阵列圆查找工具缺少参数 {key}（检查 IMVSMatrixCircleFindModuAlgorithm.xml 声明）");
		}
		return double.Parse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	private bool ParseBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"阵列圆查找工具缺少参数 {key}（检查 IMVSMatrixCircleFindModuAlgorithm.xml 声明）");
		}
		return bool.Parse(text.Trim());
	}
}
