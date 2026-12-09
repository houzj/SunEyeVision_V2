using System.Collections.ObjectModel;
using SunEyeVision.Xml;

namespace SunEyeVision.FrontendUI.Design.Editors;

public class DataGridColoumInfos : BaseNode
{
	public ObservableCollection<DataGridColoumInfo> _infoes = new ObservableCollection<DataGridColoumInfo>();

	public ObservableCollection<DataGridColoumInfo> Infoes
	{
		get
		{
			return _infoes;
		}
		set
		{
			_infoes = value;
		}
	}

	public void ClearData()
	{
		Infoes.Clear();
	}

	public void AddData(DataGridColoumInfo info)
	{
		Infoes.Add(info);
	}

	public override string ToString()
	{
		string text = "";
		foreach (DataGridColoumInfo info in Infoes)
		{
			text += info.ToString();
		}
		return text;
	}
}
