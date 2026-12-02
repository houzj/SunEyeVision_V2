using System.ComponentModel;

namespace SunEyeVision.Controls.RenderInterface;

public interface I3DBoxROI : I3DROI, IROI, INotifyPropertyChanged
{
	float Length { get; set; }

	float Width { get; set; }

	float Height { get; set; }
}
