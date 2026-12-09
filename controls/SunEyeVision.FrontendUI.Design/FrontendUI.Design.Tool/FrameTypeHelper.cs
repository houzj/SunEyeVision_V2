using System;
using System.Collections.Generic;
using System.Windows;
using SunEyeVision.FrontendUI.Design.Controls;

namespace SunEyeVision.FrontendUI.Design.Tool;

public class FrameTypeHelper : TemplateHelperBase
{
	public static DataTemplate DefaultDataTemplate;

	private FrameType _curFrameType;

	public List<FrameType> FrameTypeListA
	{
		get
		{
			List<FrameType> list = new List<FrameType>();
			foreach (FrameType enumValue in typeof(FrameType).GetEnumValues())
			{
				list.Add(enumValue);
			}
			return list;
		}
	}

	public FrameType CurFrameTypeA
	{
		get
		{
			return _curFrameType;
		}
		set
		{
			_curFrameType = value;
			OnPropertyChanged("CurFrameTypeA");
		}
	}

	static FrameTypeHelper()
	{
		TemplateHelperBase.GetTemplate(typeof(FrameTypeHelper), ref DefaultDataTemplate);
	}

	public static void ConvertTypeToGridLayoutInfo(FrameType frameType, out int nRowCount, out int ColumCount)
	{
		nRowCount = 1;
		ColumCount = 1;
		if (frameType != FrameType.Custom)
		{
			string text = frameType.ToString().Substring(1);
			string[] array = text.Split('x');
			if (array.Length == 2)
			{
				nRowCount = System.Convert.ToInt32(array[0]);
				ColumCount = System.Convert.ToInt32(array[1]);
			}
		}
	}

	public static FrameType ConvertGridLayoutInfoToType(int nCols, int nRows)
	{
		FrameType result = FrameType.Custom;
		string text = "F" + nRows + "x" + nCols;
		Array values = Enum.GetValues(typeof(FrameType));
		foreach (object item in values)
		{
			if (item.ToString() == text)
			{
				result = (FrameType)item;
			}
		}
		return result;
	}
}
