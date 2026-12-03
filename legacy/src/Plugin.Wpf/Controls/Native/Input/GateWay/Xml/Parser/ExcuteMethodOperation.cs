using System;
using System.Reflection;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class ExcuteMethodOperation : IOperation
{
	public string TargetName = "";

	private bool _Working;

	public bool Working => _Working;

	public Setter Executor { get; set; }

	public ExcuteMethodOperation(string TName)
	{
		TargetName = TName;
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		NameValueItem parentNode = Executor.GetParentNode<NameValueItem>();
		string text = "";
		if (ExtraParams.Length != 0)
		{
			text = ExtraParams[0];
		}
		if (parentNode != null && !string.IsNullOrEmpty(text))
		{
			Type type = parentNode.GetType();
			try
			{
				MethodInfo method = type.GetMethod(text);
				method.Invoke(parentNode, null);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}
	}

	public void ReOperate()
	{
	}

	public void GetOriginalValue()
	{
	}
}
