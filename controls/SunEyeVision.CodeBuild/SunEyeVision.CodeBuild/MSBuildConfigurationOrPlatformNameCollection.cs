using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Build.Construction;

namespace SunEyeVision.CodeBuild;

internal class MSBuildConfigurationOrPlatformNameCollection : IConfigurationOrPlatformNameCollection, IModelCollection<string>, IReadOnlyCollection<string>, IEnumerable<string>, IEnumerable
{
	private volatile IReadOnlyList<string> listSnapshot = EmptyList<string>.Instance;

	private readonly ModelCollectionChangedEvent<string> collectionChangedEvent;

	private readonly MSBuildBasedProject project;

	private readonly bool isPlatform;

	public int Count => listSnapshot.Count;

	public event ModelCollectionChangedEventHandler<string> CollectionChanged
	{
		add
		{
			collectionChangedEvent.AddHandler(value);
		}
		remove
		{
			collectionChangedEvent.RemoveHandler(value);
		}
	}

	public MSBuildConfigurationOrPlatformNameCollection(MSBuildBasedProject project, bool isPlatform)
	{
		this.project = project;
		this.isPlatform = isPlatform;
		collectionChangedEvent = new ModelCollectionChangedEvent<string>();
	}

	internal void SetContents(IEnumerable<string> updatedItems)
	{
		listSnapshot = updatedItems.ToArray();
	}

	internal void OnCollectionChanged(IReadOnlyCollection<string> oldItems, IReadOnlyCollection<string> newItems)
	{
		if (!oldItems.SequenceEqual(newItems))
		{
			collectionChangedEvent.Fire(oldItems, newItems);
		}
	}

	public IReadOnlyCollection<string> CreateSnapshot()
	{
		return listSnapshot;
	}

	public IEnumerator<string> GetEnumerator()
	{
		return listSnapshot.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return listSnapshot.GetEnumerator();
	}

	public string ValidateName(string name)
	{
		if (name == null)
		{
			return null;
		}
		name = name.Trim();
		if (!ConfigurationAndPlatform.IsValidName(name))
		{
			return null;
		}
		if (isPlatform)
		{
			return MSBuildInternals.FixPlatformNameForProject(name);
		}
		return name;
	}

	private string GetName(ConfigurationAndPlatform config)
	{
		if (!isPlatform)
		{
			return config.Configuration;
		}
		return config.Platform;
	}

	private bool HasName(ConfigurationAndPlatform config, string name)
	{
		return ConfigurationAndPlatform.ConfigurationNameComparer.Equals(GetName(config), name);
	}

	private ConfigurationAndPlatform SetName(ConfigurationAndPlatform config, string newName)
	{
		if (isPlatform)
		{
			return new ConfigurationAndPlatform(config.Configuration, newName);
		}
		return new ConfigurationAndPlatform(newName, config.Platform);
	}

	void IConfigurationOrPlatformNameCollection.Add(string newName, string copyFrom)
	{
		SD.MainThread.VerifyAccess();
		newName = ValidateName(newName);
		if (newName == null)
		{
			throw new ArgumentException();
		}
		lock (project.SyncRoot)
		{
			ProjectRootElement mSBuildProjectFile = project.MSBuildProjectFile;
			ProjectRootElement mSBuildUserProjectFile = project.MSBuildUserProjectFile;
			bool flag = false;
			if (copyFrom != null)
			{
				copyFrom = MSBuildInternals.FixPlatformNameForProject(copyFrom);
				foreach (ProjectPropertyGroupElement item in mSBuildProjectFile.PropertyGroups.ToList())
				{
					ConfigurationAndPlatform config = ConfigurationAndPlatform.FromCondition(item.Condition);
					if (HasName(config, copyFrom))
					{
						CopyProperties(mSBuildProjectFile, item, SetName(config, newName));
						flag = true;
					}
				}
				foreach (ProjectPropertyGroupElement item2 in mSBuildUserProjectFile.PropertyGroups.ToList())
				{
					ConfigurationAndPlatform config2 = ConfigurationAndPlatform.FromCondition(item2.Condition);
					if (HasName(config2, copyFrom))
					{
						CopyProperties(mSBuildUserProjectFile, item2, SetName(config2, newName));
					}
				}
			}
			if (!flag)
			{
				mSBuildProjectFile.AddPropertyGroup().Condition = (isPlatform ? new ConfigurationAndPlatform(null, newName) : new ConfigurationAndPlatform(newName, null)).ToCondition();
			}
			project.LoadConfigurationPlatformNamesFromMSBuild();
		}
	}

	private void CopyProperties(ProjectRootElement project, ProjectPropertyGroupElement g, ConfigurationAndPlatform newConfig)
	{
		ProjectPropertyGroupElement projectPropertyGroupElement = project.AddPropertyGroup();
		projectPropertyGroupElement.Condition = newConfig.ToCondition();
		foreach (ProjectPropertyElement property in g.Properties)
		{
			projectPropertyGroupElement.AddProperty(property.Name, property.Value).Condition = property.Condition;
		}
	}

	private ProjectPropertyElement FindConfigElement(ProjectPropertyGroupElement g)
	{
		return g.Properties.FirstOrDefault((ProjectPropertyElement p) => MSBuildInternals.PropertyNameComparer.Equals(p.Name, isPlatform ? "Platform" : "Configuration"));
	}

	void IConfigurationOrPlatformNameCollection.Remove(string name)
	{
		SD.MainThread.VerifyAccess();
		lock (project.SyncRoot)
		{
			string text = null;
			using (IEnumerator<string> enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					if (!ConfigurationAndPlatform.ConfigurationNameComparer.Equals(current, name))
					{
						text = current;
						break;
					}
				}
			}
			if (text == null)
			{
				throw new InvalidOperationException("cannot remove the last configuration/platform");
			}
			foreach (ProjectPropertyGroupElement item in project.MSBuildProjectFile.PropertyGroups.Concat(project.MSBuildUserProjectFile.PropertyGroups).ToList())
			{
				ProjectPropertyElement projectPropertyElement = FindConfigElement(item);
				if (projectPropertyElement != null && ConfigurationAndPlatform.ConfigurationNameComparer.Equals(projectPropertyElement.Value, name))
				{
					projectPropertyElement.Value = text;
				}
				ConfigurationAndPlatform config = ConfigurationAndPlatform.FromCondition(item.Condition);
				if (HasName(config, name))
				{
					item.Parent.RemoveChild(item);
				}
			}
			project.LoadConfigurationPlatformNamesFromMSBuild();
			AdjustMapping(name, text);
		}
	}

	void IConfigurationOrPlatformNameCollection.Rename(string oldName, string newName)
	{
		newName = ValidateName(newName);
		if (newName == null)
		{
			throw new ArgumentException();
		}
		lock (project.SyncRoot)
		{
			foreach (ProjectPropertyGroupElement item in project.MSBuildProjectFile.PropertyGroups.Concat(project.MSBuildUserProjectFile.PropertyGroups))
			{
				ProjectPropertyElement projectPropertyElement = FindConfigElement(item);
				if (projectPropertyElement != null && ConfigurationAndPlatform.ConfigurationNameComparer.Equals(projectPropertyElement.Value, oldName))
				{
					projectPropertyElement.Value = newName;
				}
				ConfigurationAndPlatform config = ConfigurationAndPlatform.FromCondition(item.Condition);
				if (HasName(config, oldName))
				{
					item.Condition = SetName(config, newName).ToCondition();
				}
			}
			project.LoadConfigurationPlatformNamesFromMSBuild();
			AdjustMapping(oldName, newName);
		}
	}

	private void AdjustMapping(string oldName, string newName)
	{
		if (HasName(project.ActiveConfiguration, oldName))
		{
			project.ActiveConfiguration = SetName(project.ActiveConfiguration, newName);
		}
	}
}
