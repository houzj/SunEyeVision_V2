namespace VMControls.Interface;

public interface IUserData
{
	byte[] this[string key] { get; set; }
}
