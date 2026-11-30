using System;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.HikCostomDialog;
using SunEyeVision.SourceCommon.Shell.Shell.PropertySystem.Interop;

namespace SunEyeVision.SourceCommon.Shell.Shell.PropertySystem;

public class ShellPropertyWriter : IDisposable
{
	private bool disposed;

	private ShellPropertyStore Store { get; set; }

	internal ShellPropertyWriter(ShellObject shellObject)
	{
		try
		{
			Store = ShellPropertyStore.CreateWritable(shellObject);
		}
		catch (InvalidComObjectException innerException)
		{
			throw new ShellException(ErrorMessages.ShellPropertyUnableToGetWritableProperty, innerException);
		}
		catch (InvalidCastException)
		{
			throw new ShellException(ErrorMessages.ShellPropertyUnableToGetWritableProperty);
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (disposing)
			{
				Store.Commit();
				Store.Dispose();
			}
			disposed = true;
		}
	}

	public void Close()
	{
		Dispose();
	}

	public void WriteProperty(ShellPropertyKey propertyKey, object value)
	{
		WriteProperty(propertyKey, value, allowTruncatedValue: true);
	}

	public void WriteProperty(ShellPropertyKey propertyKey, object value, bool allowTruncatedValue)
	{
		PropVariant propVar = PropVariant.FromObject(value);
		try
		{
			Store.SetValue(propertyKey, ref propVar, allowTruncatedValue);
		}
		finally
		{
			propVar.Clear();
		}
	}

	public void WriteProperty(string canonicalName, object value)
	{
		WriteProperty(canonicalName, value, allowTruncatedValue: true);
	}

	public void WriteProperty(string canonicalName, object value, bool allowTruncatedValue)
	{
		ShellPropertyKey propertyKey = ShellPropertyKey.FromCanonicalName(canonicalName);
		WriteProperty(propertyKey, value, allowTruncatedValue);
	}

	public void WriteProperty(IShellProperty shellProperty, object value)
	{
		WriteProperty(shellProperty, value, allowTruncatedValue: true);
	}

	public void WriteProperty(IShellProperty shellProperty, object value, bool allowTruncatedValue)
	{
		WriteProperty(shellProperty.PropertyKey, value, allowTruncatedValue);
	}

	public void WriteProperty<T>(ShellProperty<T> shellProperty, T value)
	{
		WriteProperty(shellProperty, value, allowTruncatedValue: true);
	}

	public void WriteProperty<T>(ShellProperty<T> shellProperty, T value, bool allowTruncatedValue)
	{
		WriteProperty(shellProperty.PropertyKey, value, allowTruncatedValue);
	}
}
