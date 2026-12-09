using System;
using System.Collections.Generic;

namespace SunEyeVision.CodeBuild;

[Serializable]
public sealed class StartupSettings
{
	private bool useSharpDevelopErrorHandler = true;

	private string applicationName = "VM";

	private string applicationRootPath;

	private string oriApplicationRootPath;

	private bool allowAddInConfigurationAndExternalAddIns = true;

	private bool allowUserAddIns;

	private string propertiesName;

	private string configDirectory;

	private string dataDirectory;

	private string domPersistencePath;

	private string resourceAssemblyName = "SunEyeVision.CodeBuild";

	internal List<string> addInDirectories = new List<string>();

	internal List<string> addInFiles = new List<string>();

	public string ResourceAssemblyName
	{
		get
		{
			return resourceAssemblyName;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			resourceAssemblyName = value;
		}
	}

	public bool UseSharpDevelopErrorHandler
	{
		get
		{
			return useSharpDevelopErrorHandler;
		}
		set
		{
			useSharpDevelopErrorHandler = value;
		}
	}

	public bool AllowAddInConfigurationAndExternalAddIns
	{
		get
		{
			return allowAddInConfigurationAndExternalAddIns;
		}
		set
		{
			allowAddInConfigurationAndExternalAddIns = value;
		}
	}

	public bool AllowUserAddIns
	{
		get
		{
			return allowUserAddIns;
		}
		set
		{
			allowUserAddIns = value;
		}
	}

	public string ApplicationName
	{
		get
		{
			return applicationName;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			applicationName = value;
		}
	}

	public string ApplicationRootPath
	{
		get
		{
			return applicationRootPath;
		}
		set
		{
			applicationRootPath = value;
		}
	}

	public string OriApplicationRootPath
	{
		get
		{
			return oriApplicationRootPath;
		}
		set
		{
			oriApplicationRootPath = value;
		}
	}

	public string ConfigDirectory
	{
		get
		{
			return configDirectory;
		}
		set
		{
			configDirectory = value;
		}
	}

	public string DataDirectory
	{
		get
		{
			return dataDirectory;
		}
		set
		{
			dataDirectory = value;
		}
	}

	public string PropertiesName
	{
		get
		{
			return propertiesName;
		}
		set
		{
			propertiesName = value;
		}
	}

	public string DomPersistencePath
	{
		get
		{
			return domPersistencePath;
		}
		set
		{
			domPersistencePath = value;
		}
	}

	public void AddAddInsFromDirectory(string addInDir)
	{
		if (addInDir == null)
		{
			throw new ArgumentNullException("addInDir");
		}
		addInDirectories.Add(addInDir);
	}

	public void AddAddInFile(string addInFile)
	{
		if (addInFile == null)
		{
			throw new ArgumentNullException("addInFile");
		}
		addInFiles.Add(addInFile);
	}
}
