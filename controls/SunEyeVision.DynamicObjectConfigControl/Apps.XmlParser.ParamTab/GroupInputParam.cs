// 来源：原厂 DynamicObjectConfigControl/Apps.XmlParser.ParamTab/GroupInputParam.cs:1-17
//   组/流程输入参数页：目标集合为 Owner 的 Inputs，默认名前缀 in，参数名 DynamicInputParam。
using SunEyeVision.DynamicObjectConfigControl;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

public class GroupInputParam : GroupParam
{
	private const string _DefaultStartName = "in";

	public override SevIOCollection TargetSevIOs => Owner?.Inputs;

	public override string DefaultStartName => "in";

	public override string CurrentParamName => "DynamicInputParam";
}
