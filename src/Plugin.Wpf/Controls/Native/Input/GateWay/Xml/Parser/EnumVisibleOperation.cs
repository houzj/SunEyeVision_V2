using System.Collections.Generic;
using System.Linq;
using SunEyeVision.SourceCommon.GateWay.BaseXml;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class EnumVisibleOperation : IOperation
{
	public string TargetName = "";

	private object TargetObj;

	private NameValueItem OwnerObj;

	private bool _Working;

	public bool OriginalValue { get; set; }

	public bool Working => _Working;

	public Setter Executor { get; set; }

	public EnumVisibleOperation(string TName)
	{
		TargetName = TName;
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		if (Executor == null || Executor.TargetObj == null)
		{
			return;
		}
		GetTargetObj();
		GetOwnerObj();
		if (TargetObj == null || (OwnerObj != null && OwnerObj.IsInit) || TargetObj == null || !(TargetObj is Enumeration { EnumEntrysA: not null } enumeration))
		{
			return;
		}
		List<EnumEntry> list = new List<EnumEntry>();
		bool flag = false;
		foreach (object item in enumeration.EnumEntrysA)
		{
			EnumEntry entry = item as EnumEntry;
			if (entry != null)
			{
				string text = ExtraParams.FirstOrDefault((string x) => x == entry.NameA);
				entry.IsVisibiltyA = text == null;
				if (entry.IsVisibiltyA)
				{
					list.Add(entry);
				}
				if (text != null && enumeration.CurValueA == entry.ValueA)
				{
					flag = true;
				}
			}
		}
		if (flag)
		{
			enumeration.CurValueA = ((list.Count > 0) ? list[0].ValueA : 0);
		}
	}

	private void GetOwnerObj()
	{
		if (Executor != null)
		{
			object parentNode = Executor.GetParentNode();
			if (parentNode != null)
			{
				OwnerObj = (parentNode as BaseNode).GetParentNode() as NameValueItem;
			}
		}
	}

	private void GetTargetObj()
	{
		if (!string.IsNullOrEmpty(TargetName))
		{
			TargetObj = AlgorithmTabRoot.GetInstance().FindBaseNodeByName(TargetName);
		}
	}

	public void ReOperate()
	{
		_Working = false;
	}

	public void GetOriginalValue()
	{
	}
}
