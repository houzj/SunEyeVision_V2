using System.ComponentModel;
using SunEyeVision.Xml;

namespace SunEyeVision.FrontendUI.Design.Editors;

public class DataGridColoumInfo : BaseNode, INotifyPropertyChanged
{
	public string _columnName;

	public bool _bIsVisible;

	public bool _bIsReadOnly;

	public string ColumnName
	{
		get
		{
			return _columnName;
		}
		set
		{
			_columnName = value;
			OnPropertyChanged("ColumnName");
		}
	}

	public bool IsVisible
	{
		get
		{
			return _bIsVisible;
		}
		set
		{
			_bIsVisible = value;
			OnPropertyChanged("IsVisible");
		}
	}

	public bool IsReadOnly
	{
		get
		{
			return _bIsReadOnly;
		}
		set
		{
			_bIsReadOnly = value;
			OnPropertyChanged("IsReadOnly");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public DataGridColoumInfo()
	{
	}

	public DataGridColoumInfo(string strColumnName, bool bIsVisible, bool bIsReadOnly)
	{
		ColumnName = strColumnName;
		IsVisible = bIsVisible;
		IsReadOnly = bIsReadOnly;
	}

	public override string ToString()
	{
		string text = "";
		return ColumnName + ";";
	}

	public virtual void OnPropertyChanged(string proName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(proName));
		}
	}
}
