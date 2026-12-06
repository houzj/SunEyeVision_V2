namespace SunEyeVision.Frontend.Interface;

public interface IViewBox
{
	void SetDataBindingA(IViewLayoutData layoutData, bool bIsBindInsEvent = true);

	void DisposeA();

	void ShowConfigPannel();
}
