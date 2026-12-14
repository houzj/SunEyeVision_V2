namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 原厂 ProtocolOutputParam_Byte（反编译同目录 ProtocolOutputParam_Byte.cs:3-13）。逐行照搬。
/// </summary>
public class ProtocolOutputParam_Byte : BridgeItemBase
{
	public override int GetParamUnit()
	{
		int result = 0;
		if (BridgeObjA != null)
		{
			result = (BridgeObjA as DataAnalysisModuleDynamicIO).InitByteData();
		}
		return result;
	}
}
