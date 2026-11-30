using System.Collections.Generic;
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

public partial class OpenFileDialog : BaseWindow, IComponentConnector
{
	private const string HOME_NAME = "/";

	private AppModel _model = new AppModel();

	private BrowserHistory _history = new BrowserHistory();

	private string filter;

	private string initialDirectory = string.Empty;

	internal ObservableCollection<string> filters = new ObservableCollection<string>();

	private bool checkFileExists = true;

	private DirectoryItem targetDirectory = null;

	private List<string> extensionList = new List<string>();

	public string[] FileNames { get; private set; }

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

	public bool CheckFileExists
	{
		get
		{
			return checkFileExists;
		}
		set
		{
			if (value != checkFileExists)
			{
				checkFileExists = value;
			}
		}
	}

	public OpenFileDialog()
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
		_model.CurrentChildren = new ObservableCollection<DirectoryItem>(item.Children.Where((DirectoryItem a) => a.Type == DirectoryItem.ItemType.Directory || (a.Type == DirectoryItem.ItemType.File && a.Name.Contains(".") && extensionList.Contains(a.Name.Substring(a.Name.LastIndexOf("."))))));
		if (_model.Recent.Where((string path) => path == item.GetFullPath()).Count() == 0)
		{
			_model.Recent.Insert(0, item.GetFullPath());
		}
		if (!isHistoryNav)
		{
			item.RefreshChildren();
			_model.CurrentChildren = new ObservableCollection<DirectoryItem>(item.Children.Where((DirectoryItem a) => a.Type == DirectoryItem.ItemType.Directory || (a.Type == DirectoryItem.ItemType.File && a.Name.Contains(".") && extensionList.Contains(a.Name.Substring(a.Name.LastIndexOf("."))))));
		}
		_model.DirectoryCount = _model.CurrentChildren.Where((DirectoryItem child) => child.Type == DirectoryItem.ItemType.Directory).Count();
		_model.FileCount = _model.CurrentChildren.Where((DirectoryItem child) => child.Type == DirectoryItem.ItemType.File).Count();
		_model.FileSize = string.Empty;
		if (!isHistoryNav)
		{
			_history.Add(item);
		}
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
				string item = currentFileName.Substring(num);
				if (extensionList != null && extensionList.Contains(item))
				{
					return currentFileName.Substring(0, num);
				}
			}
		}
		return currentFileName;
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
				return;
			}
			_model.CurrentFileName = directoryItem.Name;
			_model.CurrentPath = directoryItem.GetFullPath();
			FileNames = new string[1] { "/root/vmtempfiles/ftp" + directoryItem.GetFullPath() + directoryItem.Name };
			DialogResult = true;
			Close();
		}
	}

	private void Explorer_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!(sender is ListView { SelectedItems: var selectedItems, SelectedValue: DirectoryItem selectedValue }) || selectedItems == null || selectedValue.Type != DirectoryItem.ItemType.File)
		{
			return;
		}
		_model.AcutalFileNames.Clear();
		if (selectedItems.Count == 1)
		{
			_model.CurrentFileName = selectedValue.Name;
			_model.AcutalFileNames.Add(selectedValue.Name);
		}
		else
		{
			string text = string.Empty;
			foreach (object item in selectedItems)
			{
				if (item is DirectoryItem { Type: DirectoryItem.ItemType.File } directoryItem)
				{
					text += $"\"{directoryItem.Name}\" ";
					_model.AcutalFileNames.Add(directoryItem.Name);
				}
			}
			_model.CurrentFileName = text;
		}
		_model.CurrentPath = selectedValue.GetFullPath();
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
		if (string.IsNullOrWhiteSpace(_model.CurrentFileName))
		{
			return;
		}
		string currentPath = _model.CurrentPath;
		List<string> list = new List<string>();
		if (_model.AcutalFileNames.Count > 0)
		{
			foreach (string acutalFileName in _model.AcutalFileNames)
			{
				if (string.IsNullOrWhiteSpace(acutalFileName))
				{
					continue;
				}
				string text = currentPath + ((acutalFileName.StartsWith("\"") && acutalFileName.EndsWith("\"")) ? acutalFileName.Substring(1, acutalFileName.Length - 2) : acutalFileName);
				if (extensionList.Count > 0)
				{
					if (!text.Contains("."))
					{
						text += extensionList[0];
					}
					else
					{
						string item = text.Substring(text.LastIndexOf("."));
						if (!extensionList.Contains(item))
						{
							text += extensionList[0];
						}
					}
				}
				if (CheckFileExists && ServerSDKAPI.FtpCheckFileName(CVmObjectBase.mhandle, text))
				{
					MessageBox.Show($"文件{text}不存在");
					return;
				}
				list.Add($"/root/vmtempfiles/ftp{text}");
			}
		}
		else
		{
			string text2 = currentPath + _model.CurrentFileName;
			if (extensionList.Count > 0)
			{
				if (!text2.Contains("."))
				{
					text2 += extensionList[0];
				}
				else
				{
					string item2 = text2.Substring(text2.LastIndexOf("."));
					if (!extensionList.Contains(item2))
					{
						text2 += extensionList[0];
					}
				}
			}
			if (CheckFileExists && ServerSDKAPI.FtpCheckFileName(CVmObjectBase.mhandle, text2))
			{
				MessageBox.Show($"文件{text2}不存在");
				return;
			}
			list.Add($"/root/vmtempfiles/ftp{text2}");
		}
		DialogResult = true;
		FileNames = list.ToArray();
		Close();
	}

	private void CancelBtn_Click(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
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

	private void FilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		object obj = (sender as ComboBox)?.SelectedItem;
		if (!(obj is string text) || !text.Contains("|"))
		{
			return;
		}
		string[] array = text.Split('|');
		if (array.Count() != 2)
		{
			return;
		}
		string text2 = array[1];
		string[] array2 = text2.Split(';');
		string[] array3 = array2;
		foreach (string text3 in array3)
		{
			if (text3.Contains("."))
			{
				extensionList.Add(text3.Substring(text3.LastIndexOf(".")));
			}
		}
	}
}
