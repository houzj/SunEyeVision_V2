using System;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlUI.ParamTabControl;

public class TextBoxFocusEventArgs : EventArgs
{
	public string Text { get; set; }

	public bool IsFocus { get; set; }

	public int SelectionStart { get; set; }
}
