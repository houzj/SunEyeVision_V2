using System;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Linq.Expressions;
using System.Reflection;

namespace SunEyeVision.FrontendUI.WPF.Editors;

public abstract class ViewModelBase : INotifyPropertyChanged
{
	private ConcurrentDictionary<string, object> _values;

	public event PropertyChangedEventHandler PropertyChanged;

	public ViewModelBase()
	{
		_values = new ConcurrentDictionary<string, object>();
	}

	protected void OnPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	private string GetPropertyName(LambdaExpression lambda)
	{
		MemberExpression memberExpression;
		if (lambda.Body is UnaryExpression)
		{
			UnaryExpression unaryExpression = lambda.Body as UnaryExpression;
			memberExpression = unaryExpression.Operand as MemberExpression;
		}
		else
		{
			memberExpression = lambda.Body as MemberExpression;
		}
		ConstantExpression constantExpression = memberExpression.Expression as ConstantExpression;
		PropertyInfo propertyInfo = memberExpression.Member as PropertyInfo;
		return propertyInfo.Name;
	}

	protected void SetValue<T>(Expression<Func<T>> property, T value)
	{
		if (property == null)
		{
			throw new ArgumentException("无效的属性定义");
		}
		string propertyName = GetPropertyName(property);
		T valueInternal = GetValueInternal<T>(propertyName);
		if (!object.Equals(valueInternal, value))
		{
			_values[propertyName] = value;
			OnPropertyChanged(propertyName);
		}
	}

	protected T GetValue<T>(Expression<Func<T>> property)
	{
		if (property == null)
		{
			throw new ArgumentException("无效的属性定义");
		}
		string propertyName = GetPropertyName(property);
		return GetValueInternal<T>(propertyName);
	}

	private T GetValueInternal<T>(string propertyName)
	{
		if (_values.TryGetValue(propertyName, out var value))
		{
			return (T)value;
		}
		return default;
	}
}
