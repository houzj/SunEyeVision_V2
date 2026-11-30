using System.Collections.ObjectModel;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class DynamicLightChannelListOperation : IOperation
{
	public string TargetName = "";

	public Setter Executor { get; set; }

	public bool Working { get; }

	private ObservableCollection<LightChannel> LightChannels { get; set; }

	public void GetOriginalValue()
	{
	}

	public void ReOperate()
	{
	}

	public DynamicLightChannelListOperation(string TName)
	{
		TargetName = TName;
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		Enumeration parentNode = Executor.GetParentNode<Enumeration>();
		if (parentNode == null)
		{
			return;
		}
		LightChannelList lightChannelList = ((parentNode.GetTopBaseNode() is AlgorithmTabRoot algorithmTabRoot) ? algorithmTabRoot.FindBaseNodeByName(TargetName) : null) as LightChannelList;
		if (LightChannels == null)
		{
			LightChannels = new ObservableCollection<LightChannel>(lightChannelList.LightChannelsA);
		}
		if (lightChannelList != null)
		{
			lightChannelList.LightChannelsA.Clear();
			for (int i = 0; i < parentNode.CurValueA; i++)
			{
				lightChannelList.LightChannelsA.Add(LightChannels[i]);
			}
		}
	}
}
