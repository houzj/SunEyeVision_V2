namespace SunEyeVision.SourceModel;

public interface ILogManager
{
	int LogCreate(string logtype, string logevent, bool ifLang = true);
}
