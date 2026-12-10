using System;

namespace SunEyeVision.CodeBuild;

public class ProjectInformation
{
	public ISolution Solution { get; private set; }

	public FileName FileName { get; private set; }

	public ConfigurationMapping ConfigurationMapping { get; set; }

	public ConfigurationAndPlatform ActiveProjectConfiguration { get; set; }

	public string ProjectName { get; set; }

	public Guid IdGuid { get; set; }

	public Guid TypeGuid { get; set; }

	public bool InitializeTypeSystem { get; set; }

	public ProjectInformation(ISolution solution, FileName fileName)
	{
		if (fileName == null)
		{
			throw new ArgumentNullException("fileName");
		}
		Solution = solution;
		FileName = fileName;
		ConfigurationMapping = new ConfigurationMapping();
		ActiveProjectConfiguration = new ConfigurationAndPlatform("Debug", "AnyCPU");
		InitializeTypeSystem = true;
	}
}
