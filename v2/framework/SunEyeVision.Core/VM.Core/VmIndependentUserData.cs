namespace SunEyeVision.Core;

internal class VmIndependentUserData : UserData
{
	public override byte[] this[string key]
	{
		get
		{
			return new byte[0];
		}
		set
		{
		}
	}
}
