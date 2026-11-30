using System;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.PresentationControls.Interface;

public interface IImageViewBoxAddition
{
	object Laser3DRender { get; }

	object Laser3DRegion { get; }

	event EventHandler<EventArgs> CallBackEvent;

	void InitRender();

	void DeInitRender();

	void SetPointCloudImage();

	void RenderShapes(object shapes);

	void OpenSettingWindow();

	void RenderByActive(object renderObject, IVmModule module, IVmIO io);

	Type GetPatType(string type);
}
