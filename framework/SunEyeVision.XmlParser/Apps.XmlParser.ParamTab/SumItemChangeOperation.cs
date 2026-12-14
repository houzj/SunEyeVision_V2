// 来源：原厂 IMVSImageNormlizeModuControl/Apps.XmlParser.ParamTab/SumItemChangeOperation.cs（49 行，仅 using System）
//   原厂 IMVSMarkInspModuAlgorithmTab.xml:629,649 与 IMVSImageNormlizeModuAlgorithmTab.xml:190,211 声明本 Operation（Trigger）。
//   依赖闭包无外部引用（Float/FloatSum 在本仓 ParamTab 命名空间），逐行照搬，仅改 namespace。
using System;

namespace SunEyeVision.XmlParser.ParamTab;

public class SumItemChangeOperation : IOperation
{
	public string TargetName = "";

	private bool _Working;

	public bool Working => _Working;

	public Setter Executor { get; set; }

	public SumItemChangeOperation(string TName)
	{
		TargetName = TName;
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		try
		{
			Float parentNode = Executor.GetParentNode<Float>();
			if (parentNode != null && parentNode.GetParentNode() is FloatSum floatSum)
			{
				Float theOtherFloat = floatSum.GetTheOtherFloat(parentNode);
				if (theOtherFloat != null && parentNode.CurValueA + theOtherFloat.CurValueA > floatSum.SumA)
				{
					object value = floatSum.SumA - parentNode.CurValueA;
					theOtherFloat.SetPropertyValueByNameNotrigger("CurValueA", value);
					theOtherFloat.ValueChangedExecute();
				}
			}
		}
		catch (Exception ex)
		{
			throw new Exception(ex.Message);
		}
	}

	public void ReOperate()
	{
	}

	public void GetOriginalValue()
	{
	}
}
