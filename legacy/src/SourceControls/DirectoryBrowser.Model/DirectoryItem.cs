using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SunEyeVision.SourceCommon.PlatformSDKCS;

namespace SunEyeVision.SourceCommon.DirectoryBrowser.Model;

public class DirectoryItem : INotifyPropertyChanged
{
	public enum ItemType
	{
		Directory,
		File
	}

	public const string LOADING_STR = "...loading...";

	public const string HOME_NAME = "/";

	private bool isSelected;

	private bool isExpanded;

	public DirectoryItem Parent { get; }

	public string Name { get; }

	public string NameInPath => (Type == ItemType.Directory) ? (Name + ((Name == "/") ? string.Empty : "/")) : string.Empty;

	public ObservableCollection<DirectoryItem> Children { get; }

	public ItemType Type { get; }

	public string Size { get; }

	public string DateModified { get; }

	public ImageSource ItemIcon { get; }

	public bool IsSelected
	{
		get
		{
			return isSelected;
		}
		set
		{
			if (value != isSelected)
			{
				isSelected = value;
				NotifyPropertyChanged("IsSelected");
			}
		}
	}

	public bool IsExpanded
	{
		get
		{
			return isExpanded;
		}
		set
		{
			if (value != isExpanded)
			{
				isExpanded = value;
				NotifyPropertyChanged("IsExpanded");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void NotifyPropertyChanged(string propName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propName));
		}
	}

	public DirectoryItem(string name, DirectoryItem parent, ItemType type, string dataModified = "", string size = "")
	{
		Parent = parent;
		Name = name;
		Type = type;
		switch (Type)
		{
		case ItemType.Directory:
			Children = new ObservableCollection<DirectoryItem>();
			if (name != "...loading...")
			{
				Children.Add(new DirectoryItem("...loading...", null, ItemType.Directory));
			}
			Size = size;
			DateModified = dataModified;
			ItemIcon = new BitmapImage(new Uri("Img\\folder.png", UriKind.Relative));
			break;
		default:
			Size = size;
			DateModified = dataModified;
			break;
		}
	}

	public static DirectoryItem GetHome()
	{
		DirectoryItem directoryItem = new DirectoryItem("/", null, ItemType.Directory);
		directoryItem.Children.Clear();
		foreach (DirectoryItem directory in directoryItem.GetDirectories())
		{
			directoryItem.Children.Add(directory);
		}
		return directoryItem;
	}

	protected List<DirectoryItem> GetDirectories()
	{
		List<DirectoryItem> list = new List<DirectoryItem>();
		ImvsSdkDefine.FTP_REMOTE_FILE_LIST_INFO ftpFileInfo = default;
		if (ServerSDKAPI.FtpRemoteFileList(CVmObjectBase.mhandle, GetFullPath() + "/", ref ftpFileInfo))
		{
			for (int i = 0; i < ftpFileInfo.FileNum; i++)
			{
				ImvsSdkDefine.FTP_REMOTE_FILE_INFO fTP_REMOTE_FILE_INFO = (ImvsSdkDefine.FTP_REMOTE_FILE_INFO)Marshal.PtrToStructure(ftpFileInfo.FTPFileInfos + i * Marshal.SizeOf(typeof(ImvsSdkDefine.FTP_REMOTE_FILE_INFO)), typeof(ImvsSdkDefine.FTP_REMOTE_FILE_INFO));
				string name = Encoding.UTF8.GetString(fTP_REMOTE_FILE_INFO.FileName).TrimEnd(default(char));
				string dataModified = Encoding.UTF8.GetString(fTP_REMOTE_FILE_INFO.FileTime).TrimEnd(default(char));
				string text = Encoding.UTF8.GetString(fTP_REMOTE_FILE_INFO.FilePermission).TrimEnd(default(char));
				bool flag = text.StartsWith("d");
				DirectoryItem item = new DirectoryItem(name, this, (!flag) ? ItemType.File : ItemType.Directory, dataModified, flag ? "" : $"{fTP_REMOTE_FILE_INFO.FileSize} KB");
				list.Add(item);
			}
		}
		if (IntPtr.Zero != ftpFileInfo.FTPFileInfos)
		{
			Marshal.FreeHGlobal(ftpFileInfo.FTPFileInfos);
			ftpFileInfo.FTPFileInfos = IntPtr.Zero;
		}
		return list;
	}

	protected string GetFiles(string fileName)
	{
		int nDataLength = 0;
		byte[] dataByte = new byte[0];
		string empty = string.Empty;
		bool flag = ServerSDKAPI.FtpRemoteList(CVmObjectBase.mhandle, fileName, ref nDataLength, ref dataByte);
		if (!flag && nDataLength > 0)
		{
			dataByte = new byte[nDataLength];
			flag = ServerSDKAPI.FtpRemoteList(CVmObjectBase.mhandle, fileName, ref nDataLength, ref dataByte);
		}
		if (flag)
		{
			return Encoding.UTF8.GetString(dataByte);
		}
		return string.Empty;
	}

	public string GetFullPath()
	{
		string text = NameInPath;
		DirectoryItem directoryItem = this;
		while (directoryItem.Parent != null)
		{
			directoryItem = directoryItem.Parent;
			text = directoryItem.NameInPath + text;
		}
		return text;
	}

	public void RefreshChildren()
	{
		if (!(Name != "/") || Children == null)
		{
			return;
		}
		Children.Clear();
		List<DirectoryItem> directories = GetDirectories();
		List<string> list = Children.Select((DirectoryItem a) => a.GetFullPath() + ((a.Type == ItemType.Directory) ? string.Empty : a.Name)).ToList();
		foreach (DirectoryItem item in directories)
		{
			if (!list.Contains(item.GetFullPath() + ((item.Type == ItemType.Directory) ? string.Empty : item.Name)))
			{
				Children.Add(item);
			}
		}
	}

	public DirectoryItem SearchRelativePath(string path)
	{
		List<DirectoryItem> list = new List<DirectoryItem> { this };
		DirectoryItem directoryItem = this;
		directoryItem.RefreshChildren();
		string[] array = path.Split('/');
		foreach (string dirName in array)
		{
			if (dirName != string.Empty)
			{
				if (dirName == "/" && Name == "/")
				{
					return this;
				}
				IEnumerable<DirectoryItem> source = directoryItem.Children.Where((DirectoryItem child) => child.Name == dirName);
				if (source.Count() <= 0)
				{
					return null;
				}
				directoryItem = source.First();
				list.Add(directoryItem);
				if (directoryItem.Children.Where((DirectoryItem child) => child.Name == "...loading...").Count() > 0)
				{
					directoryItem.RefreshChildren();
				}
			}
		}
		foreach (DirectoryItem item in list)
		{
			item.IsExpanded = true;
		}
		return directoryItem;
	}
}
