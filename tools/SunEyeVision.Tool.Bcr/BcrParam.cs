using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.Bcr;

/// <summary>
/// 一维条码参数对象（原厂 Recognition/IMVSBcrModuCs 的 <c>BcrParam : CModuleParamBase</c>）。
///
/// 原件构造：ROI 管理器 <c>new RoiManager(this, "RoiType", "Full Box")</c>，随后 23 个 ParamItem
/// （反编译 artifacts/decompile/Recognition-Bcr/IMVSBcrModuCs.decompiled.cs:475-503）。
/// 参数默认值由包内 IMVSBcrModuAlgorithm.xml 提供，运行期统一从 <c>Params</c> 读取。
/// ROI 支持全屏与矩形：AlgorithmTab 的 ROISelecter FullScreenEnable=True、ROISelection=UroBox
/// （IMVSBcrModuAlgorithmTab.xml:14-22）。
/// </summary>
public class BcrParam : CModuleParamBase
{
	public RoiManager RoiManager { get; }

	public BcrParam(uint moduleId)
		: base(moduleId)
	{
		RoiManager = new RoiManager(this, "RoiType", "Full Box");
		// 每一项的上下限与原厂构造一一对应（IMVSBcrModuCs.decompiled.cs:480-502）。
		new ParamItem(this, "CODE39");
		new ParamItem(this, "CODE128");
		new ParamItem(this, "CODABAR");
		new ParamItem(this, "EAN");
		new ParamItem(this, "ITF25");
		new ParamItem(this, "CODE93");
		new ParamItem(this, "BarNum", 200.0, 1.0);
		new ParamItem(this, "PreSampleLevel", 8.0, 1.0);
		new ParamItem(this, "LocWinSize", 5.0, 4.0);
		new ParamItem(this, "SegQuietW", 200.0);
		new ParamItem(this, "DfkMinSize", 4000.0);
		new ParamItem(this, "DfkMaxSize", 4000.0);
		new ParamItem(this, "WaitingTime", 5000.0);
		new ParamItem(this, "NumLimitEnable");
		new ParamItem(this, "NumLimitLow", 99999.0);
		new ParamItem(this, "NumLimitHigh", 99999.0);
		new ParamItem(this, "VerifyEnable");
		new ParamItem(this, "NumVerifyEnable");
		new ParamItem(this, "SmallAlphabetVerify");
		new ParamItem(this, "BigAlphabetVerify");
		new ParamItem(this, "SpecialCharVerify");
		new ParamItem(this, "UserStringVerify");
		new ParamItem(this, "UserString");
	}
}
