namespace SunEyeVision.Controls.BaseInterface;

public interface ISevException
{
	int errorCode { get; }

	string Message { get; }
}
