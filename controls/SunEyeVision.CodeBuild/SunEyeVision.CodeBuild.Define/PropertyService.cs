using System;
using System.IO;
using System.Threading;
using System.Xml;

namespace SunEyeVision.CodeBuild.Define;

internal class PropertyService : PropertyServiceImpl
{
	private DirectoryName dataDirectory;

	private DirectoryName configDirectory;

	private FileName propertiesFileName;

	public override DirectoryName ConfigDirectory => configDirectory;

	public override DirectoryName DataDirectory => dataDirectory;

	public PropertyService(DirectoryName configDirectory, DirectoryName dataDirectory, string propertiesName)
		: base(LoadPropertiesFromStream(configDirectory.CombineFile(propertiesName + ".xml")))
	{
		this.dataDirectory = dataDirectory;
		this.configDirectory = configDirectory;
		propertiesFileName = configDirectory.CombineFile(propertiesName + ".xml");
	}

	private static Properties LoadPropertiesFromStream(FileName fileName)
	{
		if (!File.Exists(fileName))
		{
			return new Properties();
		}
		try
		{
			using (LockPropertyFile())
			{
				return Properties.Load(fileName);
			}
		}
		catch (XmlException)
		{
		}
		catch (IOException)
		{
		}
		return new Properties();
	}

	public override void Save()
	{
		using (LockPropertyFile())
		{
			MainPropertiesContainer.Save(propertiesFileName);
		}
	}

	private static IDisposable LockPropertyFile()
	{
		Mutex mutex = new Mutex(initiallyOwned: false, "PropertyServiceSave-30F32619-F92D-4BC0-BF49-AA18BF4AC313");
		mutex.WaitOne();
		return new CallbackOnDispose(() =>
		{
			mutex.ReleaseMutex();
			mutex.Close();
		});
	}

	private FileName GetExtraFileName(string key)
	{
		return configDirectory.CombineFile("preferences/" + key.GetStableHashCode().ToString("x8") + ".xml");
	}

	public override Properties LoadExtraProperties(string key)
	{
		FileName extraFileName = GetExtraFileName(key);
		using (LockPropertyFile())
		{
			if (File.Exists(extraFileName))
			{
				return Properties.Load(extraFileName);
			}
			return new Properties();
		}
	}

	public override void SaveExtraProperties(string key, Properties p)
	{
		FileName extraFileName = GetExtraFileName(key);
		using (LockPropertyFile())
		{
			Directory.CreateDirectory(extraFileName.GetParentDirectory());
			p.Save(extraFileName);
		}
	}
}
