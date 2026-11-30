using System.Drawing;
using System.Windows.Markup;

namespace VMBaseControls.Base.ImageView.ROI;

public partial class TopLeftRotateArea : RotateArea, IComponentConnector
{
	public TopLeftRotateArea()
	{
		InitializeComponent();
	}

	protected override void SetCursor()
	{
		Bitmap rotateImage = ROIControlFrame.GetRotateImage(RotateArea.GetBiArrowImage(), (int)RectAngle + 270);
		Cursor?.Dispose();
		Cursor = BitmapCursor.CreateBmpCursor(rotateImage);
	}
}
