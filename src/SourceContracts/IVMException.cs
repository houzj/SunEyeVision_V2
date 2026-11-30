namespace SunEyeVision.SourceContracts;

public interface IVMException
{
	int errorCode { get; }

	string Message { get; }
}
