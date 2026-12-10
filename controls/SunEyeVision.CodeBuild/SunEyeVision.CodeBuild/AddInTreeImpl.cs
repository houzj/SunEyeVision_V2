using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Resources;
using System.Xml;

namespace SunEyeVision.CodeBuild;

public class AddInTreeImpl : IAddInTree
{
	private List<AddIn> addIns = new List<AddIn>();

	private AddInTreeNode rootNode = new AddInTreeNode();

	private ConcurrentDictionary<string, IDoozer> doozers = new ConcurrentDictionary<string, IDoozer>();

	public IReadOnlyList<AddIn> AddIns => addIns;

	public ConcurrentDictionary<string, IDoozer> Doozers => doozers;

	public AddInTreeImpl()
	{
		doozers.TryAdd("Class", new ClassDoozer());
		doozers.TryAdd("Static", new StaticDoozer());
		doozers.TryAdd("FileFilter", new FileFilterDoozer());
		doozers.TryAdd("String", new StringDoozer());
		doozers.TryAdd("Icon", new IconDoozer());
		doozers.TryAdd("MenuItem", new MenuItemDoozer());
		doozers.TryAdd("ToolbarItem", new ToolbarItemDoozer());
		doozers.TryAdd("Include", new IncludeDoozer());
		doozers.TryAdd("Service", new ServiceDoozer());
	}

	public AddInTreeNode GetTreeNode(string path, bool throwOnNotFound = true)
	{
		if (path == null || path.Length == 0)
		{
			return rootNode;
		}
		string[] array = path.Split('/');
		AddInTreeNode value = rootNode;
		for (int i = 0; i < array.Length; i++)
		{
			if (!value.ChildNodes.TryGetValue(array[i], out value))
			{
				if (throwOnNotFound)
				{
					throw new TreePathNotFoundException(path);
				}
				return null;
			}
		}
		return value;
	}

	public object BuildItem(string path, object parameter)
	{
		return BuildItem(path, parameter, null);
	}

	public object BuildItem(string path, object parameter, IEnumerable<ICondition> additionalConditions)
	{
		int num = path.LastIndexOf('/');
		string path2 = path.Substring(0, num);
		string childItemID = path.Substring(num + 1);
		return GetTreeNode(path2).BuildChildItem(childItemID, parameter, additionalConditions);
	}

	public IReadOnlyList<T> BuildItems<T>(string path, object parameter, bool throwOnNotFound = true)
	{
		AddInTreeNode treeNode = GetTreeNode(path, throwOnNotFound);
		if (treeNode == null)
		{
			return new List<T>();
		}
		return treeNode.BuildChildItems<T>(parameter);
	}

	private AddInTreeNode CreatePath(AddInTreeNode localRoot, string path)
	{
		if (path == null || path.Length == 0)
		{
			return localRoot;
		}
		string[] array = path.Split('/');
		AddInTreeNode addInTreeNode = localRoot;
		for (int i = 0; i < array.Length; i++)
		{
			if (!addInTreeNode.ChildNodes.ContainsKey(array[i]))
			{
				addInTreeNode.ChildNodes[array[i]] = new AddInTreeNode();
			}
			addInTreeNode = addInTreeNode.ChildNodes[array[i]];
		}
		return addInTreeNode;
	}

	private void AddExtensionPath(ExtensionPath path)
	{
		AddInTreeNode addInTreeNode = CreatePath(rootNode, path.Name);
		foreach (IEnumerable<Codon> groupedCodon in path.GroupedCodons)
		{
			addInTreeNode.AddCodons(groupedCodon);
		}
	}

	public void InsertAddIn(AddIn addIn)
	{
		if (addIn.Enabled)
		{
			foreach (ExtensionPath value in addIn.Paths.Values)
			{
				AddExtensionPath(value);
			}
			foreach (Runtime runtime in addIn.Runtimes)
			{
				if (!runtime.IsActive)
				{
					continue;
				}
				foreach (KeyValuePair<string, IDoozer> definedDoozer in runtime.DefinedDoozers)
				{
					if (!doozers.TryAdd(definedDoozer.Key, definedDoozer.Value))
					{
						throw new AddInLoadException("Duplicate doozer: " + definedDoozer.Key);
					}
				}
			}
			string directoryName = Path.GetDirectoryName(addIn.FileName);
			foreach (string bitmapResource in addIn.BitmapResources)
			{
				string path = Path.Combine(directoryName, bitmapResource);
				ResourceManager imageManager = ResourceManager.CreateFileBasedResourceManager(Path.GetFileNameWithoutExtension(path), Path.GetDirectoryName(path), null);
				ServiceSingleton.GetRequiredService<IResourceService>().RegisterNeutralImages(imageManager);
			}
			foreach (string stringResource in addIn.StringResources)
			{
				string path2 = Path.Combine(directoryName, stringResource);
				ResourceManager stringManager = ResourceManager.CreateFileBasedResourceManager(Path.GetFileNameWithoutExtension(path2), Path.GetDirectoryName(path2), null);
				ServiceSingleton.GetRequiredService<IResourceService>().RegisterNeutralStrings(stringManager);
			}
		}
		addIns.Add(addIn);
	}

	private void DisableAddin(AddIn addIn, Dictionary<string, Version> dict, Dictionary<string, AddIn> addInDict)
	{
		addIn.Enabled = false;
		addIn.Action = AddInAction.DependencyError;
	}

	public void Load(List<string> addInFiles, List<string> disabledAddIns)
	{
		List<AddIn> list = new List<AddIn>();
		Dictionary<string, Version> dictionary = new Dictionary<string, Version>();
		Dictionary<string, AddIn> dictionary2 = new Dictionary<string, AddIn>();
		NameTable nameTable = new NameTable();
		foreach (string addInFile in addInFiles)
		{
			AddIn addIn;
			try
			{
				addIn = AddIn.Load(this, addInFile, nameTable);
			}
			catch (AddInLoadException ex)
			{
				_ = ex.InnerException;
				addIn = new AddIn(this);
				addIn.addInFileName = addInFile;
				addIn.CustomErrorMessage = ex.Message;
			}
			if (addIn.Action == AddInAction.CustomError)
			{
				list.Add(addIn);
				continue;
			}
			addIn.Enabled = true;
			if (disabledAddIns != null && disabledAddIns.Count > 0)
			{
				foreach (string key in addIn.Manifest.Identities.Keys)
				{
					if (disabledAddIns.Contains(key))
					{
						addIn.Enabled = false;
						break;
					}
				}
			}
			if (addIn.Enabled)
			{
				foreach (KeyValuePair<string, Version> identity in addIn.Manifest.Identities)
				{
					if (dictionary.ContainsKey(identity.Key))
					{
						addIn.Enabled = false;
						addIn.Action = AddInAction.InstalledTwice;
						break;
					}
					dictionary.Add(identity.Key, identity.Value);
					dictionary2.Add(identity.Key, addIn);
				}
			}
			list.Add(addIn);
		}
		while (true)
		{
			int num = 0;
			while (true)
			{
				if (num < list.Count)
				{
					AddIn addIn2 = list[num];
					if (addIn2.Enabled)
					{
						Version versionFound;
						foreach (AddInReference conflict in addIn2.Manifest.Conflicts)
						{
							if (conflict.Check(dictionary, out versionFound))
							{
								DisableAddin(addIn2, dictionary, dictionary2);
								goto end_IL_024b;
							}
						}
						foreach (AddInReference dependency in addIn2.Manifest.Dependencies)
						{
							if (!dependency.Check(dictionary, out versionFound))
							{
								_ = versionFound != null;
								DisableAddin(addIn2, dictionary, dictionary2);
								goto end_IL_024b;
							}
						}
					}
					num++;
					continue;
				}
				foreach (AddIn item in list)
				{
					try
					{
						InsertAddIn(item);
					}
					catch (AddInLoadException)
					{
					}
				}
				return;
				continue;
				end_IL_024b:
				break;
			}
		}
	}
}
