using System;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Extern;

public class EndEventArgs : EventArgs
{
	public uint ClientType { get; set; }

	public int ErrorCode { get; set; }

	public string BoxTitle { get; set; }
}
