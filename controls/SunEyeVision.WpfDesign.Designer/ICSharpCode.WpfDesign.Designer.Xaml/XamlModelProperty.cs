using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using ICSharpCode.WpfDesign.Designer.Services;
using ICSharpCode.WpfDesign.Interfaces;
using ICSharpCode.WpfDesign.XamlDom;

namespace ICSharpCode.WpfDesign.Designer.Xaml;

[DebuggerDisplay("XamlModelProperty: {Name}")]
internal sealed class XamlModelProperty : DesignItemProperty, IEquatable<XamlModelProperty>
{
	public sealed class PropertyChangeAction : ITransactionItem, IUndoAction
	{
		private readonly XamlModelProperty property;

		private readonly XamlPropertyValue oldValue;

		private readonly object oldValueOnInstance;

		private XamlPropertyValue newValue;

		private readonly bool oldIsSet;

		private bool newIsSet;

		private readonly ITransactionItem collectionTransactionItem;

		public string Title
		{
			get
			{
				if (newIsSet)
				{
					return "Set " + property.Name;
				}
				return "Reset " + property.Name;
			}
		}

		public ICollection<DesignItem> AffectedElements => new DesignItem[1] { property._designItem };

		public PropertyChangeAction(XamlModelProperty property, XamlPropertyValue newValue, bool newIsSet)
		{
			this.property = property;
			this.newValue = newValue;
			this.newIsSet = newIsSet;
			oldIsSet = property._property.IsSet;
			oldValue = property._property.PropertyValue;
			oldValueOnInstance = property._property.ValueOnInstance;
			if (oldIsSet && oldValue == null && property.IsCollection)
			{
				collectionTransactionItem = property._collectionElements.CreateResetTransaction();
			}
		}

		public void Do()
		{
			if (collectionTransactionItem != null)
			{
				collectionTransactionItem.Do();
			}
			if (newIsSet)
			{
				property.SetValueInternal(newValue);
			}
			else
			{
				property.ResetInternal();
			}
		}

		public void Undo()
		{
			if (oldIsSet)
			{
				if (collectionTransactionItem != null)
				{
					collectionTransactionItem.Undo();
				}
				else
				{
					property.SetValueInternal(oldValue);
				}
				return;
			}
			if (property.DependencyProperty == null)
			{
				try
				{
					property.SetValueOnInstance(oldValueOnInstance);
				}
				catch (Exception)
				{
				}
			}
			property.ResetInternal();
		}

		public bool MergeWith(ITransactionItem other)
		{
			if (other is PropertyChangeAction propertyChangeAction && property._property == propertyChangeAction.property._property)
			{
				newIsSet = propertyChangeAction.newIsSet;
				newValue = propertyChangeAction.newValue;
				return true;
			}
			return false;
		}
	}

	private readonly XamlDesignItem _designItem;

	private readonly XamlProperty _property;

	private readonly XamlModelCollectionElementsCollection _collectionElements;

	internal XamlDesignItem XamlDesignItem => _designItem;

	public override string Name => _property.PropertyName;

	public override bool IsCollection => _property.IsCollection;

	public override bool IsEvent => _property.IsEvent;

	public override Type ReturnType => _property.ReturnType;

	public override Type DeclaringType => _property.PropertyTargetType;

	public override string Category => _property.Category;

	public override TypeConverter TypeConverter => _property.TypeConverter;

	public override IObservableList<DesignItem> CollectionElements
	{
		get
		{
			if (!IsCollection)
			{
				throw new DesignerException("Cannot access CollectionElements for non-collection properties.");
			}
			return _collectionElements;
		}
	}

	public override DesignItem Value
	{
		get
		{
			if (_property.PropertyValue is XamlObject xamlObject)
			{
				return _designItem.ComponentService.GetDesignItem(xamlObject.Instance);
			}
			return null;
		}
	}

	public override string TextValue
	{
		get
		{
			if (!(_property.PropertyValue is XamlTextValue { Text: var text }))
			{
				return null;
			}
			return text;
		}
	}

	public override object ValueOnInstance => _property.ValueOnInstance;

	public override bool IsSet => _property.IsSet;

	public override DesignItem DesignItem => _designItem;

	public override DependencyProperty DependencyProperty => _property.DependencyProperty;

	public override bool IsAdvanced => _property.IsAdvanced;

	public override event EventHandler ValueChanged
	{
		add
		{
			_property.ValueChanged += value;
		}
		remove
		{
			_property.ValueChanged -= value;
		}
	}

	public override event EventHandler ValueOnInstanceChanged
	{
		add
		{
			_property.ValueOnInstanceChanged += value;
		}
		remove
		{
			_property.ValueOnInstanceChanged -= value;
		}
	}

	public override event EventHandler IsSetChanged
	{
		add
		{
			_property.IsSetChanged += value;
		}
		remove
		{
			_property.IsSetChanged -= value;
		}
	}

	public XamlModelProperty(XamlDesignItem designItem, XamlProperty property)
	{
		_designItem = designItem;
		_property = property;
		if (property.IsCollection)
		{
			_collectionElements = new XamlModelCollectionElementsCollection(this, property);
		}
		ValueChanged += (object x, EventArgs y) =>
		{
			OnPropertyChanged("Value");
			OnPropertyChanged("ValueOnInstanceOrView");
		};
		ValueOnInstanceChanged += (object x, EventArgs y) =>
		{
			OnPropertyChanged("ValueOnInstance");
			OnPropertyChanged("ValueOnInstanceOrView");
		};
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as XamlModelProperty);
	}

	public bool Equals(XamlModelProperty other)
	{
		if (other == null)
		{
			return false;
		}
		return _designItem == other._designItem && _property == other._property;
	}

	public override int GetHashCode()
	{
		return _designItem.GetHashCode() ^ _property.GetHashCode();
	}

	internal void SetValueOnInstance(object value)
	{
		_property.ValueOnInstance = value;
	}

	public override void CreatePropertyValue(object instanc)
	{
		try
		{
			XamlPropertyValue propertyValue = _property.ParentObject.OwnerDocument.CreatePropertyValue(instanc, _property);
			_property.PropertyValue = propertyValue;
		}
		catch (Exception)
		{
		}
	}

	public override void SetValue(object value)
	{
		XamlPropertyValue xamlPropertyValue;
		if (value == null)
		{
			xamlPropertyValue = _property.ParentObject.OwnerDocument.CreateNullValue();
		}
		else
		{
			XamlComponentService componentService = _designItem.ComponentService;
			XamlDesignItem xamlDesignItem = value as XamlDesignItem;
			if (xamlDesignItem == null)
			{
				xamlDesignItem = (XamlDesignItem)componentService.GetDesignItem(value);
			}
			if (xamlDesignItem != null)
			{
				if (xamlDesignItem.Parent != null)
				{
					throw new DesignerException("Cannot set value to design item that already has a parent");
				}
				xamlPropertyValue = xamlDesignItem.XamlObject;
			}
			else
			{
				XamlPropertyValue xamlPropertyValue2 = _property.ParentObject.OwnerDocument.CreatePropertyValue(value, _property);
				xamlDesignItem = componentService.RegisterXamlComponentRecursive(xamlPropertyValue2 as XamlObject);
				xamlPropertyValue = xamlPropertyValue2;
			}
		}
		UndoService service = _designItem.Services.GetService<UndoService>();
		if (service != null)
		{
			service.Execute(new PropertyChangeAction(this, xamlPropertyValue, newIsSet: true));
		}
		else
		{
			SetValueInternal(xamlPropertyValue);
		}
	}

	private void SetValueInternal(XamlPropertyValue newValue)
	{
		_property.PropertyValue = newValue;
		_designItem.NotifyPropertyChanged(this);
	}

	public override void Reset()
	{
		UndoService service = _designItem.Services.GetService<UndoService>();
		if (service != null)
		{
			service.Execute(new PropertyChangeAction(this, null, newIsSet: false));
		}
		else
		{
			ResetInternal();
		}
	}

	private void ResetInternal()
	{
		if (_property.IsSet)
		{
			_property.Reset();
			_designItem.NotifyPropertyChanged(this);
		}
	}
}
