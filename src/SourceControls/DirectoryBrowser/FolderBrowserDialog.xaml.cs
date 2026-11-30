using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using SunEyeVision.SourceCommon.DirectoryBrowser.Model;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceCommon.PlatformSDKCS;

namespace SunEyeVision.SourceCommon.DirectoryBrowser;

public partial class FolderBrowserDialog : BaseWindow, IComponentConnector
{
	private const string HOME_NAME = "/";

	private AppModel _model = new AppModel();

	private BrowserHistory _history = new BrowserHistory();

	public string FilePath;

	private string initialDirectory = string.Empty;

	private DirectoryItem targetDirectory = null;

	public string InitialDirectory
	{
		get
		{
			return initialDirectory;
		}
		set
		{
			if (initialDirectory != value)
			{
				initialDirectory = value;
			}
		}
	}

	public FolderBrowserDialog()
	{
		InitializeComponent();
		DataContext = _model;
		DirectoryTree.Items.Add(_model.HomeDirectory);
	}

	public override bool? ShowDialog()
	{
		if (!string.IsNullOrWhiteSpace(initialDirectory))
		{
			DirectoryItem directoryItem = _model.HomeDirectory.SearchRelativePath(initialDirectory);
			if (directoryItem != null)
			{
				directoryItem.IsSelected = true;
				directoryItem.IsExpanded = true;
			}
		}
		return base.ShowDialog();
	}

	public string GetDirectoryName()
	{
		return _model.CurrentPath;
	}

	private void _navigateTo(DirectoryItem item, bool isHistoryNav = false)
	{
		_model.CurrentPath = item.GetFullPath();
		if (item.Type != DirectoryItem.ItemType.Directory)
		{
			return;
		}
		_model.CurrentFileName = item.Name;
		_model.CurrentChildren = new ObservableCollection<DirectoryItem>(item.Children.Where((DirectoryItem a) => a.Type == DirectoryItem.ItemType.Directory));
		if (_model.Recent.Where((string path) => path == item.GetFullPath()).Count() == 0)
		{
			_model.Recent.Insert(0, item.GetFullPath());
		}
		if (!isHistoryNav)
		{
			item.RefreshChildren();
			_model.CurrentChildren = new ObservableCollection<DirectoryItem>(item.Children.Where((DirectoryItem a) => a.Type == DirectoryItem.ItemType.Directory));
		}
		_model.DirectoryCount = Enumerable.Count(_model.CurrentChildren);
		_model.FileSize = string.Empty;
		if (!isHistoryNav)
		{
			_history.Add(item);
		}
	}

	private void BackBtn_Click(object sender, RoutedEventArgs e)
	{
		DirectoryItem directoryItem = _history.Back();
		if (directoryItem != null)
		{
			_navigateTo(directoryItem, isHistoryNav: true);
		}
	}

	private void ForwardBtn_Click(object sender, RoutedEventArgs e)
	{
		DirectoryItem directoryItem = _history.Forward();
		if (directoryItem != null)
		{
			_navigateTo(directoryItem, isHistoryNav: true);
		}
	}

	private void HomeBtn_Click(object sender, RoutedEventArgs e)
	{
		_navigateTo(_model.HomeDirectory);
	}

	private void DirectoryTree_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
	{
		DirectoryItem item = e.NewValue as DirectoryItem;
		_navigateTo(item);
	}

	private void DirectoryTree_Expanded(object sender, RoutedEventArgs e)
	{
		if ((e.OriginalSource as TreeViewItem)?.Header is DirectoryItem directoryItem)
		{
			directoryItem.RefreshChildren();
		}
	}

	private void Explorer_MouseDoubleClick(object sender, MouseButtonEventArgs e)
	{
		ListView listView = sender as ListView;
		if (listView.SelectedValue is DirectoryItem { Type: var type } directoryItem)
		{
			switch (type)
			{
			case DirectoryItem.ItemType.Directory:
				_navigateTo(directoryItem);
				break;
			}
		}
	}

	private void Explorer_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		ListView listView = sender as ListView;
		if (listView.SelectedValue is DirectoryItem { Type: DirectoryItem.ItemType.Directory } directoryItem)
		{
			_model.CurrentFileName = directoryItem.Name;
			_model.CurrentPath = directoryItem.GetFullPath();
		}
	}

	private void AddressBar_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			DirectoryItem directoryItem = _model.HomeDirectory.SearchRelativePath(AddressBar.Text);
			if (directoryItem != null)
			{
				_navigateTo(directoryItem);
			}
		}
	}

	private void ConfirmBtn_Click(object sender, RoutedEventArgs e)
	{
		string text = _model.CurrentPath;
		string currentFileName = _model.CurrentFileName;
		if (!text.EndsWith(currentFileName + "/"))
		{
			text += currentFileName;
		}
		if (text.EndsWith("/"))
		{
			text = text.Substring(0, text.Length - 1);
		}
		if (ServerSDKAPI.FtpCheckFileName(CVmObjectBase.mhandle, text))
		{
			MessageBox.Show($"文件夹{text}不存在");
			return;
		}
		FilePath = $"/root/vmtempfiles/ftp{text}";
		DialogResult = true;
		Close();
	}

	private void DirectoryTree_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
	{
		DependencyObject dependencyObject = e.OriginalSource as DependencyObject;
		while (dependencyObject != null && dependencyObject.GetType() != typeof(TreeViewItem))
		{
			dependencyObject = VisualTreeHelper.GetParent(dependencyObject);
		}
		TreeViewItem treeViewItem = dependencyObject as TreeViewItem;
		CreateContextMenu(treeViewItem?.DataContext as DirectoryItem);
		if (treeViewItem != null && treeViewItem.DataContext is DirectoryItem directoryItem)
		{
			targetDirectory = directoryItem;
		}
		else
		{
			targetDirectory = null;
		}
	}

	private void CreateContextMenu(DirectoryItem item)
	{
		if (item == null)
		{
			ContextMenu = null;
			return;
		}
		ContextMenu contextMenu = new ContextMenu();
		MenuItem menuItem = new MenuItem
		{
			Header = "新建文件夹"
		};
		menuItem.Click += MenuItemAdd_Click;
		contextMenu.Items.Add(menuItem);
		if (item.Children.Count == 0)
		{
			MenuItem menuItem2 = new MenuItem
			{
				Header = "删除"
			};
			menuItem2.Click += MenuItemDelete_Click;
			contextMenu.Items.Add(menuItem2);
		}
		if (item.Name != "/")
		{
			MenuItem menuItem3 = new MenuItem
			{
				Header = "重命名"
			};
			menuItem3.Click += MenuItemReName_Click;
			contextMenu.Items.Add(menuItem3);
		}
		ContextMenu = contextMenu;
	}

	private void MenuItemReName_Click(object sender, RoutedEventArgs e)
	{
		if (targetDirectory == null)
		{
			return;
		}
		string fullPath = targetDirectory.GetFullPath();
		NameEditWindow nameEditWindow = new NameEditWindow(targetDirectory.Name);
		if (nameEditWindow.ShowDialog() == true)
		{
			string text = targetDirectory.Parent.GetFullPath() + nameEditWindow.FileName;
			if (!ServerSDKAPI.FtpCheckFileName(CVmObjectBase.mhandle, text))
			{
				MessageBox.Show("名字重复");
			}
			else if (!ServerSDKAPI.FtpRename(CVmObjectBase.mhandle, fullPath, text))
			{
				MessageBox.Show("重命名失败");
			}
			else
			{
				targetDirectory.Parent.RefreshChildren();
			}
		}
	}

	private void MenuItemDelete_Click(object sender, RoutedEventArgs e)
	{
		if (targetDirectory != null)
		{
			string fullPath = targetDirectory.GetFullPath();
			if (!ServerSDKAPI.FtpRemoveDir(CVmObjectBase.mhandle, fullPath))
			{
				MessageBox.Show("删除失败");
			}
			else
			{
				targetDirectory.Parent.RefreshChildren();
			}
		}
	}

	private void MenuItemAdd_Click(object sender, RoutedEventArgs e)
	{
		if (targetDirectory == null)
		{
			return;
		}
		NameEditWindow nameEditWindow = new NameEditWindow(string.Empty);
		if (nameEditWindow.ShowDialog() == true)
		{
			string fileName = nameEditWindow.FileName;
			string text = targetDirectory.GetFullPath() + fileName;
			if (!ServerSDKAPI.FtpCheckFileName(CVmObjectBase.mhandle, text))
			{
				MessageBox.Show("文件已存在");
			}
			else if (!ServerSDKAPI.FtpCreatDir(CVmObjectBase.mhandle, text))
			{
				MessageBox.Show("添加失败");
			}
			else
			{
				targetDirectory.RefreshChildren();
			}
		}
	}

	private void Explorer_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
	{
		ContextMenu = null;
	}

	private void CancelBtn_Click(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}
}
