namespace SunEyeVision.SourceModel;

public interface IUserData
{
	byte[] this[string key] { get; set; }
}
