namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.PresentationControls.Interface;

public interface IGroupRunParamWithMultiParams : IGroupRunParam
{
	object GetAllData();

	void SetAllData(object data);

	void Clear();
}
