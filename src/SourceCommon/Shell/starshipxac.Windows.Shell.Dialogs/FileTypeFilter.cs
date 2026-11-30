using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Interop;

namespace SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs;

public class FileTypeFilter
{
	private string displayName;

	private readonly List<string> extensions;

	public string FilterName { get; private set; }

	public IReadOnlyList<string> Extensions => extensions;

	public string DisplayName
	{
		get
		{
			if (displayName == null)
			{
				displayName = string.Format(CultureInfo.InvariantCulture, "{0} ({1})", new object[2]
				{
					FilterName,
					GetDisplayExtensionsString(Extensions)
				});
			}
			return displayName;
		}
		set
		{
			displayName = (string.IsNullOrWhiteSpace(value) ? string.Empty : value);
		}
	}

	public FileTypeFilter(string filterName, string extensionsString)
	{
		FilterName = filterName;
		extensions = extensionsString.Split(',', ';').Select(NormalizeExtensionString).ToList();
	}

	public FileTypeFilter(string filterName, IEnumerable<string> extensions)
	{
		FilterName = filterName;
		this.extensions = extensions.Select(NormalizeExtensionString).ToList();
	}

	public FileTypeFilter(string filterName, params string[] extensions)
	{
		FilterName = filterName;
		this.extensions = extensions.Select(NormalizeExtensionString).ToList();
	}

	private static string NormalizeExtensionString(string extensionString)
	{
		return extensionString.Trim().Replace("*.", string.Empty).Replace(".", string.Empty);
	}

	private static string GetDisplayExtensionsString(IEnumerable<string> extensions)
	{
		return string.Join(", ", extensions.Select((string x) => $"*.{x}"));
	}

	internal COMDLG_FILTERSPEC CreateFilterSpec()
	{
		string spec = string.Join(";", Extensions.Select((string x) => $"*.{x}"));
		return new COMDLG_FILTERSPEC(DisplayName, spec);
	}

	public override string ToString()
	{
		return DisplayName;
	}
}
