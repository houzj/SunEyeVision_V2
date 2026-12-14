// 来源：原厂 DynamicObjectConfigControl/Apps.XmlParser.ParamTab/GetSelectedObjectNameOperation.cs
//   原厂 Group.xml:3104,3137 用 <OperationName>GetSelectedObjectNameOperation</OperationName> 声明本 Operation，
//   本仓 Group.xml 已照搬该声明，但实现类漏迁——添加图形 item 后方案携带此 Operation，
//   重开克隆参数树时 OperationManager 按全名在 ActivatorWrap.TypeTable 找不到类，抛 "is unKnown"，
//   导致参数页打不开。本文件为原厂实现逐行照搬（仅机械改名 VM→Sev / Apps→SunEyeVision）。
using System;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.AppInterface;
using SunEyeVision.Xml;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

public class GetSelectedObjectNameOperation : IOperation
{
	public string TargetName = "";

	private bool _Working = false;

	public bool Working => _Working;

	public Setter Executor { get; set; }

	public GetSelectedObjectNameOperation(string TName)
	{
		TargetName = TName;
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		if (ExtraParams == null)
		{
			return;
		}
		NameValueItem parentNode = Executor.GetParentNode<NameValueItem>();
		int num = 0;
		if (parentNode is ButtonSelecter)
		{
			num = (parentNode as ButtonSelecter).Type;
		}
		string name = "";
		if (ExtraParams.Length != 0)
		{
			name = ExtraParams[0];
		}
		if (parentNode == null)
		{
			return;
		}
		BaseNode baseNode = parentNode.GetTopBaseNode() as BaseNode;
		if (!((baseNode as IOwner)?.Owner is SevModule sevModule))
		{
			return;
		}
		Object obj = null;
		obj = sevModule.GetObject(name);
		string text = (obj as DynamicObject).LoadExternInfo("OriSelectedObj");
		try
		{
			if (!string.IsNullOrEmpty(text))
			{
				List<SevIO> list = null;
				list = ((!obj.TypeA.Equals("text")) ? obj.FeaturesB[0].sevIOs : obj.FeaturesB.FirstOrDefault((FeatureBase p) => p.NameA == "Content")?.sevIOs);
				if (list != null && list.Count > 0)
				{
					string[] array = list[0].SubscriptionInfo.Split(' ', '.');
					string[] array2 = text.Split('.');
					if (array.Length == 3 && array2.Length == 2 && !array[1].Equals(array2[0]))
					{
						array2[0] = array[1];
						text = string.Join(".", array2);
						(obj as DynamicObject).SaveExternInfo("OriSelectedObj", text);
					}
				}
			}
			parentNode.SetPropertyValueByNameNotrigger(TargetName + "A", text);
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
