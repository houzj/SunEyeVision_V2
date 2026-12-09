using System.Collections.Generic;
using System.Linq;
using Microsoft.Build.Evaluation;

namespace SunEyeVision.CodeBuild;

internal sealed class MSBuildItemWrapper : IProjectItemBackendStore
{
	private readonly MSBuildBasedProject project;

	private Microsoft.Build.Evaluation.ProjectItem item;

	public string EvaluatedInclude
	{
		get
		{
			return item.EvaluatedInclude;
		}
		set
		{
			item.UnevaluatedInclude = MSBuildInternals.Escape(value);
		}
	}

	public ItemType ItemType
	{
		get
		{
			return new ItemType(item.ItemType);
		}
		set
		{
			item.ItemType = value.ItemName;
		}
	}

	public IEnumerable<string> MetadataNames => item.DirectMetadata.Select((ProjectMetadata m) => m.Name).ToList();

	public MSBuildItemWrapper(MSBuildBasedProject project, Microsoft.Build.Evaluation.ProjectItem item)
	{
		this.project = project;
		this.item = item;
	}

	public string GetMetadata(string name)
	{
		return item.GetMetadata(name)?.UnevaluatedValue;
	}

	public bool HasMetadata(string name)
	{
		return item.HasMetadata(name);
	}

	public void RemoveMetadata(string name)
	{
		item.RemoveMetadata(name);
	}

	public void SetEvaluatedMetadata(string name, string value)
	{
		item.SetMetadataValue(name, MSBuildInternals.Escape(value));
	}

	public void SetMetadata(string name, string value)
	{
		item.SetMetadataValue(name, value);
	}
}
