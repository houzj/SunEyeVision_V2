using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ICSharpCode.WpfDesign.Designer.Services;

/// <summary>
/// Manages the collection of selected components and the primary selection.
/// Notifies components with attached DesignSite when their selection state changes.
/// </summary>
internal sealed class DefaultSelectionService : ISelectionService, INotifyPropertyChanged
{
	private HashSet<DesignItem> _selectedComponents = new HashSet<DesignItem>();

	private DesignItem _primarySelection;

	public ICollection<DesignItem> SelectedItems => _selectedComponents.ToArray();

	public DesignItem PrimarySelection => _primarySelection;

	public int SelectionCount => _selectedComponents.Count;

	public event EventHandler SelectionChanging;

	public event EventHandler<DesignItemCollectionEventArgs> SelectionChanged;

	public event EventHandler PrimarySelectionChanging;

	public event EventHandler PrimarySelectionChanged;

	public event EventHandler<Rect> InnerAreaSelectionChanged;

	public event PropertyChangedEventHandler PropertyChanged;

	public bool IsComponentSelected(DesignItem component)
	{
		return _selectedComponents.Contains(component);
	}

	public void SetSelectedComponents(ICollection<DesignItem> components)
	{
		SetSelectedComponents(components, SelectionTypes.Replace);
	}

	public void SetSelectedComponents(ICollection<DesignItem> components, SelectionTypes selectionType)
	{
		if (components == null)
		{
			components = SharedInstances.EmptyDesignItemArray;
		}
		if (components.Contains(null))
		{
			throw new ArgumentException("Cannot select 'null'.");
		}
		components = components.Where((DesignItem p) => p.ComponentType != typeof(Canvas)).ToArray();
		DesignItem[] array = _selectedComponents.ToArray();
		if (SelectionChanging != null)
		{
			SelectionChanging(this, EventArgs.Empty);
		}
		DesignItem designItem = _primarySelection;
		if (selectionType == SelectionTypes.Auto)
		{
			selectionType = ((components.Count > 0 && !(components.ElementAt(0).View is Grid) && Keyboard.Modifiers == ModifierKeys.Control) ? SelectionTypes.Toggle : (((Keyboard.Modifiers & ~ModifierKeys.Control) != ModifierKeys.Shift) ? SelectionTypes.Primary : SelectionTypes.Add));
		}
		if ((selectionType & SelectionTypes.Primary) == SelectionTypes.Primary)
		{
			designItem = null;
			using (IEnumerator<DesignItem> enumerator = components.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					DesignItem current = enumerator.Current;
					designItem = current;
				}
			}
			selectionType &= ~SelectionTypes.Primary;
			if (selectionType == SelectionTypes.None && (components.Count != 1 || !IsComponentSelected(designItem) || array.Length != 1))
			{
				selectionType = SelectionTypes.Replace;
			}
		}
		HashSet<DesignItem> hashSet = new HashSet<DesignItem>();
		switch (selectionType)
		{
		case SelectionTypes.Add:
			foreach (DesignItem component in components)
			{
				if (_selectedComponents.Add(component))
				{
					hashSet.Add(component);
				}
			}
			break;
		case SelectionTypes.Remove:
			foreach (DesignItem component2 in components)
			{
				if (_selectedComponents.Remove(component2))
				{
					hashSet.Add(component2);
				}
			}
			break;
		case SelectionTypes.Replace:
			hashSet.AddRange(_selectedComponents);
			_selectedComponents.Clear();
			foreach (DesignItem component3 in components)
			{
				_selectedComponents.Add(component3);
				hashSet.Add(component3);
			}
			break;
		case SelectionTypes.Toggle:
			foreach (DesignItem component4 in components)
			{
				if (_selectedComponents.Contains(component4))
				{
					_selectedComponents.Remove(component4);
				}
				else
				{
					_selectedComponents.Add(component4);
				}
				hashSet.Add(component4);
			}
			break;
		default:
			throw new NotSupportedException(string.Concat("The selection type ", selectionType, " is not supported"));
		case SelectionTypes.None:
			break;
		}
		if (!IsComponentSelected(designItem))
		{
			designItem = null;
			using HashSet<DesignItem>.Enumerator enumerator6 = _selectedComponents.GetEnumerator();
			if (enumerator6.MoveNext())
			{
				DesignItem current6 = enumerator6.Current;
				designItem = current6;
			}
		}
		if (designItem != _primarySelection)
		{
			hashSet.Add(_primarySelection);
			hashSet.Add(designItem);
			if (PrimarySelectionChanging != null)
			{
				PrimarySelectionChanging(this, EventArgs.Empty);
			}
			_primarySelection = designItem;
			if (PrimarySelectionChanged != null)
			{
				PrimarySelectionChanged(this, EventArgs.Empty);
			}
			RaisePropertyChanged("PrimarySelection");
		}
		if (!_selectedComponents.SequenceEqual(array))
		{
			if (SelectionChanged != null)
			{
				SelectionChanged(this, new DesignItemCollectionEventArgs(hashSet));
			}
			RaisePropertyChanged("SelectedItems");
		}
	}

	private void RaisePropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}
}
