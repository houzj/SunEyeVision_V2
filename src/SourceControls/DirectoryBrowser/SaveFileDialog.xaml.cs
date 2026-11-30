using System.Collections;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.SourceCommon.DirectoryBrowser.Model;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceCommon.PlatformSDKCS;

namespace SunEyeVision.SourceCommon.DirectoryBrowser;

public partial class SaveFileDialog : BaseWindow, IComponentConnector
{
	private const string HOME_NAME = "/";

	private AppModel _model = new AppModel();

	private BrowserHistory _history = new BrowserHistory();

	public string FilePath;

	internal ObservableCollection<string> filters = new ObservableCollection<string> { "所有文件|*.*" };

	private string filter;

	private string initialDirectory = string.Empty;

	private DirectoryItem targetDirectory = null;

	private string extension = string.Empty;

	public string Filter
	{
		get
		{
			return filter;
		}
		set
		{
			if (value != filter)
			{
				filter = value;
				filters.Clear();
				filters.Add(filter);
				if (filters.Count == 1)
				{
					FilterComboBox.SelectedIndex = 0;
				}
			}
		}
	}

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

	public SaveFileDialog()
	{
		InitializeComponent();
		DataContext = _model;
		DirectoryTree.Items.Add(_model.HomeDirectory);
	}

	public override bool? ShowDialog()
	{
		FilterComboBox.ItemsSource = filters;
		FilterComboBox.SelectedIndex = 0;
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

	public string GetFilename(bool containsExtension = false)
	{
		string currentFileName = _model.CurrentFileName;
		if (!containsExtension && currentFileName.Contains("."))
		{
			int num = currentFileName.LastIndexOf(".");
			if (num != -1)
			{
				string text = currentFileName.Substring(num);
				if (extension != null && extension == text)
				{
					return currentFileName.Substring(0, num);
				}
			}
		}
		return currentFileName;
	}

	private void _navigateTo(DirectoryItem item, bool isHistoryNav = false)
	{
		_model.CurrentPath = item.GetFullPath();
		if (item.Type == DirectoryItem.ItemType.File)
		{
			_model.CurrentFileName = item.Name;
		}
		if (item.Type != DirectoryItem.ItemType.Directory)
		{
			return;
		}
		_model.CurrentChildren = new ObservableCollection<DirectoryItem>(item.Children.Where((DirectoryItem a) => a.Type == DirectoryItem.ItemType.Directory || (a.Type == DirectoryItem.ItemType.File && a.Name.EndsWith(extension))));
		if (_model.Recent.Where((string path) => path == item.GetFullPath()).Count() == 0)
		{
			_model.Recent.Insert(0, item.GetFullPath());
		}
		if (!isHistoryNav)
		{
			item.RefreshChildren();
			_model.CurrentChildren = new ObservableCollection<DirectoryItem>(item.Children.Where((DirectoryItem a) => a.Type == DirectoryItem.ItemType.Directory || (a.Type == DirectoryItem.ItemType.File && a.Name.EndsWith(extension))));
		}
		_model.DirectoryCount = _model.CurrentChildren.Where((DirectoryItem child) => child.Type == DirectoryItem.ItemType.Directory).Count();
		_model.FileCount = _model.CurrentChildren.Where((DirectoryItem child) => child.Type == DirectoryItem.ItemType.File).Count();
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
		if (!(listView.SelectedValue is DirectoryItem { Type: var type } directoryItem))
		{
			return;
		}
		switch (type)
		{
		case DirectoryItem.ItemType.Directory:
			_navigateTo(directoryItem);
			return;
		}
		_model.CurrentFileName = directoryItem.Name;
		_model.CurrentPath = directoryItem.GetFullPath();
		FilePath = "/root/vmtempfiles/ftp" + directoryItem.GetFullPath() + directoryItem.Name;
		if (MessageBox.Show("文件已存在，是否替换?", "", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
		{
			DialogResult = true;
			Close();
		}
	}

	private void Explorer_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		ListView listView = sender as ListView;
		IList list = listView?.SelectedItems;
		if (!(listView.SelectedValue is DirectoryItem directoryItem) || list == null || directoryItem.Type != DirectoryItem.ItemType.File)
		{
			return;
		}
		if (list.Count == 1)
		{
			_model.CurrentFileName = directoryItem.Name;
		}
		else
		{
			string text = string.Empty;
			foreach (object item in list)
			{
				if (item is DirectoryItem { Type: DirectoryItem.ItemType.File } directoryItem2)
				{
					text += $"\"{directoryItem2.Name}\" ";
				}
			}
			_model.CurrentFileName = text;
		}
		_model.CurrentPath = directoryItem.GetFullPath();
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

	private void SaveBtn_Click(object sender, RoutedEventArgs e)
	{
		if (!string.IsNullOrWhiteSpace(_model.CurrentFileName))
		{
			string text = _model.CurrentPath + _model.CurrentFileName;
			if (!string.IsNullOrWhiteSpace(extension) && extension != ".*" && !text.EndsWith(extension))
			{
				text += extension;
			}
			if (ServerSDKAPI.FtpCheckFileName(CVmObjectBase.mhandle, text) || MessageBox.Show(AppLocalizationService.GetLang("是否覆盖存储？"), "", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
			{
				FilePath = "/root/vmtempfiles/ftp" + text;
				DialogResult = true;
				Close();
			}
		}
	}

	private void CancelBtn_Click(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}

	private void FilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		object obj = (sender as ComboBox)?.SelectedItem;
		if (obj is string text && text.Contains("."))
		{
			extension = text.Substring(text.LastIndexOf("."));
		}
	}
}
