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
public class DrawPathExtension : BehaviorExtension, IDrawItemExtension
{
	private sealed class DrawPathMouseGesture : ClickOrDragMouseGesture
	{
		private ChangeGroup changeGroup;

		private DesignItem newLine;

		private Point sP;

		private PathFigure figure;

		private DesignItem geometry;

		private Matrix matrix;

		public DrawPathMouseGesture(PathFigure figure, DesignItem newLine, IInputElement relativeTo, ChangeGroup changeGroup, Transform transform)
		{
			this.newLine = newLine;
			positionRelativeTo = relativeTo;
			this.changeGroup = changeGroup;
			this.figure = figure;
			matrix = transform.Value;
			matrix.Invert();
			sP = Mouse.GetPosition(null);
			geometry = newLine.Properties[Path.DataProperty].Value;
		}

		protected override void OnPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			e.Handled = true;
			base.OnPreviewMouseLeftButtonDown(sender, e);
		}

		protected override void OnMouseMove(object sender, MouseEventArgs e)
		{
			Vector vector = matrix.Transform(e.GetPosition(null) - sP);
			Point point = new Point(Math.Round(vector.X, 0), Math.Round(vector.Y, 0));
			LineSegment lineSegment = figure.Segments.LastOrDefault() as LineSegment;
			if (Mouse.LeftButton == MouseButtonState.Pressed && (lineSegment == null || lineSegment.Point != point))
			{
				figure.Segments.Add(new LineSegment(point, isStroked: false));
				lineSegment = figure.Segments.Last() as LineSegment;
			}
			lineSegment.Point = point;
			DesignItemProperty designItemProperty = geometry.Properties[PathGeometry.FiguresProperty];
			if (designItemProperty != null && designItemProperty.TypeConverter != null)
			{
				designItemProperty.SetValue(designItemProperty.TypeConverter.ConvertToInvariantString(figure));
			}
		}

		protected override void OnMouseUp(object sender, MouseButtonEventArgs e)
		{
			Vector vector = matrix.Transform(e.GetPosition(null) - sP);
			Point point = new Point(Math.Round(vector.X, 0), Math.Round(vector.Y, 0));
			figure.Segments.Add(new LineSegment(point, isStroked: false));
			DesignItemProperty designItemProperty = geometry.Properties[PathGeometry.FiguresProperty];
			if (designItemProperty != null && designItemProperty.TypeConverter != null)
			{
				designItemProperty.SetValue(designItemProperty.TypeConverter.ConvertToInvariantString(figure));
			}
		}

		protected override void OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			base.OnMouseDoubleClick(sender, e);
			figure.Segments.RemoveAt(figure.Segments.Count - 1);
			DesignItemProperty designItemProperty = geometry.Properties[PathGeometry.FiguresProperty];
			if (designItemProperty != null && designItemProperty.TypeConverter != null)
			{
				designItemProperty.SetValue(designItemProperty.TypeConverter.ConvertToInvariantString(figure));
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
		changeGroup = designItem.OpenGroup("Draw Path");
		context.Services.ExtensionManager.ApplyDefaultInitializers(designItem);
		return designItem;
	}

	public bool CanItemBeDrawn(Type createItemType)
	{
		return createItemType == typeof(Path);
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
		PathFigure pathFigure = new PathFigure();
		PathGeometry pathGeometry = new PathGeometry();
		DesignItem designItem2 = designItem.Services.Component.RegisterComponentForDesigner(pathGeometry);
		DesignItem designItem3 = designItem.Services.Component.RegisterComponentForDesigner(pathFigure);
		designItem.Properties[Path.DataProperty].SetValue(pathGeometry);
		designItem3.Properties[PathFigure.StartPointProperty].SetValue(new Point(0.0, 0.0));
		new DrawPathMouseGesture(pathFigure, designItem, clickedOn.View, changeGroup, ExtendedItem.GetCompleteAppliedTransformationToView()).Start(panel, (MouseButtonEventArgs)e);
	}
}
