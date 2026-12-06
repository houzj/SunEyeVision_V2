using System;
using System.Windows;

namespace ICSharpCode.WpfDesign;

/// <summary>
/// Service for getting the view for a model or the model for a view.
/// </summary>
public abstract class ViewService
{
	/// <summary>
	/// Gets the model represented by the specified view element.
	/// </summary>
	public abstract DesignItem GetModel(DependencyObject view);

	/// <summary>
	/// Gets the view for the specified model item.
	/// This is equivalent to using <c>model.View</c>.
	/// </summary>
	public DependencyObject GetView(DesignItem model)
	{
		if (model == null)
		{
			throw new ArgumentNullException("model");
		}
		return model.View;
	}
}
