using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using HalconDotNet;

namespace SunEyeVision.FeatureMatch.Ncc;

/// <summary>
/// 灰度匹配（NCC）模型：训练、序列化、查找。
///
/// 对应原厂 <c>Location/IMVSGrayMatchModuVA</c> 的算法族（原生侧桥到
/// <c>IMVSGrayMatchV2Modu.dll</c> / <c>MVDGrayPatMatchV2Cpp.dll</c>，
/// 证据：IMVSGrayMatchVAModu.dll 导入表字符串 + MVDAlgorithmSDK 头文件
/// <c>Includes/Algorithms/GrayPatMatchV2Cpp.h:65-135</c> 的 IGrayPatternV2Data 字段
/// GetAngleStart/GetAngleEnd/GetAngleStep/GetNumLevel/GetUsePolarity）。
///
/// HALCON 侧用 NCC 模型族：
/// 训练 <see cref="HOperatorSet.CreateNccModel"/>，查找 <see cref="HOperatorSet.FindNccModel"/>，
/// 持久化 <see cref="HOperatorSet.SerializeNccModel"/>。
///
/// 本类同时定义本方模型字节容器（原厂模型格式不互通，按「不考虑兼容」直接自定义）：
/// <code>
/// [8] magic "SEVNCC01"
/// [4] int32  模板外接框宽（像素）
/// [4] int32  模板外接框高（像素）
/// [8] double 匹配框中心相对参考点的行偏移
/// [8] double 匹配框中心相对参考点的列偏移
/// [4] int32  HALCON 序列化 NCC 模型长度
/// [n] byte[] HALCON 序列化 NCC 模型
/// </code>
/// 偏移用于执行期把「匹配点（参考点）」换算成「匹配框中心」：原厂两个输出不是同一个量。
/// </summary>
public static class HalconNccMatchModel
{
	/// <summary>本方 NCC 模型容器魔数（8 字节，便于与原厂/形状模型字节区分）。</summary>
	public const string ContainerMagic = "SEVNCC01";

	private const int HeaderLength = 8 + 4 + 4 + 8 + 8 + 4;

	/// <summary>
	/// 训练参数（原厂建模窗的三组设置：金字塔 / 模型角度 / 匹配极性）。
	/// 默认值证据：GrayMatchVADialogData 字段初值 pyramidNumLevelFlag=1、pyramidNumLevel=5、
	/// modelAngleStep=2、modelAngleStart=-45、modelAngleEnd=45
	/// （ToolPackages/Location-GrayMatchModuVAControl/IMVSGrayMatchModuVAControl.decompiled.cs:80-88）。
	/// </summary>
	public sealed class NccTrainOptions
	{
		/// <summary>金字塔层数是否自动：true 自动（原厂 PyramidNumLevelFlag=1），false 手动取 <see cref="PyramidLevel"/>。</summary>
		public bool AutoPyramidLevel { get; set; } = true;

		/// <summary>手动金字塔层数（原厂 PyramidNumLevel，默认 5，范围 1–8）。</summary>
		public int PyramidLevel { get; set; } = 5;

		/// <summary>模型起始角度（度，原厂 ModelAngleStart，默认 -45）。</summary>
		public double AngleStartDeg { get; set; } = -45;

		/// <summary>模型终止角度（度，原厂 ModelAngleEnd，默认 45）。</summary>
		public double AngleEndDeg { get; set; } = 45;

		/// <summary>
		/// 角度步长是否自动：true 时向 HALCON create_ncc_model 传 "auto"（按模板尺寸自动选角度分辨率），
		/// false 时传 <see cref="AngleStepDeg"/> 固定度数。对应 HALCON angleStep 形参的 auto 语义。
		/// </summary>
		public bool AutoAngleStep { get; set; }

		/// <summary>手动角度步长（度，原厂 ModelAngleStep，默认 2；AutoAngleStep=false 时生效）。</summary>
		public double AngleStepDeg { get; set; } = 2;

		/// <summary>匹配极性（原厂 MatchingPolarity：0 不考虑 / 1 考虑；默认 1）。</summary>
		public int MatchingPolarity { get; set; } = 1;

		/// <summary>模板基准点（模板图像坐标，像素）；null 表示按区域重心，即参考点 = 重心。</summary>
		public double? FixPointRow { get; set; }

		public double? FixPointColumn { get; set; }
	}

	/// <summary>模型几何：模板外接框尺寸 + 匹配框中心相对参考点的偏移（像素，未旋转）。</summary>
	public sealed class NccPatternGeometry
	{
		public double BoxWidth { get; set; }

		public double BoxHeight { get; set; }

		public double OffsetRow { get; set; }

		public double OffsetColumn { get; set; }
	}

	/// <summary>单条 NCC 命中（像素坐标、角度、分数）。</summary>
	public sealed class NccMatchResult
	{
		public double Row { get; set; }

		public double Column { get; set; }

		public double AngleDeg { get; set; }

		public double Score { get; set; }
	}

	/// <summary>
	/// 用模板图像（域即模板区域）建 NCC 模型并返回容器字节。
	/// 角度按度传入、内部转弧度；金字塔层数按原厂「自动/手动」两态处理：
	/// 自动传 HALCON 的 <c>"auto"</c>，手动传 1–8 的整数值。
	/// </summary>
	public static byte[] Create(HObject template, NccTrainOptions options, out NccPatternGeometry geometry)
	{
		if (template == null)
		{
			throw new ArgumentNullException(nameof(template));
		}
		if (options == null)
		{
			throw new ArgumentNullException(nameof(options));
		}

		HTuple numLevels = options.AutoPyramidLevel
			? new HTuple("auto")
			: new HTuple(ValidatePyramidLevel(options.PyramidLevel));
		ValidateAngles(options);

		HOperatorSet.GetDomain(template, out HObject domain);
		int boxWidth;
		int boxHeight;
		double areaRow;
		double areaColumn;
		double boxCenterRow;
		double boxCenterColumn;
		try
		{
			HOperatorSet.SmallestRectangle1(domain, out HTuple row1, out HTuple column1, out HTuple row2, out HTuple column2);
			try
			{
				boxWidth = (int)Math.Round(column2[0].D - column1[0].D) + 1;
				boxHeight = (int)Math.Round(row2[0].D - row1[0].D) + 1;
				boxCenterRow = (row1[0].D + row2[0].D) / 2.0;
				boxCenterColumn = (column1[0].D + column2[0].D) / 2.0;
			}
			finally
			{
				row1.Dispose();
				column1.Dispose();
				row2.Dispose();
				column2.Dispose();
			}
			HOperatorSet.AreaCenter(domain, out HTuple area, out HTuple centerRow, out HTuple centerColumn);
			try
			{
				areaRow = centerRow[0].D;
				areaColumn = centerColumn[0].D;
				area.Dispose();
			}
			finally
			{
				centerRow.Dispose();
				centerColumn.Dispose();
			}
		}
		finally
		{
			domain.Dispose();
		}

		// 参考点：原厂基准点；缺省用区域重心（HALCON 建模型时的默认参考点）。
		double fixRow = options.FixPointRow ?? areaRow;
		double fixColumn = options.FixPointColumn ?? areaColumn;

		// angleStep：自动模式传 HALCON "auto"（按模板尺寸选最优角度分辨率），手动模式传固定度数。
		HTuple angleStep = options.AutoAngleStep
			? new HTuple("auto")
			: new HTuple(options.AngleStepDeg * Math.PI / 180.0);
		try
		{
			HOperatorSet.CreateNccModel(template, numLevels,
				options.AngleStartDeg * Math.PI / 180.0,
				(options.AngleEndDeg - options.AngleStartDeg) * Math.PI / 180.0,
				angleStep,
				ToMetric(options.MatchingPolarity), out HTuple modelId);
			try
			{
				// set_ncc_model_origin 与形状模型同义：给的是相对重心的偏移，不是绝对坐标。
				if (Math.Abs(fixRow - areaRow) > 1e-9 || Math.Abs(fixColumn - areaColumn) > 1e-9)
				{
					HOperatorSet.SetNccModelOrigin(modelId, fixRow - areaRow, fixColumn - areaColumn);
				}
				byte[] payload = SerializeModel(modelId);
				geometry = new NccPatternGeometry
				{
					BoxWidth = boxWidth,
					BoxHeight = boxHeight,
					OffsetRow = boxCenterRow - fixRow,
					OffsetColumn = boxCenterColumn - fixColumn
				};
				return BuildContainer(payload, geometry);
			}
			finally
			{
				HOperatorSet.ClearNccModel(modelId);
			}
		}
		finally
		{
			angleStep.Dispose();
		}
	}

	/// <summary>解析本方 NCC 模型容器；不是本方容器直接报错（不做格式猜测）。</summary>
	public static HTuple Deserialize(byte[] data, out NccPatternGeometry geometry)
	{
		if (!IsContainer(data))
		{
			throw new InvalidOperationException("模型字节不是本方 NCC 容器（缺少 SEVNCC01 头），请重新训练模板");
		}
		int width = BitConverter.ToInt32(data, 8);
		int height = BitConverter.ToInt32(data, 12);
		double offsetRow = BitConverter.ToDouble(data, 16);
		double offsetColumn = BitConverter.ToDouble(data, 24);
		int payloadLength = BitConverter.ToInt32(data, 32);
		int payloadOffset = HeaderLength;
		if (payloadLength <= 0 || payloadOffset + payloadLength > data.Length)
		{
			throw new InvalidOperationException(
				$"模型容器长度不一致：声明 {payloadLength} 字节，实际可用 {Math.Max(0, data.Length - payloadOffset)} 字节");
		}
		byte[] payload = new byte[payloadLength];
		Buffer.BlockCopy(data, payloadOffset, payload, 0, payloadLength);
		geometry = new NccPatternGeometry
		{
			BoxWidth = width,
			BoxHeight = height,
			OffsetRow = offsetRow,
			OffsetColumn = offsetColumn
		};
		return DeserializeModel(payload);
	}

	/// <summary>是否本方 NCC 容器（按 8 字节魔数判定）。</summary>
	public static bool IsContainer(byte[] data)
	{
		if (data == null || data.Length < HeaderLength)
		{
			return false;
		}
		byte[] magic = System.Text.Encoding.ASCII.GetBytes(ContainerMagic);
		for (int i = 0; i < magic.Length; i++)
		{
			if (data[i] != magic[i])
			{
				return false;
			}
		}
		return true;
	}

	/// <summary>
	/// 在图像中查找 NCC 模型。
	/// <paramref name="endPyramidLevel"/> 对应原厂「匹配结束层」（0–8，默认 0）：
	/// 0 = 使用模型全部层（HALCON numLevels=0）；N&gt;0 = 只搜索到第 N 层，
	/// 用 HALCON 的两值形式 <c>[模型层数, N]</c>（libs/halcon/net/halcondotnetxl.xml:38867
	/// "and lowest pyramid level to use if |NumLevels| = 2"）。
	/// </summary>
	/// <paramref name="subPixel"/> 对应 find_ncc_model 的 subPixel 形参：
	/// "false" 像素级 / "true" 亚像素 / "interpolation" 插值亚像素（HALCON 推荐精度更高）。
	public static List<NccMatchResult> Find(HObject image, HTuple modelId,
		double angleStartDeg, double angleEndDeg, double minScore, int maxMatches, double maxOverlap,
		int endPyramidLevel, int timeOutMs, string subPixel = "true")
	{
		if (image == null)
		{
			throw new ArgumentNullException(nameof(image));
		}
		if (modelId == null)
		{
			throw new ArgumentNullException(nameof(modelId));
		}
		if (angleStartDeg < -180 || angleEndDeg > 180 || angleEndDeg <= angleStartDeg)
		{
			throw new InvalidOperationException(
				$"角度范围无效：{angleStartDeg}–{angleEndDeg}（要求 -180 ≤ 起点 < 终点 ≤ 180）");
		}
		if (minScore < 0 || minScore > 1)
		{
			throw new InvalidOperationException($"最小分数必须在 0–1 之间（当前 {minScore}）");
		}
		if (maxMatches < 1)
		{
			throw new InvalidOperationException($"最大匹配数必须大于 0（当前 {maxMatches}）");
		}
		if (maxOverlap < 0 || maxOverlap > 1)
		{
			throw new InvalidOperationException($"重叠率必须在 0–1 之间（当前 {maxOverlap}）");
		}
		if (endPyramidLevel < 0 || endPyramidLevel > 8)
		{
			throw new InvalidOperationException($"匹配结束层必须在 0–8（当前 {endPyramidLevel}）");
		}
		if (subPixel != "false" && subPixel != "true" && subPixel != "interpolation")
		{
			throw new InvalidOperationException(
				$"亚像素模式必须是 false/true/interpolation（当前 {subPixel}）");
		}

		HTuple numLevels = BuildFindLevels(modelId, endPyramidLevel);
		ApplyTimeOut(modelId, timeOutMs);
		try
		{
			HOperatorSet.FindNccModel(image, modelId,
				angleStartDeg * Math.PI / 180.0, (angleEndDeg - angleStartDeg) * Math.PI / 180.0,
				minScore, maxMatches, maxOverlap, subPixel, numLevels,
				out HTuple rows, out HTuple columns, out HTuple angles, out HTuple scores);
			try
			{
				List<NccMatchResult> results = new List<NccMatchResult>();
				for (int i = 0; i < rows.Length; i++)
				{
					results.Add(new NccMatchResult
					{
						Row = rows[i].D,
						Column = columns[i].D,
						AngleDeg = angles[i].D * 180.0 / Math.PI,
						Score = scores[i].D
					});
				}
				return results;
			}
			finally
			{
				rows.Dispose();
				columns.Dispose();
				angles.Dispose();
				scores.Dispose();
			}
		}
		finally
		{
			numLevels.Dispose();
		}
	}

	/// <summary>
	/// 校验运行页匹配极性与模型训练期 metric 一致。
	/// NCC 的 metric 是建模期属性（<c>create_ncc_model</c> 第 6 形参，存进模型句柄），
	/// 运行页改值不会改变已训练模型；不一致时按「需要重新训练」显式报错，不静默沿用。
	/// </summary>
	public static void ValidateMetric(HTuple modelId, int matchingPolarity)
	{
		string expected = ToMetric(matchingPolarity);
		HOperatorSet.GetNccModelParams(modelId, out HTuple numLevels, out HTuple angleStart,
			out HTuple angleExtent, out HTuple angleStep, out HTuple metric);
		try
		{
			string actual = metric != null && metric.Length > 0 ? metric.S : string.Empty;
			if (!string.Equals(actual, expected, StringComparison.Ordinal))
			{
				throw new InvalidOperationException(
					$"模板训练时的匹配极性（{actual}）与运行页设置（{expected}）不同；"
					+ "匹配极性是建模期参数，请把极性改回或在训练窗重新训练模板");
			}
		}
		finally
		{
			numLevels.Dispose();
			angleStart.Dispose();
			angleExtent.Dispose();
			angleStep.Dispose();
			metric.Dispose();
		}
	}

	/// <summary>
	/// 校验运行页角度步长与模型训练期步长一致（非 VA 灰度匹配把 AngleStep 声明在运行页：
	/// IMVSGrayMatchModuAlgorithmTab.xml:87-97，默认 8）。
	/// HALCON 的角度步长是 <c>create_ncc_model</c> 的建模期形参，<c>find_ncc_model</c> 不接受步长，
	/// 因此运行页改值无法生效；不一致时按「需要重新训练」显式报错，不静默沿用。
	/// </summary>
	public static void ValidateAngleStep(HTuple modelId, double angleStepDeg)
	{
		if (angleStepDeg <= 0 || angleStepDeg > 180)
		{
			throw new InvalidOperationException($"角度步长必须在 (0,180]（当前 {angleStepDeg}）");
		}
		HOperatorSet.GetNccModelParams(modelId, out HTuple numLevels, out HTuple angleStart,
			out HTuple angleExtent, out HTuple angleStep, out HTuple metric);
		try
		{
			double actual = angleStep != null && angleStep.Length > 0 ? angleStep.D * 180.0 / Math.PI : double.NaN;
			if (double.IsNaN(actual) || Math.Abs(actual - angleStepDeg) > 1e-3)
			{
				throw new InvalidOperationException(
					$"模板训练时的角度步长（{actual:0.###}°）与运行页设置（{angleStepDeg:0.###}°）不同；"
					+ "角度步长是建模期参数，请把步长改回或在训练窗重新训练模板");
			}
		}
		finally
		{
			numLevels.Dispose();
			angleStart.Dispose();
			angleExtent.Dispose();
			angleStep.Dispose();
			metric.Dispose();
		}
	}

	/// <summary>原厂匹配极性 → HALCON NCC metric；只有两个取值（GrayMatchVAParam.MatchingPolarityEnum :414-424）。</summary>
	public static string ToMetric(int matchingPolarity)
	{
		switch (matchingPolarity)
		{
			case 0:
				return "ignore_global_polarity";
			case 1:
				return "use_polarity";
			default:
				throw new InvalidOperationException(
					$"匹配极性取值 {matchingPolarity} 不是支持的值（0 不考虑 / 1 考虑）");
		}
	}

	private static HTuple BuildFindLevels(HTuple modelId, int endPyramidLevel)
	{
		if (endPyramidLevel == 0)
		{
			return new HTuple(0);
		}
		HOperatorSet.GetNccModelParams(modelId, out HTuple modelLevels, out HTuple angleStart,
			out HTuple angleExtent, out HTuple angleStep, out HTuple metric);
		try
		{
			int levels = modelLevels.I;
			if (endPyramidLevel >= levels)
			{
				throw new InvalidOperationException(
					$"匹配结束层 {endPyramidLevel} 超出模型金字塔层数（模型共 {levels} 层，可填 0–{levels - 1}）");
			}
			return new HTuple(levels, endPyramidLevel);
		}
		finally
		{
			modelLevels.Dispose();
			angleStart.Dispose();
			angleExtent.Dispose();
			angleStep.Dispose();
			metric.Dispose();
		}
	}

	/// <summary>超时：与原厂 TimeOut 同义，按模型参数下发；HALCON 不支持时由 HALCON 报错，不静默忽略。</summary>
	private static void ApplyTimeOut(HTuple modelId, int timeOutMs)
	{
		if (timeOutMs > 0)
		{
			HOperatorSet.SetNccModelParam(modelId, "timeout", timeOutMs);
		}
	}

	private static int ValidatePyramidLevel(int level)
	{
		if (level < 1 || level > 8)
		{
			throw new InvalidOperationException($"手动金字塔层数必须在 1–8（当前 {level}）");
		}
		return level;
	}

	private static void ValidateAngles(NccTrainOptions options)
	{
		if (options.AngleStartDeg < -180 || options.AngleEndDeg > 180 || options.AngleEndDeg <= options.AngleStartDeg)
		{
			throw new InvalidOperationException(
				$"模型角度范围无效：{options.AngleStartDeg}–{options.AngleEndDeg}（要求 -180 ≤ 起点 < 终点 ≤ 180）");
		}
		if (options.AngleStepDeg <= 0 || options.AngleStepDeg > 180)
		{
			throw new InvalidOperationException($"模型角度步长必须在 (0,180]（当前 {options.AngleStepDeg}）");
		}
	}

	private static byte[] BuildContainer(byte[] payload, NccPatternGeometry geometry)
	{
		byte[] buffer = new byte[HeaderLength + payload.Length];
		byte[] magic = System.Text.Encoding.ASCII.GetBytes(ContainerMagic);
		Buffer.BlockCopy(magic, 0, buffer, 0, magic.Length);
		Buffer.BlockCopy(BitConverter.GetBytes((int)geometry.BoxWidth), 0, buffer, 8, 4);
		Buffer.BlockCopy(BitConverter.GetBytes((int)geometry.BoxHeight), 0, buffer, 12, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(geometry.OffsetRow), 0, buffer, 16, 8);
		Buffer.BlockCopy(BitConverter.GetBytes(geometry.OffsetColumn), 0, buffer, 24, 8);
		Buffer.BlockCopy(BitConverter.GetBytes(payload.Length), 0, buffer, 32, 4);
		Buffer.BlockCopy(payload, 0, buffer, HeaderLength, payload.Length);
		return buffer;
	}

	private static byte[] SerializeModel(HTuple modelId)
	{
		HOperatorSet.SerializeNccModel(modelId, out HTuple item);
		try
		{
			HOperatorSet.GetSerializedItemPtr(item, out HTuple pointer, out HTuple size);
			try
			{
				int length = size.I;
				if (length <= 0)
				{
					throw new InvalidOperationException("NCC 模型序列化结果为空");
				}
				byte[] bytes = new byte[length];
				Marshal.Copy(pointer.IP, bytes, 0, length);
				return bytes;
			}
			finally
			{
				pointer.Dispose();
				size.Dispose();
			}
		}
		finally
		{
			HOperatorSet.ClearSerializedItem(item);
			item.Dispose();
		}
	}

	private static HTuple DeserializeModel(byte[] payload)
	{
		IntPtr buffer = Marshal.AllocHGlobal(payload.Length);
		try
		{
			Marshal.Copy(payload, 0, buffer, payload.Length);
			using HTuple pointer = new HTuple(buffer);
			using HTuple size = new HTuple(payload.Length);
			HOperatorSet.CreateSerializedItemPtr(pointer, size, "true", out HTuple item);
			try
			{
				HOperatorSet.DeserializeNccModel(item, out HTuple modelId);
				return modelId;
			}
			finally
			{
				HOperatorSet.ClearSerializedItem(item);
				item.Dispose();
			}
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}
}
