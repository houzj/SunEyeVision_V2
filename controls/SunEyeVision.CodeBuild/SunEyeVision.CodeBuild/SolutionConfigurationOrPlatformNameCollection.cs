using System;
using System.Collections;
using System.Collections.Generic;

namespace SunEyeVision.CodeBuild;

internal class SolutionConfigurationOrPlatformNameCollection : IConfigurationOrPlatformNameCollection, IModelCollection<string>, IReadOnlyCollection<string>, IEnumerable<string>, IEnumerable
{
	private readonly ModelCollectionChangedEvent<string> collectionChangedEvent;

	private readonly List<string> list = new List<string>();

	private volatile IReadOnlyList<string> listSnapshot = EmptyList<string>.Instance;

	private readonly ISolution solution;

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

	public SolutionConfigurationOrPlatformNameCollection(ISolution solution, bool isPlatform)
	{
		this.solution = solution;
		this.isPlatform = isPlatform;
		collectionChangedEvent = new ModelCollectionChangedEvent<string>();
	}

	private void OnCollectionChanged(IReadOnlyCollection<string> oldItems, IReadOnlyCollection<string> newItems)
	{
		listSnapshot = list.ToArray();
		collectionChangedEvent.Fire(oldItems, newItems);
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
			return MSBuildInternals.FixPlatformNameForSolution(name);
		}
		return name;
	}

	void IConfigurationOrPlatformNameCollection.Add(string newName, string copyFrom)
	{
		newName = ValidateName(newName);
		if (newName == null)
		{
			throw new ArgumentException();
		}
		list.Add(newName);
		OnCollectionChanged(EmptyList<string>.Instance, new string[1] { newName });
		if (copyFrom == null)
		{
			return;
		}
		foreach (IProject project in solution.Projects)
		{
			_ = project;
		}
	}

	private int GetIndex(string name)
	{
		for (int i = 0; i < list.Count; i++)
		{
			if (ConfigurationAndPlatform.ConfigurationNameComparer.Equals(list[i], name))
			{
				return i;
			}
		}
		return -1;
	}

	void IConfigurationOrPlatformNameCollection.Remove(string name)
	{
		SD.MainThread.VerifyAccess();
		int index = GetIndex(name);
		if (index < 0)
		{
			return;
		}
		name = list[index];
		list.RemoveAt(index);
		OnCollectionChanged(new string[1] { name }, EmptyList<string>.Instance);
		foreach (IProject project in solution.Projects)
		{
			_ = project;
		}
	}

	void IConfigurationOrPlatformNameCollection.Rename(string oldName, string newName)
	{
		newName = ValidateName(newName);
		if (newName == null)
		{
			throw new ArgumentException();
		}
		int index = GetIndex(oldName);
		if (index < 0)
		{
			throw new ArgumentException();
		}
		oldName = list[index];
		list[index] = newName;
		listSnapshot = null;
		OnCollectionChanged(new string[1] { oldName }, new string[1] { newName });
		foreach (IProject project in solution.Projects)
		{
			_ = project;
		}
	}
}
