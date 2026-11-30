namespace SunEyeVision.SourceParameter.ParamTab;

public class InitIsSubOperation : IOperation
{
	public string TargetName = "";

	private bool _Working = false;

	public bool OriginalValue { get; set; }

	public bool Working => _Working;

	public Setter Executor { get; set; }

	public InitIsSubOperation(string TName)
	{
		TargetName = TName;
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		NameValueItem nameValueItem = Executor?.TargetObj;
		if (nameValueItem == null || !(nameValueItem.GetTopBaseNode() is AlgorithmTabRoot algorithmTabRoot) || ExtraParams.Length == 0)
		{
			return;
		}
		foreach (string name in ExtraParams)
		{
			if (algorithmTabRoot.FindBaseNodeByName(name) is ValueBase { IsSubA: var isSubA })
			{
			}
		}
	}

	public void ReOperate()
	{
	}

	public void GetOriginalValue()
	{
	}
}
