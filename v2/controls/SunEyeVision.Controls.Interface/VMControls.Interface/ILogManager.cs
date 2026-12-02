namespace SunEyeVision.Controls.Interface;

public interface ILogManager
{
	int LogCreate(string logtype, string logevent, bool ifLang = true);
}
