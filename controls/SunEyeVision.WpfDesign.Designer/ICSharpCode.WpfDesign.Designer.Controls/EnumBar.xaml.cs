using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using ICSharpCode.WpfDesign.Designer.themes;

namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// EnumBar
/// </summary>
public partial class EnumBar : UserControl, IComponentConnector
{
	private Type currentEnumType;

	public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(object), typeof(EnumBar), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

	public static readonly DependencyProperty ContainerProperty = DependencyProperty.Register("Container", typeof(Panel), typeof(EnumBar));

	public static readonly DependencyProperty ButtonStyleProperty = DependencyProperty.Register("ButtonStyle", typeof(Style), typeof(EnumBar));

	public object Value
	{
		get
		{
			return GetValue(ValueProperty);
		}
		set
		{
			SetValue(ValueProperty, value);
		}
	}

	public Panel Container
	{
		get
		{
			return (Panel)GetValue(ContainerProperty);
		}
		set
		{
			SetValue(ContainerProperty, value);
		}
	}

	public Style ButtonStyle
	{
		get
		{
			return (Style)GetValue(ButtonStyleProperty);
		}
		set
		{
			SetValue(ButtonStyleProperty, value);
		}
	}

	public EnumBar()
	{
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

	protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
	{
		base.OnPropertyChanged(e);
		if (e.Property == ValueProperty)
		{
			Type type = e.NewValue.GetType();
			if (currentEnumType != type)
			{
				currentEnumType = type;
				uxPanel.Children.Clear();
				foreach (object value in Enum.GetValues(type))
				{
					EnumButton enumButton = new EnumButton();
					enumButton.Value = value;
					enumButton.Content = Enum.GetName(type, value);
					enumButton.SetBinding(FrameworkElement.StyleProperty, new Binding("ButtonStyle")
					{
						Source = this
					});
					enumButton.PreviewMouseLeftButtonDown += button_PreviewMouseLeftButtonDown;
					uxPanel.Children.Add(enumButton);
				}
			}
			UpdateButtons();
			UpdateContainer();
		}
		else if (e.Property == ContainerProperty)
		{
			UpdateContainer();
		}
	}

	private void UpdateButtons()
	{
		foreach (EnumButton child in uxPanel.Children)
		{
			if (child.Value.Equals(Value))
			{
				child.IsChecked = true;
			}
			else
			{
				child.IsChecked = false;
			}
		}
	}

	private void UpdateContainer()
	{
		if (Container == null)
		{
			return;
		}
		for (int i = 0; i < uxPanel.Children.Count; i++)
		{
			EnumButton enumButton = uxPanel.Children[i] as EnumButton;
			if (enumButton.IsChecked.Value)
			{
				Container.Children[i].Visibility = Visibility.Visible;
			}
			else
			{
				Container.Children[i].Visibility = Visibility.Collapsed;
			}
		}
	}

	private void button_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		Value = (sender as EnumButton).Value;
		e.Handled = true;
	}
}
