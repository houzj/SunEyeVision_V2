namespace SunEyeVision.SourceModel;

public interface IVMException
{
	int errorCode { get; }

	string Message { get; }
}
