using System.ComponentModel;

namespace ICSharpCode.WpfDesign.PropertyGrid;

/// <summary>
/// View-Model class for a property grid category.
/// </summary>
public class Category : INotifyPropertyChanged
{
	private bool isExpanded = true;

	private bool isVisible;

	public string Name { get; private set; }

	public PropertyNodeCollection Properties { get; private set; }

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

	public bool IsVisible
	{
		get
		{
			return isVisible;
		}
		set
		{
			isVisible = value;
			RaisePropertyChanged("IsVisible");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public Category(string name)
	{
		Name = name;
		Properties = new PropertyNodeCollection();
	}

	private void RaisePropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}
}
