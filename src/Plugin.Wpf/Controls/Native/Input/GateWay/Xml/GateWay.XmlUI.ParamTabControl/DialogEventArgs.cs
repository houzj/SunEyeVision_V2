using System;
using System.Windows.Media;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlUI.ParamTabControl;

public class DialogEventArgs : EventArgs
{
	public DialogResult DialogResult { get; set; }

	public SolidColorBrush SelectedColor { get; set; }
}
