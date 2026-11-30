namespace SunEyeVision.SourceModel.Model;

public class UnRedo_ForbidData
{
	public string ModuleName;

	public bool OldValue;

	public bool NewValue;

	public UnRedo_ForbidData(string moduleName, bool oldValue, bool newValue)
	{
		ModuleName = moduleName;
		OldValue = oldValue;
		NewValue = newValue;
	}
}
