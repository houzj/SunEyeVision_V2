using VM.CodeBuild.Workbench;

namespace VM.CodeBuild;

public static class FileService
{
	private static VM.CodeBuild.Workbench.FileService fileService = new VM.CodeBuild.Workbench.FileService();

	public static void FireFileCreated(string fileName, bool isDirectory)
	{
		fileService.FireFileCreated(fileName, isDirectory);
	}
}
