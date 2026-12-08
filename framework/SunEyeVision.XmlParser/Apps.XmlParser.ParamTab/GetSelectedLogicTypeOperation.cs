namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 初始化时把 LogicalMode 的当前值同步到按钮选中态（原厂 GetSelectedLogicTypeOperation）。
/// </summary>
public class GetSelectedLogicTypeOperation : IOperation
{
	public string TargetName = "";

	private bool _working;

	public bool OriginalValue { get; set; }

	public bool Working => _working;

	public Setter Executor { get; set; }

	public GetSelectedLogicTypeOperation(string targetName)
	{
		TargetName = targetName;
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		if (Executor == null)
		{
			return;
		}
		if (Executor.GetTopBaseNode() is AlgorithmTabRoot root
			&& root.FindBaseNodeByName(TargetName) is EnumerationLogicType mode)
		{
			mode.SetSelectedLogicType(mode.CurValueA);
			_working = true;
		}
	}

	public void ReOperate()
	{
		_working = false;
	}

	public void GetOriginalValue()
	{
		if (Executor?.TargetObj is NameValueItem item)
		{
			OriginalValue = item.CustomVisibleA;
		}
	}
}
