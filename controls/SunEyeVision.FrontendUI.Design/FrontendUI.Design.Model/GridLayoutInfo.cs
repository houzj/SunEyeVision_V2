using System.ComponentModel;

namespace SunEyeVision.FrontendUI.Design.Model;

internal class GridLayoutInfo : INotifyPropertyChanged
{
	private int _nRowCount = 1;

	private int _nColumnCount = 1;

	public int RowCount
	{
		get
		{
			return _nRowCount;
		}
		set
		{
			int num = ((value == 0) ? 1 : value);
			if (_nRowCount != num)
			{
				_nRowCount = num;
				OnPropertyChanged("RowCount");
			}
		}
	}

	public int ColumnCount
	{
		get
		{
			return _nColumnCount;
		}
		set
		{
			int num = ((value == 0) ? 1 : value);
			if (_nColumnCount != num)
			{
				_nColumnCount = num;
				OnPropertyChanged("ColumnCount");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void OnPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	public GridLayoutInfo(int nRowCount, int nColumnCount)
	{
		RowCount = nRowCount;
		ColumnCount = nColumnCount;
	}
}
