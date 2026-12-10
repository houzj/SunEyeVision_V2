using System.Windows.Input;

namespace SunEyeVision.FrontendUI.Design.Common;

public static class CustomCommands
{
	public static ICommand AddRowCommand = new RoutedCommand();

	public static ICommand AddColumnCommand = new RoutedCommand();

	public static ICommand DeleteRowCommand = new RoutedCommand();

	public static ICommand DeleteColumnCommand = new RoutedCommand();
}
