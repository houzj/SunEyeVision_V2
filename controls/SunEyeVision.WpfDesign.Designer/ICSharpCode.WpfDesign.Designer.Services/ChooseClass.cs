using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Windows.Data;

namespace ICSharpCode.WpfDesign.Designer.Services;

public class ChooseClass : INotifyPropertyChanged
{
	private List<Type> projectClasses = new List<Type>();

	private ListCollectionView classes;

	private string filter;

	private bool showSystemClasses;

	public ICollectionView Classes => classes;

	public string Filter
	{
		get
		{
			return filter;
		}
		set
		{
			filter = value;
			Classes.Refresh();
			RaisePropertyChanged("Filter");
		}
	}

	public bool ShowSystemClasses
	{
		get
		{
			return showSystemClasses;
		}
		set
		{
			showSystemClasses = value;
			Classes.Refresh();
			RaisePropertyChanged("ShowSystemClasses");
		}
	}

	public Type CurrentClass => Classes.CurrentItem as Type;

	public event PropertyChangedEventHandler PropertyChanged;

	public ChooseClass(IEnumerable<Assembly> assemblies)
	{
		foreach (Assembly assembly in assemblies)
		{
			Type[] exportedTypes = assembly.GetExportedTypes();
			foreach (Type type in exportedTypes)
			{
				if (type.IsClass && !type.IsAbstract && !type.IsNested && !type.IsGenericTypeDefinition && !(type.GetConstructor(Type.EmptyTypes) == null))
				{
					projectClasses.Add(type);
				}
			}
		}
		projectClasses.Sort((Type c1, Type c2) => c1.Name.CompareTo(c2.Name));
		classes = new ListCollectionView(projectClasses);
		classes.Filter = FilterPredicate;
	}

	private bool FilterPredicate(object item)
	{
		Type type = item as Type;
		if (!ShowSystemClasses && (type.Namespace.StartsWith("System") || type.Namespace.StartsWith("Microsoft")))
		{
			return false;
		}
		return Match(type.Name, Filter);
	}

	private static bool Match(string className, string filter)
	{
		if (string.IsNullOrEmpty(filter))
		{
			return true;
		}
		return className.StartsWith(filter, StringComparison.InvariantCultureIgnoreCase);
	}

	private void RaisePropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}
}
