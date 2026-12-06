using System.ComponentModel;

namespace SunEyeVision.PropertyGrid.EventArgs;

public class PropertyValueChangedEventArgs
{
	private object _sourceObj;

	private PropertyDescriptor _changedPropterty;

	private object _oldValue;

	private object _newValue;

	public object SourceObjA => _sourceObj;

	public PropertyDescriptor ChangedProptertyA => _changedPropterty;

	public object OldValueA => _oldValue;

	public object NewValueA => _newValue;

	public PropertyValueChangedEventArgs(object sourceObj, PropertyDescriptor changedPropterty, object OldValue, object NewValue)
	{
		_sourceObj = sourceObj;
		_changedPropterty = changedPropterty;
		_oldValue = OldValue;
		_newValue = NewValue;
	}
}
