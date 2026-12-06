using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Shapes;
using SunEyeVision.PropertyGrid.Data;
using SunEyeVision.PropertyGrid.Tools;

namespace SunEyeVision.PropertyGrid.Controls;

public class VerticalAlignmentPathTemplateSelector : DataTemplateSelector
{
	public override DataTemplate SelectTemplate(object item, DependencyObject container)
	{
		if (item is VerticalAlignment verticalAlignment)
		{
			DataTemplate dataTemplate = new DataTemplate();
			dataTemplate.DataType = typeof(ComboBox);
			DataTemplate dataTemplate2 = dataTemplate;
			FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(Path));
			frameworkElementFactory.SetValue(FrameworkElement.WidthProperty, ValueBoxes.Double10Box);
			frameworkElementFactory.SetValue(FrameworkElement.HeightProperty, 12.0);
			frameworkElementFactory.SetBinding(Shape.FillProperty, new Binding(Control.ForegroundProperty.Name)
			{
				RelativeSource = new RelativeSource
				{
					AncestorType = typeof(ComboBoxItem)
				}
			});
			switch (verticalAlignment)
			{
			case VerticalAlignment.Top:
				frameworkElementFactory.SetValue(Path.DataProperty, HResourceHelper.GetResourceInternal<Geometry>("AlignTopGeometry"));
				break;
			case VerticalAlignment.Center:
				frameworkElementFactory.SetValue(Path.DataProperty, HResourceHelper.GetResourceInternal<Geometry>("AlignVCenterGeometry"));
				break;
			case VerticalAlignment.Bottom:
				frameworkElementFactory.SetValue(Path.DataProperty, HResourceHelper.GetResourceInternal<Geometry>("AlignBottomGeometry"));
				break;
			case VerticalAlignment.Stretch:
				frameworkElementFactory.SetValue(Path.DataProperty, HResourceHelper.GetResourceInternal<Geometry>("AlignVStretchGeometry"));
				break;
			}
			dataTemplate2.VisualTree = frameworkElementFactory;
			return dataTemplate2;
		}
		return null;
	}
}
