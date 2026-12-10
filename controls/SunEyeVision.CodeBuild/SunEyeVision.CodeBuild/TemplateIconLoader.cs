namespace SunEyeVision.CodeBuild;

public static class TemplateIconLoader
{
	public static IImage GetImage(string iconName)
	{
		IImage fileImage = GetFileImage(iconName);
		if (fileImage != null)
		{
			return fileImage;
		}
		return null;
	}

	private static IImage GetFileImage(string iconName)
	{
		if (FileIconService.IsFileImage(iconName))
		{
			return new FileImage(iconName);
		}
		return null;
	}
}
