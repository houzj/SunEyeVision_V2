namespace SunEyeVision.Tool.MatrixCircleFind;

/// <summary>
/// 本工具实际消费的运行参数键（逐字与 IMVSMatrixCircleFindModuAlgorithm.xml / AlgorithmTab.xml 对齐）。
/// 集中成常量是为了让「代码读的键」与「声明包写的键」能被机械核对：
/// 测试用反射枚举本类全部 <c>public const string</c>，逐个断言在声明包中存在（0 缺失）。
/// </summary>
internal static class MatrixCircleFindParamKeys
{
	public const string FindMode = "FindMode";

	public const string EdgePolarity = "EdgePolarity";

	public const string EdgeThresh = "EdgeThresh";

	public const string EdgeWidth = "EdgeWidth";

	public const string RadNum = "RadNum";

	public const string RejectNum = "RejectNum";

	public const string CoarseDetectFlag = "CoarseDetectFlag";

	public const string CCDSampleScale = "CCDSampleScale";

	public const string CCDCylinderThresh = "CCDCircleThresh";

	public const string RejectDist = "RejectDist";

	public const string ProLength = "ProLength";

	public const string InitType = "InitType";

	public const string FitFun = "FitFun";

	public const string RadiusLimitEnable = "RadiusLimitEnable";

	public const string RadiusLimitLow = "RadiusLimitLow";

	public const string RadiusLimitHigh = "RadiusLimitHigh";

	public const string FitErrorLimitEnable = "FitErrorLimitEnable";

	public const string FitErrorLimitLow = "FitErrorLimitLow";

	public const string FitErrorLimitHigh = "FitErrorLimitHigh";

	public const string FitPointsLimitEnable = "FitPointsLimitEnable";

	public const string FitPointsLimitLow = "FitPointsLimitLow";

	public const string FitPointsLimitHigh = "FitPointsLimitHigh";

	public const string OutputCircleNumEnable = "OutputCircleNumEnable";

	public const string OutputCircleNumLimitLow = "OutputCircleNumLimitLow";

	public const string OutputCircleNumLimitHigh = "OutputCircleNumLimitHigh";

	public const string OutputCoutourPoint = "OutputCoutourPoint";

	/// <summary>半径范围（初定位用）。Algorithm.xml 把两条注释掉，只在参数页写入后才存在，故按可选参数读。</summary>
	public const string MinRadius = "MinRadius";

	/// <summary>半径范围（初定位用），同上。</summary>
	public const string MaxRadius = "MaxRadius";
}
