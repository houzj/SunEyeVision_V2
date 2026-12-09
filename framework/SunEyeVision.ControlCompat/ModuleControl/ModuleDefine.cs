namespace SunEyeVision.ModuleControl;

/// <summary>
/// 模块控件常量（原厂 <c>VM.ModuleControl.ModuleDefine</c>，VM.ModuleControl.dll）。
/// 证据：myLibs\VM.ModuleControl.dll → ModuleDefine.cs:1-46。
///
/// <see cref="RECT_ROI_SIZE"/> 在原厂是 <c>Marshal.SizeOf(typeof(MVBI_BOX_F))</c>（= 5×float = 20），
/// 被 OCRTrainTargetPage 用它做字节流切分步长；这里保留同样的算法口径，不写死 20。
/// </summary>
public static class ModuleDefine
{
	public const int IMAGE_ADDRESS_HALF_OFFSET = 4;

	public static readonly int RECT_ROI_SIZE = System.Runtime.InteropServices.Marshal.SizeOf(typeof(MVBI_BOX_F));

	public const string ROI_COLOR = "#0F6AFC";

	public const string MATCH_BOX_COLOR = "#F76900";

	public const int MASK_SIGN_COLOR = 1291786778;

	public const uint HIGH_LIGHT_MASK_SIGN_COLOR = 2583632410u;

	public const string OK_COLOR = "#FF00d53c";

	public const string NG_COLOR = "#FFCA0831";

	public const string RED_COLOR = "#FF0000";

	public const string GREEN_COLOR = "#00FF00";

	public const int ORANGE_COLOR = 16214272;

	public const int PATH_MAX = 260;

	public const int MAX_IMAGE_NUM = 500;

	public const string TEMP_IMAGE_PATH = "./TempImage";

	public const uint DEFAULT_PARAM_TIME = 3000u;

	public const int MIN_HIGH_THRESHOLD = 1;

	public const int MAX_HIGH_THRESHOLD = 255;

	public const int MIN_FINE_PYRAMID_SCALE = 1;

	public const int MIN_ROUGH_PYRAMID_SCALE = 1;

	public const int MAX_ROUGH_PYRAMID_SCALE = 20;
}
