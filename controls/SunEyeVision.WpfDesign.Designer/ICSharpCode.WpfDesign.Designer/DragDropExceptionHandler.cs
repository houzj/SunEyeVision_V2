using System;
using System.Threading;

namespace ICSharpCode.WpfDesign.Designer;

/// <summary>
/// When the designer is hosted in a Windows.Forms application, exceptions in
/// drag'n'drop handlers are silently ignored.
/// Applications hosting the designer should listen to the event and provide their own exception handling
/// method. If no event listener is registered, exceptions will call Environment.FailFast.
/// </summary>
public static class DragDropExceptionHandler
{
	/// <summary>
	/// Event that occors when an unhandled exception occurs during drag'n'drop operators.
	/// </summary>
	public static event ThreadExceptionEventHandler UnhandledException;

	/// <summary>
	/// Raises the UnhandledException event, or calls Environment.FailFast if no event handlers are present.
	/// </summary>
	public static void RaiseUnhandledException(Exception exception)
	{
		if (exception == null)
		{
			throw new ArgumentNullException("exception");
		}
		ThreadExceptionEventHandler unhandledException = UnhandledException;
		if (unhandledException != null)
		{
			unhandledException(null, new ThreadExceptionEventArgs(exception));
		}
		else
		{
			Environment.FailFast(exception.ToString());
		}
	}
}
