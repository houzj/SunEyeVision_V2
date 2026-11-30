namespace SunEyeVision.SourceModel;

public interface IDisposeTempFile
{
	string TempPath { get; set; }

	void DeleteFile(object data);
}
