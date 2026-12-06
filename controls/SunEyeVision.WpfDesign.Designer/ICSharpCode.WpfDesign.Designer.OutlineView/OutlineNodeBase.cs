using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Designer.Xaml;
using ICSharpCode.WpfDesign.XamlDom;

namespace ICSharpCode.WpfDesign.Designer.OutlineView;

/// <summary>
/// Description of OutlineNodeBase.
/// </summary>
public abstract class OutlineNodeBase : INotifyPropertyChanged, IOutlineNode
{
	protected static PlacementType DummyPlacementType;

	private bool _collectionWasChanged;

	private string _name;

	private bool isExpanded = true;

	private bool isSelected;

	private bool _isDesignTimeVisible = true;

	private bool _isDesignTimeLocked = false;

	private ObservableCollection<IOutlineNode> children = new ObservableCollection<IOutlineNode>();

	public Visibility IsVisualNode => (!(DesignItem.Component is Visual)) ? Visibility.Collapsed : Visibility.Visible;

	public DesignItem DesignItem { get; set; }

	public ISelectionService SelectionService => (DesignItem != null) ? DesignItem.Services.Selection : null;

	public bool IsExpanded
	{
		get
		{
			return isExpanded;
		}
		set
		{
			isExpanded = value;
			RaisePropertyChanged("IsExpanded");
		}
	}

	public bool IsSelected
	{
		get
		{
			return isSelected;
		}
		set
		{
			if (isSelected != value && SelectionService != null)
			{
				isSelected = value;
				SelectionService.SetSelectedComponents(new DesignItem[1] { DesignItem }, value ? SelectionTypes.Add : SelectionTypes.Remove);
				RaisePropertyChanged("IsSelected");
			}
		}
	}

	public bool IsDesignTimeVisible
	{
		get
		{
			return _isDesignTimeVisible;
		}
		set
		{
			_isDesignTimeVisible = value;
			RaisePropertyChanged("IsDesignTimeVisible");
			if (!value)
			{
				DesignItem.Properties.GetAttachedProperty(DesignTimeProperties.IsHiddenProperty).SetValue(true);
			}
			else
			{
				DesignItem.Properties.GetAttachedProperty(DesignTimeProperties.IsHiddenProperty).Reset();
			}
		}
	}

	public bool IsDesignTimeLocked
	{
		get
		{
			return _isDesignTimeLocked;
		}
		set
		{
			_isDesignTimeLocked = value;
			((XamlDesignItem)DesignItem).IsDesignTimeLocked = _isDesignTimeLocked;
			RaisePropertyChanged("IsDesignTimeLocked");
		}
	}

	public ObservableCollection<IOutlineNode> Children => children;

	public string Name
	{
		get
		{
			if (!string.IsNullOrEmpty(_name))
			{
				return _name;
			}
			return DesignItem.Services.GetService<IOutlineNodeNameService>().GetOutlineNodeName(DesignItem);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected abstract void UpdateChildren();

	protected abstract void UpdateChildrenCollectionChanged(NotifyCollectionChangedEventArgs e);

	protected OutlineNodeBase(DesignItem designItem)
	{
		DesignItem = designItem;
		bool flag = false;
		try
		{
			flag = object.Equals(designItem.Properties.GetAttachedProperty(DesignTimeProperties.IsHiddenProperty).ValueOnInstance, true);
		}
		catch (Exception)
		{
		}
		if (flag)
		{
			_isDesignTimeVisible = false;
		}
		bool flag2 = false;
		try
		{
			flag2 = object.Equals(designItem.Properties.GetAttachedProperty(DesignTimeProperties.IsLockedProperty).ValueOnInstance, true);
		}
		catch (Exception)
		{
		}
		if (flag2)
		{
			_isDesignTimeLocked = true;
		}
		DesignItem.NameChanged += DesignItem_NameChanged;
		if (DesignItem.ContentProperty != null && DesignItem.ContentProperty.IsCollection)
		{
			DesignItem.ContentProperty.CollectionElements.CollectionChanged += CollectionElements_CollectionChanged;
			DesignItem.PropertyChanged += DesignItem_PropertyChanged;
		}
		else
		{
			DesignItem.PropertyChanged += DesignItem_PropertyChanged;
		}
	}

	protected OutlineNodeBase(string name)
	{
		_name = name;
	}

	private void DesignItem_NameChanged(object sender, EventArgs e)
	{
		RaisePropertyChanged("Name");
	}

	private void DesignItem_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!_collectionWasChanged)
		{
			UpdateChildren();
		}
		_collectionWasChanged = false;
	}

	private void CollectionElements_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		_collectionWasChanged = true;
		UpdateChildrenCollectionChanged(e);
	}

	public bool CanInsert(IEnumerable<IOutlineNode> nodes, IOutlineNode after, bool copy)
	{
		IPlacementBehavior behavior = DesignItem.GetBehavior<IPlacementBehavior>();
		if (behavior == null)
		{
			return false;
		}
		PlacementOperation placementOperation = PlacementOperation.Start(nodes.Select((IOutlineNode node) => node.DesignItem).ToArray(), DummyPlacementType);
		if (placementOperation != null)
		{
			bool result = behavior.CanEnterContainer(placementOperation, shouldAlwaysEnter: true);
			placementOperation.Abort();
			return result;
		}
		return false;
	}

	public virtual void Insert(IEnumerable<IOutlineNode> nodes, IOutlineNode after, bool copy)
	{
		using ChangeGroup changeGroup = DesignItem.Context.OpenGroup("Item moved in outline view", nodes.Select((IOutlineNode n) => n.DesignItem).ToList());
		if (copy)
		{
			nodes = nodes.Select((IOutlineNode n) => OutlineNode.Create(n.DesignItem.Clone())).ToList();
		}
		else
		{
			foreach (IOutlineNode node in nodes)
			{
				node.DesignItem.Remove();
			}
		}
		int num = ((after != null) ? (Children.IndexOf(after) + 1) : 0);
		DesignItemProperty contentProperty = DesignItem.ContentProperty;
		if (contentProperty.IsCollection)
		{
			foreach (IOutlineNode node2 in nodes)
			{
				contentProperty.CollectionElements.Insert(num++, node2.DesignItem);
			}
		}
		else
		{
			contentProperty.SetValue(nodes.First().DesignItem);
		}
		changeGroup.Commit();
	}

	public void RaisePropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}
}
