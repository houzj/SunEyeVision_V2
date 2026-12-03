namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class VisibleOperation : IOperation
{
	public string TargetName = "";

	private object TargetObj;

	private bool _Working;

	public bool OriginalValue { get; set; }

	public bool Working => _Working;

	public Setter Executor { get; set; }

	public VisibleOperation(string TName)
	{
		TargetName = TName;
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		if (Executor != null && Executor.TargetObj != null)
		{
			Executor.TargetObj.CustomVisibleA = true;
			_Working = true;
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
		Executor.TargetObj.CustomVisibleA = OriginalValue;
		_Working = false;
	}

	public void GetOriginalValue()
	{
		OriginalValue = false;
	}
}
