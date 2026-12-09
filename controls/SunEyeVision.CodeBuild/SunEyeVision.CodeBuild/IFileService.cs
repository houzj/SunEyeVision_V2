namespace SunEyeVision.CodeBuild;

[SDService("SD.FileService")]
public interface IFileService
{
	bool SaveUsingTemporaryFile { get; set; }

	void FireFileCreated(string fileName, bool isDirectory);
}
