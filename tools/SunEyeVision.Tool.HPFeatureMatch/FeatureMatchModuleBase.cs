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
using SunEyeVision.Log;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.FeatureMatch;

/// <summary>
/// 特征匹配模块公共实现（原厂 Location/IMVSHPFeatureMatchModu 与 IMVSFastFeatureMatchModu）。
///
/// 两个原厂包的差异只有：模块名、参数项集合（HP 多 MatchScaleX/Y 与 RangeScaleType）、
/// 以及输出端口是否含 MatchScaleX/MatchScaleY（<c>IMVSFastFeatureMatchModu.xml</c> 无这两个端口）。
/// 因此公共链放在基类，具体模块只声明能力差异。
///
/// 模型命令协议与轮廓匹配一致（键名取自原厂 <c>IMVSHPFeatureMatchModuCs</c> 反编译与
/// 迁移过来的训练面板 <c>FeaturepatMatchConfigPanalDataBase</c>）：
/// <c>SpareModelName</c> / <c>AddSpareModel</c> / <c>ChangeSpareModel</c> / <c>ChangeSpareModelName</c> /
/// <c>ChooseSpareModelIndex</c> / <c>SelectedModule</c> / <c>DeleteCandidateByIndex</c> /
/// <c>UpCandidate</c> / <c>DownCandidate</c> / <c>ClearCandidate</c>；
/// 槽位键为 <c>CandidateName{i}</c> / <c>CandidateData{i}</c> / <c>SelectedModule{i}</c>，
/// 最大槽位数 36（原厂 <c>IMVSHPFeatureMatchModuTool.Max_Model_Count = 36</c>，
/// artifacts/decompile/Location-HPFeatureMatch/IMVSHPFeatureMatchModuCs.decompiled.cs:1166）。
/// </summary>
public abstract class FeatureMatchModuleBase : SevModule
{
	private const string ModelNameKey = "CandidateName";

	private const string ModelDataKey = "CandidateData";

	private const string ModelSelectedKey = "SelectedModule";

	/// <summary>下一个可用槽位序号（参数页新增模型前读取）。</summary>
	private const string NextModelIndexKey = "GetNextAddModelIndex";

	/// <summary>原厂槽位上限（反编译常量 36）。</summary>
	internal const int MaxModelCount = 36;

	private string _pendingModelName;

	private int _selectedModelIndex = -1;

	/// <summary>缩放模型重建缓存：槽位 + 尺度/角度区间 → 模型字节（连续运行不重复重建）。</summary>
	private readonly Dictionary<string, byte[]> _scaledModelCache = new Dictionary<string, byte[]>();

	/// <summary>匹配轮廓点的进程内缓冲：每轮复用前先释放旧块，模块释放时再释放一次。</summary>
	private IntPtr _outlineBuffer = IntPtr.Zero;

	private readonly string _moduleKey;

	protected FeatureMatchModuleBase(object param, string moduleName)
		: base(param, moduleName)
	{
		_moduleKey = moduleName;
	}

	/// <summary>模块名（原厂包名）；用于日志与报错文案。</summary>
	protected string ModuleKey => _moduleKey;

	/// <summary>原件带模型（两个原厂模块的 <c>IsContainsModel</c> 均为 true）。</summary>
	public override bool IsContainsModel => true;

	/// <summary>HP 有各向异性尺度（RangeScaleType / ScaleX / ScaleY 参数与端口）；Fast 没有。</summary>
	protected abstract bool SupportsAnisoScale { get; }

	/// <summary>Fast 的输出声明里没有 MatchScaleX / MatchScaleY。</summary>
	protected abstract bool HasScaleXYOutputs { get; }

	/// <summary>参数对象类型名（用于创建期 ROI 默认值）；由具体模块给出。</summary>
	protected abstract string RoiTypeDefault { get; }

	/// <summary>原厂参数默认值（Algorithm.xml 逐项）；由具体模块给出。</summary>
	protected abstract FeatureMatchParameterDefaults Defaults { get; }

	public override void Dispose()
	{
		if (_outlineBuffer != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(_outlineBuffer);
			_outlineBuffer = IntPtr.Zero;
		}
		base.Dispose();
	}

	protected override void OnModuleCreated()
	{
		FeatureMatchParam parameters = new FeatureMatchParam(ID, RoiTypeDefault);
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

	/// <summary>字符串命令：模板名、目标槽位、勾选状态。</summary>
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

	/// <summary>二进制命令：模型槽位增删改与排序。</summary>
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
	/// 执行：输入图像 + ROI/屏蔽区 → 勾选模板逐个匹配 → 发布全部已声明结果。
	/// 无可用模板直接报错（原厂执行期不做现场建模，<c>ProcessAlg</c> 的日志
	/// "pCandidateList is null" 即该路径）。
	/// </summary>
	public override void ExecuteModule()
	{
		ImageData image = Inputs["InputImage"]?.Children["InImage"]?.GetValue(ExecuteCount, 0) as ImageData;
		if (image?.ImageBuffer == null)
		{
			throw new InvalidOperationException($"{ModuleKey} 未取到输入图像（InputImage.InImage）");
		}

		List<List<(double X, double Y)>> roiPolygons = ReadRoiPolygonsPixels(image.Width, image.Height);
		List<List<(double X, double Y)>> blindPolygons = ReadBlindPolygonsPixels(image.Width, image.Height);
		ResolveRoi((uint)image.Width, (uint)image.Height,
			out double roiX, out double roiY, out double roiW, out double roiH, out double roiAngleDeg,
			roiPolygons);
		PublishRoiOutput(roiX, roiY, roiW, roiH, roiAngleDeg);

		try
		{
			bool matchAll = ParseBool("UseMatchAllMode", Defaults.UseMatchAllMode);
			LogTrainingOnlyParameters();
			FeatureMatchSearch search = BuildSearch();
			List<SelectedModel> models = CollectSelectedModels();
			if (!matchAll && models.Count > 1)
			{
				// UseMatchAllMode=False 只有第一个勾选模板参与匹配（与轮廓匹配同一口径）。
				models.RemoveRange(1, models.Count - 1);
			}

			HObject halconImage = FeatureMatchAlgorithm.ToHImage(image);
			HObject searchImage = null;
			List<FeatureMatchItem> results;
			try
			{
				HObject maskImage = TryReadMaskImage();
				searchImage = FeatureMatchAlgorithm.ApplyDetectRegion(
					halconImage, image.Width, image.Height, roiX, roiY, roiW, roiH, roiAngleDeg,
					roiPolygons, blindPolygons, maskImage);
				maskImage?.Dispose();
				HObject matchImage = searchImage ?? halconImage;
				results = MatchModels(matchImage, models, search, ParseInt("Polarity", 1));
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
			FeatureMatchJudge.Sort(results, ParseInt("SortType", Defaults.SortType));

			PublishMatchResults(results);
			PublishBlindAreas(blindPolygons);
			PublishMask(image, roiX, roiY, roiW, roiH, roiAngleDeg, roiPolygons, blindPolygons);
		}
		catch
		{
			// NG 轮仍把声明的结果字段写全：匹配类结果按空集合写入，检测区域已在上面写入。
			PublishMatchResults(new List<FeatureMatchItem>());
			PublishBlindAreas(blindPolygons);
			PublishMask(image, roiX, roiY, roiW, roiH, roiAngleDeg, roiPolygons, blindPolygons);
			throw;
		}

		PublishFixture();
	}

	/// <summary>
	/// 输入掩膜（InputMask）：原厂接口 <c>CIMVSHPFeatureMatchModu::SetMaskImage</c> 存在
	/// （IMVSHPFeatureMatchModu.dll 导出符号），运行手册口径为「只在该区域中搜索」。
	/// 像素判据（非 0 为有效）无源码级证据，这里按 mask ≠ 0 取域并在日志登记。
	/// </summary>
	private HObject TryReadMaskImage()
	{
		ImageData mask = Inputs["InputMask"]?.Children["InMask"]?.GetValue(ExecuteCount, 0) as ImageData;
		if (mask?.ImageBuffer == null)
		{
			return null;
		}
		LogHelper.Info($"{ModuleKey} 输入掩膜按「非 0 像素参与搜索」解释（原厂 SetMaskImage 的像素判据未取证）");
		System.Runtime.InteropServices.GCHandle handle = System.Runtime.InteropServices.GCHandle.Alloc(
			mask.ImageBuffer, System.Runtime.InteropServices.GCHandleType.Pinned);
		try
		{
			HOperatorSet.GenImage1(out HObject maskH, "byte", mask.Width, mask.Height, handle.AddrOfPinnedObject());
			try
			{
				HOperatorSet.Threshold(maskH, out HObject region, 1, 255);
				return region;
			}
			finally
			{
				maskH.Dispose();
			}
		}
		finally
		{
			handle.Free();
		}
	}

	/// <summary>按槽位顺序匹配；单模板逐个查，多模板（全部搜索模式）逐个查后合并排序。</summary>
	private List<FeatureMatchItem> MatchModels(HObject image, List<SelectedModel> models,
		FeatureMatchSearch search, int polarity)
	{
		List<FeatureMatchItem> merged = new List<FeatureMatchItem>();
		for (int i = 0; i < models.Count; i++)
		{
			SelectedModel model = models[i];
			HTuple modelId = FeatureMatchAlgorithm.DeserializeModel(model.Data);
			try
			{
				// 极向是建模期属性：与模型 metric 不一致时明确要求重新训练，不静默沿用。
				FeatureMatchAlgorithm.ValidateMetric(modelId, polarity);
				List<FeatureMatchItem> found = FindWith(modelId, image, search, model);
				foreach (FeatureMatchItem item in found)
				{
					item.ModelIndex = model.Slot;
					item.ModelName = model.Name;
					item.ModelListIndex = i;
				}
				merged.AddRange(found);
			}
			finally
			{
				HOperatorSet.ClearShapeModel(modelId);
			}
		}
		return merged;
	}

	/// <summary>
	/// 单模板查找：尺度区间为 [1,1] 用标准查找；否则按模型轮廓重建缩放模型再查。
	/// 重建失败（模型来自旧版训练且 HALCON 拒绝）会带明确提示抛 NotSupportedException。
	/// </summary>
	private List<FeatureMatchItem> FindWith(HTuple modelId, HObject image, FeatureMatchSearch search, SelectedModel model)
	{
		if (FeatureMatchScaleMapper.IsIdentity(new FeatureMatchScaleRange(
				search.Aniso, search.ScaleRowMin, search.ScaleRowMax, search.ScaleColumnMin, search.ScaleColumnMax)))
		{
			List<FeatureMatchItem> plain = FeatureMatchAlgorithm.Find(image, modelId, search);
			FeatureMatchAlgorithm.AttachOutline(plain, modelId, false);
			return plain;
		}

		string cacheKey = BuildScaleCacheKey(model.Slot, search);
		HTuple scaledId;
		bool fromCache = _scaledModelCache.TryGetValue(cacheKey, out byte[] cached);
		if (fromCache)
		{
			scaledId = FeatureMatchAlgorithm.DeserializeModel(cached);
		}
		else
		{
			try
			{
				scaledId = search.Aniso
					? FeatureMatchAlgorithm.CreateAnisoModel(modelId, search)
					: FeatureMatchAlgorithm.CreateScaledModel(modelId, search);
			}
			catch (HOperatorException ex)
			{
				throw new NotSupportedException(
					$"模板「{model.Name}」无法做尺度搜索：按轮廓重建缩放模型被 HALCON 拒绝"
					+ $"（尺度 {(search.Aniso ? search.ScaleRowMin : search.ScaleMin)}–"
					+ $"{(search.Aniso ? search.ScaleRowMax : search.ScaleMax)}）：{ex.Message}。"
					+ "请把尺度起止都设为 1 或重新训练模板。", ex);
			}
			_scaledModelCache[cacheKey] = SerializeModel(scaledId);
		}

		try
		{
			List<FeatureMatchItem> found = search.Aniso
				? FeatureMatchAlgorithm.FindAniso(image, scaledId, search)
				: FeatureMatchAlgorithm.FindScaled(image, scaledId, search);
			FeatureMatchAlgorithm.AttachOutline(found, scaledId, search.Aniso);
			if (found.Count == 0 && !fromCache)
			{
				LogHelper.Info($"{ModuleKey} 模板「{model.Name}」在尺度区间内无命中（尺度模型已缓存）");
			}
			return found;
		}
		finally
		{
			HOperatorSet.ClearShapeModel(scaledId);
		}
	}

	private static byte[] SerializeModel(HTuple modelId)
	{
		HOperatorSet.SerializeShapeModel(modelId, out HTuple item);
		try
		{
			HOperatorSet.GetSerializedItemPtr(item, out HTuple pointer, out HTuple size);
			using (pointer)
			{
				using (size)
				{
					int length = size.I;
					if (length <= 0)
					{
						throw new InvalidOperationException("形状模型序列化结果为空");
					}
					byte[] bytes = new byte[length];
					Marshal.Copy(pointer.IP, bytes, 0, length);
					return bytes;
				}
			}
		}
		finally
		{
			HOperatorSet.ClearSerializedItem(item);
			item.Dispose();
		}
	}

	private static string BuildScaleCacheKey(int slot, FeatureMatchSearch search)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2:F6}|{3:F6}|{4:F6}|{5:F6}|{6:F6}|{7:F6}",
			slot, search.Aniso ? "aniso" : "iso",
			search.ScaleRowMin, search.ScaleRowMax, search.ScaleColumnMin, search.ScaleColumnMax,
			search.AngleStartDeg, search.AngleEndDeg);
	}

	/// <summary>按声明结构发布匹配类结果（空集合表示本轮无命中或匹配失败）。</summary>
	private void PublishMatchResults(List<FeatureMatchItem> results)
	{
		bool[] statuses = FeatureMatchJudge.Evaluate(results, BuildLimits());
		bool countWithin = FeatureMatchJudge.CountWithin(results.Count,
			ParseBool("NumLimitEnable", Defaults.NumLimitEnable),
			ParseInt("NumLimitLow", Defaults.NumLimitLow),
			ParseInt("NumLimitHigh", Defaults.NumLimitHigh));
		ReportedResultOk = FeatureMatchJudge.ModuleOk(results.Count, countWithin, statuses,
			ParseBool("OKWhenNumIsZero", Defaults.OkWhenNumIsZero));

		PublishOutputValue(Outputs["MatchNum"], new object[] { results.Count });
		PublishOutputValue(Outputs["MatchStatus"], Array.ConvertAll(statuses, passed => (object)(passed ? 1 : 0)));

		SevIO matchRect = Outputs["MatchRect"];
		SevIO matchRectCenter = matchRect.Children["MatchRectCenter"];
		PublishOutputValue(matchRectCenter.Children["MatchBoxCenterX"],
			results.ConvertAll(p => (object)(float)p.BoxCenterX).ToArray());
		PublishOutputValue(matchRectCenter.Children["MatchBoxCenterY"],
			results.ConvertAll(p => (object)(float)p.BoxCenterY).ToArray());
		PublishOutputValue(matchRect.Children["MatchBoxWidth"], results.ConvertAll(p => (object)(float)p.Width).ToArray());
		PublishOutputValue(matchRect.Children["MatchBoxHeight"], results.ConvertAll(p => (object)(float)p.Height).ToArray());
		PublishOutputValue(matchRect.Children["MatchBoxAngle"], results.ConvertAll(p => (object)(float)p.BoxAngleDeg).ToArray());

		SevIO matchPoint = Outputs["Match Point"];
		PublishOutputValue(matchPoint.Children["MatchPointX"], results.ConvertAll(p => (object)(float)p.CenterX).ToArray());
		PublishOutputValue(matchPoint.Children["MatchPointY"], results.ConvertAll(p => (object)(float)p.CenterY).ToArray());

		PublishOutputValue(Outputs["MatchScale"], results.ConvertAll(p => (object)(float)p.Scale).ToArray());
		if (HasScaleXYOutputs)
		{
			PublishOutputValue(Outputs["MatchScaleX"], results.ConvertAll(p => (object)(float)p.ScaleX).ToArray());
			PublishOutputValue(Outputs["MatchScaleY"], results.ConvertAll(p => (object)(float)p.ScaleY).ToArray());
		}
		PublishOutputValue(Outputs["MatchModelIndex"], results.ConvertAll(p => (object)p.ModelIndex).ToArray());
		PublishOutputValue(Outputs["MatchModelName"], results.ConvertAll(p => (object)p.ModelName).ToArray());
		PublishOutputValue(Outputs["MatchScore"], results.ConvertAll(p => (object)(float)p.Score).ToArray());
		PublishMatchOutline(results, ParseBool("OutLineEnable", Defaults.OutLineEnable));

		if (results.Count > 0)
		{
			LogHelper.Debug(
				$"{ModuleKey} 结果:第1条 中心=({results[0].CenterX:F3},{results[0].CenterY:F3})"
				+ $" 分={results[0].Score:F6} 尺度={results[0].Scale:F4} 轮廓点={results[0].Outline.Count}");
		}
	}

	/// <summary>
	/// 发布匹配轮廓：<c>MatchOutline</c>（pointset：x、y、分数、模型遍历序号）+ <c>MatchOutlineNum</c>。
	/// 关闭 <c>OutLineEnable</c> 时点数仍发布为 0、点集不发布（与轮廓匹配同一口径）。
	/// </summary>
	private void PublishMatchOutline(List<FeatureMatchItem> results, bool outlineEnabled)
	{
		List<FeatureOutlinePoint> points = new List<FeatureOutlinePoint>();
		if (outlineEnabled)
		{
			foreach (FeatureMatchItem result in results)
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
		if (_outlineBuffer != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(_outlineBuffer);
			_outlineBuffer = IntPtr.Zero;
		}
		_outlineBuffer = Marshal.AllocHGlobal(bytes.Length);
		Marshal.Copy(bytes, 0, _outlineBuffer, bytes.Length);
		ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data chunk = new ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data();
		chunk.SetSharedMemoryReference(null, _outlineBuffer, bytes.Length);
		chunk.IsMemory = false;
		PublishOutputValue(Outputs["MatchOutline"], new object[] { chunk });
	}

	/// <summary>运行页限值清单（字段名与声明参数一一对应，排序不影响判定）。</summary>
	private List<FeatureMatchLimit> BuildLimits()
	{
		List<FeatureMatchLimit> limits = new List<FeatureMatchLimit>
		{
			Limit("Angle", "AngleLimit"),
			Limit("Scale", "ScaleLimit"),
			Limit("Score", "ScoreLimit"),
			Limit("MatchPointX", "MatchPointXLimit"),
			Limit("MatchPointY", "MatchPointYLimit"),
			Limit("BoxPointX", "BoxPointXLimit"),
			Limit("BoxPointY", "BoxPointYLimit")
		};
		if (SupportsAnisoScale)
		{
			limits.Add(Limit("ScaleX", "ScaleXLimit"));
			limits.Add(Limit("ScaleY", "ScaleYLimit"));
		}
		return limits;
	}

	private FeatureMatchLimit Limit(string name, string keyPrefix)
	{
		return new FeatureMatchLimit(name,
			ParseBool(keyPrefix + "Enable", false),
			ParseDouble(keyPrefix + "Low", 0),
			ParseDouble(keyPrefix + "High", 0));
	}

	/// <summary>
	/// 阈值/扩展率/斑驳三项是原厂建模期参数（原生 <c>CIMVSHPFeatureMatchModu::CreateModel</c> 读，
	/// 模型字节里已固化边缘），本仓训练引擎尚未接入这三项，执行期无法补救。
	/// 这里显式登记，避免「参数页可调但完全不生效」被当成已实现。
	/// </summary>
	private void LogTrainingOnlyParameters()
	{
		int thresholdFlag = ParseInt("MatchThresholdFlag", 0);
		int extentRate = ParseInt("MatchExtentRate", 0);
		bool spotter = ParseBool("SpotterFlag", false);
		if (thresholdFlag != 0 || extentRate != 0 || spotter)
		{
			LogHelper.Info($"{ModuleKey} 阈值类型={thresholdFlag} 扩展阈值={extentRate} 斑驳={spotter}："
				+ "这三项属建模期参数（原厂 CreateModel），当前训练引擎未接入，执行期不生效（已知缺口）");
		}
	}

	private FeatureMatchSearch BuildSearch()
	{
		FeatureMatchSearch search = new FeatureMatchSearch
		{
			AngleStartDeg = ParseDouble("AngleStart", Defaults.AngleStart),
			AngleEndDeg = ParseDouble("AngleEnd", Defaults.AngleEnd),
			MinScore = ParseDouble("MinScore", Defaults.MinScore),
			MaxMatches = ParseInt("MaxMatchNum", Defaults.MaxMatchNum),
			MaxOverlap = ToOverlap(ParseInt("MaxOverlap", Defaults.MaxOverlap), "MaxOverlap"),
			SubPixel = "least_squares",
			NumLevels = 0,
			Greediness = 0.9,
			TimeOutMs = ParseInt("TimeOut", Defaults.TimeOut)
		};

		FeatureMatchScaleRange range = SupportsAnisoScale
			? FeatureMatchScaleMapper.Map(
				ParseInt("RangeScaleType", 0),
				ParseDouble("ScaleStart", 1), ParseDouble("ScaleEnd", 1),
				ParseDouble("ScaleXStart", 1), ParseDouble("ScaleXEnd", 1),
				ParseDouble("ScaleYStart", 1), ParseDouble("ScaleYEnd", 1))
			: FeatureMatchScaleMapper.MapSingle(ParseDouble("ScaleStart", 1), ParseDouble("ScaleEnd", 1));
		search.Aniso = range.Aniso;
		search.ScaleRowMin = range.RowMin;
		search.ScaleRowMax = range.RowMax;
		search.ScaleColumnMin = range.ColumnMin;
		search.ScaleColumnMax = range.ColumnMax;
		search.ScaleMin = range.ColumnMin;
		search.ScaleMax = range.ColumnMax;

		ValidateSearch(search);
		return search;
	}

	private static void ValidateSearch(FeatureMatchSearch search)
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
	}

	private static double ToOverlap(int percent, string key)
	{
		if (percent < 0 || percent > 100)
		{
			throw new InvalidOperationException($"{key} 必须在 0–100 之间（当前 {percent}）");
		}
		return percent / 100.0;
	}

	/// <summary>槽位快照（撤销重做用）；格式为本方 XML 容器，不与原厂模型文件互通。</summary>
	public override byte[] GetModel()
	{
		XElement root = new XElement("FeatureMatchModels");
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

	/// <summary>用快照整体替换模型槽位。</summary>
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
		_scaledModelCache.Clear();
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
		return ParseIndex(Encoding.UTF8.GetString(CommandBytes(key)).Trim(), key);
	}

	private static int ParseIndex(string text, string key)
	{
		return FeatureMatchSlotCommand.ParseIndex(text, key);
	}

	/// <summary>勾选且带模型数据的模板清单；一个都没有时直接报错（执行期不现场建模）。</summary>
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
			models.Add(new SelectedModel(index, ReadModelName(index), data));
		}
		if (models.Count == 0)
		{
			throw new InvalidOperationException(
				$"{ModuleKey} 没有可参与匹配的模板：请先在「模板配置」中训练模板并勾选");
		}
		return models;
	}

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

	private List<List<(double X, double Y)>> ReadRoiPolygonsPixels(int imageWidth, int imageHeight)
	{
		List<List<(double X, double Y)>> polygons = new List<List<(double X, double Y)>>();
		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null || data.Length < 2)
		{
			return polygons;
		}
		if (data[0] == (byte)RoiType.ROI_TYPE_IMAGE || data[0] == (byte)RoiType.ROI_TYPE_BOX)
		{
			return polygons;
		}
		if (data[0] != (byte)RoiType.ROI_TYPE_POLYGON)
		{
			throw new NotSupportedException(
				$"{ModuleKey} 检测区域：ROI 类型 {data[0]} 尚未迁移（当前支持全屏 / 矩形 / 多边形）");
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
			throw new InvalidOperationException($"{ModuleKey} 检测区域：多边形 ROI 解析结果为空");
		}
		return polygons;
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

	private void PublishRoiOutput(double roiX, double roiY, double roiW, double roiH, double roiAngleDeg)
	{
		SevIO roiPort = Outputs["ROI"];
		SevIO detectCenter = roiPort.Children["DetectRectCenterPoint"];
		PublishOutputValue(detectCenter.Children["DetectCenterX"], new object[] { roiX });
		PublishOutputValue(detectCenter.Children["DetectCenterY"], new object[] { roiY });
		PublishOutputValue(roiPort.Children["DetectWidth"], new object[] { roiW });
		PublishOutputValue(roiPort.Children["DetectHeight"], new object[] { roiH });
		PublishOutputValue(roiPort.Children["DetectAngle"], new object[] { roiAngleDeg });
	}

	private void PublishMask(ImageData image, double centerX, double centerY, double roiWidth, double roiHeight,
		double angleDeg, List<List<(double X, double Y)>> roiPolygons, List<List<(double X, double Y)>> blindPolygons)
	{
		SevIO port = Outputs["OutputMask"];
		if (port == null)
		{
			throw new InvalidOperationException("缺少输出端口 OutputMask");
		}
		ImageData mask = FeatureMatchAlgorithm.BuildDetectMask(image.Width, image.Height, centerX, centerY,
			roiWidth, roiHeight, angleDeg, roiPolygons, blindPolygons);
		PublishOutputValue(port.Children["OutMask"], new object[] { mask });
		PublishOutputValue(port.Children["OutMaskWidth"], new object[] { mask.Width });
		PublishOutputValue(port.Children["OutMaskHeight"], new object[] { mask.Height });
		PublishOutputValue(port.Children["OutMaskPixelFormat"], new object[] { 17301505 });
	}

	private void PublishBlindAreas(List<List<(double X, double Y)>> areas)
	{
		SevIO polygonPort = Outputs["BlindPolygon"];
		SevIO stringPort = Outputs["BlindPolygonString"];
		if (polygonPort == null || stringPort == null)
		{
			throw new InvalidOperationException("缺少屏蔽区输出端口（BlindPolygon / BlindPolygonString）");
		}
		SevIO pointsPort = polygonPort.Children["BlindPolygonPoints"];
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
			pairs[i] = xs[i].ToString("0.###", CultureInfo.InvariantCulture)
				+ "," + ys[i].ToString("0.###", CultureInfo.InvariantCulture);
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
	/// 读上游屏蔽区（<c>InputBlindPolygonString</c>）：每个元素一个多边形，元素内逗号分隔的扁平像素坐标；
	/// 坐标必须成对、最多 32 点 / 64 个多边形（与其它工具同一口径）。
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

	internal int ParseInt(string key, int fallback)
	{
		string text = Params[key];
		return string.IsNullOrWhiteSpace(text)
			? fallback
			: int.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture);
	}

	internal bool ParseBool(string key, bool fallback)
	{
		string text = Params[key];
		return string.IsNullOrWhiteSpace(text) ? fallback : bool.Parse(text);
	}

	internal double ParseDouble(string key, double fallback)
	{
		string text = Params[key];
		return string.IsNullOrWhiteSpace(text)
			? fallback
			: double.Parse(text, CultureInfo.InvariantCulture);
	}

	private double ParseInputDouble(string portName, string childName, double fallback)
	{
		SevIO port = Inputs[portName];
		object value = port?.Children[childName]?.GetValue(ExecuteCount, 0);
		return value == null ? fallback : Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	/// <summary>参与匹配的模板：槽位号、名称、模型字节。</summary>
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

/// <summary>
/// 运行页参数默认值（逐项对应包内 <c>*Algorithm.xml</c>，行号见各实现类注释）。
///
/// 原厂运行默认取模块 <c>*Algorithm.xml</c> 的 DefaultValue，既不是内核 AlgorithmRoot 默认，
/// 也不是参数页 CurValue：服务端 ModuleFrame 建参数表时读 <c>%sAlgorithm.xml</c> 的
/// AlgorithmParamList/ParamItem/DefaultValue（ModuleFrame.dll 内
/// QueryConfigParam::QueryAlgorithmDefaultConfig，字符串文件偏移 0x2248e8 / 0x22c898）。
/// 参数页打开时 IntegerBx.GetParamUnit 按 Name 从模块参数表读当前值（GetParamValue），
/// 不会把页签 CurValue 回写模块。因此 AngleStart/End=-45/45 与内核 806/808 的 ∓180、
/// 页签 CurValue 的 ∓180 同时存在时，运行默认仍是模块声明的 -45/45。
/// </summary>
public sealed class FeatureMatchParameterDefaults
{
	public double AngleStart { get; init; } = -45;

	public double AngleEnd { get; init; } = 45;

	public double MinScore { get; init; } = 0.5;

	public int MaxMatchNum { get; init; } = 1;

	public int MaxOverlap { get; init; } = 50;

	public int SortType { get; init; } = 2;

	public int TimeOut { get; init; }

	public bool OutLineEnable { get; init; } = true;

	public bool UseMatchAllMode { get; init; }

	public bool NumLimitEnable { get; init; }

	public int NumLimitLow { get; init; }

	public int NumLimitHigh { get; init; } = 99999;

	public bool OkWhenNumIsZero { get; init; }
}
