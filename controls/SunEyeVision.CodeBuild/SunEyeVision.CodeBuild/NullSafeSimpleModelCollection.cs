using System;

namespace SunEyeVision.CodeBuild;

public class NullSafeSimpleModelCollection<T> : SimpleModelCollection<T> where T : class
{
	protected override void ValidateItem(T item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		base.ValidateItem(item);
	}
}
