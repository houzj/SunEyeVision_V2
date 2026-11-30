using System;

namespace SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Controls;

public abstract class FileDialogControl : IEquatable<FileDialogControl>
{
	public static readonly int MinDialogControlId = 16;

	private static int nextId = MinDialogControlId;

	public FileDialogBase Dialog { get; private set; }

	public string Name { get; private set; }

	public int Id { get; private set; }

	public bool Enabled
	{
		get
		{
			ThrowIfNotInitialized();
			return Dialog.GetControlEnabled(this);
		}
		set
		{
			ThrowIfNotInitialized();
			if (Dialog != null)
			{
				Dialog.SetControlEnabled(this, value);
			}
		}
	}

	public bool Visible
	{
		get
		{
			ThrowIfNotInitialized();
			return Dialog.GetControlVisible(this);
		}
		set
		{
			ThrowIfNotInitialized();
			if (Dialog != null)
			{
				Dialog.SetControlVisible(this, value);
			}
		}
	}

	public abstract string Text { get; set; }

	protected FileDialogControl(string name)
	{
		Id = GetNextId();
		Name = name;
	}

	private static int GetNextId()
	{
		int result = nextId;
		if (nextId == int.MaxValue)
		{
			nextId = int.MinValue;
			return result;
		}
		nextId++;
		return result;
	}

	internal virtual void Attach(FileDialogBase dialog)
	{
		Dialog = dialog;
	}

	internal virtual void Detach()
	{
		Dialog = null;
	}

	protected void ThrowIfNotInitialized()
	{
		if (Dialog == null)
		{
			throw new InvalidOperationException();
		}
	}

	public static bool operator ==(FileDialogControl left, FileDialogControl right)
	{
		return object.Equals(left, right);
	}

	public static bool operator !=(FileDialogControl left, FileDialogControl right)
	{
		return !object.Equals(left, right);
	}

	public bool Equals(FileDialogControl other)
	{
		if ((object)other == null)
		{
			return false;
		}
		if ((object)this == other)
		{
			return true;
		}
		return Id == other.Id;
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
		return Equals((FileDialogControl)obj);
	}

	public override int GetHashCode()
	{
		return Id.GetHashCode();
	}

	public override string ToString()
	{
		return $"FileDialogControl[Name={Name}, Id={Id}]";
	}
}
