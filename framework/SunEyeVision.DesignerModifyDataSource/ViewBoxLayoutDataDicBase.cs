using System.Collections.Generic;
using SunEyeVision.Frontend.Interface;
using SunEyeVision.Xml;

namespace SunEyeVision.DesignerModifyDataSource;

public class ViewBoxLayoutDataDicBase : BaseNode, IDataDicOperation<IViewLayoutData>
{
	private Dictionary<string, IViewLayoutData> _dataDic = new Dictionary<string, IViewLayoutData>();

	public Dictionary<string, IViewLayoutData> DataDicA
	{
		get
		{
			return _dataDic;
		}
		set
		{
			_dataDic = value;
		}
	}

	public IViewLayoutData GetDataByKey(string strGuid)
	{
		if (DataDicA.ContainsKey(strGuid))
		{
			return DataDicA[strGuid];
		}
		return null;
	}

	public void AddDataToDic(IViewLayoutData viewLayoutData)
	{
		if (viewLayoutData != null && !string.IsNullOrEmpty(viewLayoutData.Guid))
		{
			DataDicA[viewLayoutData.Guid] = viewLayoutData;
		}
	}

	public void UpdateDataToDic(IViewLayoutData viewLayoutData)
	{
		if (viewLayoutData != null && !string.IsNullOrEmpty(viewLayoutData.Guid))
		{
			DataDicA[viewLayoutData.Guid] = viewLayoutData;
		}
	}

	public void RemoveDataFromDic(IViewLayoutData viewLayoutData)
	{
		if (viewLayoutData != null && !string.IsNullOrEmpty(viewLayoutData.Guid) && DataDicA.ContainsKey(viewLayoutData.Guid))
		{
			DataDicA.Remove(viewLayoutData.Guid);
		}
	}

	public IViewLayoutData GetLayoutDataByGuid(string strGuid)
	{
		if (string.IsNullOrEmpty(strGuid))
		{
			return null;
		}
		if (DataDicA.ContainsKey(strGuid))
		{
			return DataDicA[strGuid];
		}
		return null;
	}

	public void ClearDicData()
	{
		DataDicA.Clear();
	}
}
