namespace SunEyeVision.SourceCommon.UtilSpace.UserTypes;

public abstract class UserType
{
	protected string name;

	public UserType()
	{
	}

	public string GetName()
	{
		return name;
	}

	public abstract int GetTyepLength();

	public abstract byte[] GetBytes(object val);

	public abstract object ToValue(byte[] value, int startIndex);
}
