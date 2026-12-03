namespace SunEyeVision.SourceContracts;

public interface IUserBytesData
{
	byte[] this[string key] { get; set; }
}
