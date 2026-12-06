using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ICSharpCode.WpfDesign.Interfaces;
using ICSharpCode.WpfDesign.XamlDom;

namespace ICSharpCode.WpfDesign.Designer.Xaml;

/// <summary>
/// Deals with operations on controls which also require access to internal XML properties of the XAML Document.
/// </summary>
public class XamlEditOperations
{
	private readonly XamlDesignContext _context;

	private readonly XamlParserSettings _settings;

	private readonly char _delimeter = Convert.ToChar(127);

	/// <summary>
	/// Delimet character to seperate different piece of Xaml's
	/// </summary>
	public char Delimeter => _delimeter;

	public XamlEditOperations(XamlDesignContext context, XamlParserSettings settings)
	{
		_context = context;
		_settings = settings;
	}

	/// <summary>
	/// Copy <paramref name="designItems" /> from the designer to clipboard.
	/// </summary>
	public void Cut(ICollection<DesignItem> designItems)
	{
		Clipboard.Clear();
		List<DesignItem> list = RemoveChildItemsWhenContainerIsInList(designItems);
		string text = "";
		ChangeGroup changeGroup = _context.OpenGroup("Cut " + list.Count + "/" + designItems.Count + " elements", list);
		foreach (DesignItem item in list)
		{
			if (item != null && item != _context.RootItem && item is XamlDesignItem xamlDesignItem)
			{
				text += XamlStaticTools.GetXaml(xamlDesignItem.XamlObject);
				text += _delimeter;
			}
		}
		ModelTools.DeleteComponents(list, ExcuteEvent: false);
		Clipboard.SetText(text, TextDataFormat.Xaml);
		changeGroup.Commit();
	}

	/// <summary>
	/// Copy <paramref name="designItems" /> from the designer to clipboard.
	/// </summary>
	public void Copy(ICollection<DesignItem> designItems)
	{
		Clipboard.Clear();
		List<DesignItem> list = RemoveChildItemsWhenContainerIsInList(designItems);
		string text = "";
		ChangeGroup changeGroup = _context.OpenGroup("Copy " + list.Count + "/" + designItems.Count + " elements", list);
		foreach (DesignItem item in list)
		{
			if (item != null && item is XamlDesignItem xamlDesignItem)
			{
				text += XamlStaticTools.GetXaml(xamlDesignItem.XamlObject);
				text += _delimeter;
			}
		}
		Clipboard.SetText(text, TextDataFormat.Xaml);
		changeGroup.Commit();
	}

	/// <summary>
	/// Paste items from clipboard into the designer.
	/// </summary>
	/// <param name="externParam">粘贴时是否将控件偏移</param>
	public Collection<DesignItem> Paste(object externParam = null)
	{
		bool flag = false;
		string text = Clipboard.GetText(TextDataFormat.Xaml);
		IEnumerable<string> source = text.Split(_delimeter);
		source = source.Where((string xaml) => xaml != "");
		DesignItem designItem = _context.Services.Selection.PrimarySelection;
		DesignItem designItem2 = _context.Services.Selection.PrimarySelection;
		XamlDesignItem xamlDesignItem = _context.RootItem as XamlDesignItem;
		Collection<DesignItem> collection = new Collection<DesignItem>();
		foreach (string item in source)
		{
			XamlObject xamlObject = XamlParser.ParseSnippet(xamlDesignItem.XamlObject, item, _settings);
			if (xamlObject != null)
			{
				DesignItem designItem3 = _context._componentService.RegisterXamlComponentRecursive(xamlObject);
				if (designItem3 != null)
				{
					collection.Add(designItem3);
				}
			}
		}
		if (collection.Count != 0)
		{
			ChangeGroup changeGroup = _context.OpenGroup("Paste " + collection.Count + " elements", collection);
			while (designItem != null && !flag)
			{
				if (designItem.ContentProperty != null)
				{
					if (designItem.ContentProperty.IsCollection && !(designItem.Component is TabControl))
					{
						if (CollectionSupport.CanCollectionAdd(designItem.ContentProperty.ReturnType, collection.Select((DesignItem item) => item.Component)) && designItem.GetBehavior<IPlacementBehavior>() != null)
						{
							AddInParent(designItem, collection, externParam);
							flag = true;
						}
					}
					else if (collection.Count == 1 && designItem.ContentProperty.Value == null && designItem.Component is IControlContainer && designItem.ContentProperty.ValueOnInstance == null && designItem.View is ContentControl)
					{
						AddInParent(designItem, collection, externParam);
						flag = true;
					}
					else if (designItem.Component is IControlContainer && designItem.ContentProperty.ValueOnInstance is Grid component)
					{
						DesignItem designItem4 = designItem.Context.Services.Component.GetDesignItem(component);
						if (designItem4 != null)
						{
							AddInParent(designItem4, collection, externParam);
							flag = true;
						}
					}
					if (!flag)
					{
						designItem = designItem.Parent;
					}
				}
				else
				{
					designItem = designItem.Parent;
				}
			}
			while (designItem2 != null && !flag && designItem2.ContentProperty != null)
			{
				if (designItem2.ContentProperty.IsCollection)
				{
					foreach (DesignItem collectionElement in designItem2.ContentProperty.CollectionElements)
					{
						if (collectionElement.ContentProperty != null && collectionElement.ContentProperty.IsCollection && CollectionSupport.CanCollectionAdd(collectionElement.ContentProperty.ReturnType, collection.Select((DesignItem item) => item.Component)))
						{
							flag = true;
						}
					}
					break;
				}
				if (designItem2.ContentProperty.Value != null)
				{
					designItem2 = designItem2.ContentProperty.Value;
					continue;
				}
				if (collection.Count == 1)
				{
					designItem2.ContentProperty.SetValue(collection.First().Component);
					flag = true;
				}
				break;
			}
			foreach (DesignItem item2 in collection)
			{
				_context._componentService.RaiseComponentRegisteredAndAddedToContainer(item2);
			}
			changeGroup.Commit();
		}
		return collection;
	}

	/// <summary>
	/// Adds Items under a parent given that the content property is collection and can add types of <paramref name="pastedItems" />
	/// </summary>
	/// <param name="parent">The Parent element</param>
	/// <param name="pastedItems">The list of elements to be added</param>
	/// <param name="externParam">是否偏移控件</param>
	private void AddInParent(DesignItem parent, IList<DesignItem> pastedItems, object externParam)
	{
		IEnumerable<Rect> source = pastedItems.Select((DesignItem i) => new Rect(new Point(0.0, 0.0), new Point((double)i.Properties["Width"].ValueOnInstance, (double)i.Properties["Height"].ValueOnInstance)));
		PlacementOperation placementOperation = PlacementOperation.TryStartInsertNewComponents(parent, pastedItems, source.ToList(), PlacementType.PasteItem, externParam);
		ISelectionService selection = _context.Services.Selection;
		selection.SetSelectedComponents(pastedItems);
		placementOperation?.Commit();
	}

	private List<DesignItem> RemoveChildItemsWhenContainerIsInList(ICollection<DesignItem> designItems)
	{
		List<DesignItem> list = designItems.ToList();
		foreach (DesignItem designItem in designItems)
		{
			for (DesignItem parent = designItem.Parent; parent != null; parent = parent.Parent)
			{
				if (list.Contains(parent))
				{
					list.Remove(designItem);
				}
			}
		}
		return list;
	}
}
