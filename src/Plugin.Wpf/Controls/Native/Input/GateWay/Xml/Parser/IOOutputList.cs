using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Xml;
using SunEyeVision.SourceCommon.GateWay.BaseXml;
using SunEyeVision.SourceCommon.Localization;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class IOOutputList : NameValueItem, ISubChild
{
	public ObservableCollection<IOOutput> Outputs;

	public ObservableCollection<IOOutput> OutputsA
	{
		get
		{
			return Outputs;
		}
		set
		{
			SetProperty(ref Outputs, value, "OutputsA");
		}
	}

	public new double ItemWidthA
	{
		get
		{
			return ItemWidth;
		}
		set
		{
			SetProperty(ref ItemWidth, value, "ItemWidthA");
		}
	}

	public IList<object> SubChildren
	{
		get
		{
			List<object> list = new List<object>();
			foreach (IOOutput output in Outputs)
			{
				list.Add(output.ActiveLevel);
				list.Add(output.Duration);
			}
			return list;
		}
	}

	public NameValueItem GetChildByName(string name)
	{
		throw new NotImplementedException();
	}

	public override BaseNode Init(XmlNode node)
	{
		BaseNode result = base.Init(node);
		ItemWidthA = ((AppLocalizationService.GetLang("Language") == "English") ? (CustomParamENAllWidth * 2.0 - 13.0) : (CustomParamCHAllWidth * 2.0 - 14.0));
		return result;
	}
}
