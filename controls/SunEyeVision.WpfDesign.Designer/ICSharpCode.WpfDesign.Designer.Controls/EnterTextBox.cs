using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace ICSharpCode.WpfDesign.Designer.Controls;

public class EnterTextBox : TextBox
{
	protected override void OnKeyDown(KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			BindingOperations.GetBindingExpressionBase(this, TextBox.TextProperty)?.UpdateSource();
			SelectAll();
		}
		else if (e.Key == Key.Escape)
		{
			BindingOperations.GetBindingExpressionBase(this, TextBox.TextProperty)?.UpdateTarget();
		}
	}
}
