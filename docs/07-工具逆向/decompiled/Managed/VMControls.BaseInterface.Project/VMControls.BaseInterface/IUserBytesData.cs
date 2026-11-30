namespace VMControls.BaseInterface;

public interface IUserBytesData
{
	byte[] this[string key] { get; set; }
}
