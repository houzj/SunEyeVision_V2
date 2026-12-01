using System;
using System.Globalization;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.SourceCommon.PlatformSDKCS;
using SunEyeVision.SourceCommon.PlatformSDKCS.Kernel;

namespace SunEyeVision.Tool.BlobAnalysis.Native;

/// <summary>
/// BLOB 分析模块的托管执行体：原厂执行在服务端模块（<c>IMVSBlobFindModu.dll</c>）内完成，
/// 客户端 <see cref="IMVSBlobFindModuTool.Run"/> 只下发执行命令。
/// 本类替代服务端那一步：从内核输入通道读上游图像（端口 <c>InImage</c>，
/// 见 <c>BlobFindParam.cs:1958</c> 的端口名），按原厂参数名
/// （<c>LowThreshold</c>/<c>HightThreshold</c>/<c>FindNum</c>）执行阈值与连通域分析，
/// 再把结果写成 <see cref="BlobFindResult"/> 能映射的结果值
/// （<c>BlobNum</c>/<c>Area</c>/<c>TotalArea</c>、
/// 类型码见 <c>ModuleResultManager</c>：1=int、2=float）。
/// </summary>
/// <remarks>
/// 联调口径：只覆盖阈值 + 连通域 + 面积/圆度，结果字段按原厂属性名发布；
/// 形状筛选、掩膜、ROI、二值图输出等属未实现范围，后续按原厂完整算法补齐。
/// </remarks>
public static class BlobFindExecutor
{
	/// <summary>BLOB 输入图像端口名（原厂 <c>BlobFindParam</c> 的 <c>InputItem</c> 命名）。</summary>
	public const string InputImagePort = "InImage";

	/// <summary>执行一次 BLOB 模块，返回原厂错误码（0 成功）。</summary>
	public static int Execute(uint moduleId)
	{
		if (!PlatformKernel.TryGetModuleInputImage(moduleId, InputImagePort, out byte[] pixels, out int width, out int height, out int pixelFormat))
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		if (pixelFormat != 17301505)
		{
			// 联调只接受上游送来的 Mono8；其他格式需先按原厂图像转换链处理。
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		int low = ReadIntParam(moduleId, "LowThreshold", 0);
		int high = ReadIntParam(moduleId, "HightThreshold", 255);
		int findNum = ReadIntParam(moduleId, "FindNum", 1000000);
		GCHandle pinned = GCHandle.Alloc(pixels, GCHandleType.Pinned);
		HObject image = null;
		HObject binary = null;
		HObject connected = null;
		try
		{
			HOperatorSet.GenImage1(out image, "byte", width, height, new HTuple(pinned.AddrOfPinnedObject()));
			HOperatorSet.Threshold(image, out binary, low, high);
			HOperatorSet.Connection(binary, out connected);
			HOperatorSet.CountObj(connected, out HTuple countTuple);
			int count = Math.Min(countTuple.I, Math.Max(findNum, 0));
			var publisher = new ModuleResultPublisher();
			if (count <= 0)
			{
				publisher.AddInt("BlobNum", 0);
				publisher.AddFloat("TotalArea", 0f);
				byte[] emptyPayload = publisher.Build(out int emptyCount);
				PlatformKernel.PublishModuleResult(moduleId, emptyPayload, emptyCount);
				return 0;
			}
			HTuple areas;
			HTuple rows;
			HTuple columns;
			HTuple circularity;
			HOperatorSet.AreaCenter(connected, out areas, out rows, out columns);
			HOperatorSet.Circularity(connected, out circularity);
			float[] areaValues = new float[count];
			float[] circularityValues = new float[count];
			double total = 0d;
			for (int i = 0; i < count; i++)
			{
				areaValues[i] = (float)areas[i].D;
				circularityValues[i] = (float)circularity[i].D;
				total += areas[i].D;
			}
			publisher.AddInt("BlobNum", count);
			publisher.AddFloat("Area", areaValues);
			publisher.AddFloat("TotalArea", (float)total);
			publisher.AddFloat("Circularity", circularityValues);
			byte[] payload = publisher.Build(out int resultCount);
			PlatformKernel.PublishModuleResult(moduleId, payload, resultCount);
			return 0;
		}
		finally
		{
			connected?.Dispose();
			binary?.Dispose();
			image?.Dispose();
			pinned.Free();
		}
	}

	/// <summary>读整型参数（原厂参数以 double 字符串存放，例如 <c>LowThreshold=100</c>）。</summary>
	private static int ReadIntParam(uint moduleId, string name, int fallback)
	{
		if (!PlatformKernel.TryGetModuleStringParam(moduleId, name, out string text) || string.IsNullOrWhiteSpace(text))
		{
			return fallback;
		}
		return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
			? (int)value
			: fallback;
	}
}
