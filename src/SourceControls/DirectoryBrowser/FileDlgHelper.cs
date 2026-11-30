using System.Linq;

namespace SunEyeVision.SourceCommon.DirectoryBrowser;

public class FileDlgHelper
{
	public object OpenFileDialog(bool isCheckFileExit, string filterName)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			CheckFileExists = true,
			Filter = filterName
		};
		if (openFileDialog.ShowDialog() == true)
		{
			return openFileDialog.FileNames.First();
		}
		return null;
	}
}
