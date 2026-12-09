using System.Collections;

namespace VM.CodeBuild;

public interface IBuildItemsModifier
{
	void Apply(IList items);
}
