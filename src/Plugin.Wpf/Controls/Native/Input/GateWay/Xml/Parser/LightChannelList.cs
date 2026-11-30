using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Controls;
using System.Xml;
using SunEyeVision.SourceCommon.GateWay.BaseXml;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.SourceCommon.Mvvm.Commands;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class LightChannelList : NameValueItem, ISubChild
{
	public ObservableCollection<LightChannel> LightChannels;

	public ObservableCollection<LightChannel> LightChannelsA
	{
		get
		{
			return LightChannels;
		}
		set
		{
			SetProperty(ref LightChannels, value, "LightChannelsA");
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

	public DelegateCommand<DataGrid> AddColumnsCommand { get; set; }

	public IList<object> SubChildren
	{
		get
		{
			List<object> list = new List<object>();
			foreach (LightChannel lightChannel in LightChannels)
			{
				list.Add(lightChannel.ChannelBrightness);
				list.Add(lightChannel.ChannelStatus);
				list.Add(lightChannel.ChannelEdgeType);
				list.Add(lightChannel.ChannelDuration);
			}
			return list;
		}
	}

	public void ExecuteAddColumnsCommand(DataGrid dg)
	{
		LightChannel lightChannel = LightChannelsA[0];
		if (lightChannel.ChannelPortA == 0)
		{
			DataGridColumn item = dg.Columns.FirstOrDefault((DataGridColumn t) => t.Header.ToString() == AppLocalizationService.GetLang("Lang_Channel"));
			dg.Columns.Remove(item);
		}
		if (lightChannel.ChannelBrightnessA == null)
		{
			DataGridColumn item2 = dg.Columns.FirstOrDefault((DataGridColumn t) => t.Header.ToString() == AppLocalizationService.GetLang("Lang_Light_Brightness"));
			dg.Columns.Remove(item2);
		}
		if (lightChannel.ChannelEdgeType == null)
		{
			DataGridColumn item3 = dg.Columns.FirstOrDefault((DataGridColumn t) => t.Header.ToString() == AppLocalizationService.GetLang("Lang_Edge_Type"));
			dg.Columns.Remove(item3);
		}
		if (lightChannel.ChannelStatus == null)
		{
			DataGridColumn item4 = dg.Columns.FirstOrDefault((DataGridColumn t) => t.Header.ToString() == AppLocalizationService.GetLang("Lang_Light_State"));
			dg.Columns.Remove(item4);
		}
		if (lightChannel.ChannelDuration == null)
		{
			DataGridColumn item5 = dg.Columns.FirstOrDefault((DataGridColumn t) => t.Header.ToString() == AppLocalizationService.GetLang("Lang_Duration"));
			dg.Columns.Remove(item5);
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

	public LightChannelList()
	{
		AddColumnsCommand = new DelegateCommand<DataGrid>((Action<DataGrid>)ExecuteAddColumnsCommand);
	}
}
