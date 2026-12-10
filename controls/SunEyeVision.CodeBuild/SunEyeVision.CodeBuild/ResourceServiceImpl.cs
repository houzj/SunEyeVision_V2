using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Threading;

namespace SunEyeVision.CodeBuild;

public class ResourceServiceImpl : IResourceService
{
	private class ResourceAssembly
	{
		private ResourceServiceImpl service;

		private Assembly assembly;

		private string baseResourceName;

		private bool isIcons;

		public ResourceAssembly(ResourceServiceImpl service, Assembly assembly, string baseResourceName, bool isIcons)
		{
			this.service = service;
			this.assembly = assembly;
			this.baseResourceName = baseResourceName;
			this.isIcons = isIcons;
		}

		private ResourceManager TrySatellite(string language)
		{
			string path = Path.GetFileNameWithoutExtension(assembly.Location) + ".resources.dll";
			path = Path.Combine(Path.Combine(Path.GetDirectoryName(assembly.Location), language), path);
			if (File.Exists(path))
			{
				return new ResourceManager(baseResourceName, Assembly.LoadFrom(path));
			}
			return null;
		}

		public void Load()
		{
			string currentLanguage = service.currentLanguage;
			_ = "Loading resources " + baseResourceName + "." + currentLanguage + ": ";
			ResourceManager resourceManager = null;
			if (assembly.GetManifestResourceInfo(baseResourceName + "." + currentLanguage + ".resources") != null)
			{
				resourceManager = new ResourceManager(baseResourceName + "." + currentLanguage, assembly);
			}
			else if (currentLanguage.IndexOf('-') > 0 && assembly.GetManifestResourceInfo(baseResourceName + "." + currentLanguage.Split('-')[0] + ".resources") != null)
			{
				resourceManager = new ResourceManager(baseResourceName + "." + currentLanguage.Split('-')[0], assembly);
			}
			else
			{
				resourceManager = TrySatellite(currentLanguage);
				if (resourceManager == null && currentLanguage.IndexOf('-') > 0)
				{
					resourceManager = TrySatellite(currentLanguage.Split('-')[0]);
				}
			}
			if (resourceManager != null)
			{
				if (isIcons)
				{
					service.localIconsResMgrs.Add(resourceManager);
				}
				else
				{
					service.localStringsResMgrs.Add(resourceManager);
				}
			}
		}
	}

	private const string uiLanguageProperty = "CoreProperties.UILanguage";

	private const string stringResources = "StringResources";

	private const string imageResources = "BitmapResources";

	private string resourceDirectory;

	private IPropertyService propertyService;

	private readonly object loadLock = new object();

	private List<ResourceManager> strings = new List<ResourceManager>();

	private List<ResourceManager> icons = new List<ResourceManager>();

	private Hashtable localStrings;

	private Hashtable localIcons;

	private List<ResourceManager> localStringsResMgrs = new List<ResourceManager>();

	private List<ResourceManager> localIconsResMgrs = new List<ResourceManager>();

	private List<ResourceAssembly> resourceAssemblies = new List<ResourceAssembly>();

	private string currentLanguage;

	public string Language
	{
		get
		{
			return propertyService.Get("CoreProperties.UILanguage", Thread.CurrentThread.CurrentUICulture.Name);
		}
		set
		{
			if (Language != value)
			{
				propertyService.Set("CoreProperties.UILanguage", value);
			}
		}
	}

	public event EventHandler LanguageChanged;

	public ResourceServiceImpl(string resourceDirectory, IPropertyService propertyService)
	{
		if (resourceDirectory == null)
		{
			throw new ArgumentNullException("resourceDirectory");
		}
		if (propertyService == null)
		{
			throw new ArgumentNullException("propertyService");
		}
		this.resourceDirectory = resourceDirectory;
		this.propertyService = propertyService;
		propertyService.PropertyChanged += OnPropertyChange;
		LoadLanguageResources(Language);
	}

	public void RegisterNeutralStrings(ResourceManager stringManager)
	{
		strings.Add(stringManager);
	}

	public void RegisterNeutralImages(ResourceManager imageManager)
	{
		icons.Add(imageManager);
	}

	private void OnPropertyChange(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "CoreProperties.UILanguage")
		{
			LoadLanguageResources(Language);
			LanguageChanged?.Invoke(this, e);
		}
	}

	private void LoadLanguageResources(string language)
	{
		lock (loadLock)
		{
			try
			{
				Thread.CurrentThread.CurrentUICulture = new CultureInfo(language);
			}
			catch (Exception)
			{
				try
				{
					Thread.CurrentThread.CurrentUICulture = new CultureInfo(language.Split('-')[0]);
				}
				catch (Exception)
				{
				}
			}
			localStrings = Load("StringResources", language);
			if (localStrings == null && language.IndexOf('-') > 0)
			{
				localStrings = Load("StringResources", language.Split('-')[0]);
			}
			localIcons = Load("BitmapResources", language);
			if (localIcons == null && language.IndexOf('-') > 0)
			{
				localIcons = Load("BitmapResources", language.Split('-')[0]);
			}
			localStringsResMgrs.Clear();
			localIconsResMgrs.Clear();
			currentLanguage = language;
			foreach (ResourceAssembly resourceAssembly in resourceAssemblies)
			{
				resourceAssembly.Load();
			}
		}
	}

	private Hashtable Load(string fileName)
	{
		if (File.Exists(fileName))
		{
			Hashtable hashtable = new Hashtable();
			ResourceReader resourceReader = new ResourceReader(fileName);
			foreach (DictionaryEntry item in resourceReader)
			{
				hashtable.Add(item.Key, item.Value);
			}
			resourceReader.Close();
			return hashtable;
		}
		return null;
	}

	private Hashtable Load(string name, string language)
	{
		return Load(resourceDirectory + Path.DirectorySeparatorChar + name + "." + language + ".resources");
	}

	public string GetString(string name)
	{
		lock (loadLock)
		{
			if (localStrings != null && localStrings[name] != null)
			{
				return localStrings[name].ToString();
			}
			string text = null;
			foreach (ResourceManager localStringsResMgr in localStringsResMgrs)
			{
				try
				{
					text = localStringsResMgr.GetString(name);
				}
				catch (Exception)
				{
				}
				if (text != null)
				{
					break;
				}
			}
			if (text == null)
			{
				foreach (ResourceManager @string in strings)
				{
					try
					{
						text = @string.GetString(name);
					}
					catch (Exception)
					{
					}
					if (text != null)
					{
						break;
					}
				}
			}
			if (text == null)
			{
				throw new Exception("string >" + name + "<");
			}
			return text;
		}
	}
}
