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
public class DrawPolyLineExtension : BehaviorExtension, IDrawItemExtension
{
	private sealed class DrawPolylineMouseGesture : ClickOrDragMouseGesture
	{
		private ChangeGroup changeGroup;

		private DesignItem newLine;

		private new Point startPoint;

		public DrawPolylineMouseGesture(DesignItem newLine, IInputElement relativeTo, ChangeGroup changeGroup)
		{
			this.newLine = newLine;
			positionRelativeTo = relativeTo;
			this.changeGroup = changeGroup;
			startPoint = Mouse.GetPosition(null);
		}

		protected override void OnPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			e.Handled = true;
			base.OnPreviewMouseLeftButtonDown(sender, e);
		}

		protected override void OnMouseMove(object sender, MouseEventArgs e)
		{
			Vector vector = e.GetPosition(null) - startPoint;
			Point point = new Point(vector.X, vector.Y);
			if (newLine.View is Polyline)
			{
				if (((Polyline)newLine.View).Points.Count <= 1)
				{
					((Polyline)newLine.View).Points.Add(point);
				}
				if (Mouse.LeftButton != MouseButtonState.Pressed)
				{
					((Polyline)newLine.View).Points.RemoveAt(((Polyline)newLine.View).Points.Count - 1);
				}
				if (((Polyline)newLine.View).Points.Last() != point)
				{
					((Polyline)newLine.View).Points.Add(point);
				}
			}
			else
			{
				if (((Polygon)newLine.View).Points.Count <= 1)
				{
					((Polygon)newLine.View).Points.Add(point);
				}
				if (Mouse.LeftButton != MouseButtonState.Pressed)
				{
					((Polygon)newLine.View).Points.RemoveAt(((Polygon)newLine.View).Points.Count - 1);
				}
				if (((Polygon)newLine.View).Points.Last() != point)
				{
					((Polygon)newLine.View).Points.Add(point);
				}
			}
		}

		protected override void OnMouseUp(object sender, MouseButtonEventArgs e)
		{
			Vector vector = e.GetPosition(null) - startPoint;
			Point value = new Point(vector.X, vector.Y);
			if (newLine.View is Polyline)
			{
				((Polyline)newLine.View).Points.Add(value);
			}
			else
			{
				((Polygon)newLine.View).Points.Add(value);
			}
		}

		protected override void OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			base.OnMouseDoubleClick(sender, e);
			if (newLine.View is Polyline)
			{
				((Polyline)newLine.View).Points.RemoveAt(((Polyline)newLine.View).Points.Count - 1);
				newLine.Properties[Polyline.PointsProperty].SetValue(new PointCollectionConverter().ConvertToInvariantString(((Polyline)newLine.View).Points));
			}
			else
			{
				((Polygon)newLine.View).Points.RemoveAt(((Polygon)newLine.View).Points.Count - 1);
				newLine.Properties[Polygon.PointsProperty].SetValue(new PointCollectionConverter().ConvertToInvariantString(((Polygon)newLine.View).Points));
			}
			if (changeGroup != null)
			{
				changeGroup.Commit();
				changeGroup = null;
			}
			Stop();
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
			newLine.ReapplyAllExtensions();
			base.OnStopped();
		}
	}

	private ChangeGroup changeGroup;

	private DesignItem CreateItem(DesignContext context, Type componentType)
	{
		object component = context.Services.ExtensionManager.CreateInstanceWithCustomInstanceFactory(componentType, null);
		DesignItem designItem = context.Services.Component.RegisterComponentForDesigner(component);
		changeGroup = designItem.OpenGroup("Draw Polyline");
		context.Services.ExtensionManager.ApplyDefaultInitializers(designItem);
		return designItem;
	}

	public bool CanItemBeDrawn(Type createItemType)
	{
		return createItemType == typeof(Polyline) || createItemType == typeof(Polygon);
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
		if (createItemType == typeof(Polyline))
		{
			designItem.Properties[Polyline.PointsProperty].CollectionElements.Add(designItem.Services.Component.RegisterComponentForDesigner(new Point(0.0, 0.0)));
		}
		else
		{
			designItem.Properties[Polygon.PointsProperty].CollectionElements.Add(designItem.Services.Component.RegisterComponentForDesigner(new Point(0.0, 0.0)));
		}
		new DrawPolylineMouseGesture(designItem, clickedOn.View, changeGroup).Start(panel, (MouseButtonEventArgs)e);
	}
}
