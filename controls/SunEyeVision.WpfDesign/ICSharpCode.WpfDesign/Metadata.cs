using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;

namespace ICSharpCode.WpfDesign;

/// <summary>
/// Contains helper methods for retrieving meta data.
/// </summary>
public static class Metadata
{
	private static Dictionary<Type, List<object>> standardValues = new Dictionary<Type, List<object>>();

	private static Dictionary<Type, Dictionary<DependencyProperty, object>> standardPropertyValues = new Dictionary<Type, Dictionary<DependencyProperty, object>>();

	private static HashSet<string> hiddenProperties = new HashSet<string>();

	private static HashSet<string> popularProperties = new HashSet<string>();

	private static HashSet<Type> popularControls = new HashSet<Type>();

	private static Dictionary<string, NumberRange> ranges = new Dictionary<string, NumberRange>();

	private static HashSet<Type> placementDisabled = new HashSet<Type>();

	private static Dictionary<Type, Size> defaultSizes = new Dictionary<Type, Size>();

	/// <summary>
	/// Gets the full name of a dependency property (OwnerType.FullName + "." + Name).
	/// </summary>
	public static string GetFullName(this DependencyProperty p)
	{
		return p.OwnerType.FullName + "." + p.Name;
	}

	/// <summary>
	/// Registers a set of standard values for a <paramref name="type" /> by using the
	/// public static properties of the type <paramref name="valuesContainer" />.
	/// </summary>
	/// <example>Metadata.AddStandardValues(typeof(Brush), typeof(Brushes));</example>
	public static void AddStandardValues(Type type, Type valuesContainer)
	{
		AddStandardValues(type, from p in valuesContainer.GetProperties(BindingFlags.Static | BindingFlags.Public)
			select p.GetValue(null, null));
	}

	/// <summary>
	/// Registers a set of standard <paramref name="values" /> for a <paramref name="type" />.
	/// </summary>
	/// <remarks>You can call this method multiple times to add additional standard values.</remarks>
	public static void AddStandardValues<T>(Type type, IEnumerable<T> values)
	{
		lock (standardValues)
		{
			if (!standardValues.TryGetValue(type, out var value))
			{
				value = new List<object>();
				standardValues[type] = value;
			}
			foreach (T value2 in values)
			{
				value.Add(value2);
			}
		}
	}

	/// <summary>
	/// Retrieves the standard values for the specified <paramref name="type" />.
	/// </summary>
	public static IEnumerable GetStandardValues(Type type)
	{
		Type underlyingType = Nullable.GetUnderlyingType(type);
		if (type.IsEnum)
		{
			return Enum.GetValues(type);
		}
		if (underlyingType != null && underlyingType.IsEnum)
		{
			return Enum.GetValues(underlyingType);
		}
		lock (standardValues)
		{
			if (standardValues.TryGetValue(type, out var value))
			{
				return value;
			}
		}
		return null;
	}

	/// <summary>
	/// Hides the specified property (marks it as not browsable).
	/// </summary>
	public static void HideProperty(DependencyProperty p)
	{
		lock (hiddenProperties)
		{
			hiddenProperties.Add(p.GetFullName());
		}
	}

	/// <summary>
	/// Hides the specified property (marks it as not browsable).
	/// </summary>
	public static void HideProperty(Type type, string member)
	{
		lock (hiddenProperties)
		{
			hiddenProperties.Add(type.FullName + "." + member);
		}
	}

	/// <summary>
	/// Gets whether the specified property is browsable (should be visible in property grids).
	/// </summary>
	public static bool IsBrowsable(DesignItemProperty p)
	{
		lock (hiddenProperties)
		{
			if (hiddenProperties.Contains(p.DependencyFullName))
			{
				return false;
			}
		}
		return true;
	}

	/// <summary>
	/// Registers a popular property (shown first in the property grid).
	/// </summary>
	public static void AddPopularProperty(DependencyProperty p)
	{
		lock (popularProperties)
		{
			popularProperties.Add(p.GetFullName());
		}
	}

	/// <summary>
	/// Registers a popular property (shown first in the property grid).
	/// </summary>
	public static void AddPopularProperty(Type type, string member)
	{
		lock (popularProperties)
		{
			popularProperties.Add(type.FullName + "." + member);
		}
	}

	/// <summary>
	/// Gets whether the specified property was registered as popular.
	/// </summary>
	public static bool IsPopularProperty(DesignItemProperty p)
	{
		lock (popularProperties)
		{
			if (popularProperties.Contains(p.DependencyFullName))
			{
				return true;
			}
		}
		return false;
	}

	/// <summary>
	/// Registers a popular control (visible in the default toolbox).
	/// </summary>
	public static void AddPopularControl(Type t)
	{
		lock (popularControls)
		{
			popularControls.Add(t);
		}
	}

	/// <summary>
	/// Gets the list of popular controls.
	/// </summary>
	public static IEnumerable<Type> GetPopularControls()
	{
		lock (popularControls)
		{
			return popularControls.ToArray();
		}
	}

	/// <summary>
	/// Gets whether the specified control was registered as popular.
	/// </summary>
	public static bool IsPopularControl(Type t)
	{
		lock (popularControls)
		{
			return popularControls.Contains(t);
		}
	}

	/// <summary>
	/// Registers the value range for the property.
	/// </summary>
	public static void AddValueRange(DependencyProperty p, double min, double max)
	{
		lock (ranges)
		{
			ranges[p.GetFullName()] = new NumberRange
			{
				Min = min,
				Max = max
			};
		}
	}

	/// <summary>
	/// Gets the registered value range for the property, or null if no range was registered.
	/// </summary>
	public static NumberRange GetValueRange(DesignItemProperty p)
	{
		lock (ranges)
		{
			if (ranges.TryGetValue(p.DependencyFullName, out var value))
			{
				return value;
			}
		}
		return null;
	}

	/// <summary>
	/// Disables the default placement behaviour (setting the ContentProperty) for the type.
	/// </summary>
	public static void DisablePlacement(Type type)
	{
		lock (placementDisabled)
		{
			placementDisabled.Add(type);
		}
	}

	/// <summary>
	/// Gets whether thr default placement behaviour (setting the ContentProperty) was disabled for the type.
	/// </summary>
	public static bool IsPlacementDisabled(Type type)
	{
		lock (placementDisabled)
		{
			return placementDisabled.Contains(type);
		}
	}

	/// <summary>
	/// Registers a default size for new controls of the specified type.
	/// </summary>
	public static void AddDefaultSize(Type t, Size s)
	{
		lock (defaultSizes)
		{
			defaultSizes[t] = s;
		}
	}

	/// <summary>
	/// Gets the default size for new controls of the specified type,
	/// or new Size(double.NaN, double.NaN) if no default size was registered.
	/// </summary>
	public static Size? GetDefaultSize(Type t, bool checkBasetype = true)
	{
		lock (defaultSizes)
		{
			while (t != null)
			{
				if (defaultSizes.TryGetValue(t, out var value))
				{
					return value;
				}
				t = (checkBasetype ? t.BaseType : null);
			}
		}
		return null;
	}

	/// <summary>
	/// Registers a default Property Value wich should be used
	/// </summary>
	public static void AddDefaultPropertyValue(Type t, DependencyProperty p, object value)
	{
		lock (standardPropertyValues)
		{
			if (!standardPropertyValues.TryGetValue(t, out var value2))
			{
				value2 = new Dictionary<DependencyProperty, object>();
				standardPropertyValues.Add(t, value2);
			}
			value2[p] = value;
		}
	}

	/// <summary>
	/// Gets Default Propertie Values for a type
	/// </summary>
	public static Dictionary<DependencyProperty, object> GetDefaultPropertyValues(Type t)
	{
		lock (standardPropertyValues)
		{
			if (standardPropertyValues.TryGetValue(t, out var value))
			{
				return value;
			}
			return null;
		}
	}
}
