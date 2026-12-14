namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 订阅模块选择的触发操作（原厂 SetFrontDisplayOperation.cs:8-50）。
///
/// 原厂实现只从触发参数里取出选择按钮与取值并做空判断，两个 if 块体均为空 —
/// 即订阅关系的增删由 ButtonSelecter_SaveImageDisplayObject.OnPropertyChanged 完成，本操作不产生副作用。
/// 此处照搬该语义（保留参数位，避免误加逻辑改变行为）。
/// </summary>
public class SetFrontDisplayOperation : IOperation
{
	public string TargetName = string.Empty;

	private bool _working;

	public bool Working => _working;

	public Setter Executor { get; set; }

	public SetFrontDisplayOperation(string TName)
	{
		TargetName = TName;
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		if (Params == null || Params.Length < 2 || !(Params[0] is ButtonSelecter_DisplayObject))
		{
			return;
		}
	}

	public void ReOperate()
	{
	}

	public void GetOriginalValue()
	{
	}
}
