using System;
using System.Xml;

namespace ICSharpCode.WpfDesign.XamlDom;

/// <summary>
/// Used for the value of a <see cref="T:ICSharpCode.WpfDesign.XamlDom.XamlProperty" />.
/// Can be a <see cref="T:ICSharpCode.WpfDesign.XamlDom.XamlTextValue" /> or a <see cref="T:ICSharpCode.WpfDesign.XamlDom.XamlObject" />.
/// </summary>
public abstract class XamlPropertyValue
{
	private XamlProperty _parentProperty;

	/// <summary>
	/// Gets the parent property that this value is assigned to.
	/// </summary>
	public XamlProperty ParentProperty
	{
		get
		{
			return _parentProperty;
		}
		internal set
		{
			if (_parentProperty != value)
			{
				_parentProperty = value;
				OnParentPropertyChanged();
			}
		}
	}

	/// <summary>
	/// Occurs when the value of the ParentProperty property changes.
	/// </summary>
	public event EventHandler ParentPropertyChanged;

	/// <summary>
	/// used internally by the XamlParser.
	/// </summary>
	internal abstract object GetValueFor(XamlPropertyInfo targetProperty);

	internal virtual void OnParentPropertyChanged()
	{
		if (ParentPropertyChanged != null)
		{
			ParentPropertyChanged(this, EventArgs.Empty);
		}
	}

	internal abstract void RemoveNodeFromParent();

	internal abstract void AddNodeTo(XamlProperty property);

	internal abstract XmlNode GetNodeForCollection();
}
