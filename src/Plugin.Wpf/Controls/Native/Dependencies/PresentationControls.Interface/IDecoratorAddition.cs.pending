using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.PresentationControls.Interface;

public interface IDecoratorAddition
{
	bool Range2ProfileEnable { get; set; }

	bool splotVis { get; set; }

	int rangeImageHeight { get; set; }

	ObservableCollection<object> ProfilePointList { get; }

	bool IsCanDrawROIOut(IVmIO outIo, IVmModule module, List<string> ImageInputs, out bool returnVal);

	void DeInit();

	void RecoverTempImageDataSource();

	void SetTempImageDataSource(object image);

	object GetSelectTargetObject();

	IVmModule GetSelectTargetModule();

	void Set3DSelectedImage();
}
