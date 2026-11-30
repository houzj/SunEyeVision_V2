namespace SunEyeVision.SourceModel;

public interface ISaveImage
{
	void AddObjectListener(IVmModule target);

	void RemoveObjectListener(IVmModule target);
}
