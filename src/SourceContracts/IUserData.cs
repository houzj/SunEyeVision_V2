namespace SunEyeVision.SourceContracts;

public interface IUserData
{
	byte[] this[string key] { get; set; }
}
