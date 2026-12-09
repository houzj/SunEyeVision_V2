using System;
using System.IO;

namespace SunEyeVision.CodeBuild;

public sealed class ComReferenceProjectItem : ReferenceProjectItem
{
	public override FileName FileName
	{
		get
		{
			try
			{
				if (Project != null && Project.OutputAssemblyFullPath != null)
				{
					DirectoryName directoryName = Project.OutputAssemblyFullPath.GetParentDirectory();
					FileName fileName = directoryName.CombineFile("Interop." + Include + ".dll");
					if (File.Exists(fileName))
					{
						return fileName;
					}
					fileName = GetActiveXInteropFileName(directoryName, Include);
					if (File.Exists(fileName))
					{
						return fileName;
					}
					if (Project is CompilableProject)
					{
						directoryName = (Project as CompilableProject).IntermediateOutputFullPath;
						fileName = directoryName?.CombineFile("Interop." + Include + ".dll");
						if (File.Exists(fileName))
						{
							return fileName;
						}
					}
					fileName = GetActiveXInteropFileName(directoryName, Include);
					if (File.Exists(fileName))
					{
						return fileName;
					}
				}
			}
			catch (Exception)
			{
			}
			return FileName.Create(Include);
		}
		set
		{
		}
	}

	internal ComReferenceProjectItem(IProject project, IProjectItemBackendStore buildItem)
		: base(project, buildItem)
	{
		DefaultCopyLocalValue = true;
	}

	private static FileName GetActiveXInteropFileName(DirectoryName outputFolder, string include)
	{
		if (include.StartsWith("ax", StringComparison.OrdinalIgnoreCase))
		{
			return outputFolder?.CombineFile("AxInterop." + include.Substring(2) + ".dll");
		}
		return null;
	}
}
