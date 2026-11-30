using System;
using System.Windows;

namespace Apps.UIHelper.Extern;

public class DiagramEventArgs : EventArgs
{
	public object Param { get; set; }

	public Point Point { get; set; }
}
