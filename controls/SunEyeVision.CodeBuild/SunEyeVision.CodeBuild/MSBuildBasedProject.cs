using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading;
using Microsoft.Build.Construction;
using Microsoft.Build.Evaluation;
using Microsoft.Build.Execution;

namespace SunEyeVision.CodeBuild;

public class MSBuildBasedProject : AbstractProject
{
	private sealed class ConfiguredProject : IDisposable
	{
		private readonly MSBuildBasedProject p;

		private readonly bool unloadProjectOnDispose;

		public readonly Project Project;

		internal ConfiguredProject(MSBuildBasedProject parent, Project project, bool unloadProjectOnDispose)
		{
			p = parent;
			Project = project;
			this.unloadProjectOnDispose = unloadProjectOnDispose;
		}

		public ProjectProperty GetNonImportedProperty(string name, out bool wasHiddenByImportedProperty)
		{
			wasHiddenByImportedProperty = false;
			ProjectProperty property = Project.GetProperty(name);
			if (property != null && property.Xml != null)
			{
				if (property.Xml.ContainingProject == p.projectFile || property.Xml.ContainingProject == p.userProjectFile)
				{
					return property;
				}
				wasHiddenByImportedProperty = true;
			}
			return null;
		}

		public PropertyStorageLocations GetLocation(ProjectProperty prop)
		{
			PropertyStorageLocations propertyStorageLocations = MSBuildInternals.GetLocationFromCondition(prop.Xml);
			if (prop.Xml.ContainingProject == p.userProjectFile)
			{
				propertyStorageLocations |= PropertyStorageLocations.UserFile;
			}
			return propertyStorageLocations;
		}

		public void Dispose()
		{
			try
			{
				if (unloadProjectOnDispose)
				{
					MSBuildInternals.UnloadProject(p.MSBuildProjectCollection, Project);
				}
			}
			finally
			{
				Monitor.Exit(p.SyncRoot);
			}
		}
	}

	private enum PropertyPosition
	{
		UseExistingOrCreateAfterLastPropertyGroup,
		UseExistingOrCreateAfterLastImport
	}

	private class ProjectItemCollection : IMutableModelCollection<ProjectItem>, IModelCollection<ProjectItem>, IReadOnlyCollection<ProjectItem>, IEnumerable<ProjectItem>, IEnumerable, ICollection<ProjectItem>
	{
		private readonly MSBuildBasedProject project;

		public int Count => CreateSnapshot().Count;

		bool ICollection<ProjectItem>.IsReadOnly => false;

		public event ModelCollectionChangedEventHandler<ProjectItem> CollectionChanged = delegate
		{
		};

		public ProjectItemCollection(MSBuildBasedProject project)
		{
			this.project = project;
		}

		public IReadOnlyCollection<ProjectItem> CreateSnapshot()
		{
			IReadOnlyCollection<ProjectItem> readOnlyCollection = project.itemsReadOnly;
			if (readOnlyCollection == null)
			{
				lock (project.SyncRoot)
				{
					readOnlyCollection = (project.itemsReadOnly = project.items.ToArray());
				}
			}
			return readOnlyCollection;
		}

		void IMutableModelCollection<ProjectItem>.AddRange(IEnumerable<ProjectItem> items)
		{
			List<ProjectItem> list = items.ToList();
			lock (project.SyncRoot)
			{
				foreach (ProjectItem item in list)
				{
					project.AddProjectItem(item);
				}
			}
			CollectionChanged(EmptyList<ProjectItem>.Instance, list);
		}

		int IMutableModelCollection<ProjectItem>.RemoveAll(Predicate<ProjectItem> predicate)
		{
			List<ProjectItem> list = new List<ProjectItem>();
			foreach (ProjectItem item in CreateSnapshot())
			{
				if (predicate(item) && project.RemoveProjectItem(item))
				{
					list.Add(item);
				}
			}
			CollectionChanged(list, EmptyList<ProjectItem>.Instance);
			return list.Count;
		}

		IDisposable IMutableModelCollection<ProjectItem>.BatchUpdate()
		{
			return null;
		}

		IEnumerator<ProjectItem> IEnumerable<ProjectItem>.GetEnumerator()
		{
			return CreateSnapshot().GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return CreateSnapshot().GetEnumerator();
		}

		void ICollection<ProjectItem>.Add(ProjectItem item)
		{
			project.AddProjectItem(item);
			CollectionChanged(EmptyList<ProjectItem>.Instance, new ProjectItem[1] { item });
		}

		void ICollection<ProjectItem>.Clear()
		{
			throw new NotImplementedException();
		}

		bool ICollection<ProjectItem>.Contains(ProjectItem item)
		{
			return CreateSnapshot().Contains(item);
		}

		void ICollection<ProjectItem>.CopyTo(ProjectItem[] array, int arrayIndex)
		{
			foreach (ProjectItem item in CreateSnapshot())
			{
				array[arrayIndex++] = item;
			}
		}

		bool ICollection<ProjectItem>.Remove(ProjectItem item)
		{
			if (project.RemoveProjectItem(item))
			{
				CollectionChanged(new ProjectItem[1] { item }, EmptyList<ProjectItem>.Instance);
				return true;
			}
			return false;
		}
	}

	private ProjectRootElement projectFile;

	private ProjectRootElement userProjectFile;

	protected readonly ISet<string> saveAfterImportsProperties = new SortedSet<string>(MSBuildInternals.PropertyNameComparer) { "PostBuildEvent", "PreBuildEvent" };

	public const string ProjectGuidPropertyName = "ProjectGuid";

	private Project currentlyOpenProject;

	private readonly List<ProjectItem> items = new List<ProjectItem>();

	private volatile IReadOnlyCollection<ProjectItem> itemsReadOnly;

	private readonly ProjectItemCollection itemsCollection;

	private volatile IReadOnlyCollection<ItemType> availableFileItemTypes = ItemType.DefaultFileItems;

	protected bool isLoading = true;

	private readonly MSBuildConfigurationOrPlatformNameCollection configurationNames;

	private readonly MSBuildConfigurationOrPlatformNameCollection platformNames;

	internal ProjectCollection MSBuildProjectCollection => new ProjectCollection();

	[Browsable(false)]
	public ProjectRootElement MSBuildProjectFile
	{
		get
		{
			if (projectFile == null)
			{
				throw new ObjectDisposedException("MSBuildBasedProject");
			}
			return projectFile;
		}
	}

	[Browsable(false)]
	public ProjectRootElement MSBuildUserProjectFile
	{
		get
		{
			if (projectFile == null)
			{
				throw new ObjectDisposedException("MSBuildBasedProject");
			}
			return userProjectFile;
		}
	}

	public override Guid IdGuid
	{
		get
		{
			return base.IdGuid;
		}
		set
		{
			if (base.IdGuid != value)
			{
				base.IdGuid = value;
				SetPropertyInternal(null, null, "ProjectGuid", value.ToString("B").ToUpperInvariant(), PropertyStorageLocations.Base, treatPropertyValueAsLiteral: true);
			}
		}
	}

	public string ToolsVersion
	{
		get
		{
			return projectFile.ToolsVersion;
		}
		protected internal set
		{
			PerformUpdateOnProjectFile(() =>
			{
				projectFile.ToolsVersion = value;
				userProjectFile.ToolsVersion = value;
			});
		}
	}

	public override IMutableModelCollection<ProjectItem> Items => itemsCollection;

	public override IReadOnlyCollection<ItemType> AvailableFileItemTypes => availableFileItemTypes;

	public override IConfigurationOrPlatformNameCollection ConfigurationNames => configurationNames;

	public override IConfigurationOrPlatformNameCollection PlatformNames => platformNames;

	public event EventHandler<ProjectPropertyChangedEventArgs> PropertyChanged;

	public void PerformUpdateOnProjectFile(Action action)
	{
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		lock (SyncRoot)
		{
			UnloadCurrentlyOpenProject();
			action();
			CreateItemsListFromMSBuild();
		}
	}

	public MSBuildBasedProject(ProjectCreateInformation information)
		: base(information)
	{
		itemsCollection = new ProjectItemCollection(this);
		configurationNames = new MSBuildConfigurationOrPlatformNameCollection(this, isPlatform: false);
		platformNames = new MSBuildConfigurationOrPlatformNameCollection(this, isPlatform: true);
		projectFile = ProjectRootElement.Create(MSBuildProjectCollection);
		userProjectFile = ProjectRootElement.Create(MSBuildProjectCollection);
		projectFile.FullPath = information.FileName;
		projectFile.ToolsVersion = "4.0";
		projectFile.DefaultTargets = "Build";
		userProjectFile.FullPath = string.Concat(information.FileName, ".user");
		projectFile.AddProperty("ProjectGuid", IdGuid.ToString("B").ToUpperInvariant());
		projectFile.AddProperty("ProjectTypeGuids", TypeGuid.ToString("B").ToUpperInvariant());
		AddGuardedProperty("Configuration", information.ActiveProjectConfiguration.Configuration);
		AddGuardedProperty("Platform", information.ActiveProjectConfiguration.Platform);
		string platform = information.ActiveProjectConfiguration.Platform;
		if (ConfigurationAndPlatform.ConfigurationNameComparer.Equals(platform, "x86"))
		{
			SetProperty(null, platform, "PlatformTarget", "x86", PropertyStorageLocations.PlatformSpecific, treatPropertyValueAsLiteral: false);
		}
		else if (ConfigurationAndPlatform.ConfigurationNameComparer.Equals(platform, "x64"))
		{
			SetProperty(null, platform, "PlatformTarget", "x64", PropertyStorageLocations.PlatformSpecific, treatPropertyValueAsLiteral: false);
		}
		else
		{
			SetProperty(null, platform, "PlatformTarget", "x64", PropertyStorageLocations.PlatformSpecific, treatPropertyValueAsLiteral: false);
		}
		LoadConfigurationPlatformNamesFromMSBuild();
	}

	internal void AddIcoInfo(string icoName)
	{
		projectFile.AddProperty("ApplicationIcon", icoName);
	}

	protected void AddGuardedProperty(string name, string value)
	{
		AddConditionalProperty(name, value, " '$(" + name + ")' == '' ");
	}

	protected void AddConditionalProperty(string name, string value, string condition)
	{
		lock (SyncRoot)
		{
			projectFile.AddProperty(name, value).Condition = condition;
		}
	}

	protected void AddImport(string importedProjectFile, string condition)
	{
		lock (SyncRoot)
		{
			projectFile.AddImport(importedProjectFile).Condition = condition;
		}
	}

	public string GetEvaluatedProperty(string propertyName)
	{
		using ConfiguredProject configuredProject = OpenCurrentConfiguration();
		return configuredProject.Project.GetPropertyValue(propertyName);
	}

	private void UnloadCurrentlyOpenProject()
	{
		if (currentlyOpenProject != null)
		{
			MSBuildInternals.UnloadProject(MSBuildProjectCollection, currentlyOpenProject);
			currentlyOpenProject = null;
		}
	}

	public ProjectInstance CreateProjectInstance()
	{
		using ConfiguredProject configuredProject = OpenCurrentConfiguration();
		return configuredProject.Project.CreateProjectInstance();
	}

	private ConfiguredProject OpenCurrentConfiguration()
	{
		return OpenConfiguration(null, null);
	}

	private ConfiguredProject OpenConfiguration(string configuration, string platform)
	{
		bool lockTaken = false;
		try
		{
			Monitor.Enter(SyncRoot, ref lockTaken);
			if (projectFile == null)
			{
				throw new ObjectDisposedException("MSBuildBasedProject");
			}
			if (configuration == null)
			{
				configuration = ActiveConfiguration.Configuration;
			}
			if (platform == null)
			{
				platform = ActiveConfiguration.Platform;
			}
			bool flag = new ConfigurationAndPlatform(configuration, platform) == ActiveConfiguration;
			if ((currentlyOpenProject != null) & flag)
			{
				currentlyOpenProject.ReevaluateIfNecessary();
				return new ConfiguredProject(this, currentlyOpenProject, unloadProjectOnDispose: false);
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>(MSBuildInternals.PropertyNameComparer);
			MSBuildEngine sBuildEngine = SD.sBuildEngine;
			if (sBuildEngine != null)
			{
				dictionary.AddRange(sBuildEngine.GlobalBuildProperties);
			}
			dictionary["Configuration"] = configuration;
			dictionary["Platform"] = platform;
			Project project = MSBuildInternals.LoadProject(MSBuildProjectCollection, projectFile, dictionary);
			if (flag)
			{
				currentlyOpenProject = project;
			}
			return new ConfiguredProject(this, project, !flag);
		}
		catch
		{
			if (lockTaken)
			{
				Monitor.Exit(SyncRoot);
			}
			throw;
		}
	}

	protected ProjectPropertyElement FindPropertyObject(string configuration, string platform, string propertyName, out ProjectPropertyGroupElement group, out PropertyStorageLocations location)
	{
		using ConfiguredProject configuredProject = OpenConfiguration(configuration, platform);
		ProjectProperty nonImportedProperty = configuredProject.GetNonImportedProperty(propertyName, out var _);
		if (nonImportedProperty != null)
		{
			group = (ProjectPropertyGroupElement)nonImportedProperty.Xml.Parent;
			location = configuredProject.GetLocation(nonImportedProperty);
			return nonImportedProperty.Xml;
		}
		group = null;
		location = PropertyStorageLocations.Unchanged;
		return null;
	}

	private string GetAnyUnevaluatedPropertyValue(string configuration, string platform, string propertyName)
	{
		PropertyStorageLocations location;
		return GetAnyUnevaluatedPropertyValue(configuration, platform, propertyName, out location);
	}

	private string GetAnyUnevaluatedPropertyValue(string configuration, string platform, string propertyName, out PropertyStorageLocations location)
	{
		ProjectPropertyElement anyUnevaluatedProperty = GetAnyUnevaluatedProperty(projectFile, configuration, platform, propertyName, out location);
		if (anyUnevaluatedProperty == null)
		{
			anyUnevaluatedProperty = GetAnyUnevaluatedProperty(userProjectFile, configuration, platform, propertyName, out location);
			if (anyUnevaluatedProperty != null)
			{
				location |= PropertyStorageLocations.UserFile;
			}
		}
		return anyUnevaluatedProperty?.Value;
	}

	private static ProjectPropertyElement GetAnyUnevaluatedProperty(ProjectRootElement project, string configuration, string platform, string propertyName, out PropertyStorageLocations location)
	{
		location = PropertyStorageLocations.Unchanged;
		foreach (ProjectPropertyGroupElement propertyGroup in project.PropertyGroups)
		{
			ProjectPropertyElement projectPropertyElement = propertyGroup.Properties.FirstOrDefault((ProjectPropertyElement p) => MSBuildInternals.PropertyNameComparer.Equals(p.Name, propertyName));
			if (projectPropertyElement == null)
			{
				continue;
			}
			ConfigurationAndPlatform configurationAndPlatform = ConfigurationAndPlatform.FromCondition(propertyGroup.Condition);
			string configuration2 = configurationAndPlatform.Configuration;
			string platform2 = configurationAndPlatform.Platform;
			StringComparer configurationNameComparer = ConfigurationAndPlatform.ConfigurationNameComparer;
			if ((configuration != null && !configurationNameComparer.Equals(configuration, configuration2) && configuration2 != null) || (platform != null && !configurationNameComparer.Equals(platform, platform2) && platform2 != null))
			{
				continue;
			}
			if (configuration2 == null && platform2 == null)
			{
				location = PropertyStorageLocations.Base;
			}
			else
			{
				location = PropertyStorageLocations.Unchanged;
				if (configuration2 != null)
				{
					location |= PropertyStorageLocations.ConfigurationSpecific;
				}
				if (platform2 != null)
				{
					location |= PropertyStorageLocations.PlatformSpecific;
				}
			}
			return projectPropertyElement;
		}
		return null;
	}

	protected virtual void OnPropertyChanged(ProjectPropertyChangedEventArgs e)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, e);
		}
	}

	private PropertyStorageLocations FindExistingPropertyInAllConfigurations(string propertyName)
	{
		foreach (ProjectPropertyGroupElement propertyGroup in projectFile.PropertyGroups)
		{
			if (propertyGroup.Properties.Any((ProjectPropertyElement p) => MSBuildInternals.PropertyNameComparer.Equals(p.Name, propertyName)))
			{
				return MSBuildInternals.GetLocationFromCondition(propertyGroup.Condition);
			}
		}
		foreach (ProjectPropertyGroupElement propertyGroup2 in userProjectFile.PropertyGroups)
		{
			if (propertyGroup2.Properties.Any((ProjectPropertyElement p) => MSBuildInternals.PropertyNameComparer.Equals(p.Name, propertyName)))
			{
				return MSBuildInternals.GetLocationFromCondition(propertyGroup2.Condition) | PropertyStorageLocations.UserFile;
			}
		}
		return PropertyStorageLocations.Unchanged;
	}

	public void SetProperty(string propertyName, string newValue)
	{
		SetProperty(propertyName, newValue, treatPropertyValueAsLiteral: true);
	}

	public void SetProperty(string propertyName, string newValue, bool treatPropertyValueAsLiteral)
	{
		SetProperty(ActiveConfiguration.Configuration, ActiveConfiguration.Platform, propertyName, newValue, PropertyStorageLocations.Unchanged, treatPropertyValueAsLiteral);
	}

	public void SetProperty(string configuration, string platform, string propertyName, string newValue, PropertyStorageLocations location, bool treatPropertyValueAsLiteral)
	{
		ProjectPropertyChangedEventArgs e;
		lock (SyncRoot)
		{
			e = SetPropertyInternal(configuration, platform, propertyName, newValue, location, treatPropertyValueAsLiteral);
		}
		if (e.NewValue != e.OldValue || e.NewLocation != e.OldLocation)
		{
			OnPropertyChanged(e);
		}
	}

	private ProjectPropertyChangedEventArgs SetPropertyInternal(string configuration, string platform, string propertyName, string newValue, PropertyStorageLocations location, bool treatPropertyValueAsLiteral)
	{
		ProjectPropertyElement projectPropertyElement = FindPropertyObject(configuration, platform, propertyName, out var group, out var location2);
		if (location2 == PropertyStorageLocations.Unchanged)
		{
			location2 = FindExistingPropertyInAllConfigurations(propertyName);
			if (location2 == PropertyStorageLocations.Unchanged)
			{
				location2 = PropertyStorageLocations.Base;
			}
		}
		if (location == PropertyStorageLocations.Unchanged)
		{
			location = location2;
		}
		PropertyPosition position = (saveAfterImportsProperties.Contains(propertyName) ? PropertyPosition.UseExistingOrCreateAfterLastImport : PropertyPosition.UseExistingOrCreateAfterLastPropertyGroup);
		ProjectRootElement projectRootElement = (((location & PropertyStorageLocations.UserFile) != PropertyStorageLocations.UserFile) ? projectFile : userProjectFile);
		if (location2 != location)
		{
			switch (location & PropertyStorageLocations.ConfigurationAndPlatformSpecific)
			{
			case PropertyStorageLocations.Unchanged:
				RemovePropertyCompletely(propertyName);
				break;
			case PropertyStorageLocations.ConfigurationSpecific:
			{
				Dictionary<string, string> dictionary2 = new Dictionary<string, string>(ConfigurationAndPlatform.ConfigurationNameComparer);
				foreach (string configurationName in ConfigurationNames)
				{
					dictionary2[configurationName] = GetAnyUnevaluatedPropertyValue(configurationName, null, propertyName);
				}
				RemovePropertyCompletely(propertyName);
				foreach (KeyValuePair<string, string> item in dictionary2)
				{
					if (item.Value != null)
					{
						string groupCondition = string.Empty;
						try
						{
							groupCondition = ConfigurationAndPlatform.CreateCondition(item.Key, null, location);
						}
						catch
						{
						}
						MSBuildSetProperty(projectRootElement, propertyName, item.Value, groupCondition, position, treatPropertyValueAsLiteral: false);
					}
				}
				break;
			}
			case PropertyStorageLocations.PlatformSpecific:
			{
				Dictionary<string, string> dictionary3 = new Dictionary<string, string>(ConfigurationAndPlatform.ConfigurationNameComparer);
				foreach (string platformName in PlatformNames)
				{
					dictionary3[platformName] = GetAnyUnevaluatedPropertyValue(null, platformName, propertyName);
				}
				RemovePropertyCompletely(propertyName);
				foreach (KeyValuePair<string, string> item2 in dictionary3)
				{
					if (item2.Value != null)
					{
						string groupCondition2 = string.Empty;
						try
						{
							groupCondition2 = ConfigurationAndPlatform.CreateCondition(null, item2.Key, location);
						}
						catch
						{
						}
						MSBuildSetProperty(projectRootElement, propertyName, item2.Value, groupCondition2, position, treatPropertyValueAsLiteral: false);
					}
				}
				break;
			}
			case PropertyStorageLocations.ConfigurationAndPlatformSpecific:
			{
				Dictionary<ConfigurationAndPlatform, string> dictionary = new Dictionary<ConfigurationAndPlatform, string>();
				foreach (string configurationName2 in ConfigurationNames)
				{
					foreach (string platformName2 in PlatformNames)
					{
						dictionary[new ConfigurationAndPlatform(configurationName2, platformName2)] = GetAnyUnevaluatedPropertyValue(configurationName2, platformName2, propertyName);
					}
				}
				RemovePropertyCompletely(propertyName);
				foreach (KeyValuePair<ConfigurationAndPlatform, string> item3 in dictionary)
				{
					if (item3.Value != null)
					{
						MSBuildSetProperty(projectRootElement, propertyName, item3.Value, ConfigurationAndPlatform.CreateCondition(item3.Key.Configuration, item3.Key.Platform, location), position, treatPropertyValueAsLiteral: false);
					}
				}
				break;
			}
			default:
				throw new NotSupportedException();
			}
			projectPropertyElement = FindPropertyObject(configuration, platform, propertyName, out group, out var _);
		}
		ProjectPropertyChangedEventArgs e = new ProjectPropertyChangedEventArgs(propertyName);
		e.Configuration = configuration;
		e.Platform = platform;
		e.NewLocation = location;
		e.OldLocation = location2;
		if (newValue != null)
		{
			e.NewValue = (treatPropertyValueAsLiteral ? MSBuildInternals.Escape(newValue) : newValue);
		}
		if (group != null && projectPropertyElement != null)
		{
			e.OldValue = projectPropertyElement.Value;
			MSBuildSetProperty(projectRootElement, propertyName, newValue ?? "", group.Condition, position, treatPropertyValueAsLiteral);
			if (newValue == null)
			{
				group.RemoveChild(projectPropertyElement);
				if (group.Count == 0)
				{
					projectRootElement.RemoveChild(group);
				}
			}
		}
		else if (newValue != null)
		{
			MSBuildSetProperty(projectRootElement, propertyName, newValue, ConfigurationAndPlatform.CreateCondition(configuration, platform, location), position, treatPropertyValueAsLiteral);
		}
		return e;
	}

	private void MSBuildSetProperty(ProjectRootElement targetProject, string propertyName, string newValue, string groupCondition, PropertyPosition position, bool treatPropertyValueAsLiteral)
	{
		if (treatPropertyValueAsLiteral)
		{
			newValue = MSBuildInternals.Escape(newValue);
		}
		if (groupCondition == null)
		{
			groupCondition = string.Empty;
		}
		foreach (ProjectPropertyGroupElement propertyGroup in targetProject.PropertyGroups)
		{
			if (!(propertyGroup.Condition == groupCondition))
			{
				continue;
			}
			foreach (ProjectPropertyElement item in propertyGroup.Properties.ToList())
			{
				if (MSBuildInternals.PropertyNameComparer.Equals(item.Name, propertyName))
				{
					item.Value = newValue;
					return;
				}
			}
		}
		ProjectPropertyGroupElement projectPropertyGroupElement = FindPropertyGroup(targetProject, groupCondition, position);
		if (projectPropertyGroupElement != null)
		{
			projectPropertyGroupElement.AddProperty(propertyName, newValue);
			return;
		}
		ProjectPropertyGroupElement projectPropertyGroupElement2 = AddNewPropertyGroup(targetProject, position);
		projectPropertyGroupElement2.Condition = groupCondition;
		projectPropertyGroupElement2.AddProperty(propertyName, newValue);
	}

	private ProjectPropertyGroupElement FindPropertyGroup(ProjectRootElement targetProject, string groupCondition, PropertyPosition position)
	{
		ProjectPropertyGroupElement result = null;
		foreach (ProjectElement child in targetProject.Children)
		{
			if (child is ProjectPropertyGroupElement projectPropertyGroupElement && projectPropertyGroupElement.Condition == groupCondition)
			{
				result = projectPropertyGroupElement;
				if (position != PropertyPosition.UseExistingOrCreateAfterLastImport)
				{
					return result;
				}
			}
			if (position == PropertyPosition.UseExistingOrCreateAfterLastImport && child is ProjectImportElement)
			{
				result = null;
			}
		}
		return result;
	}

	private ProjectPropertyGroupElement AddNewPropertyGroup(ProjectRootElement targetProject, PropertyPosition position)
	{
		if (position == PropertyPosition.UseExistingOrCreateAfterLastImport)
		{
			ProjectPropertyGroupElement projectPropertyGroupElement = targetProject.CreatePropertyGroupElement();
			targetProject.AppendChild(projectPropertyGroupElement);
			return projectPropertyGroupElement;
		}
		return targetProject.AddPropertyGroup();
	}

	private void RemovePropertyCompletely(string propertyName)
	{
		RemovePropertyCompletely(projectFile, propertyName);
		RemovePropertyCompletely(userProjectFile, propertyName);
	}

	private static void RemovePropertyCompletely(ProjectRootElement project, string propertyName)
	{
		foreach (ProjectPropertyGroupElement item in project.PropertyGroups.ToList())
		{
			bool flag = false;
			foreach (ProjectPropertyElement item2 in item.Properties.ToList())
			{
				if (MSBuildInternals.PropertyNameComparer.Equals(item2.Name, propertyName))
				{
					item.RemoveChild(item2);
					flag = true;
				}
			}
			if (flag && item.Children.Count == 0)
			{
				project.RemoveChild(item);
			}
		}
	}

	internal void CreateItemsListFromMSBuild()
	{
		SD.MainThread.VerifyAccess();
		using ConfiguredProject configuredProject = OpenCurrentConfiguration();
		foreach (ProjectItem item in items)
		{
			item.Dispose();
		}
		items.Clear();
		itemsReadOnly = null;
		List<ItemType> list = new List<ItemType>();
		list.AddRange(ItemType.DefaultFileItems);
		foreach (Microsoft.Build.Evaluation.ProjectItem item2 in configuredProject.Project.GetItems("AvailableItemName"))
		{
			list.Add(new ItemType(item2.EvaluatedInclude));
		}
		availableFileItemTypes = (from i in list.Distinct()
			orderby i.ItemName
			select i).ToArray();
		foreach (Microsoft.Build.Evaluation.ProjectItem allEvaluatedItem in configuredProject.Project.AllEvaluatedItems)
		{
			if (!allEvaluatedItem.IsImported)
			{
				items.Add(CreateProjectItem(new MSBuildItemWrapper(this, allEvaluatedItem)));
			}
		}
		ClearFindFileCache();
	}

	private void AddProjectItem(ProjectItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (item.Project != this)
		{
			throw new ArgumentException("item does not belong to this project", "item");
		}
		if (item.IsAddedToProject)
		{
			throw new ArgumentException("item is already added to project", "item");
		}
		using ConfiguredProject configuredProject = OpenCurrentConfiguration();
		items.Add(item);
		itemsReadOnly = null;
		string unevaluatedInclude = (item.TreatIncludeAsLiteral ? MSBuildInternals.Escape(item.Include) : item.Include);
		Dictionary<string, string> dictionary = new Dictionary<string, string>(MSBuildInternals.PropertyNameComparer);
		foreach (string metadataName in item.MetadataNames)
		{
			dictionary[metadataName] = item.GetMetadata(metadataName);
		}
		IList<Microsoft.Build.Evaluation.ProjectItem> list = configuredProject.Project.AddItem(item.ItemType.ItemName, unevaluatedInclude, dictionary);
		if (list.Count != 1)
		{
			throw new InvalidOperationException("expected one new item, but got " + list.Count);
		}
	}

	private bool RemoveProjectItem(ProjectItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (item.Project != this)
		{
			throw new ArgumentException("item does not belong to this project", "item");
		}
		if (!item.IsAddedToProject)
		{
			return false;
		}
		return true;
	}

	public override void Save(string fileName)
	{
		lock (SyncRoot)
		{
			projectFile.Save(fileName);
			string path = fileName + ".user";
			if (File.Exists(path) || userProjectFile.Count > 0)
			{
				userProjectFile.Save(path);
			}
		}
		FileUtility.RaiseFileSaved(new FileNameEventArgs(fileName));
	}

	protected internal void LoadConfigurationPlatformNamesFromMSBuild()
	{
		lock (SyncRoot)
		{
			ISet<string> set = new SortedSet<string>(ConfigurationAndPlatform.ConfigurationNameComparer);
			ISet<string> set2 = new SortedSet<string>(ConfigurationAndPlatform.ConfigurationNameComparer);
			LoadConfigurationPlatformNamesFromMSBuildInternal(projectFile, set, set2);
			LoadConfigurationPlatformNamesFromMSBuildInternal(userProjectFile, set, set2);
			if (set.Count == 0)
			{
				set.Add("Debug");
				set.Add("Release");
			}
			if (set2.Count == 0)
			{
				set2.Add("AnyCPU");
			}
			IReadOnlyCollection<string> oldItems = configurationNames.CreateSnapshot();
			IReadOnlyCollection<string> oldItems2 = platformNames.CreateSnapshot();
			configurationNames.SetContents(set);
			platformNames.SetContents(set2);
			configurationNames.OnCollectionChanged(oldItems, set.ToArray());
			platformNames.OnCollectionChanged(oldItems2, set2.ToArray());
		}
	}

	private static void LoadConfigurationPlatformNamesFromMSBuildInternal(ProjectRootElement project, ICollection<string> configurationNames, ICollection<string> platformNames)
	{
		foreach (ProjectPropertyGroupElement propertyGroup in project.PropertyGroups)
		{
			if (string.IsNullOrEmpty(propertyGroup.Condition))
			{
				ProjectPropertyElement projectPropertyElement = propertyGroup.Properties.FirstOrDefault((ProjectPropertyElement p) => MSBuildInternals.PropertyNameComparer.Equals(p.Name, "Configuration"));
				if (projectPropertyElement != null && !string.IsNullOrEmpty(projectPropertyElement.Value))
				{
					configurationNames.Add(projectPropertyElement.Value);
				}
				projectPropertyElement = propertyGroup.Properties.FirstOrDefault((ProjectPropertyElement p) => MSBuildInternals.PropertyNameComparer.Equals(p.Name, "Platform"));
				if (projectPropertyElement != null && !string.IsNullOrEmpty(projectPropertyElement.Value))
				{
					platformNames.Add(projectPropertyElement.Value);
				}
			}
			else
			{
				ConfigurationAndPlatform configurationAndPlatform = ConfigurationAndPlatform.FromCondition(propertyGroup.Condition);
				if (configurationAndPlatform.Configuration != null)
				{
					configurationNames.Add(configurationAndPlatform.Configuration);
				}
				if (configurationAndPlatform.Platform != null)
				{
					platformNames.Add(configurationAndPlatform.Platform);
				}
			}
		}
	}

	public void AddProjectType(Guid projectTypeGuid)
	{
		string text = GetEvaluatedProperty("ProjectTypeGuids");
		if (string.IsNullOrEmpty(text))
		{
			text = TypeGuid.ToString("B").ToUpperInvariant();
		}
		SetProperty("ProjectTypeGuids", text + ";" + projectTypeGuid.ToString("B").ToUpperInvariant(), treatPropertyValueAsLiteral: false);
		InvalidateBehavior();
	}

	public void RemoveProjectType(Guid projectTypeGuid)
	{
		string evaluatedProperty = GetEvaluatedProperty("ProjectTypeGuids");
		if (string.IsNullOrEmpty(evaluatedProperty))
		{
			return;
		}
		List<string> list = new List<string>();
		string[] array = evaluatedProperty.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
		foreach (string text in array)
		{
			if (!Guid.TryParse(text, out var result) || !(projectTypeGuid == result))
			{
				list.Add(text);
			}
		}
		SetProperty("ProjectTypeGuids", string.Join(";", list), treatPropertyValueAsLiteral: false);
		InvalidateBehavior();
	}
}
