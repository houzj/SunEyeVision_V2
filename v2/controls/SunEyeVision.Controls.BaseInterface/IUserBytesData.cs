namespace SunEyeVision.Controls.BaseInterface;

public interface IUserBytesData
{
	byte[] this[string key] { get; set; }
}
