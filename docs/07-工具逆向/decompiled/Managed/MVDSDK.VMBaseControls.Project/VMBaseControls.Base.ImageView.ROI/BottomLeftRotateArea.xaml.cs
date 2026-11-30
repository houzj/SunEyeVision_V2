using System.Drawing;
using System.Windows.Markup;

namespace VMBaseControls.Base.ImageView.ROI;

public partial class BottomLeftRotateArea : RotateArea, IComponentConnector
{
	public BottomLeftRotateArea()
	{
		InitializeComponent();
	}

	protected override void SetCursor()
	{
		Bitmap rotateImage = ROIControlFrame.GetRotateImage(RotateArea.GetBiArrowImage(), (int)RectAngle + 180);
		Cursor?.Dispose();
		Cursor = BitmapCursor.CreateBmpCursor(rotateImage);
	}
}
