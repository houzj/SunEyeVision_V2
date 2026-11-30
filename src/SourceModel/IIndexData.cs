namespace SunEyeVision.SourceModel;

public interface IIndexData
{
	string ParamKey { get; }

	bool IsLoad { get; set; }

	byte[] ParamValue { get; }
}
