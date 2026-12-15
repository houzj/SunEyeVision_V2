using System;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.MultiLabelFilter;

/// <summary>
/// 多标签筛选模块（原厂 SplitCombination/IMVSMultiLabelFilterModu）。
///
/// 端口与参数声明沿用原厂包（IMVSMultiLabelFilterModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：灰度掩膜 + 类别编号数组 → 像素值在列表内写 255、其余写 0 → 输出图像。
/// 参数页无算法参数（Algorithm.xml 为空），类别编号由输入端口 ClassIndex 提供。
/// ClassNum（各类别像素数）是上游统计值，本模块不消费。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class MultiLabelFilterModule : SevModule
{
	private const uint Mono8PixelFormat = 17301505u;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public MultiLabelFilterModule(object param)
		: base(param, "IMVSMultiLabelFilterModu")
	{
	}

	public override void ExecuteModule()
	{
		ImageData source = ReadInputImageValue(null, "InImage", "InImageWidth", "InImageHeight", "InImagePixelFormat");
		if (source?.ImageBuffer == null)
		{
			throw new InvalidOperationException("多标签筛选未取到输入图像（InputImage.InImage）");
		}
		if (source.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException($"多标签筛选当前只迁移了 Mono8 输入（输入像素格式 {source.DetailedPixelFormat}）");
		}

		int[] classIndices = ReadInputIntArray("ClassIndex");
		ImageData output = MultiLabelFilterAlgorithm.Run(source, classIndices);

		SevIO port = Outputs["OutImage"];
		if (port == null)
		{
			throw new InvalidOperationException("多标签筛选缺少输出端口 OutImage（检查 IMVSMultiLabelFilterModu.xml 声明）");
		}
		PublishOutputValue(Outputs["OutImage"], new object[] { output });
		PublishOutputValue(Outputs["OutImageWidth"], new object[] { output.Width });
		PublishOutputValue(Outputs["OutImageHeight"], new object[] { output.Height });
		PublishOutputValue(Outputs["OutImagePixelFormat"], new object[] { Mono8PixelFormat });
	}

	private int[] ReadInputIntArray(string portName)
	{
		SevIO io = Inputs[portName];
		if (io == null)
		{
			throw new InvalidOperationException($"多标签筛选缺少输入端口 {portName}（检查 IMVSMultiLabelFilterModu.xml 声明）");
		}
		int count = io.GetCurValueCount();
		if (count == 0)
		{
			if (io.RelateIO == null)
			{
				return Array.Empty<int>();
			}
			object single = io.GetValue(ExecuteCount, 0);
			if (single == null)
			{
				return Array.Empty<int>();
			}
			return new[] { Convert.ToInt32(single, CultureInfo.InvariantCulture) };
		}
		int[] values = new int[count];
		for (int i = 0; i < count; i++)
		{
			object value = io.GetValue(ExecuteCount, i);
			if (value == null)
			{
				throw new InvalidOperationException($"多标签筛选输入 {portName} 第 {i} 个数据在本次执行无值");
			}
			values[i] = Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
		return values;
	}
}
