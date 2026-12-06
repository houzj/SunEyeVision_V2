using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using ICSharpCode.WpfDesign.Designer.themes;

namespace ICSharpCode.WpfDesign.Designer.OutlineView;

/// <summary>
/// Outline
/// </summary>
public partial class Outline : UserControl, IComponentConnector
{
	public static readonly DependencyProperty RootProperty = DependencyProperty.Register("Root", typeof(IOutlineNode), typeof(Outline));

	public IOutlineNode Root
	{
		get
		{
			return (IOutlineNode)GetValue(RootProperty);
		}
		set
		{
			SetValue(RootProperty, value);
		}
	}

	public object OutlineContent => this;

	public Outline()
	{
		SpecialInitializeComponent();
		this.AddCommandHandler(ApplicationCommands.Undo, () =>
		{
			((DesignPanel)Root.DesignItem.Services.DesignPanel).DesignSurface.Undo();
		}, () => Root != null && ((DesignPanel)Root.DesignItem.Services.DesignPanel).DesignSurface.CanUndo());
		this.AddCommandHandler(ApplicationCommands.Redo, () =>
		{
			((DesignPanel)Root.DesignItem.Services.DesignPanel).DesignSurface.Redo();
		}, () => Root != null && ((DesignPanel)Root.DesignItem.Services.DesignPanel).DesignSurface.CanRedo());
		this.AddCommandHandler(ApplicationCommands.Copy, () =>
		{
			((DesignPanel)Root.DesignItem.Services.DesignPanel).DesignSurface.Copy();
		}, () => Root != null && ((DesignPanel)Root.DesignItem.Services.DesignPanel).DesignSurface.CanCopyOrCut());
		this.AddCommandHandler(ApplicationCommands.Cut, () =>
		{
			((DesignPanel)Root.DesignItem.Services.DesignPanel).DesignSurface.Cut();
		}, () => Root != null && ((DesignPanel)Root.DesignItem.Services.DesignPanel).DesignSurface.CanCopyOrCut());
		this.AddCommandHandler(ApplicationCommands.Delete, () =>
		{
			((DesignPanel)Root.DesignItem.Services.DesignPanel).DesignSurface.Delete();
		}, () => Root != null && ((DesignPanel)Root.DesignItem.Services.DesignPanel).DesignSurface.CanDelete());
		this.AddCommandHandler(ApplicationCommands.Paste, () =>
		{
			((DesignPanel)Root.DesignItem.Services.DesignPanel).DesignSurface.Paste();
		}, () => Root != null && ((DesignPanel)Root.DesignItem.Services.DesignPanel).DesignSurface.CanPaste());
		this.AddCommandHandler(ApplicationCommands.SelectAll, () =>
		{
			((DesignPanel)Root.DesignItem.Services.DesignPanel).DesignSurface.SelectAll();
		}, () => Root != null && ((DesignPanel)Root.DesignItem.Services.DesignPanel).DesignSurface.CanSelectAll());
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
}
