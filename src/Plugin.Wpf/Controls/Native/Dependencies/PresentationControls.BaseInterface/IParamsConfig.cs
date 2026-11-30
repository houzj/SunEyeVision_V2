namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.PresentationControls.BaseInterface;

public interface IParamsConfig : IUserStringData, IUserBytesData
{
	string XmlPath { get; set; }

	uint TimeOut { get; set; }
}
