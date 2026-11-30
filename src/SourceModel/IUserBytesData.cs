namespace SunEyeVision.SourceModel;

public interface IUserBytesData
{
	byte[] this[string key] { get; set; }
}
