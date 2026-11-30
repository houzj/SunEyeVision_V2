using System;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.HikCostomDialog;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;
using SunEyeVision.SourceCommon.Shell.Shell.PropertySystem.Interop;

namespace SunEyeVision.SourceCommon.Shell.Shell.PropertySystem;

public class ShellPropertyStore : IDisposable
{
	private bool disposed;

	private readonly IPropertyStore propertyStoreNative;

	public int Count
	{
		get
		{
			propertyStoreNative.GetCount(out var propertyCount);
			return (int)propertyCount;
		}
	}

	public ShellPropertyKey this[int index] => GetAt((uint)index);

	private ShellPropertyStore(IPropertyStore propertyStoreNative)
	{
		this.propertyStoreNative = propertyStoreNative;
	}

	~ShellPropertyStore()
	{
		Dispose(disposing: false);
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
			Marshal.ReleaseComObject(propertyStoreNative);
			disposed = true;
		}
	}

	public static ShellPropertyStore Create(ShellObject shellObject)
	{
		Guid riid = new Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99");
		HRESULT propertyStore = shellObject.ShellItem.ShellItemInterface.GetPropertyStore(GETPROPERTYSTOREFLAGS.GPS_BESTEFFORT, ref riid, out var ppv);
		if (HRESULT.Failed(propertyStore) || ppv == null)
		{
			throw ShellException.FromHRESULT(propertyStore);
		}
		return new ShellPropertyStore(ppv);
	}

	public static ShellPropertyStore CreateWritable(ShellObject shellObject)
	{
		Guid riid = new Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99");
		HRESULT propertyStore = shellObject.ShellItem.ShellItemInterface.GetPropertyStore(GETPROPERTYSTOREFLAGS.GPS_READWRITE, ref riid, out var ppv);
		if (HRESULT.Failed(propertyStore))
		{
			throw new ShellException(ErrorMessages.ShellPropertyUnableToGetWritableProperty, propertyStore);
		}
		return new ShellPropertyStore(ppv);
	}

	public object GetValue(ShellPropertyKey propertyKey)
	{
		PropVariant pv = default;
		try
		{
			PROPERTYKEY key = propertyKey.PropertyKeyNative;
			propertyStoreNative.GetValue(ref key, out pv);
			return pv.GetValue();
		}
		finally
		{
			pv.Clear();
		}
	}

	public T GetValue<T>(ShellPropertyKey propertyKey)
	{
		PropVariant pv = default;
		try
		{
			PROPERTYKEY key = propertyKey.PropertyKeyNative;
			propertyStoreNative.GetValue(ref key, out pv);
			return pv.GetValue<T>();
		}
		finally
		{
			pv.Clear();
		}
	}

	internal void GetPropVariant(ShellPropertyKey propertyKey, out PropVariant propVariant)
	{
		PROPERTYKEY key = propertyKey.PropertyKeyNative;
		propertyStoreNative.GetValue(ref key, out propVariant);
	}

	internal void SetValue(ShellPropertyKey propertyKey, ref PropVariant propVar)
	{
		PROPERTYKEY key = propertyKey.PropertyKeyNative;
		HRESULT hRESULT = propertyStoreNative.SetValue(ref key, ref propVar);
		if (HRESULT.Failed(hRESULT))
		{
			throw new ShellException(ErrorMessages.ShellPropertySetValue, hRESULT);
		}
	}

	internal void SetValue(ShellPropertyKey propertyKey, ref PropVariant propVar, bool allowTruncatedValue)
	{
		PROPERTYKEY key = propertyKey.PropertyKeyNative;
		HRESULT hRESULT = propertyStoreNative.SetValue(ref key, ref propVar);
		if (HRESULT.Failed(hRESULT))
		{
			throw new ShellException(ErrorMessages.ShellPropertySetValue, hRESULT);
		}
		if (!allowTruncatedValue && hRESULT == ShellNativeMethods.InPlaceStringTruncated)
		{
			throw new ArgumentOutOfRangeException(propVar.GetType().Name, ErrorMessages.ShellPropertyValueTruncated);
		}
	}

	public ShellPropertyKey GetAt(uint propertyIndex)
	{
		propertyStoreNative.GetAt(propertyIndex, out var key);
		return new ShellPropertyKey(key);
	}

	internal PROPERTYKEY GetPropertyKeyAt(uint propertyIndex)
	{
		propertyStoreNative.GetAt(propertyIndex, out var key);
		return key;
	}

	public void ClearValue(ShellPropertyKey propertyKey)
	{
		PropVariant propVar = default;
		try
		{
			SetValue(propertyKey, ref propVar);
		}
		finally
		{
			propVar.Clear();
		}
	}

	public void Commit()
	{
		propertyStoreNative.Commit();
	}
}
