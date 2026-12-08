using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using SunEyeVision.Controls;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 脚本引用程序集对话框（原厂 <c>RefrenceEditUI</c>，由工具栏「编辑引用程序集」打开：
/// <c>ShellRun.xaml:121</c> <c>btnEditRefrences</c> + <c>ShellRun.xaml.cs:524-608</c> <c>EditRefrences_OnClick</c>）。
///
/// 原厂行为：对话框持有引用行副本，可增删；点「确定」后才回写参数 <c>ScriptRefrence</c>，
/// 取消不改动参数。新增时校验托管程序集并按所在目录判定类型（System / ShellScript / ShellScriptCustom / Core / Platform），
/// 外部 DLL 拷进产品引用库目录后只按文件名引用；清单为空时按控件给的默认项补（原厂 ShellRun.xaml.cs:548-577）。
/// </summary>
internal sealed class SevScriptReferenceWindow : Window
{
	private readonly ObservableCollection<ScriptReferenceRow> _rows = new ObservableCollection<ScriptReferenceRow>();

	private readonly StackPanel _list = new StackPanel();

	private SevScriptReferenceWindow(
		IEnumerable<ScriptReferenceRow> rows,
		IReadOnlyList<(string Name, int TypeValue)> defaults)
	{
		Title = "编辑引用程序集";
		Width = 520;
		Height = 420;
		MinWidth = 420;
		MinHeight = 280;
		WindowStartupLocation = WindowStartupLocation.CenterOwner;
		ShowInTaskbar = false;

		List<ScriptReferenceRow> seed = new List<ScriptReferenceRow>();
		foreach (ScriptReferenceRow row in rows ?? Array.Empty<ScriptReferenceRow>())
		{
			seed.Add(new ScriptReferenceRow
			{
				NameA = row.NameA,
				TypeIndexA = row.TypeIndexA
			});
		}
		if (seed.Count == 0 && defaults != null)
		{
			// 原厂 ShellRun.xaml.cs:548-577：清单为空时补默认项（C# 脚本含脚本 API 程序集）。
			foreach ((string name, int typeValue) in defaults)
			{
				seed.Add(new ScriptReferenceRow { NameA = name, TypeIndexA = ScriptReferenceRow.IndexOfValue(typeValue) });
			}
		}
		foreach (ScriptReferenceRow row in seed)
		{
			_rows.Add(row);
		}

		Grid root = new Grid { Margin = new Thickness(12) };
		root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
		root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

		Grid header = new Grid { Margin = new Thickness(0, 0, 0, 4) };
		header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
		header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
		header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(32) });
		AddText(header, 0, "程序集名称");
		AddText(header, 1, "类型");
		Grid.SetRow(header, 0);
		root.Children.Add(header);

		ScrollViewer scroll = new ScrollViewer
		{
			VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
			Content = _list
		};
		Grid.SetRow(scroll, 1);
		root.Children.Add(scroll);

		StackPanel buttons = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			HorizontalAlignment = HorizontalAlignment.Right,
			Margin = new Thickness(0, 10, 0, 0)
		};
		Button add = new Button { Content = "添加", Width = 70 };
		Button ok = new Button { Content = "确定", Width = 70, Margin = new Thickness(8, 0, 0, 0), IsDefault = true };
		Button cancel = new Button { Content = "取消", Width = 70, Margin = new Thickness(8, 0, 0, 0), IsCancel = true };
		add.Click += OnAdd;
		ok.Click += OnOk;
		buttons.Children.Add(add);
		buttons.Children.Add(ok);
		buttons.Children.Add(cancel);
		Grid.SetRow(buttons, 2);
		root.Children.Add(buttons);

		_rows.CollectionChanged += (_, _) => RebuildRows();
		RebuildRows();
		Content = root;
	}

	/// <summary>确定后的引用行（取消时为 null）。</summary>
	public IReadOnlyList<ScriptReferenceRow> Result { get; private set; }

	/// <summary>打开对话框；用户取消返回 null。<paramref name="defaults"/> 仅在清单为空时用于补默认项。</summary>
	public static IReadOnlyList<ScriptReferenceRow> Edit(
		Window owner,
		IEnumerable<ScriptReferenceRow> rows,
		IReadOnlyList<(string Name, int TypeValue)> defaults)
	{
		SevScriptReferenceWindow window = new SevScriptReferenceWindow(rows, defaults)
		{
			Owner = owner
		};
		return window.ShowDialog() == true ? window.Result : null;
	}

	/// <summary>
	/// 「添加」：选托管程序集（原厂 <c>RefrenceEditUI.BtnAdd_Click</c> 的 OpenFileDialog + *.dll）。
	/// 已在程序目录/引用库目录里的直接按文件名引用；外部 DLL 先拷进引用库再按文件名引用
	/// （原厂 CheckRefrence 同语义：参数只存名称，文件由产品目录承载）。
	/// 非托管或拷贝失败都显式提示，不加入清单。
	/// </summary>
	private void OnAdd(object sender, RoutedEventArgs e)
	{
		Microsoft.Win32.OpenFileDialog dialog = new Microsoft.Win32.OpenFileDialog
		{
			Filter = "程序集 (*.dll)|*.dll",
			Multiselect = true,
			CheckFileExists = true
		};
		if (Owner == null)
		{
			dialog.ShowDialog();
		}
		else
		{
			dialog.ShowDialog(Owner);
		}
		string[] files = dialog.FileNames;
		if (files == null || files.Length == 0)
		{
			return;
		}
		foreach (string file in files)
		{
			if (!TryArchive(file, out string name, out int typeIndex))
			{
				continue;
			}
			if (_rows.Any(row => string.Equals(row.NameA, name, StringComparison.OrdinalIgnoreCase)))
			{
				continue;
			}
			_rows.Add(new ScriptReferenceRow { NameA = name, TypeIndexA = typeIndex });
		}
	}

	/// <summary>校验托管程序集并归档到引用库；返回参数里要写的文件名与类型索引。</summary>
	private static bool TryArchive(string sourcePath, out string name, out int typeIndex)
	{
		name = Path.GetFileName(sourcePath);
		typeIndex = 4;
		try
		{
			AssemblyName.GetAssemblyName(sourcePath);
		}
		catch (Exception ex) when (ex is BadImageFormatException || ex is FileLoadException || ex is IOException)
		{
			SevMessageBox.Show($"不是可引用的托管程序集：{name}", MessageIcons.Error);
			return false;
		}
		string appDirectory = AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar);
		string referenceDirectory = SevScriptReferencePaths.Directory;
		string sourceDirectory = Path.GetDirectoryName(sourcePath) ?? string.Empty;
		if (string.Equals(sourceDirectory.TrimEnd(Path.DirectorySeparatorChar), appDirectory, StringComparison.OrdinalIgnoreCase)
			|| string.Equals(sourceDirectory.TrimEnd(Path.DirectorySeparatorChar), referenceDirectory.TrimEnd(Path.DirectorySeparatorChar), StringComparison.OrdinalIgnoreCase))
		{
			// 已在产品目录内：原厂对脚本目录下的程序集按「模块脚本」归类。
			typeIndex = 3;
			return true;
		}
		try
		{
			System.IO.Directory.CreateDirectory(referenceDirectory);
			File.Copy(sourcePath, Path.Combine(referenceDirectory, name), overwrite: true);
			return true;
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
		{
			SevMessageBox.Show($"复制引用程序集失败：{name}\r\n{ex.Message}", MessageIcons.Error);
			return false;
		}
	}

	private void OnOk(object sender, RoutedEventArgs e)
	{
		List<ScriptReferenceRow> result = new List<ScriptReferenceRow>(_rows.Count);
		foreach (ScriptReferenceRow row in _rows)
		{
			if (string.IsNullOrWhiteSpace(row.NameA))
			{
				continue;
			}
			result.Add(row);
		}
		Result = result;
		DialogResult = true;
	}

	private void RebuildRows()
	{
		_list.Children.Clear();
		foreach (ScriptReferenceRow row in _rows)
		{
			_list.Children.Add(BuildRow(row));
		}
	}

	private UIElement BuildRow(ScriptReferenceRow row)
	{
		Grid grid = new Grid { Margin = new Thickness(0, 2, 0, 2) };
		grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
		grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
		grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(32) });

		TextBox name = new TextBox { Height = 26, Margin = new Thickness(0, 0, 6, 0), Text = row.NameA };
		name.TextChanged += (_, _) => row.NameA = name.Text;
		Grid.SetColumn(name, 0);
		grid.Children.Add(name);

		ComboBox type = new ComboBox
		{
			Height = 26,
			Margin = new Thickness(0, 0, 6, 0),
			ItemsSource = row.TypeNames,
			SelectedIndex = row.TypeIndexA
		};
		type.SelectionChanged += (_, _) => row.TypeIndexA = type.SelectedIndex;
		Grid.SetColumn(type, 1);
		grid.Children.Add(type);

		Button delete = new Button { Width = 22, Height = 22, Content = "×" };
		delete.Click += (_, _) => _rows.Remove(row);
		Grid.SetColumn(delete, 2);
		grid.Children.Add(delete);
		return grid;
	}

	private static void AddText(Grid grid, int column, string text)
	{
		TextBlock block = new TextBlock { Text = text, VerticalAlignment = VerticalAlignment.Center };
		Grid.SetColumn(block, column);
		grid.Children.Add(block);
	}
}
