namespace SunEyeVision.SourceModel;

public interface IDynamicCameraProperty
{
	bool IsTriggerChanged { get; set; }

	bool IsNotifyRefreshParam { get; set; }
}
