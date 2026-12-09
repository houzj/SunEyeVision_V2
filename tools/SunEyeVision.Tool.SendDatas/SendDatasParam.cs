using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.SendDatas;

/// <summary>
/// 发送数据参数对象（原厂 SendDatasModuleCs 的 <c>SendDatasParam : CModuleParamBase</c>）。
/// 原件构造建立 16 个图像输入项 <c>InputItem(INPUT_TYPE_IMAGE, ["InImage&lt;n&gt;", "InImageWidth&lt;n&gt;",
/// "InImageHeight&lt;n&gt;", "InImagePixelFormat&lt;n&gt;"])</c> 与
/// <c>new ParamItem(this, "IgnoreErroneousDataEnable")</c>
/// （artifacts/decompile/Communication-SendDatas/SendDatasModuleCs.decompiled.cs:281-301）。
///
/// 其余参数由包内 SendDatasModuleAlgorithm.xml:3-398 提供默认值，运行期统一从 Params 读取：
///   OutputType=0、FunctionCode=4、HexSend=False、HexToHexSend=False、SplitInfo=","、
///   VisionDeviceType=2、SendEventId=-1；行参数 Data1..16/GlobalVar1..16/ModbusItem1..16/
///   PLCItem1..16/BasicItem1..16 见同文件 :67-390。
/// </summary>
public class SendDatasParam : CModuleParamBase
{
	public const string OutputTypeKey = "OutputType";

	public const string DataCenterKey = "DataCenter";

	public const string CommunicationModuleIdKey = "CommunicationModuleID";

	public const string GlobalVarKey = "GlobalVar";

	public const string FunctionCodeKey = "FunctionCode";

	public const string HexSendKey = "HexSend";

	public const string HexToHexSendKey = "HexToHexSend";

	public const string EndEnableKey = "EndEnable";

	public const string SplitEnableKey = "SplitEnable";

	public const string EndInfoKey = "EndInfo";

	public const string SplitInfoKey = "SplitInfo";

	public const string VisionDeviceTypeKey = "VisionDeviceType";

	public const string SendEventIdKey = "SendEventId";

	public const string SendEventRuleKey = "SendEventRule";

	public const string IoDeviceIdKey = "IODeviceID";

	public const string IoSendData8Key = "IOSendData8";

	public const string IgnoreErroneousDataEnableKey = "IgnoreErroneousDataEnable";

	public const string IgnoreDurationKey = "IgnoreDuration";

	/// <summary>数据队列行前缀（Algorithm.xml:263-326）。</summary>
	public const string DataItemPrefix = "Data";

	/// <summary>全局变量行前缀（Algorithm.xml:327-390）。</summary>
	public const string GlobalVarItemPrefix = "GlobalVar";

	/// <summary>Modbus 行前缀（Algorithm.xml:135-198）。</summary>
	public const string ModbusItemPrefix = "ModbusItem";

	/// <summary>PLC 行前缀（Algorithm.xml:71-134）。</summary>
	public const string PlcItemPrefix = "PLCItem";

	/// <summary>透传（Basic）行前缀（Algorithm.xml:199-262）。</summary>
	public const string BasicItemPrefix = "BasicItem";

	/// <summary>行数上限：Data/GlobalVar 由 AddButton 的 MaxCount=16 限制（AlgorithmTab.xml:1895/2819）。</summary>
	public const int MaxRowCount = 16;

	/// <summary>整型输入端口数（SendDatasModule.xml:34-65 声明 SendData1..SendData32）。</summary>
	public const int MaxStringPortCount = 32;

	/// <summary>图像输入端口数（SendDatasModule.xml:66-193 声明 InputImage1..InputImage16）。</summary>
	public const int MaxImagePortCount = 16;

	public SendDatasParam(uint moduleId)
		: base(moduleId)
	{
		// 原厂 SendDatasParam 构造函数（decompiled.cs:281-301）：
		// 16 个组合图像输入项 + 忽略错误数据开关。
		for (int i = 1; i <= MaxImagePortCount; i++)
		{
			new InputItem(this, InputItem.InputType.INPUT_TYPE_IMAGE, new[]
			{
				"InImage" + i,
				"InImageWidth" + i,
				"InImageHeight" + i,
				"InImagePixelFormat" + i
			});
		}
		new ParamItem(this, IgnoreErroneousDataEnableKey);
	}
}
