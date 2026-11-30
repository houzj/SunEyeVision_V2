using System.Windows;

namespace SunEyeVision.SourceContracts;

public interface IApplicationOperation
{
	void Dispose();

	void RegisterMainWindow(Window win);

	void ReplaceMainWindow(Window newWindow);

	void UnRegisterMainWindow(Window win);
}
