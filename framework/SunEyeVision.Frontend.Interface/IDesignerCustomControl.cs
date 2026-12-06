namespace SunEyeVision.Frontend.Interface;

public interface IDesignerCustomControl
{
	void Dispose();

	void IsVisibleChanged(bool bIsVisible);

	void ShowInDesingerMode();
}
