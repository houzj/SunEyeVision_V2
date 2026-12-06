namespace SunEyeVision.ModuleParamTool;

public class ModuleParam : NotifyPropertyChanged
{
	public uint ModuleID { get; set; }

	public string ParamName { get; set; }

	public string ParamExpression { get; set; }

	public string CurValue { get; set; }
}
