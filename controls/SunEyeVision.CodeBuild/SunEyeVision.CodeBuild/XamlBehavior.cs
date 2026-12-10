using System;
using System.IO;

namespace SunEyeVision.CodeBuild;

public class XamlBehavior : ProjectBehavior
{
	public override ItemType GetDefaultItemType(string fileName)
	{
		if (".xaml".Equals(Path.GetExtension(fileName), StringComparison.OrdinalIgnoreCase))
		{
			return ItemType.Page;
		}
		return base.GetDefaultItemType(fileName);
	}
}
