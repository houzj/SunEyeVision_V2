using System;
using System.Collections.ObjectModel;
using System.Xml;
using SunEyeVision.SourceCommon.GateWay.BaseXml;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.SourceCommon.GateWay.Server;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class IOInputList : NameValueItem
{
	private ObservableCollection<IOInput> _inputs;

	public int InputCount = 1;

	public ObservableCollection<IOInput> Inputs
	{
		get
		{
			return _inputs;
		}
		set
		{
			SetProperty(ref _inputs, value, "Inputs");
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

	public IOInputList()
	{
		Inputs = new ObservableCollection<IOInput>();
		GatewaySdkManager.Instance.DeviceReceiveDataEevnt -= Instance_DeviceReceiveDataEevnt;
		GatewaySdkManager.Instance.DeviceReceiveDataEevnt += Instance_DeviceReceiveDataEevnt;
	}

	public override BaseNode Init(XmlNode node)
	{
		BaseNode baseNode = base.Init(node);
		if (baseNode != null)
		{
			for (int i = 0; i < InputCount; i++)
			{
				Inputs.Add(new IOInput
				{
					CurName = $"IO {i + 1}"
				});
			}
		}
		ItemWidthA = ((AppLocalizationService.GetLang("Language") == "English") ? (CustomParamENAllWidth * 2.0 - 13.0) : (CustomParamCHAllWidth * 2.0 - 14.0));
		return baseNode;
	}

	private void Instance_DeviceReceiveDataEevnt(int nModuleId, int nAddressId, byte[] resultData)
	{
		if (nModuleId <= 0 || resultData == null || resultData.Length == 0)
		{
			return;
		}
		ModuleTagInfo moduleTagInfo = GetModuleTagInfo();
		if (moduleTagInfo != null && moduleTagInfo.nNodeID == nModuleId && Inputs.Count <= resultData.Length)
		{
			for (int i = 0; i < Inputs.Count; i++)
			{
				Inputs[i].CurValue = Convert.ToBoolean(resultData[i]);
			}
		}
	}
}
