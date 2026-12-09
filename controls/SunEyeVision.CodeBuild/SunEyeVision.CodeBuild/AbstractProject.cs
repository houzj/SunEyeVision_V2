using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace SunEyeVision.CodeBuild;

public class AbstractProject : IProject, ISolutionItem
{
	private sealed class ReadOnlyConfigurationOrPlatformNameCollection : ImmutableModelCollection<string>, IConfigurationOrPlatformNameCollection, IModelCollection<string>, IReadOnlyCollection<string>, IEnumerable<string>, IEnumerable
	{
		public ReadOnlyConfigurationOrPlatformNameCollection(IEnumerable<string> items)
			: base(items)
		{
		}

		public string ValidateName(string name)
		{
			if (!Contains(name))
			{
				return null;
			}
			return name;
		}

		public void Add(string newName, string copyFrom)
		{
			throw new NotSupportedException();
		}

		public void Remove(string name)
		{
			throw new NotSupportedException();
		}

		public void Rename(string oldName, string newName)
		{
			throw new NotSupportedException();
		}
	}

	private readonly ISolution parentSolution;

	private readonly ConfigurationMapping configurationMapping;

	private volatile FileName fileName;

	private volatile DirectoryName directoryName;

	private ConfigurationAndPlatform activeConfiguration = new ConfigurationAndPlatform("Debug", "AnyCPU");

	protected ProjectBehavior projectBehavior;

	private Dictionary<string, FileProjectItem> findFileCache;

	private Guid idGuid;

	private SimpleModelCollection<SolutionSection> projectSections = new NullSafeSimpleModelCollection<SolutionSection>();

	private readonly object syncRoot = new object();

	[ReadOnly(true)]
	public FileName FileName
	{
		get
		{
			return fileName;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			fileName = value;
			directoryName = value.GetParentDirectory();
		}
	}

	[ReadOnly(true)]
	public ConfigurationAndPlatform ActiveConfiguration
	{
		get
		{
			return activeConfiguration;
		}
		set
		{
			SD.MainThread.VerifyAccess();
			if (value.Configuration == null || value.Platform == null)
			{
				throw new ArgumentNullException();
			}
			if (activeConfiguration != value)
			{
				activeConfiguration = value;
				OnActiveConfigurationChanged(EventArgs.Empty);
			}
		}
	}

	[Browsable(false)]
	public string Name { get; set; }

	[Browsable(false)]
	public DirectoryName Directory => directoryName;

	[Browsable(false)]
	public Guid TypeGuid { get; private set; }

	[Browsable(false)]
	public virtual Guid IdGuid
	{
		get
		{
			return idGuid;
		}
		set
		{
			idGuid = value;
		}
	}

	public virtual IConfigurationOrPlatformNameCollection ConfigurationNames => new ReadOnlyConfigurationOrPlatformNameCollection(new string[2] { "Debug", "Release" });

	public virtual IConfigurationOrPlatformNameCollection PlatformNames => new ReadOnlyConfigurationOrPlatformNameCollection(new string[1] { "AnyCPU" });

	public bool IsReadOnly
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public FileName OutputAssemblyFullPath
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public string Language
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public virtual IMutableModelCollection<ProjectItem> Items => new ImmutableModelCollectionImplementsMutableInterface<ProjectItem>(Enumerable.Empty<ProjectItem>());

	[Browsable(false)]
	public virtual IReadOnlyCollection<ItemType> AvailableFileItemTypes => ItemType.DefaultFileItems;

	public ConfigurationMapping ConfigurationMapping => configurationMapping;

	[Browsable(false)]
	public IMutableModelCollection<SolutionSection> ProjectSections => projectSections;

	[Browsable(false)]
	public virtual SolutionFormatVersion MinimumSolutionVersion => SolutionFormatVersion.VS2005;

	[Browsable(false)]
	public ISolutionFolder ParentFolder { get; set; }

	[Browsable(false)]
	public ISolution ParentSolution => parentSolution;

	public object SyncRoot => syncRoot;

	public event EventHandler ActiveConfigurationChanged;

	protected AbstractProject(ProjectInformation information)
	{
		if (information == null)
		{
			throw new ArgumentNullException("information");
		}
		parentSolution = information.Solution;
		activeConfiguration = information.ActiveProjectConfiguration;
		configurationMapping = information.ConfigurationMapping ?? new ConfigurationMapping();
		Name = information.ProjectName;
		FileName = information.FileName;
		idGuid = ((information.IdGuid != Guid.Empty) ? information.IdGuid : Guid.NewGuid());
		TypeGuid = information.TypeGuid;
	}

	protected virtual void OnActiveConfigurationChanged(EventArgs e)
	{
		if (ActiveConfigurationChanged != null)
		{
			ActiveConfigurationChanged(this, e);
		}
	}

	public virtual ProjectItem CreateProjectItem(IProjectItemBackendStore item)
	{
		return GetOrCreateBehavior().CreateProjectItem(item);
	}

	protected virtual ProjectBehavior CreateDefaultBehavior()
	{
		return new DefaultProjectBehavior(this);
	}

	protected virtual ProjectBehavior GetOrCreateBehavior()
	{
		lock (SyncRoot)
		{
			if (projectBehavior == null)
			{
				projectBehavior = ProjectBehaviorService.LoadBehaviorsForProject(this, CreateDefaultBehavior());
			}
			return projectBehavior;
		}
	}

	protected internal void ClearFindFileCache()
	{
		lock (SyncRoot)
		{
			findFileCache = null;
		}
	}

	public virtual ItemType GetDefaultItemType(string fileName)
	{
		return GetOrCreateBehavior().GetDefaultItemType(fileName);
	}

	protected virtual void InvalidateBehavior()
	{
		lock (SyncRoot)
		{
			projectBehavior = null;
		}
	}

	public virtual IEnumerable<ProjectItem> GetItemsOfType(ItemType itemType)
	{
		foreach (ProjectItem item in Items)
		{
			if (item.ItemType == itemType)
			{
				yield return item;
			}
		}
	}

	public bool IsFileInProject(FileName fileName)
	{
		return FindFile(fileName) != null;
	}

	public void ProjectCreationComplete()
	{
		GetOrCreateBehavior().ProjectCreationComplete();
	}

	public void Save()
	{
		Save(FileName);
	}

	public virtual void Save(string fileName)
	{
	}

	public FileProjectItem FindFile(FileName fileName)
	{
		lock (SyncRoot)
		{
			if (findFileCache == null)
			{
				findFileCache = new Dictionary<string, FileProjectItem>(StringComparer.OrdinalIgnoreCase);
				foreach (ProjectItem item in Items)
				{
					if (item is FileProjectItem value && item.FileName != null)
					{
						findFileCache[item.FileName] = value;
					}
				}
			}
			findFileCache.TryGetValue(fileName, out var value2);
			return value2;
		}
	}
}
