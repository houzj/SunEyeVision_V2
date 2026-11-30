using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Markup;
using SunEyeVision.SourceCommon.HikCostomDialog;
using SunEyeVision.SourceCommon.Shell.Shell;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;
using SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Controls;
using SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Internal;
using SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Interop;

namespace SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs;

[ContentProperty("Controls")]
public abstract class FileDialogBase : IDisposable
{
	private bool disposed;

	private FileDialogInternal fileDialogInternal;

	private FileDialogEventsInternal fileDialogEventsInternal;

	private string title;

	private string okButtonText;

	private string cancelButtonText;

	protected DialogShowStates DialogShowStates => FileDialogInternal.DialogShowStates;

	public bool DialogShowing => FileDialogInternal.DialogShowing;

	protected FileDialogResult DialogResult { get; private set; }

	public string Title
	{
		get
		{
			return title;
		}
		set
		{
			if (!(title == value))
			{
				title = value ?? string.Empty;
				if (fileDialogInternal != null)
				{
					fileDialogInternal.SetTitle(title);
				}
			}
		}
	}

	public string OkButtonText
	{
		get
		{
			return okButtonText;
		}
		set
		{
			if (!(okButtonText == value))
			{
				okButtonText = value ?? string.Empty;
				if (fileDialogInternal != null)
				{
					fileDialogInternal.SetOkButtonText(okButtonText);
				}
			}
		}
	}

	public string CancelButtonText
	{
		get
		{
			return cancelButtonText;
		}
		set
		{
			if (!(cancelButtonText == value))
			{
				cancelButtonText = value ?? string.Empty;
				if (fileDialogInternal != null)
				{
					fileDialogInternal.SetCancelButtonText(cancelButtonText);
				}
			}
		}
	}

	public bool ShowPlacesList { get; set; }

	public bool ShowHiddenItems { get; set; }

	public bool NavigateToShortcut { get; set; }

	public ShellFolder InitialFolder { get; set; }

	public ShellFolder DefaultFolder { get; set; }

	public FileDialogControlCollection Controls { get; private set; }

	internal FileDialogInternal FileDialogInternal
	{
		get
		{
			if (fileDialogInternal == null)
			{
				fileDialogInternal = new FileDialogInternal(this);
			}
			return fileDialogInternal;
		}
	}

	internal FileDialogEventsInternal FileDialogEventsInternal
	{
		get
		{
			if (fileDialogEventsInternal == null)
			{
				fileDialogEventsInternal = new FileDialogEventsInternal(this);
			}
			return fileDialogEventsInternal;
		}
	}

	public event EventHandler DialogOpening;

	public event EventHandler<FileDialogFolderChangeEventArgs> FolderChanging;

	public event EventHandler FolderChanged;

	public event EventHandler SelectionChanged;

	public event EventHandler FileTypeChanged;

	public event CancelEventHandler Committed;

	protected FileDialogBase()
	{
		Controls = new FileDialogControlCollection(this);
		DialogResult = FileDialogResult.None;
	}

	protected FileDialogBase(string title)
		: this()
	{
		Title = title;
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
			if (disposing && fileDialogInternal != null)
			{
				fileDialogInternal.Dispose();
			}
			disposed = true;
		}
	}

	protected virtual void OnDialogOpening(EventArgs e)
	{
		if (DialogOpening != null)
		{
			DialogOpening(this, e);
		}
	}

	internal void RaiseDialogOpeningEvent()
	{
		OnDialogOpening(EventArgs.Empty);
	}

	protected virtual void OnFolderChanging(FileDialogFolderChangeEventArgs e)
	{
		if (FolderChanging != null)
		{
			FolderChanging(this, e);
		}
	}

	internal bool RaiseFolderChangingEvent(ShellFolder folder)
	{
		FileDialogFolderChangeEventArgs e = new FileDialogFolderChangeEventArgs(folder);
		OnFolderChanging(e);
		return !e.Cancel;
	}

	protected virtual void OnFolderChanged(EventArgs e)
	{
		if (FolderChanged != null)
		{
			FolderChanged(this, e);
		}
	}

	internal void RaiseFolderChangedEvent()
	{
		OnFolderChanged(EventArgs.Empty);
	}

	protected virtual void OnSelectionChanged(EventArgs e)
	{
		if (SelectionChanged != null)
		{
			SelectionChanged(this, e);
		}
	}

	internal void RaiseSelectionChangedEvent()
	{
		OnSelectionChanged(EventArgs.Empty);
	}

	protected virtual void OnFileTypeChanged(EventArgs e)
	{
		if (FileTypeChanged != null)
		{
			FileTypeChanged(this, e);
		}
	}

	internal void RaiseFileTypeChangedEvent()
	{
		OnFileTypeChanged(EventArgs.Empty);
	}

	protected virtual void OnCommitted(CancelEventArgs e)
	{
		if (Committed != null)
		{
			Committed(this, e);
		}
	}

	internal bool RaiseCommittedEvent()
	{
		CancelEventArgs e = new CancelEventArgs();
		OnCommitted(e);
		if (!e.Cancel)
		{
			foreach (FileDialogControl control in Controls)
			{
				control.Detach();
			}
		}
		return !e.Cancel;
	}

	public void AddPlace(ShellFolder place, FileDialogAddPlaceLocation location)
	{
		FileDialogInternal.AddPlace(place, location);
	}

	public void AddPlace(string path, FileDialogAddPlaceLocation location)
	{
		FileDialogInternal.AddPlace(path, location);
	}

	protected FileDialogResult ShowDialog()
	{
		IntPtr parentWindowHandle = IntPtr.Zero;
		if (Application.Current != null && Application.Current.MainWindow != null)
		{
			parentWindowHandle = new WindowInteropHelper(Application.Current.MainWindow).Handle;
		}
		return ShowDialog(parentWindowHandle);
	}

	protected FileDialogResult ShowDialog(Window window)
	{
		WindowInteropHelper windowInteropHelper = new WindowInteropHelper(window);
		return ShowDialog(windowInteropHelper.Handle);
	}

	private FileDialogResult ShowDialog(IntPtr parentWindowHandle)
	{
		FileDialogInternal.SetOptions(GetDialogOptions());
		SetNativeSettings();
		SetNativeEvents();
		HRESULT hRESULT = FileDialogInternal.ShowDialog(parentWindowHandle);
		DialogResult = ((!(hRESULT == COMErrorCodes.Cancelled)) ? FileDialogResult.Ok : FileDialogResult.Cancel);
		return DialogResult;
	}

	internal abstract IFileDialog2 CreateNativeFileDialog();

	protected virtual FileDialogOptions GetDialogOptions()
	{
		FileDialogOptions fileDialogOptions = FileDialogOptions.None;
		if (ShowPlacesList)
		{
			fileDialogOptions |= FileDialogOptions.ShowPlacesList;
		}
		if (ShowHiddenItems)
		{
			fileDialogOptions |= FileDialogOptions.ShowHiddenItems;
		}
		if (NavigateToShortcut)
		{
			fileDialogOptions |= FileDialogOptions.NavigateToShortcut;
		}
		return fileDialogOptions;
	}

	protected virtual void SetNativeSettings()
	{
		if (Title != null)
		{
			FileDialogInternal.SetTitle(Title);
		}
		if (OkButtonText != null)
		{
			FileDialogInternal.SetOkButtonText(OkButtonText);
		}
		if (CancelButtonText != null)
		{
			FileDialogInternal.SetCancelButtonText(CancelButtonText);
		}
		if (InitialFolder != null)
		{
			FileDialogInternal.SetInitialFolder(InitialFolder);
		}
		if (DefaultFolder != null)
		{
			FileDialogInternal.SetDefaultFolder(DefaultFolder);
		}
	}

	private void SetNativeEvents()
	{
		if (DialogOpening != null || Committed != null || FolderChanging != null || FolderChanged != null || SelectionChanged != null || FileTypeChanged != null || (Controls != null && Controls.Any()))
		{
			FileDialogInternal.Advise(FileDialogEventsInternal);
		}
	}

	public void AddButton(FileDialogButton control)
	{
		FileDialogInternal.AddButton(control.Id, control.Text);
	}

	internal void AddCheckBox(FileDialogCheckBox control)
	{
		FileDialogInternal.AddCheckBox(control.Id, control.Text, isChecked: false);
	}

	internal void AddComboBox(FileDialogComboBox control)
	{
		FileDialogInternal.AddComboBox(control.Id);
	}

	internal void AddControlItem(FileDialogControl control, int itemId, string label)
	{
		FileDialogInternal.AddControlItem(control.Id, itemId, label);
	}

	internal void AddEditBox(FileDialogTextBox control, string text)
	{
		FileDialogInternal.AddEditBox(control.Id, text);
	}

	internal void AddLabel(FileDialogLabel control, string label)
	{
		FileDialogInternal.AddText(control.Id, label);
	}

	internal void AddMenu(FileDialogMenu control, string label)
	{
		FileDialogInternal.AddMenu(control.Id, label);
	}

	internal void AddMenuItem(FileDialogMenu control, FileDialogMenuItem menuItem, string label)
	{
		FileDialogInternal.AddControlItem(control.Id, menuItem.Id, label);
	}

	internal void AddRadioButtonList(FileDialogRadioButtonList control)
	{
		FileDialogInternal.AddRadioButtonList(control.Id);
	}

	internal void AddSeparator(FileDialogSeparator control)
	{
		FileDialogInternal.AddSeparator(control.Id);
	}

	internal void StartVisualGroup(FileDialogGroupBox control, string label)
	{
		FileDialogInternal.StartVisualGroup(control.Id, label);
	}

	internal void EndVisualGroup()
	{
		FileDialogInternal.EndVisualGroup();
	}

	internal void SetDefaultControl(FileDialogControl control)
	{
		FileDialogInternal.SetDefaultControl(control.Id);
	}

	internal bool GetControlEnabled(FileDialogControl control)
	{
		return (FileDialogInternal.GetControlState(control.Id) & CDCONTROLSTATEF.CDCS_ENABLED) != 0;
	}

	internal void SetControlEnabled(FileDialogControl control, bool enabled)
	{
		CDCONTROLSTATEF controlState = FileDialogInternal.GetControlState(control.Id);
		controlState = ((!enabled) ? (controlState & ~CDCONTROLSTATEF.CDCS_ENABLED) : (controlState | CDCONTROLSTATEF.CDCS_ENABLED));
		FileDialogInternal.SetControlState(control.Id, controlState);
	}

	internal bool GetControlVisible(FileDialogControl control)
	{
		return (FileDialogInternal.GetControlState(control.Id) & CDCONTROLSTATEF.CDCS_VISIBLE) != 0;
	}

	internal void SetControlVisible(FileDialogControl control, bool visible)
	{
		CDCONTROLSTATEF controlState = FileDialogInternal.GetControlState(control.Id);
		controlState = ((!visible) ? (controlState & ~CDCONTROLSTATEF.CDCS_VISIBLE) : (controlState | CDCONTROLSTATEF.CDCS_VISIBLE));
		FileDialogInternal.SetControlState(control.Id, controlState);
	}

	internal void SetControlLabel(FileDialogControl control, string label)
	{
		FileDialogInternal.SetControlLabel(control.Id, label);
	}

	internal bool GetCheckBoxChecked(FileDialogCheckBox control)
	{
		return FileDialogInternal.GetCheckBoxChecked(control.Id);
	}

	internal void SetCheckBoxChecked(FileDialogCheckBox control, bool value)
	{
		FileDialogInternal.SetCheckBoxChecked(control.Id, value);
	}

	internal string GetEditBoxText(FileDialogTextBox control)
	{
		return FileDialogInternal.GetEditBoxText(control.Id);
	}

	internal void SetEditBoxText(FileDialogTextBox control, string text)
	{
		FileDialogInternal.SetEditBoxText(control.Id, text);
	}

	internal int GetControlSelectedIndex(FileDialogControl control)
	{
		return FileDialogInternal.GetSelectedControlItem(control.Id);
	}

	internal void SetControlSelectedIndex(FileDialogControl control, int index)
	{
		FileDialogInternal.SetSelectedControlItem(control.Id, index);
	}

	protected void ThrowIfDialogShowing(string message)
	{
		if (DialogShowing)
		{
			throw new InvalidOperationException(message);
		}
	}

	protected void ThrowIfDialogShowingPropertyCannotBeChanged([CallerMemberName] string propertyName = "")
	{
		if (DialogShowing)
		{
			throw new InvalidOperationException(string.Format(ErrorMessages.PropertyChannotBeChanged, propertyName));
		}
	}
}
