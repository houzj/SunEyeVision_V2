namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.PresentationControls.Interface;

public interface IVmFrameBase : IParent
{
	string Name { get; set; }

	string FullName { get; }

	T GetParent<T>() where T : class;
}
