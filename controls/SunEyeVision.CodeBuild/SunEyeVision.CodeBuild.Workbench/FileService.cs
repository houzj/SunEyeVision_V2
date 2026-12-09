namespace SunEyeVision.CodeBuild.Workbench;

internal sealed class FileService : IFileService
{
	public bool SaveUsingTemporaryFile
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	public void FireFileCreated(string fileName, bool isDirectory)
	{
	}
}
