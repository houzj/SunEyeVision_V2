using System.Windows;

namespace SunEyeVision.Controls.Interface;

public interface IApplicationOperation
{
	void Dispose();

	void RegisterMainWindow(Window win);

	void ReplaceMainWindow(Window newWindow);

	void UnRegisterMainWindow(Window win);
}
