using System.Windows;
using SunEyeVision.SourceCommon.Shell.Shell;

namespace SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs;

public class FileSaveDialog : FileSaveDialogBase
{
	private bool overwritePrompt = true;

	private bool createPrompt;

	private bool isExpandedMode;

	private ShellFile shellFile;

	public bool OverwritePrompt
	{
		get
		{
			return overwritePrompt;
		}
		set
		{
			ThrowIfDialogShowingPropertyCannotBeChanged("OverwritePrompt");
			overwritePrompt = value;
		}
	}

	public bool CreatePrompt
	{
		get
		{
			return createPrompt;
		}
		set
		{
			ThrowIfDialogShowingPropertyCannotBeChanged("CreatePrompt");
			createPrompt = value;
		}
	}

	public bool IsExpandedMode
	{
		get
		{
			return isExpandedMode;
		}
		set
		{
			ThrowIfDialogShowingPropertyCannotBeChanged("IsExpandedMode");
			isExpandedMode = value;
		}
	}

	public ShellFile ShellFile
	{
		get
		{
			if (shellFile == null)
			{
				shellFile = GetShellFile();
			}
			return shellFile;
		}
	}

	public FileSaveDialog()
	{
	}

	public FileSaveDialog(string title)
		: base(title)
	{
	}

	public FileDialogResult Show()
	{
		return ShowDialog();
	}

	public FileDialogResult Show(Window parentWindow)
	{
		return ShowDialog(parentWindow);
	}

	protected override FileDialogOptions GetDialogOptions()
	{
		FileDialogOptions fileDialogOptions = base.GetDialogOptions();
		if (OverwritePrompt)
		{
			fileDialogOptions |= FileDialogOptions.OverwritePrompt;
		}
		if (CreatePrompt)
		{
			fileDialogOptions |= FileDialogOptions.CreatePrompt;
		}
		if (!IsExpandedMode)
		{
			fileDialogOptions |= FileDialogOptions.ExpandMode;
		}
		return fileDialogOptions;
	}
}
