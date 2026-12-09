using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;
using System.IO;
using System.Linq;
using Microsoft.Build.Evaluation;
using SunEyeVision.CodeBuild.Define;

namespace SunEyeVision.CodeBuild;

internal class Solution : SolutionFolder, ISolution, ISolutionFolder, ISolutionItem, IConfigurable, IDisposable
{
	private sealed class ProjectModelCollection : SimpleModelCollection<IProject>
	{
		private Solution solution;

		public ProjectModelCollection(Solution solution)
		{
			this.solution = solution;
		}

		protected override void OnCollectionChanged(IReadOnlyCollection<IProject> removedItems, IReadOnlyCollection<IProject> addedItems)
		{
		}
	}

	private class FormatterSettingsEditor : UITypeEditor
	{
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.Modal;
		}
	}

	private FileName fileName;

	private FileName sdSettingsFileName;

	private DirectoryName directory;

	private readonly IProjectChangeWatcher changeWatcher;

	private readonly IFileService fileService;

	internal Version currVSVersion;

	internal Version minVSVersion;

	private static readonly Version DefaultVSVersion = new Version(12, 0, 20827, 3);

	private static readonly Version DefaultMinVSVersion = new Version(10, 0, 40219, 1);

	private IProject startupProject;

	private readonly IMutableModelCollection<IProject> projects;

	private readonly IMutableModelCollection<SolutionSection> globalSections;

	private Properties preferences = new Properties();

	private Properties sdSettings = new Properties();

	private readonly ProjectCollection msBuildProjectCollection = new ProjectCollection();

	private ConfigurationAndPlatform activeConfiguration = new ConfigurationAndPlatform("Debug", "AnyCPU");

	private bool isDirty;

	internal bool IsLoaded => SD.ProjectService.CurrentSolution == this;

	public FileName FileName
	{
		get
		{
			return fileName;
		}
		private set
		{
			if (fileName != value)
			{
				fileName = value;
				directory = value.GetParentDirectory();
				UpdateMSBuildProperties();
				FileNameChanged(this, EventArgs.Empty);
			}
		}
	}

	public DirectoryName Directory => directory;

	public override string Name
	{
		get
		{
			return base.Name;
		}
		set
		{
			FileName fileName = directory.CombineFile(value + ".sln");
			base.Name = value;
			FileName = fileName;
		}
	}

	public IModelCollection<IProject> Projects => projects;

	[Browsable(false)]
	public IEnumerable<ISolutionItem> AllItems => Items.Flatten((ISolutionItem i) => (!(i is ISolutionFolder)) ? null : ((ISolutionFolder)i).Items);

	public IMutableModelCollection<SolutionSection> GlobalSections => globalSections;

	[Browsable(false)]
	public Properties Preferences => preferences;

	[Browsable(false)]
	public Properties SDSettings => sdSettings;

	[Browsable(false)]
	public ProjectCollection MSBuildProjectCollection => msBuildProjectCollection;

	public bool IsReadOnly
	{
		get
		{
			try
			{
				FileAttributes attributes = File.GetAttributes(fileName);
				return (FileAttributes.ReadOnly & attributes) == FileAttributes.ReadOnly;
			}
			catch (FileNotFoundException)
			{
				return false;
			}
			catch (DirectoryNotFoundException)
			{
				return true;
			}
		}
	}

	public ConfigurationAndPlatform ActiveConfiguration
	{
		get
		{
			return activeConfiguration;
		}
		set
		{
			if (value.Configuration == null || value.Platform == null)
			{
				throw new ArgumentNullException();
			}
			if (activeConfiguration != value)
			{
				activeConfiguration = value;
				ActiveConfigurationChanged(this, EventArgs.Empty);
			}
		}
	}

	[Browsable(false)]
	public IConfigurationOrPlatformNameCollection ConfigurationNames { get; private set; }

	[Browsable(false)]
	public IConfigurationOrPlatformNameCollection PlatformNames { get; private set; }

	[Browsable(false)]
	public bool IsDirty
	{
		get
		{
			return isDirty;
		}
		set
		{
			if (isDirty != value)
			{
				isDirty = value;
				if (IsDirtyChanged != null)
				{
					IsDirtyChanged(this, EventArgs.Empty);
				}
			}
		}
	}

	[Editor(typeof(FormatterSettingsEditor), typeof(UITypeEditor))]
	public object FormatterSettings => null;

	public Version VSVersion => currVSVersion;

	public Version MinVSVersion => minVSVersion;

	public event EventHandler FileNameChanged = delegate
	{
	};

	public event EventHandler StartupProjectChanged = delegate
	{
	};

	public event EventHandler PreferencesSaving = delegate
	{
	};

	public event EventHandler ActiveConfigurationChanged = delegate
	{
	};

	public event EventHandler IsDirtyChanged;

	public Solution(FileName fileName, IProjectChangeWatcher changeWatcher, IFileService fileService)
	{
		this.changeWatcher = changeWatcher;
		this.fileService = fileService;
		ConfigurationNames = new SolutionConfigurationOrPlatformNameCollection(this, isPlatform: false);
		PlatformNames = new SolutionConfigurationOrPlatformNameCollection(this, isPlatform: true);
		projects = new SynchronizedModelCollection<IProject>(new ProjectModelCollection(this));
		FileName = fileName;
		sdSettingsFileName = new FileName(string.Concat(fileName, ".sdsettings"));
		base.Name = fileName.GetFileNameWithoutExtension();
		globalSections = new SynchronizedModelCollection<SolutionSection>(new NullSafeSimpleModelCollection<SolutionSection>());
		globalSections.CollectionChanged += OnSolutionSectionCollectionChanged;
	}

	public void Dispose()
	{
	}

	internal IDisposable ReportBatch()
	{
		return projects.BatchUpdate();
	}

	internal void ReportRemovedItem(ISolutionItem oldItem)
	{
	}

	internal void ReportAddedItem(ISolutionItem newItem)
	{
		if (newItem is ISolutionFolder)
		{
			foreach (ISolutionItem item in ((ISolutionFolder)newItem).Items)
			{
				ReportAddedItem(item);
			}
			return;
		}
		if (newItem is IProject)
		{
			projects.Add((IProject)newItem);
		}
	}

	private void OnSolutionSectionCollectionChanged(IReadOnlyCollection<SolutionSection> oldItems, IReadOnlyCollection<SolutionSection> newItems)
	{
		IsDirty = true;
		foreach (SolutionSection oldItem in oldItems)
		{
			oldItem.Changed -= OnSolutionSectionChanged;
		}
		foreach (SolutionSection newItem in newItems)
		{
			newItem.Changed += OnSolutionSectionChanged;
		}
	}

	private void OnSolutionSectionChanged(object sender, EventArgs e)
	{
		IsDirty = true;
	}

	public ISolutionItem GetItemByGuid(Guid guid)
	{
		return AllItems.FirstOrDefault((ISolutionItem i) => i.IdGuid == guid);
	}

	private string GetPreferencesKey()
	{
		return "solution:" + fileName.ToString().ToUpperInvariant();
	}

	internal void LoadPreferences()
	{
		CreateDefaultConfigurationsIfMissing();
		ActiveConfiguration = ConfigurationAndPlatform.FromKey(preferences.Get("ActiveConfiguration", "Debug|Any CPU"));
		ValidateConfiguration();
	}

	public void Save()
	{
		try
		{
			using SolutionWriter solutionWriter = new SolutionWriter(fileName);
			SolutionFormatVersion version = ComputeSolutionVersion();
			solutionWriter.WriteFormatHeader(version);
			solutionWriter.WriteSolutionVersionProperties(version, currVSVersion ?? DefaultVSVersion, minVSVersion ?? DefaultMinVSVersion);
			solutionWriter.WriteSolutionItems(this);
			solutionWriter.WriteGlobalSections(this);
		}
		catch (IOException)
		{
		}
		catch (UnauthorizedAccessException)
		{
			FileAttributes attributes = File.GetAttributes(fileName);
			_ = FileAttributes.ReadOnly & attributes;
			_ = 1;
		}
	}

	private SolutionFormatVersion ComputeSolutionVersion()
	{
		SolutionFormatVersion solutionFormatVersion = SolutionFormatVersion.VS2005;
		foreach (IProject project in Projects)
		{
			if (project.MinimumSolutionVersion > solutionFormatVersion)
			{
				solutionFormatVersion = project.MinimumSolutionVersion;
			}
		}
		if ((minVSVersion != null || currVSVersion != null) && solutionFormatVersion < SolutionFormatVersion.VS2012)
		{
			solutionFormatVersion = SolutionFormatVersion.VS2012;
		}
		return solutionFormatVersion;
	}

	private void UpdateMSBuildProperties()
	{
	}

	private void CreateDefaultConfigurationsIfMissing()
	{
		if (ConfigurationNames.Count == 0)
		{
			ConfigurationNames.Add("Debug");
			ConfigurationNames.Add("Release");
		}
		if (PlatformNames.Count == 0)
		{
			PlatformNames.Add("Any CPU");
		}
	}

	private void ValidateConfiguration()
	{
		string text = ActiveConfiguration.Configuration;
		string text2 = ActiveConfiguration.Platform;
		if (!ConfigurationNames.Contains(text))
		{
			text = ConfigurationNames.First();
		}
		if (!PlatformNames.Contains(text2))
		{
			text2 = PlatformNames.First();
		}
		ActiveConfiguration = new ConfigurationAndPlatform(text, text2);
	}

	public override string ToString()
	{
		return "[Solution " + (string)fileName + " with " + projects.Count + " projects]";
	}
}
