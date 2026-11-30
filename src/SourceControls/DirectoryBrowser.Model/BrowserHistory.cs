using System.Collections.ObjectModel;

namespace SunEyeVision.SourceCommon.DirectoryBrowser.Model;

internal class BrowserHistory
{
	public ObservableCollection<DirectoryItem> History { get; private set; }

	public int HistoryPointer { get; private set; }

	public BrowserHistory()
	{
		History = new ObservableCollection<DirectoryItem>();
		HistoryPointer = -1;
	}

	private DirectoryItem _jump(int offset)
	{
		DirectoryItem result = null;
		if (HistoryPointer + offset < History.Count && HistoryPointer + offset > -1)
		{
			HistoryPointer += offset;
			result = History[HistoryPointer];
		}
		return result;
	}

	public DirectoryItem Forward()
	{
		return _jump(1);
	}

	public DirectoryItem Back()
	{
		return _jump(-1);
	}

	public void Add(DirectoryItem item)
	{
		History.Add(item);
		HistoryPointer++;
	}
}
