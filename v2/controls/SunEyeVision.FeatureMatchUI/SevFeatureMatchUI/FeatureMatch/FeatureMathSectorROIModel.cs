using SunEyeVision.Data;
using SunEyeVision.Controls.RenderInterface;

namespace SunEyeVision.ModuleControl.Controls.FeatureMatch;

public class FeatureMathSectorROIModel : SectorROIModel, IROISign
{
	public bool? _Sign = true;

	public bool? Sign
	{
		get
		{
			return _Sign;
		}
		set
		{
			if (_Sign != value)
			{
				_Sign = value;
				NotifyPropertyChanged("Sign");
			}
		}
	}
}
