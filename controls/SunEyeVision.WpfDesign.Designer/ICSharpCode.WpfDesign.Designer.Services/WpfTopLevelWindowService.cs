using System.Windows;

namespace ICSharpCode.WpfDesign.Designer.Services;

internal sealed class WpfTopLevelWindowService : ITopLevelWindowService
{
	private sealed class WpfTopLevelWindow : ITopLevelWindow
	{
		private Window window;

		public WpfTopLevelWindow(Window window)
		{
			this.window = window;
		}

		public void SetOwner(Window child)
		{
			child.Owner = window;
		}

		public bool Activate()
		{
			return window.Activate();
		}
	}

	public ITopLevelWindow GetTopLevelWindow(UIElement element)
	{
		Window window = Window.GetWindow(element);
		if (window != null)
		{
			return new WpfTopLevelWindow(window);
		}
		return null;
	}
}
