using System;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using System.Xml.Serialization;
using SunEyeVision.Log;
using SunEyeVision.FrontendUI.Design.Controls;

namespace SunEyeVision.FrontendUI.Design.Tool;

public class DesignTemplateData : INotifyPropertyChanged, IDisposable, ICloneable
{
	private int id;

	private string _templateName;

	private string _createdBy;

	private string _description;

	private string _usageScenarios;

	private string _creationTime;

	private string _filePath;

	private string _templateInfoFilePath;

	private string _templateImagePath;

	private BitmapImage _templateBitmapImage;

	private string _strRoot;

	private FrontendWindow _templateWindow;

	private DependencyObject _templateTitleBar;

	private object _templateDockControl;

	private bool _IsChecked;

	private double _TemplateWidth;

	private double _TemplateHeight;

	private bool disposedValue = false;

	public int ID
	{
		get
		{
			return id;
		}
		set
		{
			if (id != value)
			{
				id = value;
				OnPropertyChanged("ID");
			}
		}
	}

	public string TemplateName
	{
		get
		{
			return _templateName;
		}
		set
		{
			if (!(_templateName == value))
			{
				_templateName = value;
				OnPropertyChanged("TemplateName");
			}
		}
	}

	public string CreatedBy
	{
		get
		{
			return _createdBy;
		}
		set
		{
			if (!(_createdBy == value))
			{
				_createdBy = value;
				OnPropertyChanged("CreatedBy");
			}
		}
	}

	public string Description
	{
		get
		{
			return _description;
		}
		set
		{
			if (!(_description == value))
			{
				_description = value;
				OnPropertyChanged("Description");
			}
		}
	}

	public string UsageScenarios
	{
		get
		{
			return _usageScenarios;
		}
		set
		{
			if (!(_usageScenarios == value))
			{
				_usageScenarios = value;
				OnPropertyChanged("UsageScenarios");
			}
		}
	}

	public string CreationTime
	{
		get
		{
			return _creationTime;
		}
		set
		{
			if (!(_creationTime == value))
			{
				_creationTime = value;
				OnPropertyChanged("CreationTime");
			}
		}
	}

	public string FilePath
	{
		get
		{
			return _filePath;
		}
		set
		{
			if (!(_filePath == value))
			{
				_filePath = value;
				OnPropertyChanged("FilePath");
			}
		}
	}

	public string TemplateXMLInfoFilePath
	{
		get
		{
			return _templateInfoFilePath;
		}
		set
		{
			if (!(_templateInfoFilePath == value))
			{
				_templateInfoFilePath = value;
				OnPropertyChanged("TemplateXMLInfoFilePath");
			}
		}
	}

	public string TemplateImagePath
	{
		get
		{
			return _templateImagePath;
		}
		set
		{
			if (!(_templateImagePath == value))
			{
				_templateImagePath = value;
				OnPropertyChanged("TemplateImagePath");
			}
		}
	}

	[XmlIgnore]
	public BitmapImage TemplateBitmapImage
	{
		get
		{
			return _templateBitmapImage;
		}
		set
		{
			if (_templateBitmapImage != value)
			{
				_templateBitmapImage = value;
				OnPropertyChanged("TemplateBitmapImage");
			}
		}
	}

	[XmlIgnore]
	public string StrRoot
	{
		get
		{
			return _strRoot;
		}
		set
		{
			if (!(_strRoot == value))
			{
				_strRoot = value;
				OnPropertyChanged("StrRoot");
			}
		}
	}

	[XmlIgnore]
	public FrontendWindow TemplateWindow
	{
		get
		{
			return _templateWindow;
		}
		set
		{
			_templateWindow = value;
			OnPropertyChanged("TemplateWindow");
		}
	}

	[XmlIgnore]
	public DependencyObject TemplateTitleBar
	{
		get
		{
			return _templateTitleBar;
		}
		set
		{
			_templateTitleBar = value;
			OnPropertyChanged("TemplateTitleBar");
		}
	}

	[XmlIgnore]
	public object TemplateDockControl
	{
		get
		{
			return _templateDockControl;
		}
		set
		{
			_templateDockControl = value;
			OnPropertyChanged("TemplateDockControl");
		}
	}

	[XmlIgnore]
	public bool IsChecked
	{
		get
		{
			return _IsChecked;
		}
		set
		{
			if (_IsChecked != value)
			{
				_IsChecked = value;
				OnPropertyChanged("IsChecked");
			}
		}
	}

	public double TemplateWidth
	{
		get
		{
			return _TemplateWidth;
		}
		set
		{
			if (_TemplateWidth != value)
			{
				_TemplateWidth = value;
				OnPropertyChanged("TemplateWidth");
			}
		}
	}

	public double TemplateHeight
	{
		get
		{
			return _TemplateHeight;
		}
		set
		{
			if (_TemplateHeight != value)
			{
				_TemplateHeight = value;
				OnPropertyChanged("TemplateHeight");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void OnPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	~DesignTemplateData()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposedValue)
		{
			return;
		}
		if (disposing)
		{
			if (TemplateWindow != null)
			{
				TemplateWindow.Close();
				TemplateWindow = null;
			}
			if (TemplateDockControl != null)
			{
				TemplateDockControl = null;
			}
			if (TemplateTitleBar != null)
			{
				TemplateTitleBar = null;
			}
		}
		disposedValue = true;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	public object LightClone()
	{
		return new DesignTemplateData
		{
			id = id,
			_templateName = _templateName,
			_createdBy = _createdBy,
			_description = _description,
			_usageScenarios = _usageScenarios,
			_creationTime = _creationTime,
			_filePath = _filePath,
			_strRoot = _strRoot,
			_IsChecked = _IsChecked,
			TemplateWidth = TemplateWidth,
			TemplateHeight = TemplateHeight,
			_templateImagePath = _templateImagePath
		};
	}

	public object Clone()
	{
		DesignTemplateData designTemplateData = new DesignTemplateData
		{
			id = id,
			_templateName = _templateName,
			_createdBy = _createdBy,
			_description = _description,
			_usageScenarios = _usageScenarios,
			_creationTime = _creationTime,
			_filePath = _filePath,
			_strRoot = _strRoot,
			_IsChecked = _IsChecked,
			TemplateWidth = TemplateWidth,
			TemplateHeight = TemplateHeight,
			_templateImagePath = _templateImagePath
		};
		try
		{
			if (!string.IsNullOrEmpty(_strRoot))
			{
				FrontendWindow frontendWindow = (FrontendWindow)XamlReader.Parse(_strRoot);
				if (frontendWindow != null)
				{
					designTemplateData._templateWindow = frontendWindow;
					designTemplateData._templateTitleBar = frontendWindow.TitleBar;
					designTemplateData._templateDockControl = frontendWindow.Content;
					designTemplateData.TemplateWidth = frontendWindow.Width;
					designTemplateData.TemplateHeight = frontendWindow.Height;
					frontendWindow.VerticalAlignment = VerticalAlignment.Stretch;
					frontendWindow.HorizontalAlignment = HorizontalAlignment.Stretch;
					frontendWindow.Height = double.NaN;
					frontendWindow.Width = double.NaN;
				}
			}
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
		return designTemplateData;
	}

	public static string CopyImageToCache(string sourcePath)
	{
		string saveFolderCache = DesignTemplateHelper.SaveFolderCache;
		if (!Directory.Exists(saveFolderCache))
		{
			Directory.CreateDirectory(saveFolderCache);
		}
		string text = Path.Combine(saveFolderCache, sourcePath);
		File.Copy(sourcePath, text, overwrite: true);
		return text;
	}

	public BitmapImage LoadImageFromSourceAnsy(string sourcePath)
	{
		if (string.IsNullOrWhiteSpace(sourcePath) || TemplateBitmapImage != null)
		{
			return null;
		}
		BitmapImage bitmapImage = null;
		byte[] array;
		using (FileStream fileStream = new FileStream(sourcePath, FileMode.Open, FileAccess.Read, FileShare.Read))
		{
			array = new byte[fileStream.Length];
			fileStream.Read(array, 0, array.Length);
		}
		if (array != null)
		{
			try
			{
				bitmapImage = new BitmapImage();
				bitmapImage.BeginInit();
				bitmapImage.StreamSource = new MemoryStream(array);
				bitmapImage.EndInit();
			}
			catch (Exception message)
			{
				LogHelper.frontedLog.Error(message);
			}
		}
		return bitmapImage;
	}
}
