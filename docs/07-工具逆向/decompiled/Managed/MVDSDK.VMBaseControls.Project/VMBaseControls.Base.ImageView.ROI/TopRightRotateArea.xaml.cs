using System.Drawing;
using System.Windows.Markup;

namespace VMBaseControls.Base.ImageView.ROI;

public partial class TopRightRotateArea : RotateArea, IComponentConnector
{
	public TopRightRotateArea()
	{
		InitializeComponent();
	}

	protected override void SetCursor()
	{
		Bitmap rotateImage = ROIControlFrame.GetRotateImage(RotateArea.GetBiArrowImage(), (int)RectAngle);
		Cursor?.Dispose();
		Cursor = BitmapCursor.CreateBmpCursor(rotateImage);
	}
}
