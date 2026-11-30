using System;

namespace Apps.UIHelper.Extern;

public class EndEventArgs : EventArgs
{
	public uint ClientType { get; set; }

	public int ErrorCode { get; set; }

	public string BoxTitle { get; set; }
}
