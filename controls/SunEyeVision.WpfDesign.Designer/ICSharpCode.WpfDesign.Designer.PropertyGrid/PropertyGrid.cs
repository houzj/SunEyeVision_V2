using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Threading;
using ICSharpCode.WpfDesign.PropertyGrid;

namespace ICSharpCode.WpfDesign.Designer.PropertyGrid;

public class PropertyGrid : INotifyPropertyChanged, IPropertyGrid
{
	private Category specialCategory = new Category("Special");

	private Category popularCategory = new Category("Popular");

	private Category otherCategory = new Category("Other");

	private Category attachedCategory = new Category("Attached");

	private Dictionary<MemberDescriptor, PropertyNode> nodeFromDescriptor = new Dictionary<MemberDescriptor, PropertyNode>();

	private PropertyGridGroupMode _groupMode;

	private PropertyGridTab currentTab;

	private string filter;

	private DesignItem singleItem;

	private bool isNameCorrect = true;

	private IList<DesignItem> selectedItems;

	private volatile bool reloadActive;

	public Dictionary<MemberDescriptor, PropertyNode> NodeFromDescriptor => nodeFromDescriptor;

	public CategoriesCollection Categories { get; private set; }

	public PropertyNodeCollection Events { get; private set; }

	public PropertyGridGroupMode GroupMode
	{
		get
		{
			return _groupMode;
		}
		set
		{
			if (_groupMode != value)
			{
				_groupMode = value;
				RaisePropertyChanged("GroupMode");
				Reload();
			}
		}
	}

	public PropertyGridTab CurrentTab
	{
		get
		{
			return currentTab;
		}
		set
		{
			currentTab = value;
			RaisePropertyChanged("CurrentTab");
			RaisePropertyChanged("NameBackground");
		}
	}

	public string Filter
	{
		get
		{
			return filter;
		}
		set
		{
			filter = value;
			Reload();
			RaisePropertyChanged("Filter");
		}
	}

	public DesignItem SingleItem
	{
		get
		{
			return singleItem;
		}
		private set
		{
			if (singleItem != null)
			{
				singleItem.NameChanged -= singleItem_NameChanged;
			}
			singleItem = value;
			if (singleItem != null)
			{
				singleItem.NameChanged += singleItem_NameChanged;
			}
			RaisePropertyChanged("SingleItem");
			RaisePropertyChanged("Name");
			RaisePropertyChanged("IsNameEnabled");
			IsNameCorrect = true;
		}
	}

	public string OldName { get; private set; }

	public string Name
	{
		get
		{
			if (SingleItem != null)
			{
				return SingleItem.Name;
			}
			return null;
		}
		set
		{
			if (SingleItem == null)
			{
				return;
			}
			try
			{
				if (string.IsNullOrEmpty(value))
				{
					OldName = null;
					SingleItem.Name = null;
				}
				else
				{
					OldName = SingleItem.Name;
					SingleItem.Name = value;
				}
				IsNameCorrect = true;
			}
			catch
			{
				IsNameCorrect = false;
			}
			RaisePropertyChanged("Name");
		}
	}

	public bool IsNameCorrect
	{
		get
		{
			return isNameCorrect;
		}
		set
		{
			isNameCorrect = value;
			RaisePropertyChanged("IsNameCorrect");
		}
	}

	public bool IsNameEnabled => SingleItem != null;

	public IEnumerable<DesignItem> SelectedItems
	{
		get
		{
			return selectedItems;
		}
		set
		{
			if (value == null)
			{
				selectedItems = null;
			}
			else
			{
				selectedItems = value.ToList();
			}
			RaisePropertyChanged("SelectedItems");
			Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, (Action)(() =>
			{
				Reload();
			}));
		}
	}

	public bool ReloadActive => reloadActive;

	public event EventHandler AggregatePropertiesUpdated;

	public event PropertyChangedEventHandler PropertyChanged;

	public PropertyGrid()
	{
		Categories = new CategoriesCollection();
		Categories.Add(specialCategory);
		Categories.Add(popularCategory);
		Categories.Add(otherCategory);
		Categories.Add(attachedCategory);
		Events = new PropertyNodeCollection();
	}

	private void singleItem_NameChanged(object sender, EventArgs e)
	{
		RaisePropertyChanged("Name");
	}

	public void ClearFilter()
	{
		Filter = null;
	}

	private void Reload()
	{
		reloadActive = true;
		try
		{
			Clear();
			if (selectedItems == null || selectedItems.Count == 0)
			{
				return;
			}
			if (selectedItems.Count == 1)
			{
				SingleItem = selectedItems[0];
			}
			foreach (MemberDescriptor descriptor in GetDescriptors())
			{
				if (PassesFilter(descriptor.Name))
				{
					AddNode(descriptor);
				}
			}
		}
		finally
		{
			reloadActive = false;
			if (AggregatePropertiesUpdated != null)
			{
				AggregatePropertiesUpdated(this, EventArgs.Empty);
			}
		}
	}

	private void Clear()
	{
		foreach (Category category in Categories)
		{
			category.IsVisible = false;
			foreach (PropertyNode property in category.Properties)
			{
				property.IsVisible = false;
			}
		}
		foreach (PropertyNode @event in Events)
		{
			@event.IsVisible = false;
		}
		SingleItem = null;
	}

	private List<MemberDescriptor> GetDescriptors()
	{
		List<MemberDescriptor> list = new List<MemberDescriptor>();
		IComponentPropertyService service = (SingleItem ?? SelectedItems.First()).Services.GetService<IComponentPropertyService>();
		if (SelectedItems.Count() == 1)
		{
			list.AddRange(service.GetAvailableProperties(SingleItem));
			list.AddRange(service.GetAvailableEvents(SingleItem));
		}
		else
		{
			list.AddRange(service.GetCommonAvailableProperties(SelectedItems));
		}
		return list;
	}

	private bool PassesFilter(string name)
	{
		if (string.IsNullOrEmpty(Filter))
		{
			return true;
		}
		for (int i = 0; i < name.Length; i++)
		{
			if ((i == 0 || char.IsUpper(name[i])) && string.Compare(name, i, Filter, 0, Filter.Length, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		return false;
	}

	private void AddNode(MemberDescriptor md)
	{
		DesignItemProperty[] array = SelectedItems.Select((DesignItem item) => item.Properties.GetProperty(md)).ToArray();
		if (!Metadata.IsBrowsable(array[0]))
		{
			return;
		}
		if (nodeFromDescriptor.TryGetValue(md, out var value))
		{
			value.Load(array);
		}
		else
		{
			value = new PropertyNode();
			value.Load(array);
			if (value.IsEvent)
			{
				Events.AddSorted(value);
			}
			else
			{
				Category category = PickCategory(value);
				category.Properties.AddSorted(value);
				value.Category = category;
			}
			nodeFromDescriptor[md] = value;
		}
		value.IsVisible = true;
		if (value.Category != null)
		{
			value.Category.IsVisible = true;
		}
	}

	private Category PickCategory(PropertyNode node)
	{
		if (Metadata.IsPopularProperty(node.FirstProperty))
		{
			return popularCategory;
		}
		if (node.FirstProperty.IsAttachedDependencyProperty())
		{
			return attachedCategory;
		}
		string fullName = node.FirstProperty.DeclaringType.FullName;
		if (fullName.StartsWith("System.Windows.", StringComparison.Ordinal) || fullName.StartsWith("ICSharpCode.WpfDesign.Designer.Controls.", StringComparison.Ordinal))
		{
			return otherCategory;
		}
		return specialCategory;
	}

	private void RaisePropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}
}
