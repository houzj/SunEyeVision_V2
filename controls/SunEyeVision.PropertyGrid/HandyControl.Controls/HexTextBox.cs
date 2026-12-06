using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace SunEyeVision.PropertyGrid.Controls;

internal class HexTextBox : TextBox
{
	protected override void OnKeyDown(KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			BindingOperations.GetBindingExpressionBase(this, TextBox.TextProperty)?.UpdateTarget();
			SelectAll();
		}
	}
}
