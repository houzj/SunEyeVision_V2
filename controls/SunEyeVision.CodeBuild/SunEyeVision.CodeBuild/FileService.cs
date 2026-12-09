using SunEyeVision.CodeBuild.Workbench;

namespace SunEyeVision.CodeBuild;

public static class FileService
{
	private static SunEyeVision.CodeBuild.Workbench.FileService fileService = new SunEyeVision.CodeBuild.Workbench.FileService();

	public static void FireFileCreated(string fileName, bool isDirectory)
	{
		fileService.FireFileCreated(fileName, isDirectory);
	}
}
