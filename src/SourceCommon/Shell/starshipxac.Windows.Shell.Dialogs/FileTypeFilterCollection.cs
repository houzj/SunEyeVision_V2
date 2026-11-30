using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Interop;

namespace SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs;

public class FileTypeFilterCollection : Collection<FileTypeFilter>
{
	public void AddFilter(string filterName, string extensionsString)
	{
		Add(new FileTypeFilter(filterName, extensionsString));
	}

	public void AddFilter(string filterName, IEnumerable<string> extensions)
	{
		Add(new FileTypeFilter(filterName, extensions));
	}

	public void AddFilter(string filterName, params string[] extensions)
	{
		Add(new FileTypeFilter(filterName, extensions));
	}

	public void AddRange(IEnumerable<FileTypeFilter> filters)
	{
		foreach (FileTypeFilter filter in filters)
		{
			Add(filter);
		}
	}

	public void AddRange(params FileTypeFilter[] filters)
	{
		AddRange((IEnumerable<FileTypeFilter>)filters);
	}

	internal IEnumerable<COMDLG_FILTERSPEC> EnumerateFilterSpecs()
	{
		return this.Select((FileTypeFilter filter) => filter.CreateFilterSpec());
	}
}
