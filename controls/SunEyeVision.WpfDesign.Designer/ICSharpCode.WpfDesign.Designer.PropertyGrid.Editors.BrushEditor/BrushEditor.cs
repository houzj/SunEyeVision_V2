using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using ICSharpCode.WpfDesign.PropertyGrid;

namespace ICSharpCode.WpfDesign.Designer.PropertyGrid.Editors.BrushEditor;

public class BrushEditor : INotifyPropertyChanged
{
	public static BrushItem[] SystemBrushes = (from p in typeof(SystemColors).GetProperties(BindingFlags.Static | BindingFlags.Public)
		where p.PropertyType == typeof(SolidColorBrush)
		select new BrushItem
		{
			Name = p.Name,
			Brush = (Brush)p.GetValue(null, null)
		}).ToArray();

	public static BrushItem[] SystemColors = (from p in typeof(SystemColors).GetProperties(BindingFlags.Static | BindingFlags.Public)
		where p.PropertyType == typeof(Color)
		select new BrushItem
		{
			Name = p.Name,
			Brush = new SolidColorBrush((Color)p.GetValue(null, null))
		}).ToArray();

	public static BrushItem[] WpfBrushes = (from p in typeof(Brushes).GetProperties(BindingFlags.Static | BindingFlags.Public)
		where p.PropertyType == typeof(SolidColorBrush)
		select new BrushItem
		{
			Name = p.Name,
			Brush = (Brush)p.GetValue(null, null)
		}).ToArray();

	public static BrushItem[] WpfColors = (from p in typeof(Colors).GetProperties(BindingFlags.Static | BindingFlags.Public)
		where p.PropertyType == typeof(Color)
		select new BrushItem
		{
			Name = p.Name,
			Brush = new SolidColorBrush((Color)p.GetValue(null, null))
		}).ToArray();

	private SolidColorBrush solidColorBrush = new SolidColorBrush(Colors.White);

	private LinearGradientBrush linearGradientBrush;

	private RadialGradientBrush radialGradientBrush;

	private PropertyNode property;

	private BrushEditorKind currentKind;

	public PropertyNode Property
	{
		get
		{
			return property;
		}
		set
		{
			property = value;
			if (property != null && property.Value is Freezable { IsFrozen: not false } freezable)
			{
				property.Value = freezable.Clone();
			}
			DetermineCurrentKind();
			RaisePropertyChanged("Property");
			RaisePropertyChanged("Brush");
		}
	}

	public Brush Brush
	{
		get
		{
			if (property != null)
			{
				return property.Value as Brush;
			}
			return null;
		}
		set
		{
			if (property != null && property.Value != value)
			{
				property.Value = value;
				DetermineCurrentKind();
				RaisePropertyChanged("Brush");
			}
		}
	}

	public Color Color
	{
		get
		{
			return (Brush is SolidColorBrush) ? ((SolidColorBrush)Brush).Color : Colors.Black;
		}
		set
		{
			if (Brush is SolidColorBrush && !Brush.IsFrozen)
			{
				((SolidColorBrush)Brush).Color = value;
			}
			else
			{
				Brush = new SolidColorBrush(value);
			}
		}
	}

	public BrushEditorKind CurrentKind
	{
		get
		{
			return currentKind;
		}
		set
		{
			currentKind = value;
			RaisePropertyChanged("CurrentKind");
			switch (CurrentKind)
			{
			case BrushEditorKind.None:
				Brush = null;
				break;
			case BrushEditorKind.Solid:
				Brush = solidColorBrush;
				break;
			case BrushEditorKind.Linear:
				Brush = linearGradientBrush;
				break;
			case BrushEditorKind.Radial:
				Brush = radialGradientBrush;
				break;
			case BrushEditorKind.List:
				Brush = solidColorBrush;
				break;
			}
		}
	}

	public double GradientAngle
	{
		get
		{
			double x = linearGradientBrush.EndPoint.X - linearGradientBrush.StartPoint.X;
			double num = linearGradientBrush.EndPoint.Y - linearGradientBrush.StartPoint.Y;
			return Vector.AngleBetween(new Vector(1.0, 0.0), new Vector(x, 0.0 - num));
		}
		set
		{
			double num = value * Math.PI / 180.0;
			Point point = new Point(Math.Cos(num), 0.0 - Math.Sin(num));
			double num2 = 1.0 / Math.Max(Math.Abs(point.X), Math.Abs(point.Y));
			point.X *= num2;
			point.Y *= num2;
			Point point2 = new Point(0.0 - point.X, 0.0 - point.Y);
			linearGradientBrush.StartPoint = new Point((point2.X + 1.0) / 2.0, (point2.Y + 1.0) / 2.0);
			linearGradientBrush.EndPoint = new Point((point.X + 1.0) / 2.0, (point.Y + 1.0) / 2.0);
			RaisePropertyChanged("GradientAngle");
		}
	}

	public IEnumerable<BrushItem> AvailableWpfBrushes => WpfBrushes;

	public event PropertyChangedEventHandler PropertyChanged;

	public BrushEditor()
	{
		GradientStopCollection gradientStopCollection = new GradientStopCollection
		{
			new GradientStop(Colors.Black, 0.0),
			new GradientStop(Colors.White, 1.0)
		};
		linearGradientBrush = new LinearGradientBrush(gradientStopCollection);
		linearGradientBrush.EndPoint = new Point(1.0, 0.0);
		radialGradientBrush = new RadialGradientBrush(gradientStopCollection);
	}

	private void DetermineCurrentKind()
	{
		if (Brush == null)
		{
			CurrentKind = BrushEditorKind.None;
		}
		else if (Brush is SolidColorBrush)
		{
			solidColorBrush = Brush as SolidColorBrush;
			CurrentKind = BrushEditorKind.Solid;
		}
		else if (Brush is LinearGradientBrush)
		{
			linearGradientBrush = Brush as LinearGradientBrush;
			radialGradientBrush.GradientStops = linearGradientBrush.GradientStops;
			CurrentKind = BrushEditorKind.Linear;
		}
		else if (Brush is RadialGradientBrush)
		{
			radialGradientBrush = Brush as RadialGradientBrush;
			linearGradientBrush.GradientStops = linearGradientBrush.GradientStops;
			CurrentKind = BrushEditorKind.Radial;
		}
	}

	public void MakeGradientHorizontal()
	{
		GradientAngle = 0.0;
	}

	public void MakeGradientVertical()
	{
		GradientAngle = -90.0;
	}

	public void Commit()
	{
		if (Brush != null)
		{
			Property.Value = Brush.Clone();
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
