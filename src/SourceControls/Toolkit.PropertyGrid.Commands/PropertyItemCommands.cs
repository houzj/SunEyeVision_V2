using System.Windows.Input;

namespace SunEyeVision.SourceCommon.Controls.PropertyGrid.Commands;

public static class PropertyItemCommands
{
	private static RoutedCommand _resetValueCommand = new RoutedCommand();

	public static RoutedCommand ResetValue => _resetValueCommand;
}
