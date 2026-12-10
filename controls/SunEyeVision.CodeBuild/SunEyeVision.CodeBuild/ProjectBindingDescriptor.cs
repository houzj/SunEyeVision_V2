using System;

namespace SunEyeVision.CodeBuild;

public class ProjectBindingDescriptor
{
	private readonly string language;

	private readonly Guid typeGuid;

	private readonly string projectFileExtension;

	private readonly string[] codeFileExtensions;

	private IProjectBinding binding;

	public IProjectBinding Binding
	{
		get
		{
			if (binding != null)
			{
				return binding;
			}
			return null;
		}
	}

	public string ProjectFileExtension => projectFileExtension;

	public Guid TypeGuid => typeGuid;

	public ProjectBindingDescriptor(IProjectBinding binding, string language, string projectFileExtension, Guid typeGuid, string[] codeFileExtensions)
	{
		if (binding == null)
		{
			throw new ArgumentNullException("binding");
		}
		if (language == null)
		{
			throw new ArgumentNullException("language");
		}
		if (projectFileExtension == null)
		{
			throw new ArgumentNullException("projectFileExtension");
		}
		if (codeFileExtensions == null)
		{
			throw new ArgumentNullException("codeFileExtensions");
		}
		this.binding = binding;
		this.projectFileExtension = projectFileExtension;
		this.typeGuid = typeGuid;
		this.language = language;
		this.codeFileExtensions = codeFileExtensions;
	}
}
