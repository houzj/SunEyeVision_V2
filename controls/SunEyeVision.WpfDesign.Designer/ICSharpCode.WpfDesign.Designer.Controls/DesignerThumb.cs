using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using ICSharpCode.WpfDesign.UIExtensions;

namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// A thumb where the look can depend on the IsPrimarySelection property.
/// </summary>
public class DesignerThumb : Thumb
{
	/// <summary>
	/// Dependency property for <see cref="P:ICSharpCode.WpfDesign.Designer.Controls.DesignerThumb.IsPrimarySelection" />.
	/// </summary>
	public static readonly DependencyProperty IsPrimarySelectionProperty;

	/// <summary>
	/// Dependency property for <see cref="P:ICSharpCode.WpfDesign.Designer.Controls.DesignerThumb.IsPrimarySelection" />.
	/// </summary>
	public static readonly DependencyProperty ThumbVisibleProperty;

	/// <summary>
	/// Dependency property for <see cref="P:ICSharpCode.WpfDesign.Designer.Controls.DesignerThumb.OperationMenu" />.
	/// </summary>
	public static readonly DependencyProperty OperationMenuProperty;

	public PlacementAlignment Alignment;

	/// <summary>
	/// Gets/Sets if the resize thumb is attached to the primary selection.
	/// </summary>
	public bool IsPrimarySelection
	{
		get
		{
			return (bool)GetValue(IsPrimarySelectionProperty);
		}
		set
		{
			SetValue(IsPrimarySelectionProperty, value);
		}
	}

	/// <summary>
	/// Gets/Sets if the resize thumb is visible.
	/// </summary>
	public bool ThumbVisible
	{
		get
		{
			return (bool)GetValue(ThumbVisibleProperty);
		}
		set
		{
			SetValue(ThumbVisibleProperty, value);
		}
	}

	/// <summary>
	/// Gets/Sets the OperationMenu.
	/// </summary>
	public Control[] OperationMenu
	{
		get
		{
			return (Control[])GetValue(OperationMenuProperty);
		}
		set
		{
			SetValue(OperationMenuProperty, value);
		}
	}

	static DesignerThumb()
	{
		IsPrimarySelectionProperty = DependencyProperty.Register("IsPrimarySelection", typeof(bool), typeof(DesignerThumb));
		ThumbVisibleProperty = DependencyProperty.Register("ThumbVisible", typeof(bool), typeof(DesignerThumb), new FrameworkPropertyMetadata(SharedInstances.BoxedTrue));
		OperationMenuProperty = DependencyProperty.Register("OperationMenu", typeof(Control[]), typeof(DesignerThumb), new PropertyMetadata(null));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(DesignerThumb), new FrameworkPropertyMetadata(typeof(DesignerThumb)));
	}

	public void ReDraw()
	{
		this.TryFindParent<FrameworkElement>()?.InvalidateArrange();
	}
}
