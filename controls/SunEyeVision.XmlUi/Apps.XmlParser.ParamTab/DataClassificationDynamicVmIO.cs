using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

// 本方桥接：原厂继承 VM.Core.DynamicVmIO；本仓等价类型为 SunEyeVision.Core.DynamicSevIO。
public class DataClassificationDynamicVmIO : DynamicSevIO
{
	public SevModule SelectedModule { get; set; }
}
