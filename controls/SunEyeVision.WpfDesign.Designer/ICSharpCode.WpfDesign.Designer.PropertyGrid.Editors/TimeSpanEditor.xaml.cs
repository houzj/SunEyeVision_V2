using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using ICSharpCode.WpfDesign.Designer.themes;
using ICSharpCode.WpfDesign.PropertyGrid;

namespace ICSharpCode.WpfDesign.Designer.PropertyGrid.Editors;

/// <summary>
/// TimeSpanEditor
/// </summary>
[TypeEditor(typeof(TimeSpan))]
public partial class TimeSpanEditor : UserControl, IComponentConnector
{
	public static readonly DependencyProperty NeagtiveProperty = DependencyProperty.Register("Neagtive", typeof(bool), typeof(TimeSpanEditor), new PropertyMetadata(OnNeagtivePropertyChanged));

	public static readonly DependencyProperty DaysProperty = DependencyProperty.Register("Days", typeof(int), typeof(TimeSpanEditor), new PropertyMetadata(OnDaysPropertyChanged));

	public static readonly DependencyProperty HoursProperty = DependencyProperty.Register("Hours", typeof(int), typeof(TimeSpanEditor), new PropertyMetadata(OnHoursPropertyChanged));

	public static readonly DependencyProperty MinutesProperty = DependencyProperty.Register("Minutes", typeof(int), typeof(TimeSpanEditor), new PropertyMetadata(OnMinutesPropertyChanged));

	public static readonly DependencyProperty SecondsProperty = DependencyProperty.Register("Seconds", typeof(int), typeof(TimeSpanEditor), new PropertyMetadata(OnSecondsPropertyChanged));

	public static readonly DependencyProperty MiliSecondsProperty = DependencyProperty.Register("MiliSeconds", typeof(int), typeof(TimeSpanEditor), new PropertyMetadata(OnMiliSecondsPropertyChanged));

	public PropertyNode PropertyNode => DataContext as PropertyNode;

	public bool Neagtive
	{
		get
		{
			return (bool)GetValue(NeagtiveProperty);
		}
		set
		{
			SetValue(NeagtiveProperty, value);
		}
	}

	public int Days
	{
		get
		{
			return (int)GetValue(DaysProperty);
		}
		set
		{
			SetValue(DaysProperty, value);
		}
	}

	public int Hours
	{
		get
		{
			return (int)GetValue(HoursProperty);
		}
		set
		{
			SetValue(HoursProperty, value);
		}
	}

	public int Minutes
	{
		get
		{
			return (int)GetValue(MinutesProperty);
		}
		set
		{
			SetValue(MinutesProperty, value);
		}
	}

	public int Seconds
	{
		get
		{
			return (int)GetValue(SecondsProperty);
		}
		set
		{
			SetValue(SecondsProperty, value);
		}
	}

	public int MiliSeconds
	{
		get
		{
			return (int)GetValue(MiliSecondsProperty);
		}
		set
		{
			SetValue(MiliSecondsProperty, value);
		}
	}

	public TimeSpanEditor()
	{
		SpecialInitializeComponent();
		DataContextChanged += NumberEditor_DataContextChanged;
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

	private void NumberEditor_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (PropertyNode != null && PropertyNode.Value != null)
		{
			TimeSpan timeSpan = (TimeSpan)PropertyNode.Value;
			if (timeSpan < TimeSpan.Zero)
			{
				Neagtive = true;
				timeSpan = timeSpan.Negate();
			}
			Days = timeSpan.Days;
			Hours = timeSpan.Hours;
			Minutes = timeSpan.Minutes;
			Seconds = timeSpan.Seconds;
			MiliSeconds = timeSpan.Milliseconds;
		}
	}

	private void UpdateValue()
	{
		TimeSpan timeSpan = new TimeSpan(Days, Hours, Minutes, Seconds, MiliSeconds);
		if (Neagtive)
		{
			timeSpan = timeSpan.Negate();
		}
		PropertyNode.Value = timeSpan;
	}

	private static void OnNeagtivePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TimeSpanEditor timeSpanEditor = (TimeSpanEditor)d;
		timeSpanEditor.UpdateValue();
	}

	private static void OnDaysPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TimeSpanEditor timeSpanEditor = (TimeSpanEditor)d;
		timeSpanEditor.UpdateValue();
	}

	private static void OnHoursPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TimeSpanEditor timeSpanEditor = (TimeSpanEditor)d;
		if (timeSpanEditor.Hours > 23)
		{
			timeSpanEditor.Days++;
			timeSpanEditor.Hours = 0;
		}
		else if (timeSpanEditor.Hours < 0)
		{
			timeSpanEditor.Days--;
			timeSpanEditor.Hours = 23;
		}
		timeSpanEditor.UpdateValue();
	}

	private static void OnMinutesPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TimeSpanEditor timeSpanEditor = (TimeSpanEditor)d;
		if (timeSpanEditor.Minutes > 59)
		{
			timeSpanEditor.Hours++;
			timeSpanEditor.Minutes = 0;
		}
		else if (timeSpanEditor.Minutes < 0)
		{
			timeSpanEditor.Hours--;
			timeSpanEditor.Minutes = 59;
		}
		timeSpanEditor.UpdateValue();
	}

	private static void OnSecondsPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TimeSpanEditor timeSpanEditor = (TimeSpanEditor)d;
		if (timeSpanEditor.Seconds > 59)
		{
			timeSpanEditor.Minutes++;
			timeSpanEditor.Seconds = 0;
		}
		else if (timeSpanEditor.Seconds < 0)
		{
			timeSpanEditor.Minutes--;
			timeSpanEditor.Seconds = 59;
		}
		timeSpanEditor.UpdateValue();
	}

	private static void OnMiliSecondsPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TimeSpanEditor timeSpanEditor = (TimeSpanEditor)d;
		if (timeSpanEditor.MiliSeconds > 999)
		{
			timeSpanEditor.Seconds++;
			timeSpanEditor.MiliSeconds = 0;
		}
		else if (timeSpanEditor.MiliSeconds < 0)
		{
			timeSpanEditor.Seconds--;
			timeSpanEditor.MiliSeconds = 999;
		}
		timeSpanEditor.UpdateValue();
	}
}
