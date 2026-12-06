using System.Windows.Input;

namespace ICSharpCode.WpfDesign.Extensions;

/// <summary>
/// interface that can be implemented if a control is to be alerted of  KeyDown Event on DesignPanel
/// </summary>
public interface IKeyDown
{
	/// <summary>
	/// if that control wants the default DesignPanel action to be suppressed, let this return false
	/// </summary>
	bool InvokeDefaultAction { get; }

	/// <summary>
	/// Action to be performed on keydown on specific control
	/// </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	void KeyDownAction(object sender, KeyEventArgs e);
}
