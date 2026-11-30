using System;
using SunEyeVision.SourceCommon.GateWay.BaseXml;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class InitParamOperation : IOperation
{
	public string TargetName = "";

	private bool _Working;

	public bool Working => _Working;

	public Setter Executor { get; set; }

	public InitParamOperation(string TName)
	{
		TargetName = TName;
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		NameValueItem parentNode = Executor.GetParentNode<NameValueItem>();
		if (parentNode == null || ExtraParams == null)
		{
			return;
		}
		AlgorithmTabRoot root = parentNode.GetTopBaseNode() as AlgorithmTabRoot;
		try
		{
			if (root != null)
			{
				Array.ForEach(ExtraParams, (string x) =>
				{
					BaseNode baseNode = root.FindBaseNodeByName(x);
					(baseNode as NameValueItem).SetParamUnit();
				});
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
