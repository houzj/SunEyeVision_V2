using System.Collections.Generic;
using SunEyeVision.Frontend.Interface;

namespace SunEyeVision.DesignerModifyDataSource;

public class DelEVBLDuringUIDesignManager : IDataDicOperation<List<string>>
{
	private static DelEVBLDuringUIDesignManager m_intance;

	private static readonly object synObj = new object();

	private Dictionary<string, List<string>> _dataDic = new Dictionary<string, List<string>>();

	public static DelEVBLDuringUIDesignManager Instance
	{
		get
		{
			lock (synObj)
			{
				if (m_intance == null)
				{
					m_intance = new DelEVBLDuringUIDesignManager();
				}
				return m_intance;
			}
		}
	}

	public Dictionary<string, List<string>> DataDicA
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

	private DelEVBLDuringUIDesignManager()
	{
	}

	public List<string> GetDataByKey(string strKey)
	{
		if (DataDicA.ContainsKey(strKey))
		{
			return DataDicA[strKey];
		}
		return null;
	}

	public void RemoveDataFromDic(IViewLayoutData viewLayoutData)
	{
		if (!_dataDic.ContainsKey(viewLayoutData.DisplyTypeName))
		{
			return;
		}
		List<string> list = _dataDic[viewLayoutData.DisplyTypeName];
		if (list == null)
		{
			return;
		}
		foreach (IViewBoxBindingParas chartConfigListum in viewLayoutData.ChartConfigListA)
		{
			if (list.Contains(chartConfigListum.Name))
			{
				list.Remove(chartConfigListum.Name);
			}
		}
	}

	public void AddOneStringDataToDic(string strDicKey, string strValue)
	{
		if (!_dataDic.ContainsKey(strDicKey))
		{
			_dataDic[strDicKey] = new List<string>();
		}
		List<string> list = _dataDic[strDicKey];
		if (!list.Contains(strValue))
		{
			list.Add(strValue);
		}
	}

	public void AddDataToDic(IViewLayoutData viewLayoutData)
	{
		if (viewLayoutData == null || string.IsNullOrEmpty(viewLayoutData.Guid))
		{
			return;
		}
		if (!_dataDic.ContainsKey(viewLayoutData.DisplyTypeName))
		{
			_dataDic[viewLayoutData.DisplyTypeName] = new List<string>();
		}
		List<string> list = _dataDic[viewLayoutData.DisplyTypeName];
		foreach (IViewBoxBindingParas chartConfigListum in viewLayoutData.ChartConfigListA)
		{
			if (!list.Contains(chartConfigListum.Name))
			{
				list.Add(chartConfigListum.Name);
			}
		}
	}

	public void ClearDicData()
	{
		_dataDic.Clear();
	}
}
