namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.PresentationControls.BaseInterface;

public interface IVMException
{
	int errorCode { get; }

	string Message { get; }
}
