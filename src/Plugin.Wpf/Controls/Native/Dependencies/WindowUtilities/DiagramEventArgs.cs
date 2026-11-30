using System;
using System.Windows;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Extern;

public class DiagramEventArgs : EventArgs
{
	public object Param { get; set; }

	public Point Point { get; set; }
}
