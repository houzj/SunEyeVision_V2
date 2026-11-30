using System;
using System.Windows;

namespace SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls.Base;

public class DiagramEventArgs : EventArgs
{
	public object Param { get; set; }

	public Point Point { get; set; }
}
