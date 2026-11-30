namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.PresentationControls.Interface;

public interface IAdditionService
{
	IImageViewAddition GetImageViewAdditionInstance(IImageViewBox image);

	void AdditionResource(object control, ResourceType resourceType);

	IDecoratorAddition GetDisplaDecoratorAddition(IDecorate decorate);

	IMoudleResultAddition GetMoudleResultAddition(IOutResultView resultView);

	IByte2ImageAddition GetByte2ImageAddition(IByte2ImageSource source);
}
