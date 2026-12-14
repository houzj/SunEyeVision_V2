using System.Collections.ObjectModel;
using SunEyeVision.PcUi.ImageView;
using SunEyeVision.ModuleControl;

namespace FewShotCommonControl;

public class RegisterImageEntity : SunEyeVision.ModuleControl.ImageEntity
{
	private ObservableCollection<RoiParameter> _roiList = null;

	public ObservableCollection<RoiParameter> RoiList
	{
		get
		{
			if (_roiList == null)
			{
				_roiList = new ObservableCollection<RoiParameter>();
			}
			return _roiList;
		}
	}
}
