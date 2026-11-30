namespace VMControls.BaseInterface;

public interface IVMException
{
	int errorCode { get; }

	string Message { get; }
}
