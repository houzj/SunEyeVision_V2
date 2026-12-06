using System.Collections.Generic;
using System.IO;
using System.Linq;
using SunEyeVision.Frontend.Interface;

namespace SunEyeVision.DesignerModifyDataSource;

public class EVBLDataSerializer : ViewBoxLayoutDataDicBase
{
	public List<IViewLayoutData> _dataList = new List<IViewLayoutData>();

	public List<IViewLayoutData> DataListA
	{
		get
		{
			return _dataList;
		}
		set
		{
			_dataList = value;
		}
	}

	public void SaveDataToFile(string filePath, List<IViewLayoutData> dataList)
	{
		if (dataList == null || dataList.Count == 0)
		{
			DataListA = DataDicA.Values.ToList();
			Save(filePath);
		}
		else
		{
			DataListA = dataList;
			Save(filePath);
		}
	}

	public void LoadDataFromFile(string filePath)
	{
		ClearData();
		if (!File.Exists(filePath))
		{
			return;
		}
		loadXml(filePath);
		foreach (IViewLayoutData dataListum in DataListA)
		{
			AddDataToDic(dataListum);
		}
	}

	public void ClearData()
	{
		DataDicA.Clear();
		DataListA.Clear();
	}
}
