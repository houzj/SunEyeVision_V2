using System.Windows.Input;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.PresentationControls.Interface;

public interface IImageViewAddition
{
	IImageViewBoxAddition InnerImageViewAddition { get; set; }

	IImageViewBoxWAddition InnerImageViewWAddition { get; set; }

	object ROIViewOut { get; }

	object InputElementOut { get; }

	ICommand MouseWheelCommand { get; }

	bool DoImageSourceChangedOut(out bool returnValue);

	void ImageSourceChangedOut();

	bool ShrinkOut();

	bool InitOut();

	bool EnlargeOut();

	void ROIListChangedOut(object eventArgs);
}
