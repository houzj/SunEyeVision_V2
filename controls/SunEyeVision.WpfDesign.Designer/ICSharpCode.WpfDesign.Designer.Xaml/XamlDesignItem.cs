using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;
using ICSharpCode.WpfDesign.Designer.Services;
using ICSharpCode.WpfDesign.XamlDom;

namespace ICSharpCode.WpfDesign.Designer.Xaml;

[DebuggerDisplay("XamlDesignItem: {ComponentType.Name}")]
public sealed class XamlDesignItem : DesignItem
{
	private sealed class SetNameAction : ITransactionItem, IUndoAction
	{
		private XamlDesignItem designItem;

		private string oldName;

		private string newName;

		public string Title => "Set name";

		public ICollection<DesignItem> AffectedElements => new DesignItem[1] { designItem };

		public SetNameAction(XamlDesignItem designItem, string newName)
		{
			this.designItem = designItem;
			this.newName = newName;
			oldName = designItem.Name;
		}

		public void Do()
		{
			designItem.SetNameInternal(newName);
		}

		public void Undo()
		{
			designItem.SetNameInternal(oldName);
		}

		public bool MergeWith(ITransactionItem other)
		{
			if (other is SetNameAction setNameAction && designItem == setNameAction.designItem)
			{
				newName = setNameAction.newName;
				return true;
			}
			return false;
		}
	}

	private readonly XamlObject _xamlObject;

	private readonly XamlDesignContext _designContext;

	private readonly XamlModelPropertyCollection _properties;

	private UIElement _view;

	internal XamlComponentService ComponentService => _designContext._componentService;

	public XamlObject XamlObject => _xamlObject;

	public override object Component => _xamlObject.Instance;

	public override Type ComponentType => _xamlObject.ElementType;

	public override string Name
	{
		get
		{
			return _xamlObject.Name;
		}
		set
		{
			UndoService service = Services.GetService<UndoService>();
			if (service != null)
			{
				service.Execute(new SetNameAction(this, value));
			}
			else
			{
				SetNameInternal(value);
			}
		}
	}

	public override string Key
	{
		get
		{
			return XamlObject.GetXamlAttribute("Key");
		}
		set
		{
			XamlObject.SetXamlAttribute("Key", value);
		}
	}

	public override DesignItem Parent
	{
		get
		{
			if (_xamlObject.ParentProperty == null)
			{
				return null;
			}
			return ComponentService.GetDesignItem(_xamlObject.ParentProperty.ParentObject.Instance);
		}
	}

	public override DesignItemProperty ParentProperty
	{
		get
		{
			DesignItem parent = Parent;
			if (parent == null)
			{
				return null;
			}
			XamlProperty parentProperty = _xamlObject.ParentProperty;
			if (parentProperty.IsAttached)
			{
				return parent.Properties.GetAttachedProperty(parentProperty.PropertyTargetType, parentProperty.PropertyName);
			}
			return parent.Properties.GetProperty(parentProperty.PropertyName);
		}
	}

	public override UIElement View
	{
		get
		{
			if (_view != null)
			{
				return _view;
			}
			return Component as UIElement;
		}
	}

	public override DesignContext Context => _designContext;

	public override DesignItemPropertyCollection Properties => _properties;

	public override IEnumerable<DesignItemProperty> AllSetProperties => _xamlObject.Properties.Select((XamlProperty x) => new XamlModelProperty(this, x));

	public override string ContentPropertyName => XamlObject.ContentPropertyName;

	/// <summary>
	/// Item is Locked at Design Time
	/// </summary>
	public bool IsDesignTimeLocked
	{
		get
		{
			object valueOnInstance = Properties.GetAttachedProperty(DesignTimeProperties.IsLockedProperty).ValueOnInstance;
			return valueOnInstance != null && (bool)valueOnInstance;
		}
		set
		{
			if (value)
			{
				Properties.GetAttachedProperty(DesignTimeProperties.IsLockedProperty).SetValue(true);
			}
			else
			{
				Properties.GetAttachedProperty(DesignTimeProperties.IsLockedProperty).Reset();
			}
		}
	}

	/// <summary>
	/// Is raised when the name of the design item changes.
	/// </summary>
	public override event EventHandler NameChanged
	{
		add
		{
			_xamlObject.NameChanged += value;
		}
		remove
		{
			_xamlObject.NameChanged -= value;
		}
	}

	/// <summary>
	/// Occurs when the parent of this design item changes.
	/// </summary>
	public override event EventHandler ParentChanged
	{
		add
		{
			_xamlObject.ParentPropertyChanged += value;
		}
		remove
		{
			_xamlObject.ParentPropertyChanged -= value;
		}
	}

	public XamlDesignItem(XamlObject xamlObject, XamlDesignContext designContext)
	{
		_xamlObject = xamlObject;
		_designContext = designContext;
		_properties = new XamlModelPropertyCollection(this);
	}

	private void SetNameInternal(string newName)
	{
		string name = Name;
		_xamlObject.Name = newName;
		FixDesignItemReferencesOnNameChange(name, Name);
	}

	/// <summary>
	/// Fixes {x:Reference and {Binding ElementName to this Element in XamlDocument
	/// </summary>
	/// <param name="oldName"></param>
	/// <param name="newName"></param>
	public void FixDesignItemReferencesOnNameChange(string oldName, string newName)
	{
		if (string.IsNullOrEmpty(oldName) || string.IsNullOrEmpty(newName))
		{
			return;
		}
		XamlObject rootXamlObject = GetRootXamlObject(XamlObject);
		IEnumerable<XamlObject> enumerable = from x in GetAllChildXamlObjects(rootXamlObject)
			where x.ElementType == typeof(Reference) && object.Equals(x.FindOrCreateProperty("Name").ValueOnInstance, oldName)
			select x;
		foreach (XamlObject item in enumerable)
		{
			XamlProperty xamlProperty = item.FindOrCreateProperty("Name");
			XamlPropertyValue xamlPropertyValue = item.OwnerDocument.CreatePropertyValue(newName, xamlProperty);
			ComponentService.RegisterXamlComponentRecursive(xamlPropertyValue as XamlObject);
			xamlProperty.PropertyValue = xamlPropertyValue;
		}
		rootXamlObject = GetRootXamlObject(XamlObject, onlyFromSameNamescope: true);
		IEnumerable<XamlObject> enumerable2 = from x in GetAllChildXamlObjects(rootXamlObject, onlyFromSameNamescope: true)
			where x.ElementType == typeof(Binding) && object.Equals(x.FindOrCreateProperty("ElementName").ValueOnInstance, oldName)
			select x;
		foreach (XamlObject item2 in enumerable2)
		{
			XamlProperty xamlProperty2 = item2.FindOrCreateProperty("ElementName");
			XamlPropertyValue xamlPropertyValue2 = item2.OwnerDocument.CreatePropertyValue(newName, xamlProperty2);
			ComponentService.RegisterXamlComponentRecursive(xamlPropertyValue2 as XamlObject);
			xamlProperty2.PropertyValue = xamlPropertyValue2;
		}
	}

	/// <summary>
	/// Find's the Root XamlObject (real Root, or Root Object in Namescope)
	/// </summary>
	/// <param name="item"></param>
	/// <param name="onlyFromSameNamescope"></param>
	/// <returns></returns>
	internal static XamlObject GetRootXamlObject(XamlObject item, bool onlyFromSameNamescope = false)
	{
		XamlObject xamlObject = item;
		while (xamlObject.ParentObject != null && (!onlyFromSameNamescope || NameScopeHelper.GetNameScopeFromObject(xamlObject) == NameScopeHelper.GetNameScopeFromObject(xamlObject.ParentObject)))
		{
			xamlObject = xamlObject.ParentObject;
		}
		return xamlObject;
	}

	/// <summary>
	/// Get's all Child XamlObject Instances
	/// </summary>
	/// <param name="item"></param>
	/// <param name="onlyFromSameNamescope"></param>
	/// <returns></returns>
	internal static IEnumerable<XamlObject> GetAllChildXamlObjects(XamlObject item, bool onlyFromSameNamescope = false)
	{
		foreach (XamlProperty prop in item.Properties)
		{
			if (prop.PropertyValue is XamlObject)
			{
				if (!onlyFromSameNamescope || NameScopeHelper.GetNameScopeFromObject(item) == NameScopeHelper.GetNameScopeFromObject(prop.PropertyValue as XamlObject))
				{
					yield return prop.PropertyValue as XamlObject;
				}
				foreach (XamlObject i in GetAllChildXamlObjects(prop.PropertyValue as XamlObject))
				{
					if (!onlyFromSameNamescope || NameScopeHelper.GetNameScopeFromObject(item) == NameScopeHelper.GetNameScopeFromObject(i))
					{
						yield return i;
					}
				}
			}
			if (!prop.IsCollection)
			{
				continue;
			}
			foreach (XamlPropertyValue collectionElement in prop.CollectionElements)
			{
				if (!(collectionElement is XamlObject))
				{
					continue;
				}
				if (!onlyFromSameNamescope || NameScopeHelper.GetNameScopeFromObject(item) == NameScopeHelper.GetNameScopeFromObject(collectionElement as XamlObject))
				{
					yield return collectionElement as XamlObject;
				}
				foreach (XamlObject i2 in GetAllChildXamlObjects(collectionElement as XamlObject))
				{
					if (!onlyFromSameNamescope || NameScopeHelper.GetNameScopeFromObject(item) == NameScopeHelper.GetNameScopeFromObject(i2))
					{
						yield return i2;
					}
				}
			}
		}
	}

	public override void SetView(UIElement newView)
	{
		_view = newView;
	}

	internal void NotifyPropertyChanged(XamlModelProperty property)
	{
		OnPropertyChanged(new PropertyChangedEventArgs(property.Name));
		((XamlComponentService)Services.Component).RaisePropertyChanged(property);
	}

	public override DesignItem Clone()
	{
		DesignItem result = null;
		string xaml = XamlStaticTools.GetXaml(XamlObject);
		XamlDesignItem xamlDesignItem = Context.RootItem as XamlDesignItem;
		XamlObject xamlObject = XamlParser.ParseSnippet(xamlDesignItem.XamlObject, xaml, ((XamlDesignContext)Context).ParserSettings);
		if (xamlObject != null)
		{
			result = ((XamlDesignContext)Context)._componentService.RegisterXamlComponentRecursive(xamlObject);
		}
		return result;
	}
}
