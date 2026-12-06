using System;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.Frontend.Interface;
using SunEyeVision.Util;

namespace SunEyeVision.DesignerModifyDataSource;

public class ExpendChartViewBoxTypeHelper : SingletonBase<ExpendChartViewBoxTypeHelper>
{
	private const string _strViewLayoutDataBaseName = "ViewLayoutDataBase";

	private List<IViewLayoutData> _viewLayoutTypelst = null;

	public List<IViewLayoutData> ViewLayoutTypelstA
	{
		get
		{
			return _viewLayoutTypelst;
		}
		set
		{
			_viewLayoutTypelst = value;
		}
	}

	private ExpendChartViewBoxTypeHelper()
	{
		ViewLayoutTypelstA = getViewBoxTypeList();
	}

	private List<IViewLayoutData> getViewBoxTypeList()
	{
		List<IViewLayoutData> list = new List<IViewLayoutData>();
		foreach (object key in ActivatorWrap.TypeTable.Keys)
		{
			Type type = (Type)ActivatorWrap.TypeTable[key];
			if (type?.BaseType?.Name == "ViewLayoutDataBase")
			{
				IViewLayoutData item = ActivatorWrap.CreateInstance(type) as IViewLayoutData;
				list.Add(item);
			}
		}
		return list;
	}

	public IViewLayoutData CreateViewLayoutData(string strType)
	{
		if (strType == null)
		{
			return null;
		}
		return ActivatorWrap.CreateInstance(strType) as IViewLayoutData;
	}

	public IViewLayoutData CreateViewLayoutDataByViewBoxType(Type viewBoxType)
	{
		return CreateViewLayoutData((ViewLayoutTypelstA?.FirstOrDefault((IViewLayoutData t) => t.ViewBoxClassFullName == viewBoxType.FullName))?.GetType().FullName);
	}
}
