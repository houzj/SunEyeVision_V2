namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.PresentationControls.Interface;

public interface IRootBuilder
{
	object InputsLock { get; set; }

	object OutputsLock { get; set; }

	void BuildIO();
}
