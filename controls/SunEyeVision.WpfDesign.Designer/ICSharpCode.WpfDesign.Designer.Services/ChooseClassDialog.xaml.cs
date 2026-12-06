using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Reflection;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using ICSharpCode.WpfDesign.Designer.themes;

namespace ICSharpCode.WpfDesign.Designer.Services;

/// <summary>
/// ChooseClassDialog
/// </summary>
public partial class ChooseClassDialog : Window, IComponentConnector
{
	public static DependencyPropertyKey IsSelectionActivePropertyKey = (DependencyPropertyKey)(typeof(Selector).GetField("IsSelectionActivePropertyKey", BindingFlags.Static | BindingFlags.NonPublic)?.GetValue(null));

	public ChooseClassDialog(ChooseClass core)
	{
		DataContext = core;
		SpecialInitializeComponent();
		uxFilter.Focus();
		uxList.MouseDoubleClick += uxList_MouseDoubleClick;
		uxOk.Click += delegate
		{
			Ok();
		};
		AddHandler(Keyboard.GotKeyboardFocusEvent, (KeyboardFocusChangedEventHandler)((object sender, KeyboardFocusChangedEventArgs e) =>
		{
			uxList.SetValue(IsSelectionActivePropertyKey, true);
		}), handledEventsToo: true);
	}

	/// <summary>
	/// Fixes InitializeComponent with multiple Versions of same Assembly loaded
	/// </summary>
	public void SpecialInitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri(VersionedAssemblyResourceDictionary.GetXamlNameForType(GetType()), UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
		InitializeComponent();
	}

	protected override void OnPreviewKeyDown(KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			Ok();
			e.Handled = true;
		}
		else if (e.Key == Key.Up)
		{
			uxList.SelectedIndex = Math.Max(0, uxList.SelectedIndex - 1);
			e.Handled = true;
		}
		else if (e.Key == Key.Down)
		{
			uxList.SelectedIndex++;
			e.Handled = true;
		}
	}

	private void uxList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
	{
		if (e.OriginalSource is FrameworkElement frameworkElement && frameworkElement.DataContext is Type)
		{
			Ok();
		}
	}

	private void Ok()
	{
		DialogResult = true;
		Close();
	}
}
