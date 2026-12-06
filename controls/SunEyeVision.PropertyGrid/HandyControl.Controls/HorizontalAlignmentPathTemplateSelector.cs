using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Shapes;
using SunEyeVision.PropertyGrid.Data;
using SunEyeVision.PropertyGrid.Tools;

namespace SunEyeVision.PropertyGrid.Controls;

public class HorizontalAlignmentPathTemplateSelector : DataTemplateSelector
{
	public override DataTemplate SelectTemplate(object item, DependencyObject container)
	{
		if (item is HorizontalAlignment horizontalAlignment)
		{
			DataTemplate dataTemplate = new DataTemplate();
			dataTemplate.DataType = typeof(ComboBox);
			DataTemplate dataTemplate2 = dataTemplate;
			FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(Path));
			frameworkElementFactory.SetValue(FrameworkElement.WidthProperty, 12.0);
			frameworkElementFactory.SetValue(FrameworkElement.HeightProperty, ValueBoxes.Double10Box);
			frameworkElementFactory.SetBinding(Shape.FillProperty, new Binding(Control.ForegroundProperty.Name)
			{
				RelativeSource = new RelativeSource
				{
					AncestorType = typeof(ComboBoxItem)
				}
			});
			switch (horizontalAlignment)
			{
			case HorizontalAlignment.Left:
				frameworkElementFactory.SetValue(Path.DataProperty, HResourceHelper.GetResourceInternal<Geometry>("AlignLeftGeometry"));
				break;
			case HorizontalAlignment.Center:
				frameworkElementFactory.SetValue(Path.DataProperty, HResourceHelper.GetResourceInternal<Geometry>("AlignHCenterGeometry"));
				break;
			case HorizontalAlignment.Right:
				frameworkElementFactory.SetValue(Path.DataProperty, HResourceHelper.GetResourceInternal<Geometry>("AlignRightGeometry"));
				break;
			case HorizontalAlignment.Stretch:
				frameworkElementFactory.SetValue(Path.DataProperty, HResourceHelper.GetResourceInternal<Geometry>("AlignHStretchGeometry"));
				break;
			}
			dataTemplate2.VisualTree = frameworkElementFactory;
			return dataTemplate2;
		}
		return null;
	}
}
