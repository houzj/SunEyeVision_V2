using System;
using System.Threading.Tasks;
using System.Windows;
using SunEyeVision.SourceCommon.Shell.Shell;

namespace SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs;

public sealed class SaveFileSelector : FileSaveDialogBase
{
	private bool overwritePrompt = true;

	private bool createPrompt;

	private bool isExpandedMode;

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

	public SaveFileSelector()
	{
	}

	public SaveFileSelector(string title)
		: base(title)
	{
	}

	public async Task<ShellFile> SelectSingleFileAsync()
	{
		ShellFile result = null;
		await InvokeAsync(() =>
		{
			if (ShowDialog() == FileDialogResult.Ok)
			{
				result = GetShellFile();
			}
		});
		return result;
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

	private static async Task InvokeAsync(Action action)
	{
		if (Application.Current != null && Application.Current.Dispatcher != null)
		{
			if (Application.Current.Dispatcher.CheckAccess())
			{
				action();
			}
			else
			{
				await Application.Current.Dispatcher.InvokeAsync(action);
			}
		}
	}
}
