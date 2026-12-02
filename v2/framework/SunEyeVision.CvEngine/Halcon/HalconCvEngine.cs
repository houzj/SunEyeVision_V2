using System;
using System.Collections.Generic;
using HalconDotNet;

namespace SunEyeVision.CvEngine.Halcon;

/// <summary>HALCON 图像句柄。</summary>
internal sealed class HalconCvImage : ICvImage
{
	private readonly HImage _image;

	private readonly int _width;

	private readonly int _height;

	internal HalconCvImage(HImage image)
	{
		_image = image ?? throw new ArgumentNullException(nameof(image));
		HOperatorSet.GetImageSize(_image, out HTuple width, out HTuple height);
		_width = width.I;
		_height = height.I;
	}

	/// <summary>引擎私有句柄：工具需要 HALCON 专有能力时自行向下转型取用。</summary>
	internal HImage Image => _image;

	public int Width => _width;

	public int Height => _height;

	public void Dispose()
	{
		_image.Dispose();
	}
}

/// <summary>HALCON 区域句柄。</summary>
internal sealed class HalconCvRegion : ICvRegion
{
	private readonly HRegion _region;

	internal HalconCvRegion(HRegion region)
	{
		_region = region ?? throw new ArgumentNullException(nameof(region));
	}

	/// <summary>引擎私有句柄：工具需要 HALCON 专有能力时自行向下转型取用。</summary>
	internal HRegion Region => _region;

	public int Count
	{
		get
		{
			HOperatorSet.CountObj(_region, out HTuple count);
			return count.Length == 0 ? 0 : count[0].I;
		}
	}

	public void Dispose()
	{
		_region.Dispose();
	}
}

/// <summary>
/// HALCON 引擎适配实现。算子调用一律走 <see cref="HOperatorSet"/> 静态方法
/// （实例方法在部分版本存在拓扑变更不生效的问题），异常直接向上抛，不静默返回空结果。
/// 授权由 HALCON 自身按加密狗解析，本类不做 license 配置。
/// </summary>
public sealed class HalconCvEngine : ICvEngine
{
	public string Name => "HALCON";

	public ICvImage ReadImage(string path)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			throw new ArgumentException("图像路径不能为空。", nameof(path));
		}
		HOperatorSet.ReadImage(out HObject image, path);
		return new HalconCvImage(new HImage(image));
	}

	public ICvRegion Threshold(ICvImage image, double minGray, double maxGray)
	{
		HImage halconImage = RequireImage(image);
		if (minGray > maxGray)
		{
			throw new ArgumentException($"灰度下限 {minGray} 不能大于上限 {maxGray}。");
		}
		HOperatorSet.Threshold(halconImage, out HObject region, minGray, maxGray);
		return new HalconCvRegion(new HRegion(region));
	}

	public ICvRegion Connection(ICvRegion region)
	{
		HOperatorSet.Connection(RequireRegion(region), out HObject connected);
		return new HalconCvRegion(new HRegion(connected));
	}

	public ICvRegion SelectShapeArea(ICvRegion region, double minArea, double maxArea)
	{
		HOperatorSet.SelectShape(RequireRegion(region), out HObject selected, "area", "and", minArea, maxArea);
		return new HalconCvRegion(new HRegion(selected));
	}

	public ICvRegion Opening(ICvRegion region, double radius)
	{
		HOperatorSet.GenCircle(out HObject disk, 0, 0, radius);
		using HRegion element = new HRegion(disk);
		HOperatorSet.Opening(RequireRegion(region), element, out HObject opened);
		return new HalconCvRegion(new HRegion(opened));
	}

	public IReadOnlyList<double> RegionAreas(ICvRegion region)
	{
		HOperatorSet.AreaCenter(RequireRegion(region), out HTuple areas, out HTuple _, out HTuple __);
		double[] result = new double[areas.Length];
		for (int i = 0; i < areas.Length; i++)
		{
			result[i] = areas[i].D;
		}
		return result;
	}

	private static HImage RequireImage(ICvImage image)
	{
		if (image is HalconCvImage halcon)
		{
			return halcon.Image;
		}
		throw new ArgumentException($"图像句柄不属于 HALCON 引擎:{image?.GetType().Name ?? "null"}");
	}

	private static HRegion RequireRegion(ICvRegion region)
	{
		if (region is HalconCvRegion halcon)
		{
			return halcon.Region;
		}
		throw new ArgumentException($"区域句柄不属于 HALCON 引擎:{region?.GetType().Name ?? "null"}");
	}
}
