namespace SunEyeVision.SourceContracts;

public interface IIndexData
{
	string ParamKey { get; }

	bool IsLoad { get; set; }

	byte[] ParamValue { get; }
}
