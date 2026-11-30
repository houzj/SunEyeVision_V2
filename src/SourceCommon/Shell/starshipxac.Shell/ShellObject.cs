using System;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using SunEyeVision.SourceCommon.Shell.Shell.Media.Imaging;
using SunEyeVision.SourceCommon.Shell.Shell.PropertySystem;

namespace SunEyeVision.SourceCommon.Shell.Shell;

public abstract class ShellObject : INotifyPropertyChanged, IDisposable, IEquatable<ShellObject>
{
	private bool disposed;

	private string parsingName;

	private ShellProperties properties;

	private ShellProperty<string> contentTypeProperty;

	private ShellProperty<DateTime?> dateCreatedProperty;

	private ShellProperty<DateTime?> dateModifiedProperty;

	private ShellProperty<DateTime?> dateAccessedProperty;

	private ShellThumbnailFactory thumbnailFactory;

	private static readonly ConcurrentDictionary<string, PropertyChangedEventArgs> PropertyChangedEventArgsDictionary = new ConcurrentDictionary<string, PropertyChangedEventArgs>();

	internal ShellItem ShellItem { get; private set; }

	public virtual string ParsingName
	{
		get
		{
			if (parsingName == null)
			{
				parsingName = ShellItem.GetParsingName();
			}
			return parsingName;
		}
	}

	public virtual string Name => Path.GetFileName(ParsingName);

	public virtual string DisplayName
	{
		get
		{
			return ShellItem.GetDisplayName();
		}
		protected set
		{
		}
	}

	public bool IsFileSystem => ShellItem.IsFileSystem;

	public string ContentType
	{
		get
		{
			if (contentTypeProperty == null)
			{
				contentTypeProperty = new ShellProperty<string>(this, "System.ContentType");
			}
			return contentTypeProperty.Value ?? string.Empty;
		}
	}

	public virtual DateTime DateCreated
	{
		get
		{
			if (dateCreatedProperty == null)
			{
				dateCreatedProperty = new ShellProperty<DateTime?>(this, "System.DateCreated");
			}
			return dateCreatedProperty.Value.GetValueOrDefault(DateTime.MinValue);
		}
	}

	public virtual DateTime DateModified
	{
		get
		{
			if (dateModifiedProperty == null)
			{
				dateModifiedProperty = new ShellProperty<DateTime?>(this, "System.DateModified");
			}
			return dateModifiedProperty.Value.GetValueOrDefault(DateTime.MinValue);
		}
	}

	public virtual DateTime DateAccessed
	{
		get
		{
			if (dateAccessedProperty == null)
			{
				dateAccessedProperty = new ShellProperty<DateTime?>(this, "System.DateAccessed");
			}
			return dateAccessedProperty.Value.GetValueOrDefault(DateTime.MinValue);
		}
	}

	private ShellThumbnailFactory ThumbnailFactory
	{
		get
		{
			if (thumbnailFactory == null)
			{
				thumbnailFactory = new ShellThumbnailFactory(ShellItem);
			}
			return thumbnailFactory;
		}
	}

	public ShellProperties Properties
	{
		get
		{
			if (properties == null)
			{
				properties = new ShellProperties(this);
			}
			return properties;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	internal ShellObject(ShellItem shellItem)
	{
		ShellItem = shellItem;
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
				ShellItem.Dispose();
			}
			disposed = true;
		}
	}

	public virtual string GetDisplayName(DisplayNameTypes displayNameType)
	{
		return ShellItem.GetDisplayName(displayNameType);
	}

	public ShellThumbnail GetThumbnail(ThumbnailMode thumbnailMode)
	{
		return ThumbnailFactory.Create(thumbnailMode);
	}

	public ShellThumbnail GetThumbnail(double width, double height)
	{
		return ThumbnailFactory.Create(width, height);
	}

	public ShellFolder GetFolder()
	{
		ShellItem parent = ShellItem.GetParent();
		if (parent == null)
		{
			return null;
		}
		return ShellFactory.FromShellFolderItem(parent);
	}

	protected virtual void RaisePropertyChanged([CallerMemberName] string propertyName = "")
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, GetPropertyChangedEventArgs(propertyName));
		}
	}

	private static PropertyChangedEventArgs GetPropertyChangedEventArgs(string propertyName)
	{
		return PropertyChangedEventArgsDictionary.GetOrAdd(propertyName, (string name) => new PropertyChangedEventArgs(name));
	}

	public static bool operator ==(ShellObject left, ShellObject right)
	{
		return object.Equals(left, right);
	}

	public static bool operator !=(ShellObject left, ShellObject right)
	{
		return !object.Equals(left, right);
	}

	public bool Equals(ShellObject other)
	{
		if ((object)other == null)
		{
			return false;
		}
		if ((object)this == other)
		{
			return true;
		}
		return string.Compare(ParsingName, other.ParsingName, StringComparison.OrdinalIgnoreCase) == 0;
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (this == obj)
		{
			return true;
		}
		if (GetType() != obj.GetType())
		{
			return false;
		}
		return string.Compare(ParsingName, ((ShellObject)obj).ParsingName, StringComparison.OrdinalIgnoreCase) == 0;
	}

	public override int GetHashCode()
	{
		return ParsingName.GetHashCode();
	}

	public override string ToString()
	{
		return $"{{{ParsingName.GetType().Name}: {ParsingName}}}";
	}
}
