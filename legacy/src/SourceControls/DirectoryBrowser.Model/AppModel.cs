using System.Collections.ObjectModel;
using System.ComponentModel;

namespace SunEyeVision.SourceCommon.DirectoryBrowser.Model;

internal class AppModel : INotifyPropertyChanged
{
	private ObservableCollection<string> _recent;

	private ObservableCollection<DirectoryItem> _curChildren;

	private string _currentPath;

	private int _dirCount;

	private int _fileCount;

	private string _fileSize;

	private DirectoryItem _dirItems;

	private string _currentFileName;

	protected ObservableCollection<string> _acutalFileNames;

	public ObservableCollection<string> Recent
	{
		get
		{
			return _recent;
		}
		set
		{
			_recent = value;
			NotifyPropertyChanged("History");
		}
	}

	public ObservableCollection<DirectoryItem> CurrentChildren
	{
		get
		{
			return _curChildren;
		}
		set
		{
			_curChildren = value;
			NotifyPropertyChanged("CurrentChildren");
		}
	}

	public string CurrentPath
	{
		get
		{
			return _currentPath;
		}
		set
		{
			_currentPath = value;
			NotifyPropertyChanged("CurrentPath");
		}
	}

	public int DirectoryCount
	{
		get
		{
			return _dirCount;
		}
		set
		{
			_dirCount = value;
			NotifyPropertyChanged("DirectoryCount");
		}
	}

	public int FileCount
	{
		get
		{
			return _fileCount;
		}
		set
		{
			_fileCount = value;
			NotifyPropertyChanged("FileCount");
		}
	}

	public string FileSize
	{
		get
		{
			return _fileSize;
		}
		set
		{
			_fileSize = value;
			NotifyPropertyChanged("FileSize");
		}
	}

	public DirectoryItem HomeDirectory
	{
		get
		{
			return _dirItems;
		}
		set
		{
			_dirItems = value;
			NotifyPropertyChanged("DirectoryItems");
		}
	}

	public string CurrentFileName
	{
		get
		{
			return _currentFileName;
		}
		set
		{
			_currentFileName = value;
			NotifyPropertyChanged("CurrentFileName");
		}
	}

	public ObservableCollection<string> AcutalFileNames
	{
		get
		{
			return _acutalFileNames;
		}
		set
		{
			_acutalFileNames = value;
			NotifyPropertyChanged("AcutalFileNames");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public AppModel()
	{
		_recent = new ObservableCollection<string>();
		_dirItems = DirectoryItem.GetHome();
		_currentPath = _dirItems.NameInPath;
		_acutalFileNames = new ObservableCollection<string>();
	}

	private void NotifyPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
