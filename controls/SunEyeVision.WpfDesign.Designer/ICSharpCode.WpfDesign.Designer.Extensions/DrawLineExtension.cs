using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using ICSharpCode.WpfDesign.Designer.Services;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

[ExtensionFor(typeof(Canvas))]
[ExtensionFor(typeof(Grid))]
public class DrawLineExtension : BehaviorExtension, IDrawItemExtension
{
	private sealed class DrawLineMouseGesture : ClickOrDragMouseGesture
	{
		private LineHandlerExtension l;

		private ChangeGroup changeGroup;

		public DrawLineMouseGesture(LineHandlerExtension l, IInputElement relativeTo, ChangeGroup changeGroup)
		{
			this.l = l;
			positionRelativeTo = relativeTo;
			this.changeGroup = changeGroup;
		}

		protected override void OnMouseMove(object sender, MouseEventArgs e)
		{
			base.OnMouseMove(sender, e);
			l.DragListener.ExternalMouseMove(e);
		}

		protected override void OnMouseUp(object sender, MouseButtonEventArgs e)
		{
			l.DragListener.ExternalStop();
			if (changeGroup != null)
			{
				changeGroup.Commit();
				changeGroup = null;
			}
			base.OnMouseUp(sender, e);
		}

		protected override void OnStopped()
		{
			if (changeGroup != null)
			{
				changeGroup.Abort();
				changeGroup = null;
			}
			if (services.Tool.CurrentTool is CreateComponentTool)
			{
				services.Tool.CurrentTool = services.Tool.PointerTool;
			}
			base.OnStopped();
		}
	}

	private ChangeGroup changeGroup;

	private DesignItem CreateItem(DesignContext context, Type componentType)
	{
		object component = context.Services.ExtensionManager.CreateInstanceWithCustomInstanceFactory(componentType, null);
		DesignItem designItem = context.Services.Component.RegisterComponentForDesigner(component);
		changeGroup = designItem.OpenGroup("Draw Line");
		context.Services.ExtensionManager.ApplyDefaultInitializers(designItem);
		return designItem;
	}

	public bool CanItemBeDrawn(Type createItemType)
	{
		return createItemType == typeof(Line);
	}

	public void StartDrawItem(DesignItem clickedOn, Type createItemType, IDesignPanel panel, MouseEventArgs e)
	{
		DesignItem designItem = CreateItem(panel.Context, createItemType);
		Point position = e.GetPosition(clickedOn.View);
		PlacementOperation placementOperation = PlacementOperation.TryStartInsertNewComponents(clickedOn, new DesignItem[1] { designItem }, new Rect[1]
		{
			new Rect(position.X, position.Y, double.NaN, double.NaN)
		}, PlacementType.AddItem);
		if (placementOperation != null)
		{
			designItem.Services.Selection.SetSelectedComponents(new DesignItem[1] { designItem });
			placementOperation.Commit();
		}
		designItem.Properties[Shape.StrokeProperty].SetValue(Brushes.Black);
		designItem.Properties[Shape.StrokeThicknessProperty].SetValue(2.0);
		designItem.Properties[Shape.StretchProperty].SetValue(Stretch.None);
		LineHandlerExtension lineHandlerExtension = designItem.Extensions.OfType<LineHandlerExtension>().First();
		lineHandlerExtension.DragListener.ExternalStart();
		new DrawLineMouseGesture(lineHandlerExtension, clickedOn.View, changeGroup).Start(panel, (MouseButtonEventArgs)e);
	}
}
