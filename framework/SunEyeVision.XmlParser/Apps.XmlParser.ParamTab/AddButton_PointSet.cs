using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Input;
using System.Xml;
using Mvvm.Commands;
using SunEyeVision.Controls;
using SunEyeVision.Localization;
using SunEyeVision.Xml;
using SunEyeVision.XmlParser;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 点集的「添加」按钮（原厂 PointSetMODU_STDControl/Apps.XmlParser.ParamTab/AddButton_PointSet.cs）。
/// 两个按钮分别按点（参数 0）与按坐标（参数 1）添加；最多 <see cref="MaxCount"/> 个（原厂 AlgorithmTab 为 16）。
/// 添加逻辑：取第一个未启用的 <see cref="PointSet"/> 行，把它移到按钮前面并置为启用，
/// 同时按当前已启用行数补出 X/Y 坐标选择器（名 PointX&lt;n&gt; / PointY&lt;n&gt;，与原厂一致）。
/// 该节点本身不落库（GetParamUnit/SetParamUnit 原厂也是空实现，参数由各行 PointSet 写 DataN）。
/// </summary>
public class AddButton_PointSet : NameValueItem
{
	private List<string> RelatedItemsName;

	private List<PointSet> pointSetSource;

	public int MaxCount;

	public string RelatedItems;

	private DelegateCommand<object> _ClickCommand;

	public List<PointSet> PointSetSource
	{
		get
		{
			if (pointSetSource == null)
			{
				pointSetSource = new List<PointSet>();
				if (GetParentNode(2u) is Tab tab && RelatedItemsName != null)
				{
					foreach (string item in RelatedItemsName)
					{
						if (tab.FindBaseNodeByName(item) is PointSet pointSet)
						{
							pointSetSource.Add(pointSet);
						}
					}
				}
			}
			return pointSetSource;
		}
	}

	public ICommand ClickCommand
	{
		get
		{
			if (_ClickCommand == null)
			{
				_ClickCommand = new DelegateCommand<object>((Action<object>)ClickCommandCmdExecute);
			}
			return _ClickCommand;
		}
	}

	public override BaseNode Init(XmlNode node)
	{
		base.Init(node);
		if (!string.IsNullOrEmpty(RelatedItems))
		{
			RelatedItems = RelatedItems.Replace("\r", string.Empty)
				.Replace("\n", string.Empty)
				.Replace("\t", string.Empty)
				.Replace(" ", string.Empty);
			RelatedItemsName = RelatedItems.Split(',').ToList();
		}
		return this;
	}

	private void ClickCommandCmdExecute(object e)
	{
		int curCount = GetCurCount();
		if (curCount >= MaxCount)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("最多添加") + ":" + MaxCount, MessageButtons.Normal, MessageIcons.Warning);
			return;
		}
		AddPoint(Convert.ToInt32(e, CultureInfo.InvariantCulture));
	}

	private void AddPoint(int addType)
	{
		PointSet pointSet = PointSetSource.FirstOrDefault(p => !p.CustomVisibleA);
		if (pointSet == null)
		{
			return;
		}
		pointSet.CurValueA = null;
		if (GetParentNode() is Category category)
		{
			category.ItemsA.Remove(pointSet);
			category.ItemsA.Insert(category.ItemsA.IndexOf(this), pointSet);
		}
		if (GetParentNode(2u) is Tab tab)
		{
			tab.Collection.Remove(pointSet);
			tab.Collection.Insert(tab.Collection.IndexOf(this), pointSet);
		}
		switch (addType)
		{
			case 0:
				pointSet.IsPointA = true;
				pointSet.IsPointCoordinateA = false;
				break;
			case 1:
				pointSet.IsPointA = false;
				pointSet.IsPointCoordinateA = true;
				break;
			default:
				throw new InvalidOperationException($"点集添加按钮收到未知的添加方式 {addType}（0=按点 1=按坐标）");
		}
		pointSet.CurValueA = null;
		if (pointSet.XCoordButtonSelecter == null)
		{
			pointSet.XCoordButtonSelecterA = new ButtonSelecter(this, "float", "PointX" + (GetCurCount() + 1));
			pointSet.XCoordButtonSelecterA.AccessModeA = "O";
			pointSet.XCoordButtonSelecterA.ReadOnlyA = false;
			pointSet.XCoordButtonSelecterA.SetParentNode(pointSet);
		}
		if (pointSet.YCoordButtonSelecterA == null)
		{
			pointSet.YCoordButtonSelecterA = new ButtonSelecter(this, "float", "PointY" + (GetCurCount() + 1));
			pointSet.YCoordButtonSelecterA.AccessModeA = "O";
			pointSet.YCoordButtonSelecterA.ReadOnlyA = false;
			pointSet.YCoordButtonSelecterA.SetParentNode(pointSet);
		}
		pointSet.XCoordButtonSelecterA.CurValueA = null;
		pointSet.YCoordButtonSelecterA.CurValueA = null;
		pointSet.CustomVisibleA = true;
	}

	private int GetCurCount()
	{
		return PointSetSource.FindAll(p => p.CustomVisibleA).Count;
	}
}
