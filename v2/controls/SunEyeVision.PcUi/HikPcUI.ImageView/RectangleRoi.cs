using System.Windows;
using System.Windows.Input;

namespace SunEyeVision.PcUi.ImageView;

public interface RectangleRoi
{
	void Doth(FrameworkElement rectangleArea, MouseEventArgs e);

	void DoCallBack();
}
