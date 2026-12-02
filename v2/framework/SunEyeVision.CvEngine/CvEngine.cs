using System;
using System.Collections.Generic;
using HalconDotNet;

namespace SunEyeVision.CvEngine;

/// <summary>
/// 算子层统一入口。工具算法只通过本类调用 HALCON，不直接使用 HOperatorSet，
/// 以便集中管理句柄生命周期、异常语义与后续替换实现（例如局部改 OpenCV）。
/// 授权由 HALCON 自身按加密狗解析，本类不做任何 license 配置。
/// </summary>
public static class CvEngine
{
	/// <summary>读取图像；文件不存在或格式不支持时由 HALCON 抛出异常（不静默返回空图）。</summary>
	public static HImage ReadImage(string path)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			throw new ArgumentException("图像路径不能为空。", nameof(path));
		}
		HOperatorSet.ReadImage(out HObject image, path);
		return new HImage(image);
	}

	/// <summary>阈值分割，返回区域。</summary>
	public static HRegion Threshold(HImage image, double minGray, double maxGray)
	{
		if (image == null)
		{
			throw new ArgumentNullException(nameof(image));
		}
		if (minGray > maxGray)
		{
			throw new ArgumentException($"灰度下限 {minGray} 不能大于上限 {maxGray}。");
		}
		HOperatorSet.Threshold(image, out HObject region, minGray, maxGray);
		return new HRegion(region);
	}

	/// <summary>连通域拆分。</summary>
	public static HRegion Connection(HRegion region)
	{
		if (region == null)
		{
			throw new ArgumentNullException(nameof(region));
		}
		HOperatorSet.Connection(region, out HObject connected);
		return new HRegion(connected);
	}

	/// <summary>按面积筛选区域。</summary>
	public static HRegion SelectShapeArea(HRegion region, double minArea, double maxArea)
	{
		if (region == null)
		{
			throw new ArgumentNullException(nameof(region));
		}
		HOperatorSet.SelectShape(region, out HObject selected, "area", "and", minArea, maxArea);
		return new HRegion(selected);
	}

	/// <summary>形态学开运算（先腐蚀后膨胀），se 为结构元素尺寸。</summary>
	public static HRegion Opening(HRegion region, double radius)
	{
		if (region == null)
		{
			throw new ArgumentNullException(nameof(region));
		}
		HOperatorSet.GenCircle(out HObject disk, 0, 0, radius);
		using HRegion element = new HRegion(disk);
		HOperatorSet.Opening(region, element, out HObject opened);
		return new HRegion(opened);
	}

	/// <summary>区域数量。</summary>
	public static int CountObjects(HRegion region)
	{
		if (region == null)
		{
			throw new ArgumentNullException(nameof(region));
		}
		HOperatorSet.CountObj(region, out HTuple count);
		return count.Length == 0 ? 0 : count[0].I;
	}

	/// <summary>逐区域取面积。</summary>
	public static IReadOnlyList<double> RegionAreas(HRegion region)
	{
		if (region == null)
		{
			throw new ArgumentNullException(nameof(region));
		}
		HOperatorSet.AreaCenter(region, out HTuple areas, out HTuple _, out HTuple __);
		double[] result = new double[areas.Length];
		for (int i = 0; i < areas.Length; i++)
		{
			result[i] = areas[i].D;
		}
		return result;
	}
}
