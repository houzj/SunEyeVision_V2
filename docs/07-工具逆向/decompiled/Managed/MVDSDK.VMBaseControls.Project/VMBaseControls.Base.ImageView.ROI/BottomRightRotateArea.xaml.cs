using System.Drawing;
using System.Windows.Markup;

namespace VMBaseControls.Base.ImageView.ROI;

public partial class BottomRightRotateArea : RotateArea, IComponentConnector
{
	public BottomRightRotateArea()
	{
		InitializeComponent();
	}

	protected override void SetCursor()
	{
		Bitmap rotateImage = ROIControlFrame.GetRotateImage(RotateArea.GetBiArrowImage(), (int)RectAngle + 90);
		Cursor?.Dispose();
		Cursor = BitmapCursor.CreateBmpCursor(rotateImage);
	}
}
