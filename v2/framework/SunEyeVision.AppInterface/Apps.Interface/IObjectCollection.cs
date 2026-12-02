using System.Collections;

namespace SunEyeVision.AppInterface;

public interface IObjectCollection
{
	void OnAddCollection(IList ls);

	void OnRemoveCollection();
}
