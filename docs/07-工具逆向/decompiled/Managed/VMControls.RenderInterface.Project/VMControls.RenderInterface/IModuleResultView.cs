using System;

namespace VMControls.RenderInterface;

public interface IModuleResultView
{
	bool IsCanDrawROI { get; }

	event Action<object> ImageChangedEvent;

	void SetRoiVisible();

	void ImageChanged(string strDisplayImageName);
}
