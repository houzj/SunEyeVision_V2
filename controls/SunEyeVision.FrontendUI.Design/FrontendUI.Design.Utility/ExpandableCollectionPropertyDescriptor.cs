using System;
using System.ComponentModel;
using System.Reflection;

namespace SunEyeVision.FrontendUI.Design.Utility;

public class ExpandableCollectionPropertyDescriptor<T> : PropertyDescriptor where T : INotifyPropertyChanged, INotifyPropertyChanging
{
	private readonly ExpandableCollection<T> _collection;

	private readonly int _index;

	private bool _isGeteditor;

	private object _editor;

	public override AttributeCollection Attributes => new AttributeCollection((Attribute[])null);

	public override Type ComponentType => _collection.GetType();

	public override string DisplayName
	{
		get
		{
			if (_index >= _collection.Count)
			{
				return string.Empty;
			}
			T val = _collection[_index];
			PropertyInfo property = typeof(T).GetProperty("Name");
			return $"{((property == null) ? ((object)val) : property.GetValue(val))}";
		}
	}

	public override string Description
	{
		get
		{
			if (_index >= _collection.Count)
			{
				return string.Empty;
			}
			T val = _collection[_index];
			return $"{val}";
		}
	}

	public override bool IsReadOnly => _editor == null;

	public override string Name => "#" + _index;

	public override Type PropertyType
	{
		get
		{
			if (_index >= _collection.Count)
			{
				return null;
			}
			return _collection[_index].GetType();
		}
	}

	public ExpandableCollectionPropertyDescriptor(ExpandableCollection<T> coll, int idx)
		: base("#" + idx, null)
	{
		_collection = coll;
		_index = idx;
	}

	public override object GetEditor(Type editorBaseType)
	{
		if (_isGeteditor)
		{
			return _editor;
		}
		if (PropertyType != null)
		{
			_editor = TypeDescriptor.GetEditor(PropertyType, editorBaseType);
		}
		_isGeteditor = true;
		return _editor;
	}

	public override bool CanResetValue(object component)
	{
		return true;
	}

	public override object GetValue(object component)
	{
		if (_index >= _collection.Count)
		{
			return null;
		}
		return _collection[_index];
	}

	public override void ResetValue(object component)
	{
	}

	public override bool ShouldSerializeValue(object component)
	{
		return true;
	}

	public override void SetValue(object component, object value)
	{
	}
}
