using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ReadDatas;

/// <summary>
/// 读通信数据参数对象（原厂 ReadDatasModuleCs 的 <c>ReadDatasParam : CModuleParamBase</c>）。
/// 原件构造只建立 <c>new ParamItem(this, "RowNum", 256.0, 1.0)</c>
/// （artifacts/decompile/Communication-ReadDatas/ReadDatasModuleCs.decompiled.cs:139-143）。
/// 其余参数（OutputType/DataCenter/CommunicationModuleID/HexReceive/GlobalVarId/LocalVarId）
/// 由包内 ReadDatasModuleAlgorithm.xml:3-30 提供默认值，运行期统一从 Params 读取。
/// </summary>
public class ReadDatasParam : CModuleParamBase
{
	public const string OutputTypeKey = "OutputType";

	public const string DataCenterKey = "DataCenter";

	public const string RowNumKey = "RowNum";

	public const string CommunicationModuleIdKey = "CommunicationModuleID";

	public const string HexReceiveKey = "HexReceive";

	public const string GlobalVarIdKey = "GlobalVarId";

	public const string LocalVarIdKey = "LocalVarId";

	public const string OutputFilterKey = "OutputFilter";

	public ReadDatasParam(uint moduleId)
		: base(moduleId)
	{
		// 原厂 ReadDatasParam 构造函数（decompiled.cs:139-143）。
		new ParamItem(this, RowNumKey, 256.0, 1.0);
	}
}
