namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class HiddenOperation : IOperation
{
	public string TargetName = "";

	private bool _Working;

	public bool OriginalValue { get; set; }

	public bool Working => _Working;

	public Setter Executor { get; set; }

	public HiddenOperation(string TName)
	{
		TargetName = TName;
	}

	public void ReOperate()
	{
		Executor.TargetObj.CustomVisibleA = OriginalValue;
		_Working = false;
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		if (Executor != null && Executor.TargetObj != null)
		{
			Executor.TargetObj.CustomVisibleA = false;
			_Working = true;
		}
	}

	public void GetOriginalValue()
	{
		OriginalValue = true;
	}
}
