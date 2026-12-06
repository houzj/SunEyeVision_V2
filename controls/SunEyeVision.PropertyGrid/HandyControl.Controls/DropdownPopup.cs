using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace SunEyeVision.PropertyGrid.Controls;

internal class DropdownPopup : Popup
{
	protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		bool isOpen = IsOpen;
		base.OnPreviewMouseLeftButtonDown(e);
		if (isOpen && !IsOpen)
		{
			e.Handled = true;
		}
	}
}
