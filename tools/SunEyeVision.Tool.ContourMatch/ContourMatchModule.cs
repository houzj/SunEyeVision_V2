using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Core;
using SunEyeVision.Data;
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

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	// 模块名由基类写入（CreatModuleByInfo 另外再赋 StrModuleName），不要用可选参数，否则反射找不到构造。
	public ContourMatchModule(object param)
		: base(param, "ContourMatch")
	{
	}

	/// <summary>原件带模型（IMVSContourMatchModuTool.IsContainsModel = true），模型因此参与撤销重做。</summary>
	public override bool IsContainsModel => true;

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
	protected override void OnBinaryParamChanged(string key, byte[] value)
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
	public override void ExecuteModule()
	{
		ImageData image = Inputs["InputImage"]?.Children["InImage"]?.GetValue(ExecuteCount, 0) as ImageData;
		if (image?.ImageBuffer == null)
		{
			throw new InvalidOperationException("轮廓匹配未取到输入图像（InputImage.InImage）");
		}

		// ROI：优先用输入端口，缺省则整幅图（仅用于结果里的检测框，不参与匹配）。
		// 原厂模块每轮先写检测区域这类已确定的结果，再写匹配类结果；NG 轮同样保留已写字段，
		// 平台不补字段（ModuleFrame/02708 构造只建空容器、02743 写入才建字段）。
		ResolveRoi((uint)image.Width, (uint)image.Height, out double roiX, out double roiY, out double roiW, out double roiH);
		PublishRoiOutput(roiX, roiY, roiW, roiH);

		try
		{
			List<SelectedModel> models = CollectSelectedModels();
			bool matchAll = ParseBool("UseMatchAllMode", false);
			int polarity = ParseInt("Polarity", 1);
			ContourMatchSearch search = BuildSearch(matchAll);
			if (matchAll)
			{
				foreach (SelectedModel model in models)
				{
					ValidateTrainedRange(model, search, polarity);
				}
				if (models.Count > 1)
				{
					EnsureSameTrainedRange(models);
				}
			}
			else
			{
				// 关闭「全部模板参与」时只有第一个勾选模板参与匹配，其余模板不参与，也不做校验。
				ValidateTrainedRange(models[0], search, polarity);
			}

			HObject halconImage = ContourMatchAlgorithm.ToHImage(image);
			List<ContourMatchResult> results;
			try
			{
				results = matchAll
					? MatchAllModels(halconImage, models, search)
					: MatchFirstModel(halconImage, models[0], search);
			}
			finally
			{
				halconImage.Dispose();
			}

			if (results.Count > search.MaxMatches)
			{
				results.RemoveRange(search.MaxMatches, results.Count - search.MaxMatches);
			}
			SortResults(results, ParseInt("SortType", 2));

			PublishMatchResults(results);
		}
		catch
		{
			// 原厂 NG 轮仍把声明的结果字段写全：失败时匹配类结果按空集合写入，
			// 检测区域已在上面写入，因此结果区仍有 ROI、状态为 NG。
			PublishMatchResults(new List<ContourMatchResult>());
			throw;
		}
	}

	/// <summary>
	/// 按声明结构发布匹配类结果（空集合表示本轮无命中或匹配失败）。
	/// 输出端口分组与原厂 IMVSContourMatchModu.xml 逐字相同：MatchRect / Match Point 是组合端口，
	/// 其余是 Output 分类下的平级 Filter。
	/// </summary>
	private void PublishMatchResults(List<ContourMatchResult> results)
	{
		PublishOutputValue(Outputs["MatchNum"], new object[] { results.Count });
		// 声明里 MatchStatus 是逐条数组（Display 用 ArrayMatch 与匹配框对齐），这里按条给“该条命中”。
		// 分数/个数/角度限值判定尚未实现，因此它目前只表示“有命中”，不代表原厂全部判定语义。
		PublishOutputValue(Outputs["MatchStatus"], results.ConvertAll(_ => (object)1).ToArray());

		SevIO matchRect = Outputs["MatchRect"];
		SevIO matchRectCenter = matchRect.Children["MatchRectCenter"];
		PublishOutputValue(matchRectCenter.Children["MatchBoxCenterX"], results.ConvertAll(p => (object)p.CenterX).ToArray());
		PublishOutputValue(matchRectCenter.Children["MatchBoxCenterY"], results.ConvertAll(p => (object)p.CenterY).ToArray());
		PublishOutputValue(matchRect.Children["MatchBoxWidth"], results.ConvertAll(p => (object)p.Width).ToArray());
		PublishOutputValue(matchRect.Children["MatchBoxHeight"], results.ConvertAll(p => (object)p.Height).ToArray());
		PublishOutputValue(matchRect.Children["MatchBoxAngle"], results.ConvertAll(p => (object)p.AngleDeg).ToArray());

		SevIO matchPoint = Outputs["Match Point"];
		PublishOutputValue(matchPoint.Children["MatchPointX"], results.ConvertAll(p => (object)p.CenterX).ToArray());
		PublishOutputValue(matchPoint.Children["MatchPointY"], results.ConvertAll(p => (object)p.CenterY).ToArray());

		PublishOutputValue(Outputs["MatchScale"], results.ConvertAll(p => (object)p.Scale).ToArray());
		PublishOutputValue(Outputs["MatchScaleX"], results.ConvertAll(p => (object)p.ScaleX).ToArray());
		PublishOutputValue(Outputs["MatchScaleY"], results.ConvertAll(p => (object)p.ScaleY).ToArray());
		PublishOutputValue(Outputs["MatchModelIndex"], results.ConvertAll(p => (object)p.ModelIndex).ToArray());
		PublishOutputValue(Outputs["MatchModelName"], results.ConvertAll(p => (object)p.ModelName).ToArray());
		PublishOutputValue(Outputs["MatchScore"], results.ConvertAll(p => (object)p.Score).ToArray());
	}

	/// <summary>
	/// 解析检测区域（像素坐标）。
	///
	/// 原厂检测区域来自参数页写入的 <c>RoiType</c> 二进制（归一化 <see cref="RoiBox"/>），
	/// 未绘制时创建期写的是全屏类型；<c>InputROI</c> 仅在已连接上游时覆盖参数 ROI。
	/// 任何情况下宽高必须大于 0：未绘制 ROI 时检测区域就是整幅图。
	/// </summary>
	private void ResolveRoi(uint imageWidth, uint imageHeight,
		out double centerX, out double centerY, out double width, out double height)
	{
		centerX = imageWidth / 2.0;
		centerY = imageHeight / 2.0;
		width = imageWidth;
		height = imageHeight;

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
			}
			return;
		}

		if (TryReadDrawBox(imageWidth, imageHeight, out RectBox box))
		{
			centerX = box.CenterPoint.X;
			centerY = box.CenterPoint.Y;
			width = box.BoxWidth;
			height = box.BoxHeight;
		}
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
		RoiBox raw = ToStructure<RoiBox>(data);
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

	private static T ToStructure<T>(byte[] data) where T : struct
	{
		GCHandle handle = GCHandle.Alloc(data, GCHandleType.Pinned);
		try
		{
			return Marshal.PtrToStructure<T>(handle.AddrOfPinnedObject());
		}
		finally
		{
			handle.Free();
		}
	}

	/// <summary>
	/// 发布检测区域（ROI）结果。原厂服务端每轮都写这段结果（状态 NG 只影响显示颜色），
	/// 因此独立成方法并在匹配之前调用：模板未训练导致执行失败时也能画出检测区域。
	/// </summary>
	private void PublishRoiOutput(double roiX, double roiY, double roiW, double roiH)
	{
		// 检测区域回读：本工具的 ROI 是轴对齐矩形，角度恒为 0。
		SevIO roiPort = Outputs["ROI"];
		SevIO detectCenter = roiPort.Children["DetectRectCenterPoint"];
		PublishOutputValue(detectCenter.Children["DetectCenterX"], new object[] { roiX });
		PublishOutputValue(detectCenter.Children["DetectCenterY"], new object[] { roiY });
		PublishOutputValue(roiPort.Children["DetectWidth"], new object[] { roiW });
		PublishOutputValue(roiPort.Children["DetectHeight"], new object[] { roiH });
		PublishOutputValue(roiPort.Children["DetectAngle"], new object[] { 0.0 });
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
			if (!TryGetBinaryParam(ModelDataKey + index, out byte[] data) || data == null || data.Length == 0)
			{
				throw new InvalidOperationException($"模板「{ReadModelName(index)}」没有模型数据，请重新训练");
			}
			TryGetParam(ModelTrainedKey + index, out string trained);
			models.Add(new SelectedModel(index, ReadModelName(index), data, trained));
		}
		if (models.Count == 0)
		{
			throw new InvalidOperationException("轮廓匹配没有可参与匹配的模板：请先在「模板配置」中训练模板并勾选");
		}
		return models;
	}

	/// <summary>只匹配第一个勾选的模板（原厂 UseMatchAllMode=False 只喂第一个有效模板，证据见验收文档 10.2）。</summary>
	private static List<ContourMatchResult> MatchFirstModel(HObject image, SelectedModel model, ContourMatchSearch search)
	{
		HTuple modelId = ContourMatchAlgorithm.DeserializeModel(model.Data);
		try
		{
			List<ContourMatchResult> results = ContourMatchAlgorithm.Find(image, modelId, search);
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
	private static List<ContourMatchResult> MatchAllModels(HObject image, List<SelectedModel> models, ContourMatchSearch search)
	{
		HTuple[] modelIds = new HTuple[models.Count];
		try
		{
			for (int i = 0; i < models.Count; i++)
			{
				modelIds[i] = ContourMatchAlgorithm.DeserializeModel(models[i].Data);
			}
			List<ContourMatchResult> results = ContourMatchAlgorithm.FindMany(image, modelIds, search);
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
				results.Sort((a, b) => a.CenterX.CompareTo(b.CenterX));
				break;
			case 5:
				results.Sort((a, b) => a.CenterY.CompareTo(b.CenterY));
				break;
			case 6:
				results.Sort((a, b) => a.CenterX != b.CenterX
					? a.CenterX.CompareTo(b.CenterX)
					: a.CenterY.CompareTo(b.CenterY));
				break;
			case 7:
				results.Sort((a, b) => a.CenterY != b.CenterY
					? a.CenterY.CompareTo(b.CenterY)
					: a.CenterX.CompareTo(b.CenterX));
				break;
			default:
				throw new InvalidOperationException($"排序方式 {sortType} 不是支持的取值（2–7）");
		}
	}

	/// <summary>把运行页参数翻译成 HALCON 查找形参，并做取值校验（不合法就报错，不静默纠正）。</summary>
	private ContourMatchSearch BuildSearch(bool matchAll)
	{
		string overlapKey = matchAll ? "MultiModelMaxOverlap" : "MaxOverlap";
		ContourMatchSearch search = new ContourMatchSearch
		{
			AngleStartDeg = ParseDouble("AngleStart", -45),
			AngleEndDeg = ParseDouble("AngleEnd", 45),
			MinScore = ParseDouble("MinScore", 0.5),
			MaxMatches = ParseInt("MaxMatchNum", 1),
			SubPixel = ToSubPixel(ParseInt("SubPixel", 2)),
			NumLevels = ParseInt("FindLevels", 0),
			Greediness = ParseDouble("Greediness", 0.9),
			TimeOutMs = ParseInt("TimeOut", 0),
			MaxOverlap = ToOverlap(ParseInt(overlapKey, 50), overlapKey)
		};
		if (ParseInt("RangeScaleType", 0) == 0)
		{
			search.ScaleRMin = ParseDouble("ScaleStart", 1);
			search.ScaleRMax = ParseDouble("ScaleEnd", 1);
			search.ScaleCMin = search.ScaleRMin;
			search.ScaleCMax = search.ScaleRMax;
		}
		else
		{
			search.ScaleRMin = ParseDouble("ScaleXStart", 1);
			search.ScaleRMax = ParseDouble("ScaleXEnd", 1);
			search.ScaleCMin = ParseDouble("ScaleYStart", 1);
			search.ScaleCMax = ParseDouble("ScaleYEnd", 1);
		}
		ValidateSearch(search);
		return search;
	}

	/// <summary>查找参数校验：角度、缩放、分数、个数、贪心度、层数都在 HALCON 接受的范围内。</summary>
	private static void ValidateSearch(ContourMatchSearch search)
	{
		if (search.AngleStartDeg < -180 || search.AngleEndDeg > 180 || search.AngleEndDeg <= search.AngleStartDeg)
		{
			throw new InvalidOperationException(
				$"角度范围无效：{search.AngleStartDeg}–{search.AngleEndDeg}（要求 -180 ≤ 起点 < 终点 ≤ 180）");
		}
		ValidateScaleRange("行方向（Y）", search.ScaleRMin, search.ScaleRMax);
		ValidateScaleRange("列方向（X）", search.ScaleCMin, search.ScaleCMax);
		if (search.MinScore < 0 || search.MinScore > 1)
		{
			throw new InvalidOperationException($"最小分数必须在 0–1 之间（当前 {search.MinScore}）");
		}
		if (search.MaxMatches < 1)
		{
			throw new InvalidOperationException($"最大匹配数必须大于 0（当前 {search.MaxMatches}）");
		}
		if (search.NumLevels < 0)
		{
			throw new InvalidOperationException($"搜索金字塔层数不能为负（当前 {search.NumLevels}）");
		}
		if (search.Greediness < 0 || search.Greediness > 1)
		{
			throw new InvalidOperationException($"贪心度必须在 0–1 之间（当前 {search.Greediness}）");
		}
	}

	private static void ValidateScaleRange(string direction, double min, double max)
	{
		if (min <= 0 || max <= 0 || min > max)
		{
			throw new InvalidOperationException($"{direction}缩放范围无效：{min}–{max}（要求 0 < 下限 ≤ 上限）");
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
	/// 记录本次建模用的搜索范围：训练窗调用引擎时用的就是运行页当前值，
	/// 因此这里按同一份参数取值，执行期用它判断运行页是否越界。
	/// </summary>
	private string BuildTrainedSignature()
	{
		double rMin;
		double rMax;
		double cMin;
		double cMax;
		if (ParseInt("RangeScaleType", 0) == 0)
		{
			rMin = ParseDouble("ScaleStart", 1);
			rMax = ParseDouble("ScaleEnd", 1);
			cMin = rMin;
			cMax = rMax;
		}
		else
		{
			rMin = ParseDouble("ScaleXStart", 1);
			rMax = ParseDouble("ScaleXEnd", 1);
			cMin = ParseDouble("ScaleYStart", 1);
			cMax = ParseDouble("ScaleYEnd", 1);
		}
		return string.Format(CultureInfo.InvariantCulture, "{0:F6},{1:F6},{2:F6},{3:F6},{4}",
			rMin, rMax, cMin, cMax, ParseInt("Polarity", 1));
	}

	/// <summary>
	/// 校验运行页范围是否落在建模范围内：HALCON 的缩放搜索不能超出建模时给定的范围，
	/// 越界必须让用户知道（改回范围或重新训练），不能丢给 HALCON 报 #1306。
	/// </summary>
	private static void ValidateTrainedRange(SelectedModel model, ContourMatchSearch search, int polarity)
	{
		if (string.IsNullOrWhiteSpace(model.Trained))
		{
			throw new InvalidOperationException($"模板「{model.Name}」没有训练参数记录（旧版本模型），请重新训练");
		}
		string[] parts = model.Trained.Split(',');
		if (parts.Length != 5)
		{
			throw new InvalidOperationException($"模板「{model.Name}」的训练参数记录格式无效：\"{model.Trained}\"");
		}
		double[] values = new double[5];
		for (int i = 0; i < 5; i++)
		{
			values[i] = double.Parse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture);
		}
		if (Math.Abs(values[4] - polarity) > 0.5)
		{
			throw new InvalidOperationException(
				$"模板「{model.Name}」训练时的极向与当前设置不同；极向是建模期参数，请把极向改回或重新训练模板");
		}
		CheckWithinTrainedRange(model.Name, "行方向（Y）", search.ScaleRMin, search.ScaleRMax, values[0], values[1]);
		CheckWithinTrainedRange(model.Name, "列方向（X）", search.ScaleCMin, search.ScaleCMax, values[2], values[3]);
	}

	private static void CheckWithinTrainedRange(string modelName, string direction, double min, double max,
		double trainedMin, double trainedMax)
	{
		const double Tolerance = 1e-6;
		if (min < trainedMin - Tolerance || max > trainedMax + Tolerance)
		{
			throw new InvalidOperationException(
				$"模板「{modelName}」按{direction}缩放 {trainedMin:F2}–{trainedMax:F2} 训练，当前搜索范围 {min:F2}–{max:F2} 超出建模范围；" +
				"HALCON 只能在训练范围内搜索，请把范围改回或重新训练模板");
		}
	}

	/// <summary>多模板一次匹配要求各模板的训练范围一致（HALCON 多模型调用只接受一组缩放范围）。</summary>
	private static void EnsureSameTrainedRange(List<SelectedModel> models)
	{
		string first = models[0].Trained;
		foreach (SelectedModel model in models)
		{
			if (!string.Equals(model.Trained, first, StringComparison.Ordinal))
			{
				throw new InvalidOperationException(
					$"多模板匹配要求各模板按相同缩放范围训练：模板「{models[0].Name}」与「{model.Name}」的训练参数不同，请分别重新训练");
			}
		}
	}

	private int ParseInt(string key, int fallback)
	{
		string text = Params[key];
		return string.IsNullOrWhiteSpace(text)
			? fallback
			: int.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture);
	}

	private bool ParseBool(string key, bool fallback)
	{
		string text = Params[key];
		return string.IsNullOrWhiteSpace(text) ? fallback : bool.Parse(text);
	}

	private double ParseDouble(string key, double fallback)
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
