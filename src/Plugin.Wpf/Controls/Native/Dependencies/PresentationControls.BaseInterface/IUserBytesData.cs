namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.PresentationControls.BaseInterface;

public interface IUserBytesData
{
	byte[] this[string key] { get; set; }
}
