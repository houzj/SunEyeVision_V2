using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.SourceCommon.Controls;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class DynamicLightChannelNumberOperation : IOperation
{
	public string TargetName = "";

	public Setter Executor { get; set; }

	public bool Working { get; }

	public void GetOriginalValue()
	{
	}

	public void ReOperate()
	{
	}

	public DynamicLightChannelNumberOperation(string TName)
	{
		TargetName = TName;
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		EnumEntryLight parentNode = Executor.GetParentNode<EnumEntryLight>();
		if (parentNode != null && ((parentNode.GetTopBaseNode() is AlgorithmTabRoot algorithmTabRoot) ? algorithmTabRoot.FindBaseNodeByName(TargetName) : null) is Enumeration { Operation: not null } enumeration && enumeration.GetParamUnit() != 0)
		{
			string lang = AppLocalizationService.GetLang("Lang_zmqGetOT");
			HikMessageBox.Show("Lang_CommOT", lang + " " + AppLocalizationService.GetLang(enumeration.DisplayName) + " " + enumeration.ComName, MessageIcons.Error);
		}
	}
}
