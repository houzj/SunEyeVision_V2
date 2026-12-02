using System;
using SunEyeVision.Frontend.Base.Interface;

namespace SunEyeVision.Frontend.Base;

public class FunctionInfo : IDataSource
{
	public int NodeId { get; set; }

	public string strPubAddress { get; set; }

	public bool IsValueRegister { get; set; }

	public object Value { get; set; }

	public string Type { get; set; }

	public string FilterName { get; set; }

	public event EventHandler ValueChanged;
}
