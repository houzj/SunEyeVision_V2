namespace SunEyeVision.Controls.Wpf.CalibGuide;

public interface IGuidePage
{
	object Owner { get; set; }

	object CurDiagram { get; set; }

	bool CanChangeMode { get; set; }
}
