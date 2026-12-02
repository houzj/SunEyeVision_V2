using System;
using System.Collections.Generic;
using SunEyeVision.CvEngine.Halcon;

namespace SunEyeVision.CvEngine;

/// <summary>
/// 算子层统一入口（门面）。工具算法只通过本类调用视觉算子，
/// 不直接使用 HOperatorSet / Cv2，便于集中管理句柄生命周期、异常语义与引擎替换。
///
/// 引擎由 <see cref="Current"/> 决定：默认 HALCON，宿主可在启动时替换为其它实现；
/// 工具要引擎私有能力时把 <see cref="ICvImage"/> / <see cref="ICvRegion"/> 自行向下转型。
/// </summary>
public static class CvEngine
{
	private static ICvEngine _current = new HalconCvEngine();

	/// <summary>当前引擎实现。设置后对之后的所有调用生效。</summary>
	public static ICvEngine Current
	{
		get
		{
			return _current;
		}
		set
		{
			_current = value ?? throw new ArgumentNullException(nameof(value));
		}
	}

	/// <summary>当前引擎标识。</summary>
	public static string EngineName => _current.Name;

	public static ICvImage ReadImage(string path)
	{
		return _current.ReadImage(path);
	}

	public static ICvRegion Threshold(ICvImage image, double minGray, double maxGray)
	{
		return _current.Threshold(image, minGray, maxGray);
	}

	public static ICvRegion Connection(ICvRegion region)
	{
		return _current.Connection(region);
	}

	public static ICvRegion SelectShapeArea(ICvRegion region, double minArea, double maxArea)
	{
		return _current.SelectShapeArea(region, minArea, maxArea);
	}

	public static ICvRegion Opening(ICvRegion region, double radius)
	{
		return _current.Opening(region, radius);
	}

	public static IReadOnlyList<double> RegionAreas(ICvRegion region)
	{
		return _current.RegionAreas(region);
	}
}
