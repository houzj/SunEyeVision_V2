namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// Specifies the Handle orientation
/// </summary>
public enum HandleOrientation
{
	/// <summary>
	/// Indicates that the margin handle is left-oriented and rotated 180 degrees with respect to <see cref="F:ICSharpCode.WpfDesign.Designer.Controls.HandleOrientation.Right" />.
	/// </summary>
	Left = 180,
	/// <summary>
	/// Indicates that the margin handle is top-oriented and rotated 270 degrees with respect to <see cref="F:ICSharpCode.WpfDesign.Designer.Controls.HandleOrientation.Right" />.
	/// </summary>
	Top = 270,
	/// <summary>
	/// Indicates that the margin handle is right.
	/// </summary>
	Right = 0,
	/// <summary>
	/// Indicates that the margin handle is left-oriented and rotated 180 degrees with respect to <see cref="F:ICSharpCode.WpfDesign.Designer.Controls.HandleOrientation.Right" />.
	/// </summary>
	Bottom = 90
}
