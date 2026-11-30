using System.Linq;
using SunEyeVision.SourceCommon.Shell.Shell;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;
using SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Interop;

namespace SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs;

public abstract class FileSaveDialogBase : FileDialogBase
{
	private bool validateNames = true;

	private bool appendExtension = true;

	private bool restoreDirectory = true;

	private bool addToMruList = true;

	private bool setFilter;

	private string defaultFileExtension;

	public bool ValidateNames
	{
		get
		{
			return validateNames;
		}
		set
		{
			ThrowIfDialogShowingPropertyCannotBeChanged("ValidateNames");
			validateNames = value;
		}
	}

	public bool AppendExtension
	{
		get
		{
			return appendExtension;
		}
		set
		{
			ThrowIfDialogShowingPropertyCannotBeChanged("AppendExtension");
			appendExtension = value;
		}
	}

	public bool RestoreDirectory
	{
		get
		{
			return restoreDirectory;
		}
		set
		{
			ThrowIfDialogShowingPropertyCannotBeChanged("RestoreDirectory");
			restoreDirectory = value;
		}
	}

	public bool AddToMostRecentlyUsedList
	{
		get
		{
			return addToMruList;
		}
		set
		{
			ThrowIfDialogShowingPropertyCannotBeChanged("AddToMostRecentlyUsedList");
			addToMruList = value;
		}
	}

	public bool AllowPropertyEditing { get; set; }

	public string DefaultFileName { get; set; }

	public string DefaultFileExtension
	{
		get
		{
			return defaultFileExtension;
		}
		set
		{
			defaultFileExtension = value;
			AppendExtension = !string.IsNullOrWhiteSpace(defaultFileExtension);
		}
	}

	public FileTypeFilterCollection FileTypeFilters { get; set; }

	public FileTypeFilter SelectedFileTypeFilter
	{
		get
		{
			IFileSaveDialog fileSaveDialog = (IFileSaveDialog)FileDialogInternal.FileDialogNative;
			if (fileSaveDialog == null)
			{
				return null;
			}
			fileSaveDialog.GetFileTypeIndex(out var piFileType);
			return FileTypeFilters[(int)piFileType];
		}
	}

	public int SelectedFileTypeFilterIndex
	{
		get
		{
			IFileSaveDialog fileSaveDialog = (IFileSaveDialog)FileDialogInternal.FileDialogNative;
			if (fileSaveDialog == null)
			{
				return -1;
			}
			fileSaveDialog.GetFileTypeIndex(out var piFileType);
			return (int)piFileType;
		}
	}

	protected FileSaveDialogBase()
	{
		FileTypeFilters = new FileTypeFilterCollection();
	}

	protected FileSaveDialogBase(string title)
		: base(title)
	{
		FileTypeFilters = new FileTypeFilterCollection();
	}

	public ShellFile GetShellFile()
	{
		((IFileSaveDialog)FileDialogInternal.FileDialogNative).GetResult(out var ppsi);
		if (ppsi == null)
		{
			return null;
		}
		return ShellFactory.FromShellItem(new ShellItem((IShellItem2)ppsi)) as ShellFile;
	}

	public void SetSaveAsFile(ShellFile shellFile)
	{
		((IFileSaveDialog)FileDialogInternal.FileDialogNative).SetSaveAsItem(shellFile.ShellItem.ShellItemInterface);
	}

	internal override IFileDialog2 CreateNativeFileDialog()
	{
		return (FileSaveDialogNative)new FileSaveDialogCoClass();
	}

	protected override FileDialogOptions GetDialogOptions()
	{
		FileDialogOptions fileDialogOptions = base.GetDialogOptions();
		if (appendExtension)
		{
			fileDialogOptions |= FileDialogOptions.AppendDefaultExtension;
		}
		if (restoreDirectory)
		{
			fileDialogOptions |= FileDialogOptions.RestoreDirectory;
		}
		return fileDialogOptions;
	}

	protected override void SetNativeSettings()
	{
		base.SetNativeSettings();
		if (FileTypeFilters.Any() && !setFilter)
		{
			SetFilter();
		}
		if (!string.IsNullOrWhiteSpace(DefaultFileName))
		{
			FileDialogInternal.SetDefaultFileName(DefaultFileName);
		}
		if (!string.IsNullOrEmpty(DefaultFileExtension))
		{
			FileDialogInternal.SetDefaultExtension(DefaultFileExtension);
		}
	}

	private void SetFilter()
	{
		FileDialogInternal.SetFilters(FileTypeFilters);
		setFilter = true;
		if (string.IsNullOrWhiteSpace(DefaultFileExtension))
		{
			return;
		}
		for (int i = 0; i < FileTypeFilters.Count; i++)
		{
			if (FileTypeFilters[i].Extensions.Contains(DefaultFileExtension))
			{
				FileDialogInternal.SetFilterIndex(i + 1);
				break;
			}
		}
	}
}
