using System;

namespace ICSharpCode.WpfDesign;

/// <summary>
/// Defines the type how a selection can be changed.
/// </summary>
[Flags]
public enum SelectionTypes
{
	/// <summary>
	/// No selection type specified.
	/// </summary>
	None = 0,
	/// <summary>
	/// Automatically determine the selection type using the currently pressed
	/// modifier keys.
	/// </summary>
	Auto = 1,
	/// <summary>
	/// Change the primary selection only.
	/// </summary>
	Primary = 2,
	/// <summary>
	/// Toggle the selection.
	/// </summary>
	Toggle = 4,
	/// <summary>
	/// Add to the selection.
	/// </summary>
	Add = 8,
	/// <summary>
	/// Remove from the selection.
	/// </summary>
	Remove = 0x10,
	/// <summary>
	/// Replace the selection.
	/// </summary>
	Replace = 0x20
}
