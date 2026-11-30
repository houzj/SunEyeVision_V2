using System;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace VMBaseControls.Base.ImageView.ROI;

public class ROIControlBase : ROIControlFrame
{
	public static readonly DependencyProperty DataChangedCommandProperty = DependencyProperty.Register("DataChangedCommand", typeof(ICommand), typeof(ROIControlBase), new PropertyMetadata(null));

	public static readonly DependencyProperty ContainerPositionProperty = DependencyProperty.Register("ContainerPosition", typeof(Point), typeof(ROIControlBase), new PropertyMetadata(default(Point)));

	protected static Point mouseOffset;

	protected static Type drawRoiType;

	protected static ROIItemsPage rOIItemsPage;

	protected static bool IsMoved;

	private static ResourceDictionary resource;

	public ICommand DataChangedCommand
	{
		get
		{
			return (ICommand)GetValue(DataChangedCommandProperty);
		}
		set
		{
			SetValue(DataChangedCommandProperty, value);
		}
	}

	public Point ContainerPosition
	{
		get
		{
			return (Point)GetValue(ContainerPositionProperty);
		}
		set
		{
			SetValue(ContainerPositionProperty, value);
		}
	}

	protected static void BaseBeforeDraw(FrameworkElement parent, Type roiDataType)
	{
		mouseOffset = Mouse.GetPosition(parent);
		drawRoiType = roiDataType;
		IsMoved = false;
		rOIItemsPage = parent as ROIItemsPage;
	}

	protected static void BaseAfterDraw(FrameworkElement frameworkElement, FrameworkElement parent)
	{
		frameworkElement.SetBinding(ROIControlFrame.ThicknessScaleProperty, new Binding("ThicknessScale")
		{
			Source = parent
		});
		frameworkElement.SetBinding(ROIControlFrame.ControlToImageRadioProperty, new Binding("ControlToImageRadio")
		{
			Source = parent
		});
		parent.CaptureMouse();
		rOIItemsPage.SubstituteHost.Children.Add(frameworkElement);
	}

	protected static void BaseFinishDraw(FrameworkElement frameworkElement, FrameworkElement parent, object data = null)
	{
		rOIItemsPage.SubstituteHost.Children.Remove(frameworkElement);
		if (data != null)
		{
			rOIItemsPage.CompleteDrawSubstitute(data);
		}
		parent.ReleaseMouseCapture();
		IsMoved = false;
		frameworkElement = null;
	}

	protected static void CompleteDraw(object data)
	{
		rOIItemsPage.CompleteDrawSubstitute(data);
	}

	public object GetResource(string key)
	{
		try
		{
			if (resource == null)
			{
				resource = new ResourceDictionary
				{
					Source = new Uri("MVDSDK.VMBaseControls;component/Base/ImageView/ROI/ROIControlBaseStyle.xaml", UriKind.Relative)
				};
			}
			return resource[key];
		}
		catch (Exception)
		{
			return null;
		}
	}

	public Point GetImagePoint(Point p)
	{
		return new Point(p.X / ControlToImageRadio - 0.5, p.Y / ControlToImageRadio - 0.5);
	}

	public Point GetControlPoint(Point p)
	{
		return new Point((p.X + 0.5) * ControlToImageRadio, (p.Y + 0.5) * ControlToImageRadio);
	}
}
