using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Adorners;

namespace ICSharpCode.WpfDesign;

/// <summary>
/// Interface for the design panel. The design panel is the UIElement containing the
/// designed elements and is responsible for handling mouse and keyboard events.
/// </summary>
public interface IDesignPanel : IInputElement
{
	/// <summary>
	/// Set a custom filter callback so that any element can be filtered out
	/// </summary>
	HitTestFilterCallback CustomHitTestFilterBehavior { get; set; }

	/// <summary>
	/// Gets the design context used by the DesignPanel.
	/// </summary>
	DesignContext Context { get; }

	/// <summary>
	/// Gets/Sets if the design content is visible for hit-testing purposes.
	/// </summary>
	bool IsContentHitTestVisible { get; set; }

	/// <summary>
	/// Gets/Sets if the adorner layer is visible for hit-testing purposes.
	/// </summary>
	bool IsAdornerLayerHitTestVisible { get; set; }

	/// <summary>
	/// Gets the list of adorners displayed on the design panel.
	/// </summary>
	ICollection<AdornerPanel> Adorners { get; }

	/// <summary>
	/// Occurs when a mouse button is pressed.
	/// </summary>
	event MouseButtonEventHandler MouseDown;

	/// <summary>
	/// Occurs when a mouse button is released.
	/// </summary>
	event MouseButtonEventHandler MouseUp;

	/// <summary>
	/// Occurs when a drag operation enters the design panel.
	/// </summary>
	event DragEventHandler DragEnter;

	/// <summary>
	/// Occurs when a drag operation is over the design panel.
	/// </summary>
	event DragEventHandler DragOver;

	/// <summary>
	/// Occurs when a drag operation leaves the design panel.
	/// </summary>
	event DragEventHandler DragLeave;

	/// <summary>
	/// Occurs when an element is dropped on the design panel.
	/// </summary>
	event DragEventHandler Drop;

	/// <summary>
	/// Performs a hit test on the design surface.
	/// </summary>
	DesignPanelHitTestResult HitTest(Point mousePosition, bool testAdorners, bool testDesignSurface, HitTestType hitTestType);

	/// <summary>
	/// Performs a hit test on the design surface, raising <paramref name="callback" /> for each match.
	/// Hit testing continues while the callback returns true.
	/// </summary>
	void HitTest(Point mousePosition, bool testAdorners, bool testDesignSurface, Predicate<DesignPanelHitTestResult> callback, HitTestType hitTestType);
}
