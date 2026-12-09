using System;

namespace SunEyeVision.Tool.ColorRecognition;

/// <summary>
/// 颜色识别算法入口。
///
/// 现状：**运行时分类能力显式拒绝**，原因是颜色模型（训练产物）的二进制格式没有可追溯证据：
/// — 颜色模型由参数页「颜色模型」训练后经 <c>SetModelData</c> 写入二进制参数
///   （ColorDstgshPanel.xaml.cs:242-254；ColorDstgshDialog.xaml.cs:747-785 用
///   EncryptionAndDecryptionHelper.GetLibFile 解密 *.bin 后 SetModelData）；
/// — 算法 SDK 只暴露 <c>SaveModelData(string)</c> / <c>ImportModel(byte[], ulong)</c> 与
///   <c>Pattern</c> 属性（MVDColorRecognition.NET.xml:330-348、181-185），模型内部布局未公开；
/// — 本地无该 .bin / ModelData 的格式说明或反编译证据，按 rule-023 不自造格式。
///
/// 未实现分支必须抛异常（rule-015），不得返回空结果或伪造识别结果。
/// 已实现并可验证的部分：KNN 参数值域（K 1~100、距离 1~4，IMVSColorRecognitionModuAlgorithmTab.xml:53-97）。
/// </summary>
internal static class ColorRecognitionAlgorithm
{
	internal const string ModelGapMessage =
		"颜色识别暂不支持执行：本工具依赖「颜色模型」训练产物（SetModelData 写入的加密 .bin，" +
		"算法 SDK 仅提供 ImportModel/SaveModelData 接口），该二进制格式无原厂证据，按 rule-023 不猜测格式。" +
		"请在颜色模型页训练或导入模型后再接续迁移模型解析与 KNN 识别。";

	/// <summary>K 值范围 [1,100]（IMVSColorRecognitionModuAlgorithmTab.xml:60-62 MinValue/MaxValue）。</summary>
	public static int ValidateKnnK(int k)
	{
		if (k < 1 || k > 100)
		{
			throw new InvalidOperationException($"颜色识别 K 值 {k} 超出原厂范围 [1,100]（IMVSColorRecognitionModuAlgorithmTab.xml:60-62）。");
		}
		return k;
	}

	/// <summary>
	/// KNN 距离枚举名（IMVSColorRecognitionModuAlgorithmTab.xml:64-97：
	/// 1 欧式 / 2 曼哈顿 / 3 相交 / 4 偏移）。
	/// </summary>
	public static string GetKnnDistanceName(int distance)
	{
		switch (distance)
		{
			case 1:
				return "EuclideanDistance";
			case 2:
				return "ManhattanDistance";
			case 3:
				return "IntersectDistance";
			case 4:
				return "EarthmoversDistance";
			default:
				throw new InvalidOperationException(
					$"颜色识别 KNN 距离 {distance} 不在原厂取值 1~4 内（IMVSColorRecognitionModuAlgorithmTab.xml:64-97）。");
		}
	}

	/// <summary>运行时入口：当前一律显式拒绝并说明模型格式缺口。</summary>
	public static void EnsureRuntimeSupported()
	{
		throw new NotSupportedException(ModelGapMessage);
	}
}
