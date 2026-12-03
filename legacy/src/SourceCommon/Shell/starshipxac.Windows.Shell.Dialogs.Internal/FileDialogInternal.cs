using System;
using System.Linq;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.Shell.Shell;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;
using SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Interop;

namespace SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Internal;

internal sealed class FileDialogInternal : IDisposable
{
	private bool diposed;

	private IFileDialog2 fileDialogNative;

	public FileDialogBase Dialog { get; private set; }

	internal IFileDialog2 FileDialogNative
	{
		get
		{
			if (fileDialogNative == null)
			{
				fileDialogNative = Dialog.CreateNativeFileDialog();
			}
			return fileDialogNative;
		}
	}

	private IFileDialogCustomize FileDialogCustomizeNative => (IFileDialogCustomize)FileDialogNative;

	public DialogShowStates DialogShowStates { get; internal set; }

	public bool DialogShowing
	{
		get
		{
			if (FileDialogNative != null)
			{
				if (DialogShowStates != DialogShowStates.Showing)
				{
					return DialogShowStates == DialogShowStates.Closing;
				}
				return true;
			}
			return false;
		}
	}

	public uint Cookie { get; private set; }

	public FileDialogInternal(FileDialogBase dialog)
	{
		Dialog = dialog;
		DialogShowStates = DialogShowStates.PreShow;
	}

	~FileDialogInternal()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (!diposed)
		{
			if (fileDialogNative != null)
			{
				Marshal.ReleaseComObject(fileDialogNative);
				fileDialogNative = null;
			}
			diposed = true;
		}
	}

	public HRESULT ShowDialog(IntPtr parentWindowHandle)
	{
		DialogShowStates = DialogShowStates.Showing;
		HRESULT result = (HRESULT)FileDialogNative.Show(parentWindowHandle);
		DialogShowStates = DialogShowStates.Closed;
		return result;
	}

	public void Advise(FileDialogEventsInternal fileDialogEvents)
	{
		FileDialogNative.Advise(fileDialogEvents, out var pdwCookie);
		Cookie = pdwCookie;
	}

	public void SetOptions(FileDialogOptions fileDialogOptions)
	{
		FILEOPENDIALOGOPTIONS options = (FILEOPENDIALOGOPTIONS)((FileDialogOptions)0x10000u | fileDialogOptions);
		FileDialogNative.SetOptions(options);
	}

	public void SetTitle(string title)
	{
		FileDialogNative.SetTitle(title);
	}

	public void SetOkButtonText(string label)
	{
		FileDialogNative.SetOkButtonLabel(label);
	}

	public void SetCancelButtonText(string label)
	{
		FileDialogNative.SetCancelButtonLabel(label);
	}

	public void SetDefaultFileName(string filename)
	{
		FileDialogNative.SetFileName(filename);
	}

	public void SetDefaultExtension(string extension)
	{
		FileDialogNative.SetDefaultExtension(extension);
	}

	public void SetInitialFolder(ShellFolder folder)
	{
		FileDialogNative.SetFolder(folder.ShellItem.ShellItemInterface);
	}

	public void SetDefaultFolder(ShellFolder folder)
	{
		FileDialogNative.SetDefaultFolder(folder.ShellItem.ShellItemInterface);
	}

	public void SetClientId(Guid cliendId)
	{
		IFileDialog2 fileDialog = FileDialogNative;
		Guid guid = cliendId;
		fileDialog.SetClientGuid(ref guid);
	}

	public void SetFilters(FileTypeFilterCollection filters)
	{
		FileDialogNative.SetFileTypes((uint)filters.Count, filters.EnumerateFilterSpecs().ToArray());
	}

	public void SetFilterIndex(int index)
	{
		FileDialogNative.SetFileTypeIndex((uint)index);
	}

	public void AddPlace(ShellFolder place, FileDialogAddPlaceLocation location)
	{
		if (FileDialogNative != null)
		{
			FileDialogNative.AddPlace(place.ShellItem.ShellItemInterface, (FDAP)location);
		}
	}

	public void AddPlace(string path, FileDialogAddPlaceLocation location)
	{
		if (FileDialogNative != null)
		{
			using (ShellItem shellItem = ShellItem.FromParsingName(path))
			{
				FileDialogNative.AddPlace(shellItem.ShellItemInterface, (FDAP)location);
			}
		}
	}

	public void AddButton(int id, string label)
	{
		FileDialogCustomizeNative.AddPushButton((uint)id, label);
	}

	public void AddCheckBox(int id, string label, bool isChecked)
	{
		FileDialogCustomizeNative.AddCheckButton((uint)id, label, isChecked);
	}

	public void AddComboBox(int id)
	{
		FileDialogCustomizeNative.AddComboBox((uint)id);
	}

	public void AddEditBox(int id, string text)
	{
		FileDialogCustomizeNative.AddEditBox((uint)id, text);
	}

	public void AddMenu(int id, string label)
	{
		FileDialogCustomizeNative.AddMenu((uint)id, label);
	}

	public void AddRadioButtonList(int id)
	{
		FileDialogCustomizeNative.AddRadioButtonList((uint)id);
	}

	public void AddSeparator(int id)
	{
		FileDialogCustomizeNative.AddSeparator((uint)id);
	}

	public void AddText(int id, string label)
	{
		FileDialogCustomizeNative.AddText((uint)id, label);
	}

	public void AddControlItem(int id, int itemId, string label)
	{
		FileDialogCustomizeNative.AddControlItem((uint)id, (uint)itemId, label);
	}

	public void StartVisualGroup(int id, string label)
	{
		FileDialogCustomizeNative.StartVisualGroup((uint)id, label);
	}

	public void EndVisualGroup()
	{
		FileDialogCustomizeNative.EndVisualGroup();
	}

	public void SetDefaultControl(int id)
	{
		FileDialogCustomizeNative.MakeProminent((uint)id);
	}

	public CDCONTROLSTATEF GetControlState(int id)
	{
		CDCONTROLSTATEF pdwState = CDCONTROLSTATEF.CDCS_ENABLED;
		FileDialogCustomizeNative.GetControlState((uint)id, out pdwState);
		return pdwState;
	}

	public void SetControlState(int id, CDCONTROLSTATEF state)
	{
		FileDialogCustomizeNative.SetControlState((uint)id, state);
	}

	public void SetControlLabel(int id, string label)
	{
		FileDialogCustomizeNative.SetControlLabel((uint)id, label);
	}

	public bool GetCheckBoxChecked(int id)
	{
		bool pbChecked = false;
		FileDialogCustomizeNative.GetCheckButtonState((uint)id, out pbChecked);
		return pbChecked;
	}

	public void SetCheckBoxChecked(int id, bool isChecked)
	{
		FileDialogCustomizeNative.SetCheckButtonState((uint)id, isChecked);
	}

	public string GetEditBoxText(int id)
	{
		string ppszText = string.Empty;
		FileDialogCustomizeNative.GetEditBoxText((uint)id, out ppszText);
		return ppszText;
	}

	public void SetEditBoxText(int id, string value)
	{
		FileDialogCustomizeNative.SetEditBoxText((uint)id, value);
	}

	public int GetSelectedControlItem(int id)
	{
		uint pdwIDItem = 0u;
		FileDialogCustomizeNative.GetSelectedControlItem((uint)id, out pdwIDItem);
		return (int)pdwIDItem;
	}

	public void SetSelectedControlItem(int id, int selectedIndex)
	{
		FileDialogCustomizeNative.SetSelectedControlItem((uint)id, (uint)selectedIndex);
	}
}
