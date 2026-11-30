namespace SunEyeVision.SourceContracts;

public interface ILogManager
{
	int LogCreate(string logtype, string logevent, bool ifLang = true);
}
