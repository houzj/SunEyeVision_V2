using System.Linq;
using System.Windows;
using System.Windows.Controls;
using FrontendUI.Design.Controls;

namespace VMControls.WPF.Release.Front;

public class Root : FrontendUI.Design.Controls.Root
{
	public Root()
	{
		Unloaded += (object s, RoutedEventArgs e) =>
		{
			if (!IsDesignMode)
			{
				UIElementCollection children = Children;
				if (children != null)
				{
					children.OfType<SubWindow>()?.ToList().ForEach((SubWindow x) =>
					{
						(x.Content as FrontendUI.Design.Controls.SubWindow)._dialog?.Close();
					});
				}
			}
		};
	}
}
