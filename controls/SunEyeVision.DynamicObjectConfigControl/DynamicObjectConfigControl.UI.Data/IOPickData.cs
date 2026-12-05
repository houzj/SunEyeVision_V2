// 来源：原厂 DynamicObjectConfigControl/DynamicObjectConfigControl.UI.Data/IOPickData.cs:1-29
//   组/流程输入输出参数「多选」的数据源：按方向取「前置模块输出树」或「本模块内部输出树」，
//   类型集合固定为 int/float/string/image/pointset/byte/double。
//   原厂该类与其窗口 Picker 同属 DynamicObjectConfigControl 程序集。
using SunEyeVision.Core;
using SunEyeVision.XmlParser.ParamTab;

namespace SunEyeVision.DynamicObjectConfigControl.UI.Data;

public class IOPickData : PickDataBase
{
	public static readonly string[] allType = new string[7] { "int", "float", "string", "image", "pointset", "byte", "double" };

	private SevIOCollection targetSevIOs;

	public SevIOCollection TargetSevIOs
	{
		get
		{
			return targetSevIOs;
		}
		set
		{
			targetSevIOs = value;
		}
	}

	public override void Init()
	{
		if (targetSevIOs == (Node as SevModule).Inputs)
		{
			EnumEntrysA = (Node as SevModule).GetFrontSevIOTree((SevModule p) => true, "Output", allType, IsIncludeSelf: false, IsIncludeInside: false, IsNeedNull: false, IsGlobalVar: false);
		}
		else
		{
			EnumEntrysA = (Node as SevModule).GetInsideSevIOTree((SevModule p) => true, "Output", allType, IsIncludeSelf: false, IsIncludeInside: false, IsNeedNull: false, IsGlobalVar: false);
		}
	}
}
