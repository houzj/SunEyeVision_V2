// 来源：原厂 DynamicObjectConfigControl/Apps.XmlParser.ParamTab/GetFeatureRelatedIOOperation.cs（70 行）
//   原厂 ShapePropertyConfig.xml:194,223 声明本 Operation（PositionX/PositionY 初值，Initers 初始化即执行）。
//   本仓 XML 已照搬声明但实现类漏迁；本文件为原厂实现逐行照搬，仅机械改名：
//   VM.Core→SunEyeVision.Core、VmIO→SevIO、VmConstantIO→SevConstantIO、feature.vmIOs→feature.sevIOs。
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

public class GetFeatureRelatedIOOperation : IOperation
{
	public string TargetName = "";

	private bool _Working = false;

	public bool Working => _Working;

	public Setter Executor { get; set; }

	public GetFeatureRelatedIOOperation(string TName)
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
		string name = "";
		if (ExtraParams.Length != 0)
		{
			name = ExtraParams[0];
		}
		if (parentNode == null)
		{
			return;
		}
		Feature feature = parentNode.GetParentNode<Object>()?.GetFeatureByName(name);
		if (feature == null)
		{
			return;
		}
		string value = feature.ValueA;
		IEnumerable<SevIO> enumerable = feature.sevIOs.OfType<SevIO>();
		using (IEnumerator<SevIO> enumerator = enumerable.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				SevIO current = enumerator.Current;
				if (!current.Visible)
				{
					SevIO relateIO = current.RelateIO;
					if (relateIO != null)
					{
						value = ((!(relateIO is SevConstantIO)) ? current.SubscriptionInfo : relateIO.Name);
					}
				}
			}
		}
		parentNode.SetPropertyValueByNameNotrigger(TargetName + "A", value);
	}

	public void ReOperate()
	{
	}

	public void GetOriginalValue()
	{
	}
}
