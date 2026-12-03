using System;
using System.Collections.Generic;

namespace SunEyeVision.CvEngine;

/// <summary>
/// 算子层图像句柄（引擎中立）。工具算法只依赖本接口，不依赖具体引擎的类型，
/// 更换引擎（例如 HALCON → OpenCV）时无需改工具代码。
/// </summary>
public interface ICvImage : IDisposable
{
	int Width { get; }

	int Height { get; }
}

/// <summary>
/// 算子层区域句柄（引擎中立）。同一个句柄里可能包含多个连通域，数量见 <see cref="Count"/>。
/// </summary>
public interface ICvRegion : IDisposable
{
	/// <summary>区域内包含的连通域数量。</summary>
	int Count { get; }
}

/// <summary>
/// 视觉算子引擎适配接口。
///
/// 工具只通过本接口声明「要做什么算子」，具体实现（HALCON / OpenCV / 其它）由宿主在启动时选择，
/// 见 <see cref="CvEngine.Current"/>。参数与返回值都是引擎中立类型，
/// 需要引擎私有能力时由工具自己向下转型（工具内部自己转），框架层不暴露特定引擎类型。
/// </summary>
public interface ICvEngine
{
	/// <summary>引擎标识（日志与诊断用）。</summary>
	string Name { get; }

	/// <summary>读取图像文件；失败直接抛异常，不返回空图。</summary>
	ICvImage ReadImage(string path);

	/// <summary>阈值分割。</summary>
	ICvRegion Threshold(ICvImage image, double minGray, double maxGray);

	/// <summary>连通域拆分。</summary>
	ICvRegion Connection(ICvRegion region);

	/// <summary>按面积筛选连通域。</summary>
	ICvRegion SelectShapeArea(ICvRegion region, double minArea, double maxArea);

	/// <summary>形态学开运算，radius 为圆形结构元素半径。</summary>
	ICvRegion Opening(ICvRegion region, double radius);

	/// <summary>逐连通域取面积。</summary>
	IReadOnlyList<double> RegionAreas(ICvRegion region);
}
