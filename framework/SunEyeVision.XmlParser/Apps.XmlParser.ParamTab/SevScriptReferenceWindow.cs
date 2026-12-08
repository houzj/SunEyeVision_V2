using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using SunEyeVision.Controls;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 脚本引用程序集对话框（原厂 <c>RefrenceEditUI</c>，由工具栏「编辑引用程序集」打开：
/// <c>ShellRun.xaml:121</c> <c>btnEditRefrences</c> + <c>ShellRun.xaml.cs:524-608</c> <c>EditRefrences_OnClick</c>）。
///
/// 原厂行为：对话框持有引用行副本，可增删；点「确定」后才回写参数 <c>ScriptRefrence</c>，
/// 取消不改动参数。新增时按程序集所在目录判定类型（System / ShellScript / ShellScriptCustom / Core / Platform）。
/// 本实现沿用同一交互，行内直接编辑名称与类型；文件选择与拷贝入库（原厂 <c>CheckRefrence</c>）
/// 依赖产品引用目录口径，尚未落地，故此处不提供文件选择。
/// </summary>
internal sealed class SevScriptReferenceWindow : Window
{
	private readonly ObservableCollection<ScriptReferenceRow> _rows = new ObservableCollection<ScriptReferenceRow>();

	private readonly StackPanel _list = new StackPanel();

	private SevScriptReferenceWindow(IEnumerable<ScriptReferenceRow> rows)
	{
		Title = "编辑引用程序集";
		Width = 520;
		Height = 420;
		MinWidth = 420;
		MinHeight = 280;
		WindowStartupLocation = WindowStartupLocation.CenterOwner;
		ShowInTaskbar = false;

		foreach (ScriptReferenceRow row in rows ?? Array.Empty<ScriptReferenceRow>())
		{
			_rows.Add(new ScriptReferenceRow
			{
				NameA = row.NameA,
				TypeIndexA = row.TypeIndexA
			});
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
		add.Click += (_, _) => _rows.Add(new ScriptReferenceRow());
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

	/// <summary>打开对话框；用户取消返回 null。</summary>
	public static IReadOnlyList<ScriptReferenceRow> Edit(Window owner, IEnumerable<ScriptReferenceRow> rows)
	{
		SevScriptReferenceWindow window = new SevScriptReferenceWindow(rows)
		{
			Owner = owner
		};
		return window.ShowDialog() == true ? window.Result : null;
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
