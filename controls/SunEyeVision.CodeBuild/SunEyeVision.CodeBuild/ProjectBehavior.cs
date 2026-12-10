using System;
using System.Collections.Generic;
using System.Linq;

namespace SunEyeVision.CodeBuild;

public abstract class ProjectBehavior
{
	private ProjectBehavior next;

	protected IProject Project { get; private set; }

	public virtual TargetFramework CurrentTargetFramework
	{
		get
		{
			if (next != null)
			{
				return next.CurrentTargetFramework;
			}
			throw new InvalidOperationException();
		}
	}

	public ProjectBehavior()
	{
	}

	protected ProjectBehavior(IProject project, ProjectBehavior next = null)
	{
		Project = project;
		this.next = next;
	}

	internal void SetNext(ProjectBehavior next)
	{
		if (next == null)
		{
			throw new ArgumentNullException("next");
		}
		this.next = next;
	}

	public virtual ItemType GetDefaultItemType(string fileName)
	{
		if (next != null)
		{
			return next.GetDefaultItemType(fileName);
		}
		return default;
	}

	public virtual ProjectItem CreateProjectItem(IProjectItemBackendStore item)
	{
		if (next != null)
		{
			return next.CreateProjectItem(item);
		}
		return null;
	}

	public virtual void ProjectCreationComplete()
	{
		if (next != null)
		{
			next.ProjectCreationComplete();
		}
	}

	public virtual IEnumerable<TargetFramework> GetAvailableTargetFrameworks()
	{
		if (next != null)
		{
			return next.GetAvailableTargetFrameworks();
		}
		return Enumerable.Empty<TargetFramework>();
	}
}
