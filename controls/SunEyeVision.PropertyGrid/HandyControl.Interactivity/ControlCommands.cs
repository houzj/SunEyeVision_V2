using System.Windows.Input;

namespace SunEyeVision.PropertyGrid.Interactivity;

public static class ControlCommands
{
	public static RoutedCommand Switch { get; } = new RoutedCommand("Switch", typeof(ControlCommands));
}
