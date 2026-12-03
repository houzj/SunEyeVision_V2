using System;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class RangeChecker : IChecker
{
	public void Check(object[] Params, string Value, string TargetName)
	{
		if (Params.Length < 0)
		{
			throw new Exception(TargetName + "参数错误");
		}
		double num = Convert.ToDouble(Params[0]);
		double num2 = Convert.ToDouble(Params[1]);
		if (double.TryParse(Value, out var result))
		{
			if (num - result > 1E-08 || result - num2 > 1E-08)
			{
				string message = TargetName + " :" + Value + "参数越界(" + num + "," + num2 + ")！";
				throw new Exception(message);
			}
			return;
		}
		throw new Exception(TargetName + "参数错误");
	}
}
