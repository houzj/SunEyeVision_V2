using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;
using SunEyeVision.Log;

namespace SunEyeVision.Tool.ContourMatch;

/// <summary>
/// 轮廓匹配算法（HALCON 链路，不经 CvEngine）。
///
/// 建模与匹配使用 HALCON 标准形状模型族：
/// 建模 <see cref="HOperatorSet.CreateShapeModel"/>，匹配 <see cref="HOperatorSet.FindShapeModel"/> /
/// <see cref="HOperatorSet.FindShapeModels"/>；建模参数按 HALCON 推荐的 <c>"auto"</c>，
/// 运行期只保留角度范围、最小分数、匹配个数、重叠、精度、金字塔层数、贪心度。
/// </summary>
internal sealed class ContourMatchAlgorithm
{
	/// <summary>把 MONO8 图像数据转成 HALCON 图像；调用方负责释放返回对象。</summary>
	public static HObject ToHImage(ImageData image)
	{
		GCHandle handle = GCHandle.Alloc(image.ImageBuffer, GCHandleType.Pinned);
		try
		{
			HOperatorSet.GenImage1(out HObject himage, "byte", image.Width, image.Height, handle.AddrOfPinnedObject());
			return himage;
		}
		finally
		{
			handle.Free();
		}
	}

	/// <summary>
	/// 还原训练时保存的模型字节（<see cref="HOperatorSet.SerializeShapeModel"/> 的输出）。
	/// HALCON 的序列化产物是「序列化项句柄」，从字节还原须先按数据指针重建句柄再反序列化
	/// （libs/halcon/net/halcondotnetxl.xml:34552-34562、38082-38096）；
	/// 字节格式是本方 HALCON 序列化结果，不与原厂模型文件互通。
	/// </summary>
	public static HTuple DeserializeModel(byte[] data)
	{
		if (data == null || data.Length == 0)
		{
			throw new InvalidOperationException("模型数据为空，无法还原形状模板");
		}
		IntPtr buffer = Marshal.AllocHGlobal(data.Length);
		try
		{
			Marshal.Copy(data, 0, buffer, data.Length);
			using HTuple pointer = new HTuple(buffer);
			using HTuple size = new HTuple(data.Length);
			HOperatorSet.CreateSerializedItemPtr(pointer, size, "true", out HTuple item);
			try
			{
				HOperatorSet.DeserializeShapeModel(item, out HTuple modelId);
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

	/// <summary>
	/// 用模板图像建标准形状模型（HALCON <c>create_shape_model</c>）并返回可持久化字节。
	/// 金字塔层数与对比度取 <c>"auto"</c>（HALCON 自动参数），角度固定 −180°..180°（运行页可改角度不必重训），
	/// 极向映射 HALCON metric。本方法供「方案里只有模板图像与 BasicData、没有 CandidateData」时在装载后重建模型用。
	/// </summary>
	public static byte[] CreateShapeModelFromTemplate(HObject template, int polarity)
	{
		HOperatorSet.CreateShapeModel(template, "auto", -Math.PI, 2 * Math.PI, "auto",
			"auto", ToMetric(polarity), "auto", "auto", out HTuple modelId);
		try
		{
			return SerializeModel(modelId);
		}
		finally
		{
			HOperatorSet.ClearShapeModel(modelId);
		}
	}

	/// <summary>
	/// 模型句柄 → 可持久化字节（与训练窗写入 <c>CandidateData</c> 的格式一致）。
	/// <see cref="HOperatorSet.SerializeShapeModel"/> 输出的是序列化项句柄，只能按数据指针复制，
	/// 不能当数字逐项读出（libs/halcon/net/halcondotnetxl.xml:38092-38096）。
	/// </summary>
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

	/// <summary>极向（原厂 Polarity）→ HALCON metric，四个取值一一对应，不接受未定义值。</summary>
	private static string ToMetric(int polarity)
	{
		switch (polarity)
		{
			case 0:
				return "ignore_global_polarity";
			case 1:
				return "use_polarity";
			case 2:
				return "ignore_local_polarity";
			case 3:
				return "ignore_color_polarity";
			default:
				throw new InvalidOperationException($"极向取值 {polarity} 不是支持的取值（0 忽略全局 / 1 考虑 / 2 忽略局部 / 3 忽略颜色）");
		}
	}

	/// <summary>
	/// 取模型的轮廓点（模型坐标系）。原厂匹配轮廓点就是这组点按命中位姿变换后的结果，
	/// 匹配框也用同一组点算外接框，两者永远一致。
	/// </summary>
	public static List<(double Row, double Column)> GetModelOutline(HTuple modelId)
	{
		HOperatorSet.GetShapeModelContours(out HObject contours, modelId, 1);
		try
		{
			// 模型轮廓可能是多段（对象元组）：GetContourXld 只接受单个轮廓对象，
			// 必须先按对象数逐段取点（直接传入元组会报 HALCON #1501）。
			HOperatorSet.CountObj(contours, out HTuple contourCount);
			List<(double Row, double Column)> points = new List<(double Row, double Column)>();
			try
			{
				for (int index = 1; index <= contourCount.I; index++)
				{
					HOperatorSet.SelectObj(contours, out HObject contour, index);
					try
					{
						HOperatorSet.GetContourXld(contour, out HTuple rows, out HTuple columns);
						try
						{
							for (int i = 0; i < columns.Length; i++)
							{
								points.Add((rows[i].D, columns[i].D));
							}
						}
						finally
						{
							rows.Dispose();
							columns.Dispose();
						}
					}
					finally
					{
						contour.Dispose();
					}
				}
			}
			finally
			{
				contourCount.Dispose();
			}
			return points;
		}
		finally
		{
			contours.Dispose();
		}
	}

	/// <summary>
	/// 把模板轮廓按每条结果的位姿变换到图像坐标，写入 <see cref="ContourMatchResult.Outline"/>；
	/// 同时用这组点的外接框覆盖匹配框宽高/中心（原厂框 = 包住匹配轮廓的外接框）。
	///
	/// <c>create_shape_model</c> 的模型轮廓以模型原点 (0,0) 为中心，完全按 HALCON 官方
	/// find_shape_model 示例：先 <c>vector_angle_to_rigid(0, 0, 0, Row, Column, Angle)</c>
	/// 把模型原点仿射到命中位置，再 <c>affine_trans_contour_xld</c> 变换整条轮廓，
	/// 最后 <c>get_contour_xld</c> 把轮廓转成点显示。find 返回的 Row/Column 就是模型原点的位置。
	/// </summary>
	public static void AttachOutline(List<ContourMatchResult> results, HTuple modelId)
	{
		HOperatorSet.GetShapeModelContours(out HObject contours, modelId, 1);
		try
		{
			// 模型轮廓可能是多段（对象元组）：AffineTransContourXld 可以直接变换整组，
			// 但 GetContourXld 只接受单个轮廓对象，必须先按对象数逐段取点（直接传元组会报 HALCON #1501）。
			HOperatorSet.CountObj(contours, out HTuple contourCount);
			try
			{
				foreach (ContourMatchResult result in results)
				{
					using HTuple homMat = BuildHitTransform(result);
					HOperatorSet.AffineTransContourXld(contours, out HObject transformed, homMat);
					try
					{
						HOperatorSet.CountObj(transformed, out HTuple transformedCount);
						List<ContourOutlinePoint> outline = new List<ContourOutlinePoint>();
						double minX = double.MaxValue;
						double minY = double.MaxValue;
						double maxX = double.MinValue;
						double maxY = double.MinValue;
						try
						{
							for (int index = 1; index <= transformedCount.I; index++)
							{
								HOperatorSet.SelectObj(transformed, out HObject contour, index);
								try
								{
									HOperatorSet.GetContourXld(contour, out HTuple rows, out HTuple columns);
									try
									{
										for (int i = 0; i < columns.Length; i++)
										{
											double x = columns[i].D;
											double y = rows[i].D;
											outline.Add(new ContourOutlinePoint
											{
												X = (float)x,
												Y = (float)y,
												// 原厂轮廓点分数的颜色语义：0=绿、1=黄、其它=红（MultiPointShape.cs:374-376）。
												Score = 0f,
												Index = outline.Count
											});
											minX = Math.Min(minX, x);
											maxX = Math.Max(maxX, x);
											minY = Math.Min(minY, y);
											maxY = Math.Max(maxY, y);
										}
									}
									finally
									{
										rows.Dispose();
										columns.Dispose();
									}
								}
								finally
								{
									contour.Dispose();
								}
							}
						}
						finally
						{
							transformedCount.Dispose();
						}
						result.Outline = outline;
						result.Width = maxX - minX;
						result.Height = maxY - minY;
						// 原厂框中心取匹配点（实测 MatchBoxCenter 551.615 ≈ MatchPoint 551.505）。
						result.BoxCenterX = result.CenterX;
						result.BoxCenterY = result.CenterY;
						if (results.Count > 0 && ReferenceEquals(result, results[0]))
						{
							LogHelper.Info($"轮廓点变换诊断: 中心=({result.CenterX:F2},{result.CenterY:F2}) 角={result.AngleDeg:F4} "
								+ $"轮廓点={outline.Count} 变换后 x=[{minX:F1},{maxX:F1}] y=[{minY:F1},{maxY:F1}]");
						}
					}
					finally
					{
						transformed.Dispose();
					}
				}
			}
			finally
			{
				contourCount.Dispose();
			}
		}
		finally
		{
			contours.Dispose();
		}
	}

	/// <summary>
	/// 命中位姿：<c>vector_angle_to_rigid(0, 0, 0 → CenterY, CenterX, Angle)</c>，
	/// 与 HALCON 官方 find_shape_model 示例一致（模型原点 → 命中位置 + 旋转）。
	/// </summary>
	private static HTuple BuildHitTransform(ContourMatchResult result)
	{
		HOperatorSet.VectorAngleToRigid(0, 0, 0, result.CenterY, result.CenterX,
			result.AngleDeg * Math.PI / 180.0, out HTuple homMat);
		return homMat;
	}

	/// <summary>在图像中查找单个模板，返回按分数排序的匹配结果。</summary>
	public static List<ContourMatchResult> Find(HObject image, HTuple modelId, ContourMatchSearch search)
	{
		ApplyTimeOut(modelId, search.TimeOutMs);
		HOperatorSet.FindShapeModel(image, modelId, search.AngleStartRad, search.AngleExtentRad,
			search.MinScore, search.MaxMatches, search.MaxOverlap, search.SubPixel, search.NumLevels,
			search.Greediness, out HTuple rows, out HTuple columns, out HTuple angles, out HTuple scores);

		return ToResults(rows, columns, angles, scores, null, new[] { MeasureModel(modelId) });
	}

	/// <summary>
	/// 一次匹配多个模板：跨模板的重叠抑制由 HALCON 按 maxOverlap 统一处理（原厂
	/// <c>UseMatchAllMode</c> + <c>MultiModelMaxOverlap</c> 的对应能力），返回结果带命中的模型序号。
	/// </summary>
	public static List<ContourMatchResult> FindMany(HObject image, HTuple[] modelIds, ContourMatchSearch search)
	{
		if (modelIds == null || modelIds.Length == 0)
		{
			throw new InvalidOperationException("多模板匹配至少需要一个模板");
		}
		foreach (HTuple modelId in modelIds)
		{
			ApplyTimeOut(modelId, search.TimeOutMs);
		}
		HOperatorSet.FindShapeModels(image, new HTuple(modelIds), search.AngleStartRad, search.AngleExtentRad,
			search.MinScore, search.MaxMatches, search.MaxOverlap, search.SubPixel, search.NumLevels,
			search.Greediness, out HTuple rows, out HTuple columns, out HTuple angles,
			out HTuple scores, out HTuple modelIndex);

		ModelExtent[] extents = new ModelExtent[modelIds.Length];
		for (int i = 0; i < modelIds.Length; i++)
		{
			extents[i] = MeasureModel(modelIds[i]);
		}
		return ToResults(rows, columns, angles, scores, modelIndex, extents);
	}

	/// <summary>
	/// 超时：HALCON 的时间限制通过模型参数设置（毫秒，0 = 不限），不是查找算子的形参。
	/// </summary>
	private static void ApplyTimeOut(HTuple modelId, int timeoutMs)
	{
		if (timeoutMs > 0)
		{
			HOperatorSet.SetShapeModelParam(modelId, "timeout", timeoutMs);
		}
	}

	/// <summary>模型轮廓的外接框尺寸：没有方案模板点时的框尺寸来源（随后由命中点集覆盖）。</summary>
	private static ModelExtent MeasureModel(HTuple modelId)
	{
		HOperatorSet.GetShapeModelContours(out HObject contours, modelId, 1);
		try
		{
			HOperatorSet.SmallestRectangle1Xld(contours, out HTuple row1, out HTuple column1,
				out HTuple row2, out HTuple column2);
			return new ModelExtent
			{
				Width = Math.Abs(column2[0].D - column1[0].D),
				Height = Math.Abs(row2[0].D - row1[0].D)
			};
		}
		finally
		{
			contours.Dispose();
		}
	}

	private static List<ContourMatchResult> ToResults(HTuple rows, HTuple columns, HTuple angles,
		HTuple scores, HTuple modelIndex, ModelExtent[] extents)
	{
		List<ContourMatchResult> results = new List<ContourMatchResult>();
		if (rows == null || rows.Length == 0)
		{
			return results;
		}
		for (int i = 0; i < rows.Length; i++)
		{
			int index = modelIndex == null ? 0 : modelIndex[i].I;
			ModelExtent extent = extents[index];
			results.Add(new ContourMatchResult
			{
				CenterX = columns[i].D,
				CenterY = rows[i].D,
				AngleDeg = (angles[i].D * 180.0) / Math.PI,
				Score = scores[i].D,
				// 标准 shape model 不带缩放：三个缩放端口恒为 1（原厂这些端口保持可读）。
				ScaleX = 1.0,
				ScaleY = 1.0,
				Scale = 1.0,
				Width = extent.Width,
				Height = extent.Height,
				ModelIndex = index
			});
		}
		return results;
	}

	/// <summary>模型参考尺度下的外接框（像素）。</summary>
	private readonly struct ModelExtent
	{
		public double Width { get; init; }

		public double Height { get; init; }
	}
}

/// <summary>
/// 单次匹配的查找参数，字段与 HALCON 查找算子形参一一对应，
/// 按原厂参数名取值后由此对象携带，不在算子调用处写死。
/// </summary>
internal sealed class ContourMatchSearch
{
	/// <summary>角度起点（度），对应 angleStart。</summary>
	public double AngleStartDeg { get; set; }

	/// <summary>角度终点（度），对应 angleStart + angleExtent。</summary>
	public double AngleEndDeg { get; set; }

	/// <summary>最小分数，对应 minScore。</summary>
	public double MinScore { get; set; } = 0.5;

	/// <summary>最多返回几个，对应 numMatches。</summary>
	public int MaxMatches { get; set; } = 1;

	/// <summary>结果最大重叠率（0–1），对应 maxOverlap。</summary>
	public double MaxOverlap { get; set; } = 0.5;

	/// <summary>亚像素精度，对应 subPixel。</summary>
	public string SubPixel { get; set; } = "least_squares";

	/// <summary>搜索金字塔层数，对应 numLevels（0 = 用模型全部层）。</summary>
	public int NumLevels { get; set; }

	/// <summary>搜索贪心度（0 稳/1 快），对应 greediness。</summary>
	public double Greediness { get; set; } = 0.9;

	/// <summary>单次匹配超时（毫秒，0 = 不限），对应模型的 timeout 参数。</summary>
	public int TimeOutMs { get; set; }

	/// <summary>角度起点（弧度）。</summary>
	public double AngleStartRad => (AngleStartDeg * Math.PI) / 180.0;

	/// <summary>角度范围（弧度）。</summary>
	public double AngleExtentRad => ((AngleEndDeg - AngleStartDeg) * Math.PI) / 180.0;
}

/// <summary>单次匹配结果（像素坐标、角度、分数、尺度，以及命中的模板槽位）。</summary>
internal sealed class ContourMatchResult
{
	/// <summary>命中的模型槽位号。</summary>
	public int ModelIndex = -1;

	/// <summary>命中的模型名；由调用方按槽位回填。</summary>
	public string ModelName = string.Empty;

	public double CenterX;
	public double CenterY;
	public double AngleDeg;
	public double Score;
	public double Scale;
	public double ScaleX;
	public double ScaleY;
	public double Width;
	public double Height;

	/// <summary>匹配框中心（原厂 MatchBoxCenterX/Y）：取匹配轮廓外接框中心，与匹配点（模型原点）不同。</summary>
	public double BoxCenterX;
	public double BoxCenterY;

	/// <summary>
	/// 本条结果对应的匹配轮廓点（图像坐标，原厂 <c>MatchOutline</c> 点集）。
	/// 与匹配框同源：框的宽高由这组点的外接框给出（原厂框就是包住匹配轮廓的外接框）。
	/// </summary>
	public List<ContourOutlinePoint> Outline = new List<ContourOutlinePoint>();
}

/// <summary>匹配轮廓点（原厂 <c>IMVS_PATMATCH_POINT_INFO</c>：x、y、分数、序号）。</summary>
internal struct ContourOutlinePoint
{
	public float X;
	public float Y;
	public float Score;
	public int Index;
}
