using System;

namespace SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs;

[Flags]
public enum FileDialogOptions : uint
{
	None = 0u,
	SelectFolers = 0x20u,
	MultiSelect = 0x200u,
	ExpandMode = 0x20000000u,
	AppendDefaultExtension = 4u,
	EnsureReadOnly = 0x8000u,
	PathMustExist = 0x800u,
	FileMustExist = 0x1000u,
	OverwritePrompt = 2u,
	CreatePrompt = 0x2000u,
	RestoreDirectory = 8u,
	ForceFileSystem = 0x40u,
	AllNonStotageItems = 0x80u,
	ShowPlacesList = 0x40000u,
	ShowHiddenItems = 0x10000000u,
	NavigateToShortcut = 0x100000u
}
