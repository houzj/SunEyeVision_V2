using System.Collections.ObjectModel;

using SunEyeVision.SourceCommon.Controls.HikPcUI.ImageView;

namespace SunEyeVision.Plugin.Wpf.Native.Input.Interaction.ImageView;

public interface IRoiOwner
{
	ObservableCollection<object> RoiList { get; set; }

	bool IsSelectMulRoiEnable { get; set; }
}
