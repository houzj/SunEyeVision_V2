using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;

namespace ICSharpCode.WpfDesign.XamlDom;

internal class BindingWrapper : MarkupExtensionWrapper
{
	public BindingWrapper(XamlObject xamlObject)
		: base(xamlObject)
	{
	}

	public override object ProvideValue()
	{
		BindingBase target = XamlObject.Instance as BindingBase;
		BindingBase bindingBase = CopyBinding(target);
		return bindingBase.ProvideValue(XamlObject.ServiceProvider);
	}

	private BindingBase CopyBinding(BindingBase target)
	{
		BindingBase bindingBase = ((target == null) ? new Binding() : ((BindingBase)Activator.CreateInstance(target.GetType())));
		foreach (PropertyDescriptor property in TypeDescriptor.GetProperties(target))
		{
			if (property.IsReadOnly)
			{
				if (!property.Name.Equals("Bindings", StringComparison.Ordinal))
				{
					continue;
				}
				Collection<BindingBase> collection = (Collection<BindingBase>)property.GetValue(target);
				Collection<BindingBase> collection2 = (Collection<BindingBase>)property.GetValue(bindingBase);
				foreach (BindingBase item in collection)
				{
					collection2.Add(CopyBinding(item));
				}
				continue;
			}
			try
			{
				object value = property.GetValue(bindingBase);
				object value2 = property.GetValue(target);
				if (!object.Equals(value, value2))
				{
					property.SetValue(bindingBase, value2);
				}
			}
			catch
			{
			}
		}
		return bindingBase;
	}
}
