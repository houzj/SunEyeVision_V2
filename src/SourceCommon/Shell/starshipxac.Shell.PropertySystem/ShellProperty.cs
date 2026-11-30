using System;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.HikCostomDialog;
using SunEyeVision.SourceCommon.Shell.Shell.PropertySystem.Internal;
using SunEyeVision.SourceCommon.Shell.Shell.PropertySystem.Interop;
using SunEyeVision.SourceCommon.Shell.Shell.Resources;

namespace SunEyeVision.SourceCommon.Shell.Shell.PropertySystem;

public class ShellProperty<T> : IShellProperty
{
	private ShellPropertyDescription description;

	private IconReference iconReference;

	private ShellObject ShellObject { get; set; }

	private ShellPropertyStore PropertyStore { get; set; }

	public ShellPropertyKey PropertyKey { get; private set; }

	public ShellPropertyDescription Description
	{
		get
		{
			if (description == null)
			{
				description = ShellPropertyDescriptionFactory.Create(PropertyKey);
			}
			return description;
		}
	}

	public string CanonicalName => Description.CanonicalName;

	public T Value
	{
		get
		{
			if (ShellObject != null)
			{
				return ShellObject.ShellItem.GetPropertyValue<T>(PropertyKey);
			}
			if (PropertyStore != null)
			{
				return PropertyStore.GetValue<T>(PropertyKey);
			}
			return default;
		}
		set
		{
			if (ShellObject != null)
			{
				using (ShellPropertyWriter shellPropertyWriter = new ShellPropertyWriter(ShellObject))
				{
					shellPropertyWriter.WriteProperty(this, value, AllowSetTruncatedValue);
					return;
				}
			}
			if (PropertyStore != null)
			{
				throw new InvalidOperationException(ErrorMessages.ShellPropertyCannotSetProperty);
			}
		}
	}

	public object ValueAsObject
	{
		get
		{
			if (ShellObject != null)
			{
				return ShellObject.ShellItem.GetPropertyValue(PropertyKey);
			}
			if (PropertyStore != null)
			{
				return PropertyStore.GetValue(PropertyKey);
			}
			return null;
		}
	}

	public Type ValueType => Description.ValueType;

	public bool AllowSetTruncatedValue { get; set; }

	public IconReference IconReference
	{
		get
		{
			if (iconReference == null)
			{
				using ShellPropertyStore shellPropertyStore = ShellPropertyStore.Create(ShellObject);
				PropVariant propVariant = default;
				try
				{
					shellPropertyStore.GetPropVariant(PropertyKey, out propVariant);
					string imageReferencePath = Description.GetImageReferencePath(ref propVariant);
					if (imageReferencePath != null)
					{
						iconReference = new IconReference(imageReferencePath);
					}
				}
				finally
				{
					propVariant.Clear();
				}
			}
			return iconReference;
		}
	}

	public ShellProperty(ShellObject shellObject, Guid formatId, uint propId)
	{
		PropertyKey = ShellPropertyKeyFactory.Create(formatId, propId);
		ShellObject = shellObject;
		AllowSetTruncatedValue = false;
		if (Description.ValueType != typeof(T))
		{
			throw new InvalidOperationException(string.Format(ErrorMessages.ShellPropertyUnmatchValueType, typeof(T), Description.ValueType));
		}
	}

	public ShellProperty(ShellObject shellObject, string canonicalName)
	{
		PropertyKey = ShellPropertyKeyFactory.Create(canonicalName);
		ShellObject = shellObject;
		AllowSetTruncatedValue = false;
		if (Description.ValueType != typeof(T))
		{
			throw new InvalidOperationException(string.Format(ErrorMessages.ShellPropertyUnmatchValueType, typeof(T), Description.ValueType));
		}
	}

	internal ShellProperty(ShellPropertyKey propertyKey, ShellPropertyDescription description, ShellObject shellObject)
	{
		ShellObject = shellObject;
		PropertyKey = propertyKey;
		this.description = description;
		AllowSetTruncatedValue = false;
		if (Description.ValueType != typeof(T))
		{
			throw new InvalidOperationException(string.Format(ErrorMessages.ShellPropertyUnmatchValueType, typeof(T), Description.ValueType));
		}
	}

	internal ShellProperty(ShellPropertyKey propertyKey, ShellPropertyDescription description, ShellPropertyStore propertyStore)
	{
		PropertyStore = propertyStore;
		PropertyKey = propertyKey;
		this.description = description;
		AllowSetTruncatedValue = false;
		if (Description.ValueType != typeof(T))
		{
			throw new InvalidOperationException(string.Format(ErrorMessages.ShellPropertyUnmatchValueType, typeof(T), Description.ValueType));
		}
	}

	public T GetValue(T defaultValue = default(T))
	{
		try
		{
			if (ShellObject != null)
			{
				return ShellObject.ShellItem.GetPropertyValue<T>(PropertyKey);
			}
			if (PropertyStore != null)
			{
				return PropertyStore.GetValue<T>(PropertyKey);
			}
			return defaultValue;
		}
		catch
		{
			return defaultValue;
		}
	}

	public bool TryGetValue(out T result)
	{
		try
		{
			if (ShellObject != null)
			{
				result = ShellObject.ShellItem.GetPropertyValue<T>(PropertyKey);
				return true;
			}
			if (PropertyStore != null)
			{
				result = PropertyStore.GetValue<T>(PropertyKey);
				return true;
			}
			result = default;
			return false;
		}
		catch (Exception)
		{
			result = default;
			return false;
		}
	}

	public string GetDisplayText(PropertyDescriptionFormatFlags formatFlags)
	{
		using ShellPropertyStore shellPropertyStore = ShellPropertyStore.Create(ShellObject);
		PropVariant propVariant = default;
		try
		{
			shellPropertyStore.GetPropVariant(PropertyKey, out propVariant);
			return Description.GetDisplayText(ref propVariant, formatFlags);
		}
		finally
		{
			propVariant.Clear();
		}
	}

	public bool TryGetDisplayText(PropertyDescriptionFormatFlags formatFlags, out string text)
	{
		using ShellPropertyStore shellPropertyStore = ShellPropertyStore.Create(ShellObject);
		PropVariant propVariant = default;
		try
		{
			shellPropertyStore.GetPropVariant(PropertyKey, out propVariant);
			if (!Description.TryGetDisplayText(ref propVariant, formatFlags, out text))
			{
				text = string.Empty;
				return false;
			}
			return true;
		}
		finally
		{
			propVariant.Clear();
		}
	}

	public void ClearValue()
	{
		try
		{
			using ShellPropertyStore shellPropertyStore = ShellPropertyStore.CreateWritable(ShellObject);
			shellPropertyStore.ClearValue(PropertyKey);
			shellPropertyStore.Commit();
		}
		catch (InvalidComObjectException innerException)
		{
			throw new ShellException(ErrorMessages.ShellPropertyUnableToGetWritableProperty, innerException);
		}
		catch (InvalidCastException innerException2)
		{
			throw new ShellException(ErrorMessages.ShellPropertyUnableToGetWritableProperty, innerException2);
		}
	}

	public override string ToString()
	{
		if (Value == null)
		{
			return string.Empty;
		}
		return $"{Value}";
	}
}
