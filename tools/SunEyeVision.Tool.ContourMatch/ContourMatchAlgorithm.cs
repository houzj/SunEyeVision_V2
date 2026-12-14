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
	/// 同时用这组点的最小外接矩形覆盖匹配框的中心/宽高/角度（原厂框 = 将匹配对象框选起来的最小矩形框）。
	///
	/// <c>create_shape_model</c> 的模型轮廓以模型原点 (0,0) 为中心，完全按 HALCON 官方
	/// find_shape_model 示例：先 <c>vector_angle_to_rigid(0, 0, 0, Row, Column, Angle)</c>
	/// 把模型原点仿射到命中位置，再 <c>affine_trans_contour_xld</c> 变换整条轮廓，
	/// 最后 <c>get_contour_xld</c> 把轮廓转成点显示。find 返回的 Row/Column 就是模型原点的位置。
	/// </summary>
	/// <summary>
	/// 取模型实际金字塔层数（auto/建模设定都由 HALCON 报告），用于取对应层轮廓。
	/// </summary>
	private static int GetContourLevel(HTuple modelId)
	{
		try
		{
			HOperatorSet.GetShapeModelParams(modelId, out HTuple numLevels, out _, out _, out _,
				out _, out _, out _, out _, out _);
			using (numLevels)
			{
				int levels = numLevels.I;
				return levels > 0 ? levels : 1;
			}
		}
		catch (Exception ex)
		{
			LogHelper.Info($"读取模型金字塔层数失败，轮廓层级回退到1：{ex.Message}");
			return 1;
		}
	}

	/// <summary>
	/// 取"尺度已还原到原图像素"的模型轮廓：level 层轮廓坐标被降采样 1/2^(level-1)，
	/// 先以原点为中心做一次纯尺度放大，再按命中位姿仿射——两步独立，
	/// 缩放矩阵只作用于局部轮廓、不含平移，绝不污染 BuildHitTransform 的刚体变换。
	/// level=1 时 scale=1，直接返回原始轮廓，后续流程与改动前逐字一致。
	/// </summary>
	private static HObject GetRestoredContours(HTuple modelId, int level)
	{
		HOperatorSet.GetShapeModelContours(out HObject raw, modelId, level);
		double scale = Math.Pow(2.0, level - 1);
		if (Math.Abs(scale - 1.0) < 1e-9)
		{
			return raw;
		}
		try
		{
			HOperatorSet.HomMat2dIdentity(out HTuple identity);
			try
			{
				HOperatorSet.HomMat2dScale(identity, scale, scale, 0, 0, out HTuple scaleMat);
				try
				{
					HOperatorSet.AffineTransContourXld(raw, out HObject restored, scaleMat);
					return restored;
				}
				finally
				{
					scaleMat.Dispose();
				}
			}
			finally
			{
				identity.Dispose();
			}
		}
		finally
		{
			raw.Dispose();
		}
	}

	public static void AttachOutline(List<ContourMatchResult> results, HTuple modelId)
	{
		int contourLevel = GetContourLevel(modelId);
		HObject contours = GetRestoredContours(modelId, contourLevel);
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
												// 点结构第 4 字段与原厂一致填模型遍历序号（ProcessOutput 中写入 iVar9），
												// 不是点在本条轮廓内的序号；同一模型的所有点共用一个值。
												Index = result.ModelListIndex
											});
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
						// 原厂匹配框 = 「将匹配对象框选起来的最小矩形框」（VM 手册·模块结果·匹配框），
						// 中心取该最小矩形框中心（≠ 匹配点，G0 实测差 0.18/0.20px），
						// 宽高取它的两条边，角度取较长边到水平轴（顺时针为正）。
						// 曾用轴向包围盒（maxX-minX / maxY-minY）再叠命中角度：旋转被算了两遍，
						// 框必然偏大、转角也对不上。
						(double boxCenterX, double boxCenterY, double boxWidth, double boxHeight, double boxAngleDeg) =
							MinimumAreaBox(outline);
						result.BoxCenterX = boxCenterX;
						result.BoxCenterY = boxCenterY;
						result.Width = boxWidth;
						result.Height = boxHeight;
						result.BoxAngleDeg = boxAngleDeg;
						if (results.Count > 0 && ReferenceEquals(result, results[0]))
						{
							LogHelper.Info($"轮廓点变换诊断: 匹配点=({result.CenterX:F2},{result.CenterY:F2}) 位姿角={result.AngleDeg:F4} "
								+ $"轮廓点={outline.Count} 框中心=({boxCenterX:F2},{boxCenterY:F2}) "
								+ $"框宽={boxWidth:F2} 框高={boxHeight:F2} 框角={boxAngleDeg:F4}");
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
	/// 按原厂语义建立检测域并返回作用域后的图像：检测区域（ROI）内，再挖掉屏蔽区。
	/// 手册：「ROI 区域可设置输入图像的检测区域」「模块运行时不检测 ROI 区域中的屏蔽区域」。
	/// 返回 null 表示整幅图（未绘制 ROI 且无屏蔽区），调用方直接用原图。
	/// 四角按图像坐标「顺时针为正」的角度算出，与参数页绘制/显示同一口径，不依赖 HALCON 的角度方向。
	/// </summary>
	public static HObject ApplyDetectRegion(HObject image, int imageWidth, int imageHeight,
		double centerX, double centerY, double roiWidth, double roiHeight, double angleDeg,
		List<List<(double X, double Y)>> roiPolygons,
		List<List<(double X, double Y)>> blindPolygons)
	{
		HObject region = BuildDetectRegion(imageWidth, imageHeight, centerX, centerY, roiWidth, roiHeight,
			angleDeg, roiPolygons, blindPolygons);
		if (region == null)
		{
			return null;
		}
		try
		{
			HOperatorSet.ReduceDomain(image, region, out HObject reduced);
			return reduced;
		}
		finally
		{
			region.Dispose();
		}
	}

	/// <summary>
	/// 输出掩膜（<c>OutputMask.OutMask</c>）：检测域内 255、域外 0。
	/// 手册「输出掩膜根据检测区域和屏蔽区域计算」；未绘制 ROI 且无屏蔽区时为整幅 255。
	/// 区域来自同一 <see cref="BuildDetectRegion"/>，与匹配所用检测域完全一致。
	/// </summary>
	public static ImageData BuildDetectMask(int imageWidth, int imageHeight,
		double centerX, double centerY, double roiWidth, double roiHeight, double angleDeg,
		List<List<(double X, double Y)>> roiPolygons,
		List<List<(double X, double Y)>> blindPolygons)
	{
		HObject region = BuildDetectRegion(imageWidth, imageHeight, centerX, centerY, roiWidth, roiHeight,
			angleDeg, roiPolygons, blindPolygons);
		byte[] buffer = new byte[imageWidth * imageHeight];
		if (region == null)
		{
			for (int i = 0; i < buffer.Length; i++)
			{
				buffer[i] = 255;
			}
		}
		else
		{
			try
			{
				HOperatorSet.RegionToBin(region, out HObject binary, 255, 0, imageWidth, imageHeight);
				try
				{
					HOperatorSet.GetImagePointer1(binary, out HTuple pointer, out HTuple type, out HTuple width, out HTuple height);
					Marshal.Copy(new IntPtr(pointer.L), buffer, 0, buffer.Length);
				}
				finally
				{
					binary.Dispose();
				}
			}
			finally
			{
				region.Dispose();
			}
		}
		return new ImageData
		{
			Width = imageWidth,
			Height = imageHeight,
			ImageBuffer = buffer,
			Size = buffer.Length,
			PixelFormat = System.Windows.Media.PixelFormats.Gray8,
			DetailedPixelFormat = 17301505u
		};
	}

	/// <summary>
	/// 构造检测域 region（检测区域 − 屏蔽区）；返回 null 表示整幅图（未绘制 ROI 且无屏蔽区）。
	/// 调用方负责 Dispose 返回的 region。四角按图像坐标「顺时针为正」的角度算出，
	/// 与参数页绘制/显示同一口径，不依赖 HALCON 的角度方向。
	/// </summary>
	private static HObject BuildDetectRegion(int imageWidth, int imageHeight,
		double centerX, double centerY, double roiWidth, double roiHeight, double angleDeg,
		List<List<(double X, double Y)>> roiPolygons,
		List<List<(double X, double Y)>> blindPolygons)
	{
		bool fullImage = roiPolygons.Count == 0
			&& roiWidth >= imageWidth - 0.5 && roiHeight >= imageHeight - 0.5
			&& Math.Abs(angleDeg) < 1e-6;
		if (fullImage && blindPolygons.Count == 0)
		{
			return null;
		}

		HObject region;
		if (roiPolygons.Count > 0)
		{
			// 原厂 ProcessAlg 只取形状列表第一条（0x1800239b0），这里同样只用第一条多边形。
			region = GenFilledPolygon(roiPolygons[0]);
		}
		else if (fullImage)
		{
			HOperatorSet.GenRectangle1(out region, 0, 0, imageHeight - 1, imageWidth - 1);
		}
		else
		{
			double rad = angleDeg * Math.PI / 180.0;
			double cos = Math.Cos(rad);
			double sin = Math.Sin(rad);
			double halfWidth = roiWidth / 2.0;
			double halfHeight = roiHeight / 2.0;
			double[] dx = { -halfWidth, halfWidth, halfWidth, -halfWidth };
			double[] dy = { -halfHeight, -halfHeight, halfHeight, halfHeight };
			double[] rows = new double[4];
			double[] columns = new double[4];
			for (int i = 0; i < 4; i++)
			{
				columns[i] = centerX + dx[i] * cos - dy[i] * sin;
				rows[i] = centerY + dx[i] * sin + dy[i] * cos;
			}
			HOperatorSet.GenRegionPolygonFilled(out region, new HTuple(rows), new HTuple(columns));
		}

		try
		{
			foreach (List<(double X, double Y)> polygon in blindPolygons)
			{
				if (polygon.Count < 3)
				{
					continue;
				}
				HObject blindRegion = GenFilledPolygon(polygon);
				try
				{
					HOperatorSet.Difference(region, blindRegion, out HObject remain);
					region.Dispose();
					region = remain;
				}
				finally
				{
					blindRegion.Dispose();
				}
			}
			return region;
		}
		catch
		{
			region.Dispose();
			throw;
		}
	}

	/// <summary>像素点集 → 填充区域。</summary>
	private static HObject GenFilledPolygon(List<(double X, double Y)> polygon)
	{
		double[] rows = new double[polygon.Count];
		double[] columns = new double[polygon.Count];
		for (int i = 0; i < polygon.Count; i++)
		{
			rows[i] = polygon[i].Y;
			columns[i] = polygon[i].X;
		}
		HOperatorSet.GenRegionPolygonFilled(out HObject region, new HTuple(rows), new HTuple(columns));
		return region;
	}

	/// <summary>
	/// 匹配对象的最小外接矩形：凸包 + 旋转卡壳，返回中心、宽高与较长边角度。
	/// 角度口径按原厂手册「匹配框 / 角度」：较长边旋转至水平轴，**顺时针为正、逆时针为负**。
	/// 图像坐标 y 向下，<c>atan2(dy, dx)</c> 得到的就是屏幕顺时针角，与 WPF <c>RotateTransform</c> 同号，
	/// 因此这里不把 HALCON 的旋转量直接交给渲染层：HALCON 的角度按其坐标系定义，
	/// 与渲染侧是否同号取决于其轴方向，直接透传会出现「框转向反了」。
	/// </summary>
	private static (double CenterX, double CenterY, double Width, double Height, double AngleDeg)
		MinimumAreaBox(List<ContourOutlinePoint> points)
	{
		if (points.Count == 0)
		{
			throw new InvalidOperationException("轮廓点为空，无法计算匹配框");
		}

		List<(double X, double Y)> hull = ConvexHull(points);
		if (hull.Count < 3)
		{
			// 点集退化（共线）：轴向包围盒就是最小矩形，角度取 0。
			double minX = double.MaxValue, minY = double.MaxValue;
			double maxX = double.MinValue, maxY = double.MinValue;
			foreach ((double X, double Y) point in hull)
			{
				minX = Math.Min(minX, point.X);
				maxX = Math.Max(maxX, point.X);
				minY = Math.Min(minY, point.Y);
				maxY = Math.Max(maxY, point.Y);
			}
			return ((minX + maxX) / 2.0, (minY + maxY) / 2.0, maxX - minX, maxY - minY, 0.0);
		}

		double bestArea = double.MaxValue;
		double bestUx = 1, bestUy = 0;
		double bestMinU = 0, bestMaxU = 0, bestMinV = 0, bestMaxV = 0;
		for (int i = 0; i < hull.Count; i++)
		{
			(double X, double Y) a = hull[i];
			(double X, double Y) b = hull[(i + 1) % hull.Count];
			double dx = b.X - a.X;
			double dy = b.Y - a.Y;
			double edgeLength = Math.Sqrt(dx * dx + dy * dy);
			if (edgeLength < 1e-9)
			{
				continue;
			}
			double ux = dx / edgeLength;
			double uy = dy / edgeLength;
			double minU = double.MaxValue, maxU = double.MinValue;
			double minV = double.MaxValue, maxV = double.MinValue;
			foreach ((double X, double Y) point in hull)
			{
				double u = point.X * ux + point.Y * uy;
				double v = -point.X * uy + point.Y * ux;
				minU = Math.Min(minU, u);
				maxU = Math.Max(maxU, u);
				minV = Math.Min(minV, v);
				maxV = Math.Max(maxV, v);
			}
			double area = (maxU - minU) * (maxV - minV);
			if (area < bestArea)
			{
				bestArea = area;
				bestUx = ux;
				bestUy = uy;
				bestMinU = minU;
				bestMaxU = maxU;
				bestMinV = minV;
				bestMaxV = maxV;
			}
		}

		double centerU = (bestMinU + bestMaxU) / 2.0;
		double centerV = (bestMinV + bestMaxV) / 2.0;
		double centerX = centerU * bestUx - centerV * bestUy;
		double centerY = centerU * bestUy + centerV * bestUx;
		double width = bestMaxU - bestMinU;
		double height = bestMaxV - bestMinV;
		double angleDeg = Math.Atan2(bestUy, bestUx) * 180.0 / Math.PI;
		if (width < height)
		{
			double swap = width;
			width = height;
			height = swap;
			angleDeg += 90.0;
		}
		while (angleDeg > 90.0)
		{
			angleDeg -= 180.0;
		}
		while (angleDeg <= -90.0)
		{
			angleDeg += 180.0;
		}
		return (centerX, centerY, width, height, angleDeg);
	}

	/// <summary>点集凸包（Andrew 单调链），供最小外接矩形使用。</summary>
	private static List<(double X, double Y)> ConvexHull(List<ContourOutlinePoint> points)
	{
		List<(double X, double Y)> sorted = new List<(double X, double Y)>(points.Count);
		foreach (ContourOutlinePoint point in points)
		{
			sorted.Add((point.X, point.Y));
		}
		sorted.Sort((left, right) => left.X != right.X ? left.X.CompareTo(right.X) : left.Y.CompareTo(right.Y));

		List<(double X, double Y)> lower = new List<(double X, double Y)>();
		foreach ((double X, double Y) point in sorted)
		{
			while (lower.Count >= 2 && Cross(lower[lower.Count - 2], lower[lower.Count - 1], point) <= 0)
			{
				lower.RemoveAt(lower.Count - 1);
			}
			lower.Add(point);
		}

		List<(double X, double Y)> upper = new List<(double X, double Y)>();
		for (int i = sorted.Count - 1; i >= 0; i--)
		{
			(double X, double Y) point = sorted[i];
			while (upper.Count >= 2 && Cross(upper[upper.Count - 2], upper[upper.Count - 1], point) <= 0)
			{
				upper.RemoveAt(upper.Count - 1);
			}
			upper.Add(point);
		}

		// 两条链的首尾各是同一个点：各去掉尾点后拼成闭合凸包。
		// 点集完全共线时两条链各只剩一个点，结果为 2 点，由调用方按退化情形处理。
		lower.RemoveAt(lower.Count - 1);
		upper.RemoveAt(upper.Count - 1);
		lower.AddRange(upper);
		return lower;
	}

	/// <summary>二维叉积：(b-a)×(c-a)，用于单调链判断转向。</summary>
	private static double Cross((double X, double Y) a, (double X, double Y) b, (double X, double Y) c)
	{
		return (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X);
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
		// 与 AttachOutline 同层级、同还原，保证兜底框尺寸与实际轮廓一致。
		HObject contours = GetRestoredContours(modelId, GetContourLevel(modelId));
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
				ModelIndex = index,
				ModelListIndex = index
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

	/// <summary>
	/// 搜索金字塔层数，对应 numLevels。单值 0 = 用模型全部层（auto）；
	/// 双值 [起始层, 最低层] = 从起始层跟踪到最低层（HALCON find_shape_model 官方支持，
	/// 默认 [5,2]，影响查找速度）。
	/// </summary>
	public HTuple NumLevels { get; set; } = new HTuple(0);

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

	/// <summary>
	/// 命中模型在本次匹配模型列表中的序号（HALCON <c>FindShapeModels</c> 返回的索引，对应 <c>modelIds</c> 下标）。
	/// 原厂 <c>ContourIndex</c> 与轮廓点第 4 字段填的就是这个遍历序号（IMVSContourMatchModu.dll
	/// <c>CIMVSContourMatchModu::ProcessOutput @0x180023d00</c>），不是模型槽位号（槽位号用于 <c>MatchModelIndex</c>）。
	/// </summary>
	public int ModelListIndex = -1;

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

	/// <summary>匹配框中心（原厂 MatchBoxCenterX/Y）：最小外接矩形中心，与匹配点（模型原点）不同。</summary>
	public double BoxCenterX;
	public double BoxCenterY;

	/// <summary>
	/// 匹配框角度（原厂 MatchBoxAngle）：最小外接矩形较长边到水平轴的角度，
	/// 顺时针为正、逆时针为负（VM 手册「角度」条目），与 <see cref="AngleDeg"/>（命中位姿角）不是一个量。
	/// </summary>
	public double BoxAngleDeg;

	/// <summary>
	/// 本条结果对应的匹配轮廓点（图像坐标，原厂 <c>MatchOutline</c> 点集）。
	/// 与匹配框同源：框的宽高由这组点的外接框给出（原厂框就是包住匹配轮廓的外接框）。
	/// </summary>
	public List<ContourOutlinePoint> Outline = new List<ContourOutlinePoint>();
}

/// <summary>
/// 匹配轮廓点（原厂 <c>IMVS_PATMATCH_POINT_INFO</c>：x、y、分数、序号）。
/// <see cref="Index"/> 是点所属模型的遍历序号（原厂 <c>ContourIndex</c> 同源），不是点序号。
/// </summary>
internal struct ContourOutlinePoint
{
	public float X;
	public float Y;
	public float Score;
	public int Index;
}
