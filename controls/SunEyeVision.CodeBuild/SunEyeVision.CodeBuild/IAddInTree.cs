using System.Collections.Concurrent;
using System.Collections.Generic;

namespace SunEyeVision.CodeBuild;

public interface IAddInTree
{
	IReadOnlyList<AddIn> AddIns { get; }

	ConcurrentDictionary<string, IDoozer> Doozers { get; }

	IReadOnlyList<T> BuildItems<T>(string path, object parameter, bool throwOnNotFound = true);

	object BuildItem(string path, object parameter);

	object BuildItem(string path, object parameter, IEnumerable<ICondition> additionalConditions);

	AddInTreeNode GetTreeNode(string path, bool throwOnNotFound = true);
}
