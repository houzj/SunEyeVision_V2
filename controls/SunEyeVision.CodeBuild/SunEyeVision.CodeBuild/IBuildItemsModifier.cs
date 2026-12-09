using System.Collections;

namespace SunEyeVision.CodeBuild;

public interface IBuildItemsModifier
{
	void Apply(IList items);
}
