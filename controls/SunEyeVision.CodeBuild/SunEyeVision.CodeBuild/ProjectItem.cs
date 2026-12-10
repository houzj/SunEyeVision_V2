using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace SunEyeVision.CodeBuild;

public abstract class ProjectItem
{
	private IProject project;

	private volatile FileName fileNameCache;

	private bool treatIncludeAsLiteral;

	private IProjectItemBackendStore buildItem;

	private string virtualInclude;

	private ItemType virtualItemType;

	private Dictionary<string, string> virtualMetadata = new Dictionary<string, string>();

	private bool disposed;

	[Browsable(false)]
	public IProject Project => project;

	[Browsable(false)]
	public bool TreatIncludeAsLiteral
	{
		get
		{
			return treatIncludeAsLiteral;
		}
		set
		{
			treatIncludeAsLiteral = value;
		}
	}

	private object SyncRoot
	{
		get
		{
			if (project != null)
			{
				return project.SyncRoot;
			}
			return virtualMetadata;
		}
	}

	[Browsable(false)]
	internal bool IsAddedToProject => buildItem != null;

	[Browsable(false)]
	public ItemType ItemType
	{
		get
		{
			lock (SyncRoot)
			{
				if (buildItem != null)
				{
					return buildItem.ItemType;
				}
				return virtualItemType;
			}
		}
		set
		{
			lock (SyncRoot)
			{
				if (buildItem != null)
				{
					buildItem.ItemType = value;
				}
				else
				{
					virtualItemType = value;
				}
			}
		}
	}

	[Browsable(false)]
	public string Include
	{
		get
		{
			lock (SyncRoot)
			{
				if (buildItem != null)
				{
					return buildItem.EvaluatedInclude;
				}
				return virtualInclude;
			}
		}
		set
		{
			lock (SyncRoot)
			{
				if (project is AbstractProject)
				{
					((AbstractProject)project).ClearFindFileCache();
				}
				if (buildItem != null)
				{
					buildItem.EvaluatedInclude = value;
				}
				else
				{
					virtualInclude = value ?? "";
				}
				fileNameCache = null;
			}
		}
	}

	[Browsable(false)]
	public IEnumerable<string> MetadataNames
	{
		get
		{
			lock (SyncRoot)
			{
				if (buildItem != null)
				{
					return buildItem.MetadataNames;
				}
				return virtualMetadata.Keys.ToArray();
			}
		}
	}

	[Browsable(false)]
	public virtual FileName FileName
	{
		get
		{
			return fileNameCache;
		}
		set
		{
		}
	}

	protected ProjectItem(IProject project, IProjectItemBackendStore buildItem)
	{
		if (project == null)
		{
			throw new ArgumentNullException("project");
		}
		this.project = project;
		this.buildItem = buildItem;
		treatIncludeAsLiteral = true;
	}

	protected ProjectItem(IProject project, ItemType itemType)
		: this(project, itemType, null)
	{
	}

	protected ProjectItem(IProject project, ItemType itemType, string include)
		: this(project, itemType, include, treatIncludeAsLiteral: true)
	{
	}

	protected ProjectItem(IProject project, ItemType itemType, string include, bool treatIncludeAsLiteral)
	{
		this.project = project;
		virtualItemType = itemType;
		virtualInclude = include ?? "";
		virtualMetadata = new Dictionary<string, string>();
		this.treatIncludeAsLiteral = treatIncludeAsLiteral;
	}

	public bool HasMetadata(string metadataName)
	{
		lock (SyncRoot)
		{
			if (buildItem != null)
			{
				return buildItem.HasMetadata(metadataName);
			}
			return virtualMetadata.ContainsKey(metadataName);
		}
	}

	public string GetMetadata(string metadataName)
	{
		lock (SyncRoot)
		{
			if (buildItem != null)
			{
				return buildItem.GetMetadata(metadataName) ?? "";
			}
			virtualMetadata.TryGetValue(metadataName, out var value);
			return value ?? "";
		}
	}

	public void SetEvaluatedMetadata(string metadataName, string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			RemoveMetadata(metadataName);
			return;
		}
		lock (SyncRoot)
		{
			if (buildItem != null)
			{
				buildItem.SetEvaluatedMetadata(metadataName, value);
			}
			else
			{
				virtualMetadata[metadataName] = MSBuildInternals.Escape(value);
			}
		}
	}

	public void SetMetadata(string metadataName, string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			RemoveMetadata(metadataName);
			return;
		}
		lock (SyncRoot)
		{
			if (buildItem != null)
			{
				buildItem.SetMetadata(metadataName, value);
			}
			else
			{
				virtualMetadata[metadataName] = value;
			}
		}
	}

	public void RemoveMetadata(string metadataName)
	{
		lock (SyncRoot)
		{
			if (buildItem != null)
			{
				buildItem.RemoveMetadata(metadataName);
			}
			else
			{
				virtualMetadata.Remove(metadataName);
			}
		}
	}

	public virtual void Dispose()
	{
		disposed = true;
	}
}
