using SunEyeVision.PropertyGrid.Controls;

namespace SunEyeVision.PropertyGrid.Interface;

public interface IReadOnlyCondition
{
	bool IsReadOnly(PropertyItem pi);
}
