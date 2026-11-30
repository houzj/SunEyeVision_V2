namespace SunEyeVision.SourceContracts;

public interface ISaveImage
{
	void AddObjectListener(IVmModule target);

	void RemoveObjectListener(IVmModule target);
}
