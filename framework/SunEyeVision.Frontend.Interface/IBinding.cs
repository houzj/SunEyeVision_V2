using System;

namespace SunEyeVision.Frontend.Interface;

public interface IBinding
{
	IDataSource BindingDataContext { get; }

	string ValueType { get; }

	string BindingPath { get; set; }

	event EventHandler BindingDataContextChanged;
}
