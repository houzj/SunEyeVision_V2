using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using System.Xml;
using Mvvm.Commands;
using SunEyeVision.Controls;
using SunEyeVision.Localization;
using SunEyeVision.Xml;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 文本保存「添加列」按钮（原厂 AddButton_SaveText，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/SaveTextModuleControl/Apps.XmlParser.ParamTab/AddButton_SaveText.cs）。
///
/// XML 里通过 RelatedItems 列出可添加的列元素（GlobalVar1..GlobalVar100），
/// 点击后把第一个「未添加且不可见」的 SaveTextItem 上移到按钮之前并置 IsAdded。
/// </summary>
public class AddButton_SaveText : NameValueItem
{
	private List<string> _relatedItemsName;

	private List<SaveTextItem> _globalVarItemSource;

	public int MaxCount;

	public string RelatedItems;

	private DelegateCommand _clickCommand;

	public override string DisplayType => "AddButton_SaveText";

	public List<SaveTextItem> GlobalVarItemSource
	{
		get
		{
			if (_globalVarItemSource == null)
			{
				_globalVarItemSource = new List<SaveTextItem>();
				if (GetParentNode(2u) is Tab tab)
				{
					foreach (string item in _relatedItemsName ?? new List<string>())
					{
						if (tab.FindBaseNodeByName(item) is SaveTextItem saveTextItem)
						{
							_globalVarItemSource.Add(saveTextItem);
						}
					}
				}
			}
			return _globalVarItemSource;
		}
	}

	public ICommand ClickCommand => _clickCommand ?? (_clickCommand = new DelegateCommand(ClickCommandCmdExecute));

	public override BaseNode Init(XmlNode node)
	{
		base.Init(node);
		if (!string.IsNullOrEmpty(RelatedItems))
		{
			RelatedItems = RelatedItems.Replace("\r", string.Empty);
			RelatedItems = RelatedItems.Replace("\n", string.Empty);
			RelatedItems = RelatedItems.Replace("\t", string.Empty);
			RelatedItems = RelatedItems.Replace(" ", string.Empty);
			_relatedItemsName = RelatedItems.Split(',').ToList();
		}
		return this;
	}

	private void ClickCommandCmdExecute()
	{
		int curCount = GetCurCount();
		if (curCount >= MaxCount)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("最多添加") + ":" + MaxCount, MessageButtons.Normal, MessageIcons.Warning);
			return;
		}
		AddGlobalVarItem();
	}

	private void AddGlobalVarItem()
	{
		SaveTextItem saveTextItem = GlobalVarItemSource.FirstOrDefault(p => !p.CustomVisibleA && !p.IsAddedA);
		if (saveTextItem == null)
		{
			return;
		}
		if (GetParentNode() is Category category)
		{
			category.ItemsA.Remove(saveTextItem);
			category.ItemsA.Insert(category.ItemsA.IndexOf(this), saveTextItem);
		}
		if (GetParentNode(2u) is Tab tab)
		{
			tab.Collection.Remove(saveTextItem);
			tab.Collection.Insert(tab.Collection.IndexOf(this), saveTextItem);
		}
		saveTextItem.IsAddedA = true;
		saveTextItem.CustomVisibleA = true;
	}

	public int GetCurCount()
	{
		return GlobalVarItemSource.FindAll(p => p.IsAddedA).Count;
	}

	public override int GetParamUnit()
	{
		return 0;
	}

	public override int SetParamUnit()
	{
		return 0;
	}
}
