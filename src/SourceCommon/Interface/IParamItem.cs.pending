using System;
using System.ComponentModel;

namespace SunEyeVision.SourceCommon.Interface;

public interface IParamItem : INotifyPropertyChanged
{
	string NameA { get; set; }

	string DisplayNameA { get; set; }

	string Value { get; set; }

	event EventHandler SetValueCompleted;

	void Check(string value);

	int SetParamUnit();

	int GetParamUnit();

	void SetPropertyValueByName(string Name, object value);

	object GetPropertyValueByName(string Name);

	void OnPropertyChanged(string proName);
}
