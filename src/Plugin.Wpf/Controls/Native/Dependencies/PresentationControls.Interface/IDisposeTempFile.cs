namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.PresentationControls.Interface;

public interface IDisposeTempFile
{
	string TempPath { get; set; }

	void DeleteFile(object data);
}
