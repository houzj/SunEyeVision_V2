using SunEyeVision.Xml;

namespace SunEyeVision.XmlUi.ModuleControls;

public class SDKFeatureMatchUIData : BaseNode
{
	public string SDKDataNameFormat = "SolModelFile_%u_%s";

	public byte[] BasicData_ByteArray = null;

	public byte[] CurImageData_ByteArray = null;

	public byte[] OtherMask_ByteArray = null;

	public byte[] PointsData_ByteArray = null;
}
