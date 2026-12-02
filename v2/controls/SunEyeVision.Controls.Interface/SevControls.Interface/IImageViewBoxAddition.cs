using System;

namespace SunEyeVision.Controls.Interface;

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

	void RenderByActive(object renderObject, ISevModule module, ISevIO io);

	Type GetPatType(string type);
}
