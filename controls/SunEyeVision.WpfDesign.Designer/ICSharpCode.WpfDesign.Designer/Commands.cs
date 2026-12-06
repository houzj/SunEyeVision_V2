using System.Windows.Input;

namespace ICSharpCode.WpfDesign.Designer;

/// <summary>
/// Description of Commands.
/// </summary>
public static class Commands
{
	public static ICommand AlignTopCommand;

	public static ICommand AlignMiddleCommand;

	public static ICommand AlignBottomCommand;

	public static ICommand AlignLeftCommand;

	public static ICommand AlignCenterCommand;

	public static ICommand AlignRightCommand;

	public static ICommand RotateLeftCommand;

	public static ICommand RotateRightCommand;

	public static ICommand StretchToSameWidthCommand;

	public static ICommand StretchToSameHeightCommand;

	public static ICommand BringToFrontCommand;

	public static ICommand SendToBackCommand;

	public static ICommand BackwardCommand;

	public static ICommand ForwardCommand;

	public static ICommand HorizSpaceMakeEqual;

	public static ICommand VertSpaceMakeEqual;

	public static ICommand ChooseParentCommand;

	public static ICommand UndoCommand;

	static Commands()
	{
		AlignTopCommand = new RoutedCommand();
		AlignMiddleCommand = new RoutedCommand();
		AlignBottomCommand = new RoutedCommand();
		AlignLeftCommand = new RoutedCommand();
		AlignCenterCommand = new RoutedCommand();
		AlignRightCommand = new RoutedCommand();
		RotateLeftCommand = new RoutedCommand();
		RotateRightCommand = new RoutedCommand();
		StretchToSameWidthCommand = new RoutedCommand();
		StretchToSameHeightCommand = new RoutedCommand();
		BringToFrontCommand = new RoutedCommand();
		SendToBackCommand = new RoutedCommand();
		BackwardCommand = new RoutedCommand();
		ForwardCommand = new RoutedCommand();
		HorizSpaceMakeEqual = new RoutedCommand();
		VertSpaceMakeEqual = new RoutedCommand();
		ChooseParentCommand = new RoutedCommand();
		UndoCommand = new RoutedCommand();
	}
}
