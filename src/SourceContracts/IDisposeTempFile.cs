namespace SunEyeVision.SourceContracts;

public interface IDisposeTempFile
{
	string TempPath { get; set; }

	void DeleteFile(object data);
}
