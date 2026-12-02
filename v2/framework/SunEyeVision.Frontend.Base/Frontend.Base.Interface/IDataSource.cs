using System;

namespace SunEyeVision.Frontend.Base.Interface;

public interface IDataSource
{
	int NodeId { get; }

	string strPubAddress { get; }

	bool IsValueRegister { get; }

	object Value { get; set; }

	string Type { get; }

	string FilterName { get; }

	event EventHandler ValueChanged;

	string ToString();
}
