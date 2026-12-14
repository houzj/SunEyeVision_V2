using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.Log;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ContourMatch;

/// <summary>
/// 轮廓匹配模块（原厂 Location/IMVSContourMatchModu）。
///
/// 原件模块类 IMVSContourMatchModuTool 带模型数据（<c>IsContainsModel = true</c>），
/// 模型由参数页「模板配置」窗训练产生，经二进制参数命令写回模块；执行时按模型匹配。
///
/// 模型命令协议（键名与语义取自迁移过来的原厂参数面板，证据见
/// <c>docs/collaboration/acceptance/轮廓匹配模块闭口-20261203.html</c>）：
/// - 读：<c>GetNextAddModelIndex</c>、<c>CandidateName{i}</c>、<c>CandidateData{i}</c>、<c>SelectedModule{i}</c>
/// - 写（字符串）：<c>SpareModelName</c>（新增前给名）、<c>ChooseSpareModelIndex</c>（选定要改的槽位）
/// - 写（二进制）：<c>AddSpareModel</c>、<c>ChangeSpareModel</c>、<c>ChangeSpareModelName</c>、
///   <c>DeleteCandidateByIndex</c>、<c>UpCandidate</c>、<c>DownCandidate</c>、<c>ClearCandidate</c>
/// </summary>
public class ContourMatchModule : SevModule
{
	/// <summary>模型槽位名参数前缀，实际键为 <c>CandidateName0</c> 起。</summary>
	private const string ModelNameKey = "CandidateName";

	/// <summary>模型槽位数据参数前缀，实际键为 <c>CandidateData0</c> 起。</summary>
	private const string ModelDataKey = "CandidateData";

	/// <summary>模型槽位选中标记前缀（"0"/"1"），实际键为 <c>SelectedModule0</c> 起。</summary>
	private const string ModelSelectedKey = "SelectedModule";

	/// <summary>
	/// 模型槽位训练参数记录前缀：训练时的行/列缩放范围与极向。
	/// 缩放范围在 HALCON 里是建模期属性，执行期用它判断运行页是否越界。
	/// </summary>
	private const string ModelTrainedKey = "CandidateTrained";

	/// <summary>下一个可用槽位序号（参数页新增模型前读取）。</summary>
	private const string NextModelIndexKey = "GetNextAddModelIndex";

	private string _pendingModelName;

	private int _selectedModelIndex = -1;

	/// <summary>由界面条目重建的形状模型缓存（槽位 → 模型字节）：连续运行每轮复用，不重复建模。</summary>
	private readonly Dictionary<int, byte[]> _rebuiltModels = new Dictionary<int, byte[]>();

	/// <summary>匹配轮廓点的进程内缓冲：每轮复用前先释放旧块，模块释放时再释放一次。</summary>
	private IntPtr _outlineBuffer = IntPtr.Zero;
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	// 模块名由基类写入（CreatModuleByInfo 另外再赋 StrModuleName），不要用可选参数，否则反射找不到构造。
	public ContourMatchModule(object param)
		: base(param, "IMVSContourMatchModu")
	{
	}

	/// <summary>原件带模型（IMVSContourMatchModuTool.IsContainsModel = true），模型因此参与撤销重做。</summary>
	public override bool IsContainsModel => true;

	/// <summary>释放模块时回收匹配轮廓点的进程内缓冲。</summary>
	public override void Dispose()
	{
		if (_outlineBuffer != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(_outlineBuffer);
			_outlineBuffer = IntPtr.Zero;
		}
		base.Dispose();
	}

	/// <summary>
	/// 模块创建完成后建立参数对象：原厂 <c>ContourMatchParam</c> 构造时即建立 ROI 管理器，
	/// 首次创建时把默认 ROI（全图）写进 <c>RoiType</c>、把「无屏蔽区」写进 <c>ExternRoiType</c>，
	/// 参数页的 ROI 区域才有可读数据。已存在（重开方案）时保持原值，不覆盖用户设置。
	/// 同时刷新 <c>GetNextAddModelIndex</c>，保证重开方案后参数页仍能拿到正确槽位号。
	/// </summary>
	protected override void OnModuleCreated()
	{
		ContourMatchParam contourParam = new ContourMatchParam(ID);
		if (!HasBinaryParam(contourParam.RoiManager.RoiName))
		{
			contourParam.RoiManager.SetDrawRoi();
		}
		if (!HasBinaryParam("ExternRoiType"))
		{
			contourParam.EnsureEmptyExternRoi();
		}
		RefreshNextModelIndex();
	}

	/// <summary>字符串命令：新增前的模板名、「要修改哪个槽位」、以及模型参与匹配的勾选状态。</summary>
	protected override void OnParamChanged(string key, string value)
	{
		switch (key)
		{
			case "SpareModelName":
				_pendingModelName = value;
				break;
			case "ChooseSpareModelIndex":
				_selectedModelIndex = ParseIndex(value, key);
				break;
			case "SelectedModule":
				ApplySelectedCommand(value);
				break;
		}
	}

	/// <summary>原厂写法是「序号,状态」一条字符串（ModelItem.cs:409-411），这里落到 <c>SelectedModule{i}</c>。</summary>
	private void ApplySelectedCommand(string value)
	{
		string[] parts = (value ?? string.Empty).Split(',');
		if (parts.Length != 2)
		{
			throw new InvalidOperationException($"模型选中命令格式无效：\"{value}\"（应为「序号,0/1」）");
		}
		int index = ParseIndex(parts[0].Trim(), "SelectedModule");
		if (index >= ModelCount())
		{
			throw new InvalidOperationException($"模型选中命令的序号 {index} 超出范围（当前 {ModelCount()} 个模型）");
		}
		SetParamValue(ModelSelectedKey + index, parts[1].Trim() == "1" ? "1" : "0");
	}

	/// <summary>二进制命令：模型槽位的增、改、改名、删除、上下移、清空。</summary>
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
	/// 执行：取输入图像 → 用已训练且勾选的模板匹配 → 发布匹配结果。
	/// 一个可用模板都没有时直接报错：原厂执行期不做现场建模（证据见验收文档 10.2 ProcessAlg 链路）。
	/// 参数逐个对应 HALCON 查找算子形参，取值与校验见 <see cref="BuildSearch"/>。
	/// </summary>
	/// <summary>
	/// 读输入图像：与框架标准口径一致（见 CircleFindModule.ReadInputImage /
	/// SevModule.ValidateImageInputIntegrity），同时兼容 ImageData 直传与 chunk（共享内存通道）两种上游形式。
	/// </summary>
	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"];
		SevIO leaf = port?.Children["InImage"];
		object raw = leaf?.GetValue(ExecuteCount, 0);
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
					$"轮廓匹配未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，尺寸={width}x{height}，格式={pixelFormat}");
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
			$"轮廓匹配未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}，请求轮={ExecuteCount}");
	}

	private int ReadLeafInt(string portName, string leafName)
	{
		// 图像宽/高/格式叶子端口的 ExecuteCount 常比 InImage 端口领先一轮
		// （实测请求轮=N、端口轮=N+1，GetValue 计数校验会返回 null）。
		// 与框架渲染层口径一致，用 uint.MaxValue 取该端口最新值，跳过轮次校验。
		object value = Inputs[portName]?.Children[leafName]?.GetValue(uint.MaxValue, 0);
		return value == null ? 0 : Convert.ToInt32(value, CultureInfo.InvariantCulture);
	}

	public override void ExecuteModule()
	{
		ImageData image = ReadInputImage();
		// 【错位判据·临时】取证后删除：本轮取用的像素指纹，与图像源 [像素] 发布行对比。
		if (image.ImageBuffer.Length >= 8)
		{
			LogHelper.Info($"[像素] 取用 轮={ExecuteCount} 尺寸={image.Width}x{image.Height} "
				+ $"头={image.ImageBuffer[0]:X2}{image.ImageBuffer[1]:X2}{image.ImageBuffer[2]:X2}{image.ImageBuffer[3]:X2}"
				+ $"{image.ImageBuffer[4]:X2}{image.ImageBuffer[5]:X2}{image.ImageBuffer[6]:X2}{image.ImageBuffer[7]:X2} "
				+ $"实例={System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(image)}");
		}

		// 检测区域（ROI）与屏蔽区在匹配前作用到图像域：手册「ROI 区域可设置输入图像的检测区域」、
		// 「模块运行时不检测 ROI 区域中的屏蔽区域」。原厂 ProcessAlg（0x1800239b0）把整幅图 +
		// 掩膜（ROI−屏蔽区）+ ROI 形状交给算法，不裁图；HALCON 没有单独掩膜通道，等价做法是取域。
		List<List<(double X, double Y)>> roiPolygons = ReadRoiPolygonsPixels(image.Width, image.Height);
		List<List<(double X, double Y)>> blindPolygons = ReadBlindPolygonsPixels(image.Width, image.Height);
		ResolveRoi((uint)image.Width, (uint)image.Height,
			out double roiX, out double roiY, out double roiW, out double roiH, out double roiAngleDeg,
			roiPolygons);
		PublishRoiOutput(roiX, roiY, roiW, roiH, roiAngleDeg);

		try
		{
			bool matchAll = ParseBool("UseMatchAllMode", false);
			int polarity = ParseInt("Polarity", 1);
			ContourMatchSearch search = BuildSearch(matchAll);
			List<SelectedModel> models = CollectSelectedModels(polarity);
			if (matchAll)
			{
				foreach (SelectedModel model in models)
				{
					ValidateTrainedPolarity(model, polarity);
				}
				if (models.Count > 1)
				{
					EnsureSameTrainedPolarity(models);
				}
			}
			else
			{
				// 关闭「全部模板参与」时只有第一个勾选模板参与匹配，其余模板不参与，也不做校验。
				ValidateTrainedPolarity(models[0], polarity);
			}

			HObject halconImage = ContourMatchAlgorithm.ToHImage(image);
			// 检测域 = 检测区域 − 屏蔽区；返回 null 表示整幅图（未绘制 ROI 且无屏蔽区）。
			HObject searchImage = ContourMatchAlgorithm.ApplyDetectRegion(
				halconImage, image.Width, image.Height, roiX, roiY, roiW, roiH, roiAngleDeg,
				roiPolygons, blindPolygons);
			HObject matchImage = searchImage ?? halconImage;
			List<ContourMatchResult> results;
			try
			{
				results = matchAll
					? MatchAllModels(matchImage, models, search)
					: MatchFirstModel(matchImage, models[0], search);
			}
			finally
			{
				searchImage?.Dispose();
				halconImage.Dispose();
			}

			if (results.Count > search.MaxMatches)
			{
				results.RemoveRange(search.MaxMatches, results.Count - search.MaxMatches);
			}
			SortResults(results, ParseInt("SortType", 2));

			PublishMatchResults(results);
			PublishBlindAreas(blindPolygons);
			PublishMask(image, roiX, roiY, roiW, roiH, roiAngleDeg, roiPolygons, blindPolygons);
		}
		catch (Exception ex)
		{
			// 记录完整异常（含 InnerException / HALCON 错误码），否则上层只看到 "Error in the application"，无法定位。
			LogHelper.Error($"[匹配异常] {ex}");
			// 原厂 NG 轮仍把声明的结果字段写全：失败时匹配类结果按空集合写入，
			// 检测区域已在上面写入，因此结果区仍有 ROI、状态为 NG。
			PublishMatchResults(new List<ContourMatchResult>());
			PublishBlindAreas(blindPolygons);
			PublishMask(image, roiX, roiY, roiW, roiH, roiAngleDeg, roiPolygons, blindPolygons);
			throw;
		}
	
		PublishFixture();
	}

	/// <summary>
	/// 位置修正（夹具）：原厂只在夹具有效时把输入 10 个值原样透传到 OutputFixture*。
	/// 证据：IMVSCircleFindModu.dll <c>FUN_18000bba0 @0x18000bba0</c>（CVmAlgModuleBase::ProcessOutput）
	/// 仅当 moduleState+0xc == 1 时写 10 个 OutputFixture* 叶子，不做坐标换算；
	/// 取值与归一化见 IMVSImageFixtureModu.dll <c>FUN_180008100 @0x180008100</c>：
	/// 逐项取值（任一缺失即无效）、角度归一到 (-180,180]、缩放 0 按 1。
	/// 工具层不做坐标变换（原厂亦不做），下游按该信息自行修正。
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
			values[i] = Convert.ToDouble(raw, System.Globalization.CultureInfo.InvariantCulture);
		}
		values[2] = FixtureNormalizeAngle(values[2]);
		values[7] = FixtureNormalizeAngle(values[7]);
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

	/// <summary>角度归一到 (-180,180]（原厂 IMVSImageFixtureModu.dll FUN_180008100 口径）。</summary>
	private static double FixtureNormalizeAngle(double angle)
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
	/// 按声明结构发布匹配类结果（空集合表示本轮无命中或匹配失败）。
	/// 输出端口分组与原厂 IMVSContourMatchModu.xml 逐字相同：MatchRect / Match Point 是组合端口，
	/// 其余是 Output 分类下的平级 Filter。
	/// </summary>
	private void PublishMatchResults(List<ContourMatchResult> results)
	{
		// 原厂 LimitJudge（0x22ee0）在 ProcessOutput 之前跑：逐条限值判定写入 MatchStatus，
		// 模块结果状态 = 个数限值 与 全部条目判定 的与。结果状态交给执行引擎写 ModuStatus（不自报伪值）。
		bool[] matchStatuses = EvaluateMatchStatuses(results);
		ReportedResultOk = IsCountWithinLimit(results.Count) && AllPassed(matchStatuses);
		PublishOutputValue(Outputs["MatchNum"], new object[] { results.Count });
		// 声明里 MatchStatus 是逐条数组（Display 用 ArrayMatch 与匹配框对齐），按原厂判据给「该条是否通过限值」。
		PublishOutputValue(Outputs["MatchStatus"], Array.ConvertAll(matchStatuses, passed => (object)(passed ? 1 : 0)));

		// 原厂这些结果参数声明为 float（ContourMatch.xml:97-103：MatchBoxCenterX / MatchBoxCenterY /
		// MatchBoxWidth / MatchBoxHeight / MatchBoxAngle 均 ValueType="float"）。
		// 按 float 发布，界面与结果表显示的位数才与原件一致；用 double 会多出 8 位小数
		// （实测 654.949805… / -4.3383265，原件为 652.0508 / -9.27664）。
		SevIO matchRect = Outputs["MatchRect"];
		SevIO matchRectCenter = matchRect.Children["MatchRectCenter"];
		PublishOutputValue(matchRectCenter.Children["MatchBoxCenterX"], results.ConvertAll(p => (object)(float)p.BoxCenterX).ToArray());
		PublishOutputValue(matchRectCenter.Children["MatchBoxCenterY"], results.ConvertAll(p => (object)(float)p.BoxCenterY).ToArray());
		PublishOutputValue(matchRect.Children["MatchBoxWidth"], results.ConvertAll(p => (object)(float)p.Width).ToArray());
		PublishOutputValue(matchRect.Children["MatchBoxHeight"], results.ConvertAll(p => (object)(float)p.Height).ToArray());
		PublishOutputValue(matchRect.Children["MatchBoxAngle"], results.ConvertAll(p => (object)(float)p.BoxAngleDeg).ToArray());

		SevIO matchPoint = Outputs["Match Point"];
		PublishOutputValue(matchPoint.Children["MatchPointX"], results.ConvertAll(p => (object)(float)p.CenterX).ToArray());
		PublishOutputValue(matchPoint.Children["MatchPointY"], results.ConvertAll(p => (object)(float)p.CenterY).ToArray());

		PublishOutputValue(Outputs["MatchScale"], results.ConvertAll(p => (object)(float)p.Scale).ToArray());
		PublishOutputValue(Outputs["MatchScaleX"], results.ConvertAll(p => (object)(float)p.ScaleX).ToArray());
		PublishOutputValue(Outputs["MatchScaleY"], results.ConvertAll(p => (object)(float)p.ScaleY).ToArray());
		PublishOutputValue(Outputs["MatchModelIndex"], results.ConvertAll(p => (object)p.ModelIndex).ToArray());
		PublishOutputValue(Outputs["MatchModelName"], results.ConvertAll(p => (object)p.ModelName).ToArray());
		PublishOutputValue(Outputs["MatchScore"], results.ConvertAll(p => (object)(float)p.Score).ToArray());
		// SkewX 不发布：原厂逐匹配项透传算法结果结构偏移 0x30 的倾斜角
		// （IMVSContourMatchModu.dll CIMVSContourMatchModu::ProcessOutput @0x180023d00：
		//  FUN_180020fb0(..., puVar17[0xc], "SkewX", i)），
		// 当前算法用 HALCON FindShapeModels，只返回 row/column/angle/score/modelIndex，无仿射倾斜量
		// （MatchScaleX/Y 同样恒为 1）。按「不静默给错值」保留端口缺口，待算法具备仿射匹配后再接入。
		// 原厂 ProcessOutput 对轮廓输出有两道门控（SetParam 分别写 this+0x15dd4 / this+0x15dd5）：
		// OutLineEnable 默认 True 控制 MatchOutline，OutLinePointEnable 默认 False 控制 ContourPoints/ContourIndex。
		PublishMatchOutline(results, ParseBool("OutLineEnable", true), ParseBool("OutLinePointEnable", false));
		if (results.Count > 0)
		{
			LogHelper.Debug(
				$"轮廓匹配结果:第1条 中心=({results[0].CenterX:F3},{results[0].CenterY:F3})"
				+ $" 宽={results[0].Width:F3} 高={results[0].Height:F3} 角={results[0].AngleDeg:F6} 分={results[0].Score:F6}"
				+ $" 轮廓点={results[0].Outline.Count}");
		}
	}

	/// <summary>限值判定的单精度容差（原厂 LimitJudge 内联常量 1.1920929e-07）。</summary>
	private const float LimitEpsilon = 1.1920929e-07f;

	/// <summary>
	/// 逐条限值判定（原厂 IMVSContourMatchModu.dll <c>CIMVSContourMatchModu::LimitJudge @0x22ee0</c>）。
	///
	/// 每条匹配项依次比较（字段索引取自原厂 <c>pfVar15[n]</c>）：
	/// <c>[4]</c> 匹配框角度、<c>[7]</c> MatchScale、<c>[8]</c> MatchScaleX、<c>[9]</c> MatchScaleY、
	/// <c>[10]</c> MatchScore、<c>[5]/[6]</c> MatchPointX/Y、<c>[0]/[1]</c> MatchBoxCenterX/Y；
	/// 任一「启用且越界」即该条判 NG。
	/// 越界判据：<c>value &lt; low - 1.1920929e-07</c> 或 <c>high + 1.1920929e-07 &lt; value</c>（原厂 FUN_18001c690）。
	/// </summary>
	private bool[] EvaluateMatchStatuses(List<ContourMatchResult> results)
	{
		bool angleEnabled = ParseBool("AngleLimitEnable", false);
		float angleLow = (float)ParseDouble("AngleLimitLow", -180.0);
		float angleHigh = (float)ParseDouble("AngleLimitHigh", 180.0);

		bool scaleEnabled = ParseBool("ScaleLimitEnable", false);
		float scaleLow = (float)ParseDouble("ScaleLimitLow", 0.1);
		float scaleHigh = (float)ParseDouble("ScaleLimitHigh", 10.0);

		bool scaleXEnabled = ParseBool("ScaleXLimitEnable", false);
		float scaleXLow = (float)ParseDouble("ScaleXLimitLow", 0.1);
		float scaleXHigh = (float)ParseDouble("ScaleXLimitHigh", 10.0);

		bool scaleYEnabled = ParseBool("ScaleYLimitEnable", false);
		float scaleYLow = (float)ParseDouble("ScaleYLimitLow", 0.1);
		float scaleYHigh = (float)ParseDouble("ScaleYLimitHigh", 10.0);

		bool scoreEnabled = ParseBool("ScoreLimitEnable", false);
		float scoreLow = (float)ParseDouble("ScoreLimitLow", 0.0);
		float scoreHigh = (float)ParseDouble("ScoreLimitHigh", 1.0);

		bool pointXEnabled = ParseBool("MatchPointXLimitEnable", false);
		float pointXLow = (float)ParseDouble("MatchPointXLimitLow", -99999.0);
		float pointXHigh = (float)ParseDouble("MatchPointXLimitHigh", 99999.0);

		bool pointYEnabled = ParseBool("MatchPointYLimitEnable", false);
		float pointYLow = (float)ParseDouble("MatchPointYLimitLow", -99999.0);
		float pointYHigh = (float)ParseDouble("MatchPointYLimitHigh", 99999.0);

		bool boxXEnabled = ParseBool("BoxPointXLimitEnable", false);
		float boxXLow = (float)ParseDouble("BoxPointXLimitLow", -99999.0);
		float boxXHigh = (float)ParseDouble("BoxPointXLimitHigh", 99999.0);

		bool boxYEnabled = ParseBool("BoxPointYLimitEnable", false);
		float boxYLow = (float)ParseDouble("BoxPointYLimitLow", -99999.0);
		float boxYHigh = (float)ParseDouble("BoxPointYLimitHigh", 99999.0);

		bool[] statuses = new bool[results.Count];
		for (int i = 0; i < results.Count; i++)
		{
			ContourMatchResult item = results[i];
			// 原厂比较的是 float 结构体字段：先按 float 截断再比，避免 double 精度把边界值判反。
			statuses[i] =
				IsValueWithinLimit((float)item.BoxAngleDeg, angleEnabled, angleLow, angleHigh)
				&& IsValueWithinLimit((float)item.Scale, scaleEnabled, scaleLow, scaleHigh)
				&& IsValueWithinLimit((float)item.ScaleX, scaleXEnabled, scaleXLow, scaleXHigh)
				&& IsValueWithinLimit((float)item.ScaleY, scaleYEnabled, scaleYLow, scaleYHigh)
				&& IsValueWithinLimit((float)item.Score, scoreEnabled, scoreLow, scoreHigh)
				&& IsValueWithinLimit((float)item.CenterX, pointXEnabled, pointXLow, pointXHigh)
				&& IsValueWithinLimit((float)item.CenterY, pointYEnabled, pointYLow, pointYHigh)
				&& IsValueWithinLimit((float)item.BoxCenterX, boxXEnabled, boxXLow, boxXHigh)
				&& IsValueWithinLimit((float)item.BoxCenterY, boxYEnabled, boxYLow, boxYHigh);
		}
		return statuses;
	}

	/// <summary>个数限值（原厂 FUN_18001c6d0）：启用且 count 越界即模块 NG，整数无容差。</summary>
	private bool IsCountWithinLimit(int count)
	{
		if (!ParseBool("NumLimitEnable", false))
		{
			return true;
		}
		int low = ParseInt("NumLimitLow", 0);
		int high = ParseInt("NumLimitHigh", 99999);
		return !(count < low || high < count);
	}

	private static bool IsValueWithinLimit(float value, bool enabled, float low, float high)
	{
		if (!enabled)
		{
			return true;
		}
		return !(value < low - LimitEpsilon || high + LimitEpsilon < value);
	}

	private static bool AllPassed(bool[] statuses)
	{
		for (int i = 0; i < statuses.Length; i++)
		{
			if (!statuses[i])
			{
				return false;
			}
		}
		return true;
	}

	/// <summary>
	/// 发布匹配轮廓结果：<c>MatchOutline</c>（pointset：x、y、分数、模型遍历序号）+ <c>MatchOutlineNum</c>（点数）
	/// + <c>ContourPointsX/Y</c>（按模型顺序拼接的点坐标数组）+ <c>ContourIndex</c>（每个点所属模型遍历序号）。
	///
	/// 口径取自原厂 IMVSContourMatchModu.dll <c>CIMVSContourMatchModu::ProcessOutput @0x180023d00</c>：
	/// - <c>MatchOutlineNum</c> 每轮都发布（轮廓关闭时为 0，对应原厂 local_36c 保持 0）；
	/// - <c>MatchOutline</c> 只在 <c>OutLineEnable</c>（SetParam 写 this+0x15dd4）为真时发布；
	/// - <c>ContourPointsX/Y</c> 与 <c>ContourIndex</c> 需 <c>OutLineEnable</c> 与 <c>OutLinePointEnable</c>
	///   （this+0x15dd5）同时为真——原厂在 OutLineEnable 为假时直接跳过整段，单开点开关也不会发布；
	/// - 三个数组长度都等于点数，元素顺序与点集相同，索引值取模型遍历序号（非点序号、非槽位号）。
	/// </summary>
	private void PublishMatchOutline(List<ContourMatchResult> results, bool outlineEnabled, bool outlinePointsEnabled)
	{
		List<ContourOutlinePoint> points = new List<ContourOutlinePoint>();
		if (outlineEnabled)
		{
			foreach (ContourMatchResult result in results)
			{
				points.AddRange(result.Outline);
			}
		}
		PublishOutputValue(Outputs["MatchOutlineNum"], new object[] { points.Count });
		if (!outlineEnabled)
		{
			return;
		}
		if (points.Count == 0)
		{
			PublishOutputValue(Outputs["MatchOutline"], Array.Empty<object>());
			return;
		}
		const int PointSize = 16;
		byte[] bytes = new byte[points.Count * PointSize];
		for (int i = 0; i < points.Count; i++)
		{
			Buffer.BlockCopy(BitConverter.GetBytes(points[i].X), 0, bytes, i * PointSize, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(points[i].Y), 0, bytes, i * PointSize + 4, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(points[i].Score), 0, bytes, i * PointSize + 8, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(points[i].Index), 0, bytes, i * PointSize + 12, 4);
		}
		// 释放上一轮的点集缓冲，避免连续运行累积内存。
		if (_outlineBuffer != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(_outlineBuffer);
			_outlineBuffer = IntPtr.Zero;
		}
		_outlineBuffer = Marshal.AllocHGlobal(bytes.Length);
		Marshal.Copy(bytes, 0, _outlineBuffer, bytes.Length);
		ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data chunk = new ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data();
		// 工具在服务端进程内：先按公开入口绑定指针（内部会置 IsMemory=true），
		// 再置回 false 让 GetData 直接按指针复制；跨进程由结果通道搬进命名共享内存。
		chunk.SetSharedMemoryReference(null, _outlineBuffer, bytes.Length);
		chunk.IsMemory = false;
		PublishOutputValue(Outputs["MatchOutline"], new object[] { chunk });

		if (!outlinePointsEnabled)
		{
			return;
		}
		SevIO contourPoints = Outputs["ContourPoints"];
		if (contourPoints == null)
		{
			throw new InvalidOperationException("轮廓匹配缺少输出端口 ContourPoints");
		}
		object[] xs = new object[points.Count];
		object[] ys = new object[points.Count];
		object[] indexes = new object[points.Count];
		for (int i = 0; i < points.Count; i++)
		{
			xs[i] = points[i].X;
			ys[i] = points[i].Y;
			indexes[i] = points[i].Index;
		}
		PublishOutputValue(contourPoints.Children["ContourPointsX"], xs);
		PublishOutputValue(contourPoints.Children["ContourPointsY"], ys);
		PublishOutputValue(Outputs["ContourIndex"], indexes);
	}

	/// <summary>
	/// 解析检测区域（像素坐标）。
	///
	/// 原厂检测区域来自参数页写入的 <c>RoiType</c> 二进制（归一化 <see cref="RoiBox"/>），
	/// 未绘制时创建期写的是全屏类型；<c>InputROI</c> 仅在已连接上游时覆盖参数 ROI。
	/// 任何情况下宽高必须大于 0：未绘制 ROI 时检测区域就是整幅图。
	/// </summary>
	private void ResolveRoi(uint imageWidth, uint imageHeight,
		out double centerX, out double centerY, out double width, out double height, out double angleDeg,
		List<List<(double X, double Y)>> roiPolygons)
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

		if (roiPolygons.Count > 0)
		{
			// 多边形检测区域：原厂结果里检测区域只有 box 型回读，这里按多边形外接框发布
			// （原厂多边形 ROI 的回读口径未取证，先给能对齐绘制范围的矩形）。
			List<(double X, double Y)> polygon = roiPolygons[0];
			double minX = double.MaxValue, minY = double.MaxValue;
			double maxX = double.MinValue, maxY = double.MinValue;
			foreach ((double X, double Y) point in polygon)
			{
				minX = Math.Min(minX, point.X);
				maxX = Math.Max(maxX, point.X);
				minY = Math.Min(minY, point.Y);
				maxY = Math.Max(maxY, point.Y);
			}
			centerX = (minX + maxX) / 2.0;
			centerY = (minY + maxY) / 2.0;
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
		}
	}

	/// <summary>
	/// 读参数页绘制的多边形检测区域（像素坐标）。原厂 <c>SetROI</c> 收的是 <c>IMvdShape</c>，
	/// 矩形与多边形都走同一入口（IMVSContourMatchModu.dll:?SetROI@…），
	/// 且 <c>ProcessAlg</c> 只取形状列表的**第一条**（0x1800239b0），这里同样只用第一条。
	/// </summary>
	private List<List<(double X, double Y)>> ReadRoiPolygonsPixels(int imageWidth, int imageHeight)
	{
		List<List<(double X, double Y)>> polygons = new List<List<(double X, double Y)>>();
		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null || data.Length < 2)
		{
			return polygons;
		}
		if (data[0] == (byte)RoiType.ROI_TYPE_IMAGE || data[0] == (byte)RoiType.ROI_TYPE_BOX)
		{
			// 全屏头 / 矩形走各自的解析分支。
			return polygons;
		}
		if (data[0] != (byte)RoiType.ROI_TYPE_POLYGON)
		{
			throw new NotSupportedException(
				$"轮廓匹配检测区域：ROI 类型 {data[0]} 尚未迁移（当前支持全屏 / 矩形 / 多边形）");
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
			throw new InvalidOperationException("轮廓匹配检测区域：多边形 ROI 解析结果为空");
		}
		return polygons;
	}

	/// <summary>
	/// 读取参数页绘制的矩形 ROI。原厂 ROI 二进制布局即 RoiBox 结构本身
	/// （<c>[bRoiType][bVersion][fCenterX][fCenterY][fWidth][fHeight][fAngle]</c>，归一化），
	/// 这里按图像尺寸还原成像素。
	/// </summary>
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

	/// <summary>
	/// 发布检测区域（ROI）结果。原厂服务端每轮都写这段结果（状态 NG 只影响显示颜色），
	/// 因此独立成方法并在匹配之前调用：模板未训练导致执行失败时也能画出检测区域。
	/// </summary>
	private void PublishRoiOutput(double roiX, double roiY, double roiW, double roiH, double roiAngleDeg)
	{
		SevIO roiPort = Outputs["ROI"];
		SevIO detectCenter = roiPort.Children["DetectRectCenterPoint"];
		PublishOutputValue(detectCenter.Children["DetectCenterX"], new object[] { roiX });
		PublishOutputValue(detectCenter.Children["DetectCenterY"], new object[] { roiY });
		PublishOutputValue(roiPort.Children["DetectWidth"], new object[] { roiW });
		PublishOutputValue(roiPort.Children["DetectHeight"], new object[] { roiH });
		// 原厂「检测区域角度」：相对水平方向的旋转角，顺时针为正（VM 手册·检测区域角度）。
		PublishOutputValue(roiPort.Children["DetectAngle"], new object[] { roiAngleDeg });
	}

	/// <summary>
	/// 读屏蔽区多边形并还原成像素坐标。原厂参数页把屏蔽区写在 <c>ExternRoiType</c>
	/// （<c>SevRoiCodec.ParseBlindAreas</c>，归一化顶点），运行期用它把检测区域挖空：
	/// 手册「模块运行时不检测 ROI 区域中的屏蔽区域」。
	/// </summary>
	/// <summary>
	/// 发布输出掩膜（<c>OutputMask</c>）：检测域内 255、域外 0，区域与匹配所用检测域完全一致
	/// （<see cref="ContourMatchAlgorithm.BuildDetectMask"/> 复用同一个 <c>BuildDetectRegion</c>）。
	/// 手册「输出掩膜根据检测区域和屏蔽区域计算」；未绘制 ROI 且无屏蔽区时为整幅 255。
	/// </summary>
	private void PublishMask(ImageData image, double centerX, double centerY, double roiWidth, double roiHeight,
		double angleDeg, List<List<(double X, double Y)>> roiPolygons, List<List<(double X, double Y)>> blindPolygons)
	{
		SevIO port = Outputs["OutputMask"];
		if (port == null)
		{
			throw new InvalidOperationException("轮廓匹配缺少输出端口 OutputMask");
		}
		ImageData mask = ContourMatchAlgorithm.BuildDetectMask(image.Width, image.Height, centerX, centerY,
			roiWidth, roiHeight, angleDeg, roiPolygons, blindPolygons);
		PublishOutputValue(port.Children["OutMask"], new object[] { mask });
		PublishOutputValue(port.Children["OutMaskWidth"], new object[] { mask.Width });
		PublishOutputValue(port.Children["OutMaskHeight"], new object[] { mask.Height });
		PublishOutputValue(port.Children["OutMaskPixelFormat"], new object[] { 17301505 });
	}

	/// <summary>
	/// 发布屏蔽区结果（BlindPolygon 点数/点集 + BlindPolygonString 数组），本模块屏蔽区 = 参数页绘制 + 上游继承。
	/// 字符串口径与其它工具一致：每个数组元素是一个多边形，元素内为逗号分隔的扁平像素坐标 X0,Y0,X1,Y1；
	/// 依据原厂 IMVSBinaryModu.dll <c>FUN_18001bb20 @0x18001bb20</c>（按逗号切分、坐标成对）。
	/// </summary>
	private void PublishBlindAreas(List<List<(double X, double Y)>> areas)
	{
		SevIO polygonPort = Outputs["BlindPolygon"];
		SevIO stringPort = Outputs["BlindPolygonString"];
		if (polygonPort == null || stringPort == null)
		{
			throw new InvalidOperationException("轮廓匹配缺少屏蔽区输出端口（BlindPolygon / BlindPolygonString）");
		}
		SevIO pointsPort = polygonPort.Children["BlindPolygonPoints"];
		if (pointsPort == null)
		{
			throw new InvalidOperationException("轮廓匹配缺少屏蔽区点集端口 BlindPolygonPoints");
		}
		int count = areas?.Count ?? 0;
		object[] pointNums = new object[count];
		object[] xsByPolygon = new object[count];
		object[] ysByPolygon = new object[count];
		object[] strings = new object[count];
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
			strings[i] = FormatBlindPolygonString(xs, ys);
		}
		PublishOutputValue(polygonPort.Children["BlindPolygonPointNum"], pointNums);
		PublishOutputValue(pointsPort.Children["BlindPolygonPointsX"], xsByPolygon);
		PublishOutputValue(pointsPort.Children["BlindPolygonPointsY"], ysByPolygon);
		PublishOutputValue(stringPort, strings);
	}

	private static string FormatBlindPolygonString(float[] xs, float[] ys)
	{
		string[] pairs = new string[xs.Length];
		for (int i = 0; i < xs.Length; i++)
		{
			pairs[i] = xs[i].ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)
				+ "," + ys[i].ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
		}
		return string.Join(",", pairs);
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
		polygons.AddRange(ReadInheritedBlindPolygons());
		return polygons;
	}

	/// <summary>
	/// 读上游屏蔽区（<c>InputBlindPolygonString</c>）。口径来自原厂 IMVSBinaryModu.dll
	/// <c>FUN_18001bb20 @0x18001bb20</c>：端口按索引取字符串数组（每个元素一个多边形），
	/// 元素内是逗号分隔的扁平坐标 X0,Y0,X1,Y1,...；坐标必须成对（奇数即返回 0xe000030b）、
	/// 单个多边形最多 32 点、最多 64 个多边形，坐标为像素值（atof 直接取用，无归一化换算）。
	/// </summary>
	private List<List<(double X, double Y)>> ReadInheritedBlindPolygons()
	{
		List<List<(double X, double Y)>> polygons = new List<List<(double X, double Y)>>();
		SevIO port = Inputs["InputBlindPolygonString"];
		if (port?.RelateIO == null)
		{
			return polygons;
		}
		int count = port.GetCurValueCount();
		if (count == 0)
		{
			if (port.GetValue(ExecuteCount, 0) is string single && !string.IsNullOrWhiteSpace(single))
			{
				polygons.Add(ParseInheritedBlindPolygon(single));
			}
			return polygons;
		}
		if (count > 64)
		{
			throw new InvalidOperationException($"上游屏蔽区字符串数量 {count} 超过原厂上限 64");
		}
		for (int i = 0; i < count; i++)
		{
			if (port.GetValue(ExecuteCount, i) is string text && !string.IsNullOrWhiteSpace(text))
			{
				polygons.Add(ParseInheritedBlindPolygon(text));
			}
		}
		return polygons;
	}

	private static List<(double X, double Y)> ParseInheritedBlindPolygon(string text)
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
		List<(double X, double Y)> result = new List<(double X, double Y)>(points);
		for (int i = 0; i < points; i++)
		{
			result.Add((ParseInheritedBlindCoordinate(tokens[i * 2], text), ParseInheritedBlindCoordinate(tokens[i * 2 + 1], text)));
		}
		return result;
	}

	private static double ParseInheritedBlindCoordinate(string token, string source)
	{
		if (!double.TryParse(token.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
		{
			throw new InvalidOperationException($"上游屏蔽区字符串含无法解析的坐标 \"{token}\"：{source}");
		}
		return value;
	}

	/// <summary>汇总全部模型槽位（撤销重做用）；格式为本方格式，不与原厂模型文件互通。</summary>
	public override byte[] GetModel()
	{
		ContourMatchModelData snapshot = new ContourMatchModelData();
		int count = ModelCount();
		for (int index = 0; index < count; index++)
		{
			TryGetBinaryParam(ModelDataKey + index, out byte[] data);
			TryGetParam(ModelTrainedKey + index, out string trained);
			snapshot.Models.Add(new ContourMatchModelItem
			{
				Name = ReadModelName(index),
				Data = data,
				IsSelected = IsModelSelected(index),
				Trained = trained ?? string.Empty
			});
		}
		return snapshot.Serialize();
	}

	/// <summary>用快照整体替换模型槽位（撤销重做用）。</summary>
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
		ContourMatchModelData snapshot = ContourMatchModelData.Deserialize(data);
		ClearModels();
		for (int index = 0; index < snapshot.Models.Count; index++)
		{
			ContourMatchModelItem item = snapshot.Models[index]
				?? throw new InvalidOperationException($"模型快照第 {index} 项为空");
			SetParamValue(ModelNameKey + index, item.Name ?? string.Empty);
			SetBinaryParamValue(ModelDataKey + index, item.Data ?? Array.Empty<byte>());
			SetParamValue(ModelSelectedKey + index, item.IsSelected ? "1" : "0");
			SetParamValue(ModelTrainedKey + index, item.Trained ?? string.Empty);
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
		SetParamValue(ModelNameKey + index, _pendingModelName);
		SetBinaryParamValue(ModelDataKey + index, data);
		// 新建模板默认参与匹配：原厂模板项 isSelected 初值为 true
		// （decompiled/ModuleControls/FeatureMatchCommonControl/.../ModelItem.cs:29），
		// 对话框重载时又从 SelectedModule{index} 回读勾选态
		// （.../FeaturepatMatchConfigPanalDataDecorate.cs:294-295），
		// 两者一致即「模板创建完就参与匹配」；写 0 会让新模板落在未勾选态，执行报无可用模板。
		SetParamValue(ModelSelectedKey + index, "1");
		SetParamValue(ModelTrainedKey + index, BuildTrainedSignature());
		_pendingModelName = null;
		_selectedModelIndex = index;
		RefreshNextModelIndex();
	}

	private void ChangeModelData(byte[] data)
	{
		int index = RequireSelectedModel("ChangeSpareModel");
		SetBinaryParamValue(ModelDataKey + index, data);
		SetParamValue(ModelTrainedKey + index, BuildTrainedSignature());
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
		TryGetParam(ModelTrainedKey + index, out string trained);
		return new ModelSlot(name, data, selected, trained);
	}

	private void WriteSlot(int index, ModelSlot slot)
	{
		SetParamValue(ModelNameKey + index, slot.Name ?? string.Empty);
		SetBinaryParamValue(ModelDataKey + index, slot.Data ?? Array.Empty<byte>());
		SetParamValue(ModelSelectedKey + index, slot.Selected ?? "0");
		SetParamValue(ModelTrainedKey + index, slot.Trained ?? string.Empty);
	}

	private readonly struct ModelSlot
	{
		public ModelSlot(string name, byte[] data, string selected, string trained)
		{
			Name = name;
			Data = data;
			Selected = selected;
			Trained = trained;
		}

		public string Name { get; }

		public byte[] Data { get; }

		public string Selected { get; }

		public string Trained { get; }
	}

	private void RemoveSlot(int index)
	{
		RemoveParam(ModelNameKey + index);
		RemoveParam(ModelDataKey + index);
		RemoveParam(ModelSelectedKey + index);
		RemoveParam(ModelTrainedKey + index);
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

	private int ModelCount()
	{
		int count = 0;
		while (TryGetParam(ModelNameKey + count, out string name) && !string.IsNullOrEmpty(name))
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
		return ParseIndex(Encoding.UTF8.GetString(CommandBytes(key)).Trim(), key);
	}

	private static int ParseIndex(string text, string key)
	{
		if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int index) || index < 0)
		{
			throw new InvalidOperationException($"模型命令 {key} 的索引无效：\"{text}\"");
		}
		return index;
	}

	/// <summary>勾选且带模型数据的模板清单；一个都没有时直接报错（不再现场建模）。</summary>
	private List<SelectedModel> CollectSelectedModels(int polarity)
	{
		List<SelectedModel> models = new List<SelectedModel>();
		int count = ModelCount();
		for (int index = 0; index < count; index++)
		{
			if (!IsModelSelected(index))
			{
				continue;
			}
			string trained;
			byte[] data = TryGetBinaryParam(ModelDataKey + index, out byte[] stored) && stored != null && stored.Length > 0
				? stored
				: null;
			if (data == null)
			{
				// 原厂方案把模板存成界面条目（模板图 + BasicData），执行期由此重建标准形状模型；
				// 极向是建模期参数，训练记录就按当前极向合成，后续替代一致性校验。
				data = ContourTemplateModelRebuilder.BuildOrGet(this, _rebuiltModels, index, polarity);
				trained = polarity.ToString(CultureInfo.InvariantCulture);
				LogHelper.Info($"轮廓匹配模板「{ReadModelName(index)}」没有 CandidateData，已由界面条目重建形状模型（{data.Length} 字节）");
			}
			else
			{
				TryGetParam(ModelTrainedKey + index, out trained);
			}
			if (data == null || data.Length == 0)
			{
				throw new InvalidOperationException($"模板「{ReadModelName(index)}」没有模型数据，请重新训练");
			}
			models.Add(new SelectedModel(index, ReadModelName(index), data, trained));
		}
		if (models.Count == 0)
		{
			throw new InvalidOperationException("轮廓匹配没有可参与匹配的模板：请先在「模板配置」中训练模板并勾选");
		}
		return models;
	}

	/// <summary>只匹配第一个勾选的模板（原厂 UseMatchAllMode=False 只喂第一个有效模板，证据见验收文档 10.2）。</summary>
	private List<ContourMatchResult> MatchFirstModel(HObject image, SelectedModel model, ContourMatchSearch search)
	{
		HTuple modelId = ContourMatchAlgorithm.DeserializeModel(model.Data);
		try
		{
			List<ContourMatchResult> results = ContourMatchAlgorithm.Find(image, modelId, search);
			if (results.Count == 0)
			{
				// 【匹配失败诊断·临时】取证后删除：无命中时把实际查找参数与模型信息打全，
				// 用于区分「参数越界/模型过弱/图像异常」三类失败，而不是靠猜。
				HOperatorSet.GetImageSize(image, out HTuple diagW, out HTuple diagH);
				LogHelper.Info($"[匹配失败诊断] 模板槽={model.Slot} 模板名={model.Name} 模型字节={model.Data?.Length ?? 0} "
					+ $"图={diagW?.I}x{diagH?.I} 角度={search.AngleStartDeg:F1}..{search.AngleEndDeg:F1} "
					+ $"最小分数={search.MinScore:F3} 最大数={search.MaxMatches} 层数={search.NumLevels} "
					+ $"贪心度={search.Greediness:F2} 重叠={search.MaxOverlap:F2} 亚像素={search.SubPixel} 超时={search.TimeOutMs}");
				diagW?.Dispose();
				diagH?.Dispose();
			}
			// 模型轮廓以模型原点 (0,0) 为中心：仿射到命中位姿后转点显示（HALCON find_shape_model 标准用法）。
			ContourMatchAlgorithm.AttachOutline(results, modelId);
			foreach (ContourMatchResult item in results)
			{
				item.ModelIndex = model.Slot;
				item.ModelName = model.Name;
			}
			return results;
		}
		finally
		{
			HOperatorSet.ClearShapeModel(modelId);
		}
	}

	/// <summary>全部勾选模板参与匹配：一次调用，跨模板重叠由 MultiModelMaxOverlap 控制。</summary>
	private List<ContourMatchResult> MatchAllModels(HObject image, List<SelectedModel> models, ContourMatchSearch search)
	{
		HTuple[] modelIds = new HTuple[models.Count];
		try
		{
			for (int i = 0; i < models.Count; i++)
			{
				modelIds[i] = ContourMatchAlgorithm.DeserializeModel(models[i].Data);
			}
			List<ContourMatchResult> results = ContourMatchAlgorithm.FindMany(image, modelIds, search);
			// 多模板命中的每个结果用各自模板的模型轮廓算点集与框（与单模板同一条路径）。
			foreach (ContourMatchResult item in results)
			{
				ContourMatchAlgorithm.AttachOutline(
					new List<ContourMatchResult> { item }, modelIds[item.ModelIndex]);
			}
			foreach (ContourMatchResult item in results)
			{
				SelectedModel model = models[item.ModelIndex];
				item.ModelIndex = model.Slot;
				item.ModelName = model.Name;
			}
			return results;
		}
		finally
		{
			foreach (HTuple modelId in modelIds)
			{
				if (modelId != null)
				{
					HOperatorSet.ClearShapeModel(modelId);
				}
			}
		}
	}

	/// <summary>按原厂 SortType 排序：2 分数降序、3 角度降序、4 X 升序、5 Y 升序、6/7 X/Y 组合升序。</summary>
	private static void SortResults(List<ContourMatchResult> results, int sortType)
	{
		switch (sortType)
		{
			case 2:
				results.Sort((a, b) => b.Score.CompareTo(a.Score));
				break;
			case 3:
				results.Sort((a, b) => b.AngleDeg.CompareTo(a.AngleDeg));
				break;
			case 4:
				results.Sort((a, b) => a.BoxCenterX.CompareTo(b.BoxCenterX));
				break;
			case 5:
				results.Sort((a, b) => a.BoxCenterY.CompareTo(b.BoxCenterY));
				break;
			case 6:
				results.Sort((a, b) => a.BoxCenterX != b.BoxCenterX
					? a.BoxCenterX.CompareTo(b.BoxCenterX)
					: a.BoxCenterY.CompareTo(b.BoxCenterY));
				break;
			case 7:
				results.Sort((a, b) => a.BoxCenterY != b.BoxCenterY
					? a.BoxCenterY.CompareTo(b.BoxCenterY)
					: a.BoxCenterX.CompareTo(b.BoxCenterX));
				break;
			default:
				throw new InvalidOperationException($"排序方式 {sortType} 不是支持的取值（2–7）");
		}
	}

	/// <summary>把运行页参数翻译成 HALCON 查找形参，并做取值校验（不合法就报错，不静默纠正）。</summary>
	/// <summary>
	/// 查找金字塔等级 → HALCON find_shape_model 的 numLevels。
	/// auto（默认）→ 单值 0（用建模时的层数）；
	/// 手动 → 双值 [起始层, 最低层]，默认 [5,2]，从起始层跟踪到最低层以提升查找速度。
	/// </summary>
	private HTuple BuildNumLevels()
	{
		int mode = ParseInt("FindPyramidMode", 0); // 0=auto, 1=手动
		if (mode != 1)
		{
			return new HTuple(0);
		}
		int high = ParseInt("FindPyramidLevel", 5);
		int low = ParseInt("FindPyramidLowLevel", 2);
		if (high < 1 || high > 10 || low < 1 || low > high)
		{
			throw new InvalidOperationException($"查找金字塔等级无效：[{high},{low}]（要求 1 ≤ 最低 ≤ 起始 ≤ 10）");
		}
		return new HTuple(high, low);
	}

	private ContourMatchSearch BuildSearch(bool matchAll)
	{
		string overlapKey = matchAll ? "MultiModelMaxOverlap" : "MaxOverlap";
		// 默认值取模块声明：AngleStart -45 / AngleEnd 45 / MaxOverlap 50
		// （IMVSContourMatchModuAlgorithm.xml:80/:60/:48）。内核 811 的 ∓180 与 40 是内核 AlgorithmRoot
		// 默认，服务端建参数表时取模块 Algorithm.xml 的 DefaultValue，运行默认不取内核/页签值。
		ContourMatchSearch search = new ContourMatchSearch
		{
			AngleStartDeg = ParseDouble("AngleStart", -45),
			AngleEndDeg = ParseDouble("AngleEnd", 45),
			MinScore = ParseDouble("MinScore", 0.5),
			MaxMatches = ParseInt("MaxMatchNum", 1),
			SubPixel = ToSubPixel(ParseInt("SubPixel", 2)),
			NumLevels = BuildNumLevels(),
			Greediness = ParseDouble("Greediness", 0.9),
			TimeOutMs = ParseInt("TimeOut", 0),
			MaxOverlap = ToOverlap(ParseInt(overlapKey, 50), overlapKey)
		};
		ValidateSearch(search);
		return search;
	}

	/// <summary>查找参数校验：角度、分数、个数、贪心度、层数都在 HALCON 接受的范围内。</summary>
	private static void ValidateSearch(ContourMatchSearch search)
	{
		if (search.AngleStartDeg < -180 || search.AngleEndDeg > 180 || search.AngleEndDeg <= search.AngleStartDeg)
		{
			throw new InvalidOperationException(
				$"角度范围无效：{search.AngleStartDeg}–{search.AngleEndDeg}（要求 -180 ≤ 起点 < 终点 ≤ 180）");
		}
		if (search.MinScore < 0 || search.MinScore > 1)
		{
			throw new InvalidOperationException($"最小分数必须在 0–1 之间（当前 {search.MinScore}）");
		}
		if (search.MaxMatches < 1)
		{
			throw new InvalidOperationException($"最大匹配数必须大于 0（当前 {search.MaxMatches}）");
		}
		// 金字塔层数（NumLevels）的合法性已在 BuildNumLevels 中校验（auto 单值 / 手动 [高,低] 双值）
		if (search.Greediness < 0 || search.Greediness > 1)
		{
			throw new InvalidOperationException($"贪心度必须在 0–1 之间（当前 {search.Greediness}）");
		}
	}

	/// <summary>原厂按 0–100 存重叠率，HALCON 要 0–1。</summary>
	private static double ToOverlap(int percent, string key)
	{
		if (percent < 0 || percent > 100)
		{
			throw new InvalidOperationException($"{key} 必须在 0–100 之间（当前 {percent}）");
		}
		return percent / 100.0;
	}

	private static string ToSubPixel(int value)
	{
		switch (value)
		{
			case 0:
				return "none";
			case 1:
				return "interpolation";
			case 2:
				return "least_squares";
			default:
				throw new InvalidOperationException($"亚像素精度 {value} 不是支持的取值（0 无 / 1 插值 / 2 最小二乘）");
		}
	}

	/// <summary>
	/// 记录本次建模用的极向。极向是 HALCON 形状模型的建模期参数（metric），
	/// 执行期用它判断运行页是否与建模时一致。
	/// </summary>
	private string BuildTrainedSignature()
	{
		return ParseInt("Polarity", 1).ToString(CultureInfo.InvariantCulture);
	}

	/// <summary>
	/// 校验运行页极向与建模时一致：极向在 HALCON 里是建模期参数（metric），
	/// 改了就与已训练的模型不符，必须让用户重新训练，不能静默沿用旧模型。
	/// </summary>
	private static void ValidateTrainedPolarity(SelectedModel model, int polarity)
	{
		if (string.IsNullOrWhiteSpace(model.Trained))
		{
			throw new InvalidOperationException($"模板「{model.Name}」没有训练参数记录（旧版本模型），请重新训练");
		}
		string first = model.Trained.Split(',')[0];
		if (!int.TryParse(first, NumberStyles.Integer, CultureInfo.InvariantCulture, out int trainedPolarity))
		{
			throw new InvalidOperationException($"模板「{model.Name}」的训练参数记录格式无效：\"{model.Trained}\"");
		}
		if (trainedPolarity != polarity)
		{
			throw new InvalidOperationException(
				$"模板「{model.Name}」训练时的极向与当前设置不同；极向是建模期参数，请把极向改回或重新训练模板");
		}
	}

	/// <summary>多模板一次匹配要求各模板的建模极向一致（同一次查找共用一组 metric）。</summary>
	private static void EnsureSameTrainedPolarity(List<SelectedModel> models)
	{
		string first = models[0].Trained;
		foreach (SelectedModel model in models)
		{
			if (!string.Equals(model.Trained, first, StringComparison.Ordinal))
			{
				throw new InvalidOperationException(
					$"多模板匹配要求各模板按相同极向训练：模板「{models[0].Name}」与「{model.Name}」的训练参数不同，请分别重新训练");
			}
		}
	}

	/// <summary>
	/// 读运行页参数：ModuleParam 索引器对不存在的 key 会抛 SevCoreException（bThrowException=true），
	/// 而非返回空串。因此读不到/解析失败时一律降级为 fallback，与原厂「缺失参数取默认」一致，
	/// 避免像 SubPixel/Greediness 这类未声明的 key 让整个执行中断。
	/// </summary>
	private string ReadParamString(string key)
	{
		try
		{
			return Params[key];
		}
		catch
		{
			return null;
		}
	}

	private int ParseInt(string key, int fallback)
	{
		string text = ReadParamString(key);
		return string.IsNullOrWhiteSpace(text)
			|| !int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int v)
			? fallback : v;
	}

	private bool ParseBool(string key, bool fallback)
	{
		string text = ReadParamString(key);
		return string.IsNullOrWhiteSpace(text)
			|| !bool.TryParse(text, out bool v)
			? fallback : v;
	}

	private double ParseDouble(string key, double fallback)
	{
		string text = ReadParamString(key);
		return string.IsNullOrWhiteSpace(text)
			|| !double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double v)
			? fallback : v;
	}

	private double ParseInputDouble(string portName, string childName, double fallback)
	{
		SevIO port = Inputs[portName];
		object value = port?.Children[childName]?.GetValue(ExecuteCount, 0);
		return value == null ? fallback : Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	/// <summary>参与匹配的模板：槽位号、名称、模型字节、训练参数记录。</summary>
	private readonly struct SelectedModel
	{
		public SelectedModel(int slot, string name, byte[] data, string trained)
		{
			Slot = slot;
			Name = name;
			Data = data;
			Trained = trained;
		}

		public int Slot { get; }

		public string Name { get; }

		public byte[] Data { get; }

		public string Trained { get; }
	}
}
