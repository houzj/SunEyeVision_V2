using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.Bcr2d;

/// <summary>
/// 二维码参数对象（原厂 Recognition/IMVS2dBcrModuCs 的 <c>Bcr2dParam : CModuleParamBase</c>）。
///
/// 原件构造：ROI 管理器 <c>new RoiManager(this, "RoiType", "Full Box")</c>，随后 23 个 ParamItem
/// （反编译 artifacts/decompile/Recognition-2dBcr/IMVS2dBcrModuCs.decompiled.cs）。
/// 默认值由包内 IMVS2dBcrModuAlgorithm.xml 提供，运行期统一从 <c>Params</c> 读取。
/// ROI 支持全屏与矩形：AlgorithmTab 的 ROISelecter FullScreenEnable=True、ROISelection=UroBox
/// （IMVS2dBcrModuAlgorithmTab.xml:14-22）。
/// </summary>
public class Bcr2dParam : CModuleParamBase
{
	public RoiManager RoiManager { get; }

	public Bcr2dParam(uint moduleId)
		: base(moduleId)
	{
		RoiManager = new RoiManager(this, "RoiType", "Full UroBox");
		// 上下限逐项对应原厂构造（IMVS2dBcrModuCs.decompiled.cs:590-612）；
		// 枚举项原厂未传上下限，这里同样不传，避免框架侧额外截断。
		new ParamItem(this, "LocCodeNum", 1000.0, 1.0);
		new ParamItem(this, "MinBarSize", 1000.0, 40.0);
		new ParamItem(this, "MaxBarSize", 1000.0, 40.0);
		new ParamItem(this, "SampleLevel", 8.0, 1.0);
		new ParamItem(this, "Mirror");
		new ParamItem(this, "Polarity");
		new ParamItem(this, "EdgeType");
		new ParamItem(this, "DistortionFlag");
		new ParamItem(this, "WaitingTime", 5000.0);
		new ParamItem(this, "DMCode");
		new ParamItem(this, "QRCode");
		new ParamItem(this, "AppMode");
		new ParamItem(this, "NumVerifyEnable");
		new ParamItem(this, "UserStringVerify");
		new ParamItem(this, "NumLimitHigh", 99999.0);
		new ParamItem(this, "BigAlphabetVerify");
		new ParamItem(this, "VerifyEnable");
		new ParamItem(this, "SpecialCharVerify");
		new ParamItem(this, "UserString");
		new ParamItem(this, "NumLimitLow", 99999.0);
		new ParamItem(this, "NumLimitEnable");
		new ParamItem(this, "SmallAlphabetVerify");
		new ParamItem(this, "Rectangle");
	}
}
