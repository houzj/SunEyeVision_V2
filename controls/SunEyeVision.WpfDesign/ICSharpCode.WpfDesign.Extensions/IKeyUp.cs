using System.Windows.Input;

namespace ICSharpCode.WpfDesign.Extensions;

/// <summary>
/// interface that can be implemented if a control is to be alerted of  KeyUp Event on DesignPanel
/// </summary>
public interface IKeyUp
{
	/// <summary>
	/// Action to be performed on keyup on specific control
	/// </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	void KeyUpAction(object sender, KeyEventArgs e);
}
