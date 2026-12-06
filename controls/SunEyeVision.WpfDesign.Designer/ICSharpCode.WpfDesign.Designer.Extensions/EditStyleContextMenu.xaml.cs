using System;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Xml;
using ICSharpCode.WpfDesign.Designer.Xaml;
using ICSharpCode.WpfDesign.Designer.themes;
using ICSharpCode.WpfDesign.XamlDom;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
/// EditStyleContextMenu
/// </summary>
public partial class EditStyleContextMenu : ContextMenu, IComponentConnector
{
	private DesignItem designItem;

	public EditStyleContextMenu(DesignItem designItem)
	{
		this.designItem = designItem;
		SpecialInitializeComponent();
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

	private void Click_EditStyle(object sender, RoutedEventArgs e)
	{
		UIElement view = designItem.View;
		object value = view.GetValue(FrameworkElement.DefaultStyleKeyProperty);
		Style obj = Application.Current.TryFindResource(value) as Style;
		XamlComponentService xamlComponentService = (XamlComponentService)designItem.Services.Component;
		MemoryStream memoryStream = new MemoryStream();
		XmlTextWriter xmlTextWriter = new XmlTextWriter(memoryStream, Encoding.UTF8);
		xmlTextWriter.Formatting = Formatting.Indented;
		XamlWriter.Save(obj, xmlTextWriter);
		XamlDesignItem xamlDesignItem = designItem.Context.RootItem as XamlDesignItem;
		memoryStream.Position = 0L;
		StreamReader streamReader = new StreamReader(memoryStream);
		string xaml = streamReader.ReadToEnd();
		XamlObject obj2 = XamlParser.ParseSnippet(xamlDesignItem.XamlObject, xaml, ((XamlDesignContext)designItem.Context).ParserSettings);
		XamlDesignItem item = xamlComponentService.RegisterXamlComponentRecursive(obj2);
		designItem.Properties.GetProperty("Resources").CollectionElements.Add(item);
	}
}
