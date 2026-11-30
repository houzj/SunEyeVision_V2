using System.Linq;
using SunEyeVision.SourceCommon.Shell.Shell;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;
using SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Controls;
using SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Interop;

namespace SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Internal;

internal class FileDialogEventsInternal : IFileDialogEvents, IFileDialogControlEvents
{
	private bool firstFolderChanged = true;

	public FileDialogBase Dialog { get; private set; }

	public FileDialogEventsInternal(FileDialogBase dialog)
	{
		Dialog = dialog;
	}

	public HRESULT OnFileOk(IFileDialog pfd)
	{
		if (!Dialog.RaiseCommittedEvent())
		{
			return COMErrorCodes.S_FALSE;
		}
		return COMErrorCodes.S_OK;
	}

	public HRESULT OnFolderChanging(IFileDialog pfd, IShellItem psiFolder)
	{
		ShellFolder folder = ShellFactory.FromShellItem(new ShellItem(psiFolder)) as ShellFolder;
		bool flag = true;
		if (!firstFolderChanged)
		{
			flag = Dialog.RaiseFolderChangingEvent(folder);
		}
		if (!flag)
		{
			return COMErrorCodes.S_FALSE;
		}
		return COMErrorCodes.S_OK;
	}

	public void OnFolderChange(IFileDialog pfd)
	{
		if (firstFolderChanged)
		{
			firstFolderChanged = false;
			Dialog.RaiseDialogOpeningEvent();
		}
		else
		{
			Dialog.RaiseFolderChangedEvent();
		}
	}

	public void OnSelectionChange(IFileDialog pfd)
	{
		Dialog.RaiseSelectionChangedEvent();
	}

	public void OnShareViolation(IFileDialog pfd, IShellItem psi, out FDE_SHAREVIOLATION_RESPONSE pResponse)
	{
		pResponse = FDE_SHAREVIOLATION_RESPONSE.FDESVR_ACCEPT;
	}

	public void OnTypeChange(IFileDialog pfd)
	{
		Dialog.RaiseFileTypeChangedEvent();
	}

	public void OnOverwrite(IFileDialog pfd, IShellItem psi, out FDE_OVERWRITE_RESPONSE pResponse)
	{
		pResponse = FDE_OVERWRITE_RESPONSE.FDEOR_DEFAULT;
	}

	public void OnItemSelected(IFileDialogCustomize pfdc, uint dwIDCtl, uint dwIDItem)
	{
		FileDialogControl fileDialogControl = Dialog.Controls.FirstOrDefault((FileDialogControl x) => x.Id == dwIDCtl);
		if (fileDialogControl is IFileDialogIndexedControls)
		{
			IFileDialogIndexedControls obj = fileDialogControl as IFileDialogIndexedControls;
			obj.SelectedIndex = (int)dwIDItem;
			obj.RaiseSelectedIndexChangedEvent();
		}
		else if (fileDialogControl is FileDialogMenu)
		{
			FileDialogMenuItem fileDialogMenuItem = (fileDialogControl as FileDialogMenu).Items.FirstOrDefault((FileDialogMenuItem x) => x.Id == dwIDItem);
			if (fileDialogMenuItem != null)
			{
				fileDialogMenuItem.RaiseClickEvent();
			}
		}
	}

	public void OnButtonClicked(IFileDialogCustomize pfdc, uint dwIDCtl)
	{
		FileDialogButton fileDialogButton = Dialog.Controls.FirstOrDefault((FileDialogControl x) => x.Id == dwIDCtl) as FileDialogButton;
		if (fileDialogButton != null)
		{
			fileDialogButton.RaiseClickEvent();
		}
	}

	public void OnCheckButtonToggled(IFileDialogCustomize pfdc, uint dwIDCtl, bool bChecked)
	{
		FileDialogCheckBox fileDialogCheckBox = Dialog.Controls.FirstOrDefault((FileDialogControl x) => x.Id == dwIDCtl) as FileDialogCheckBox;
		if (fileDialogCheckBox != null)
		{
			fileDialogCheckBox.RaiseCheckedChangedEvent(bChecked);
		}
	}

	public void OnControlActivating(IFileDialogCustomize pfdc, uint dwIDCtl)
	{
	}
}
