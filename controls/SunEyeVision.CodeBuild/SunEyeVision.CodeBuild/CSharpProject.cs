using SunEyeVision.CodeBuild.Define;

namespace SunEyeVision.CodeBuild;

public class CSharpProject : CompilableProject
{
	private Properties globalPreferences;

	public const string DefaultTargetsFile = "$(MSBuildToolsPath)\\Microsoft.CSharp.targets";

	private void Init()
	{
		globalPreferences = new Properties();
		reparseReferencesSensitiveProperties.Add("TargetFrameworkVersion");
		reparseCodeSensitiveProperties.Add("DefineConstants");
		reparseCodeSensitiveProperties.Add("AllowUnsafeBlocks");
		reparseCodeSensitiveProperties.Add("CheckForOverflowUnderflow");
	}

	public CSharpProject(ProjectCreateInformation info)
		: base(info)
	{
		Init();
		AddImport("$(MSBuildToolsPath)\\Microsoft.CSharp.targets", null);
		SetProperty("Debug", null, "CheckForOverflowUnderflow", "True", PropertyStorageLocations.ConfigurationSpecific, treatPropertyValueAsLiteral: true);
		SetProperty("Release", null, "CheckForOverflowUnderflow", "False", PropertyStorageLocations.ConfigurationSpecific, treatPropertyValueAsLiteral: true);
		SetProperty("Debug", null, "DefineConstants", "DEBUG;TRACE", PropertyStorageLocations.ConfigurationSpecific, treatPropertyValueAsLiteral: false);
		SetProperty("Release", null, "DefineConstants", "TRACE", PropertyStorageLocations.ConfigurationSpecific, treatPropertyValueAsLiteral: false);
	}

	public override void Save(string fileName)
	{
		if (globalPreferences != null && globalPreferences.IsDirty)
		{
			globalPreferences.Save(new FileName(fileName + ".sdsettings"));
			globalPreferences.IsDirty = false;
		}
		base.Save(fileName);
	}
}
