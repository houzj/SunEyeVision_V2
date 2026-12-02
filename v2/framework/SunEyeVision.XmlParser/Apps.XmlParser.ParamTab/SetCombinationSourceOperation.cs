using System.Collections.Generic;
using System.Linq;
using SunEyeVision.AppInterface;
using SunEyeVision.Localization;
using SunEyeVision.Controls;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

public class SetCombinationSourceOperation : IOperation
{
	public string TargetName = "";

	private bool _Working = false;

	public bool Working => _Working;

	public Setter Executor { get; set; }

	public SetCombinationSourceOperation(string TName)
	{
		TargetName = TName;
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		NameValueItem nameValueItem = Params[0] as NameValueItem;
		string text = ExtraParams[0];
		int num = 0;
		if (nameValueItem is ButtonSelecter buttonSelecter)
		{
			buttonSelecter.ReadOnlyA = false;
			num = buttonSelecter.Type;
		}
		if (nameValueItem == null)
		{
			return;
		}
		object topBaseNode = nameValueItem.GetTopBaseNode();
		IOwner owner = null;
		if (topBaseNode is AlgorithmTabRoot)
		{
			owner = nameValueItem.GetTopBaseNode() as AlgorithmTabRoot;
		}
		else if (topBaseNode is ParamRoot)
		{
			owner = topBaseNode as ParamRoot;
		}
		if (owner == null || owner.Owner == null)
		{
			return;
		}
		SevModule sevModule = owner.Owner as SevModule;
		string text2 = Params[1] as string;
		string bindingIndex = null;
		int num2 = -1;
		SevIO iO = sevModule.GetIO(text);
		if (iO == null && topBaseNode is SubAlgorithmTabRoot subAlgorithmTabRoot)
		{
			iO = sevModule.GetIO(AppLocalizationService.UnDoTranslate(text + "_" + subAlgorithmTabRoot.HashCode));
		}
		if (!string.IsNullOrEmpty(text2))
		{
			int num3 = text2.IndexOf('[', 0);
			if (num3 > 0)
			{
				bindingIndex = text2.Substring(num3);
				bindingIndex = bindingIndex.Replace("[", "").Replace("]", "");
				text2 = text2.Remove(text2.IndexOf('[', 0));
			}
			SevIO ioByPathFromAround = sevModule.GetIoByPathFromAround(text2);
			if (ioByPathFromAround == null)
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("订阅失败"), MessageIcons.Warning);
				return;
			}
			if (iO != null)
			{
				iO.RelateIO = ioByPathFromAround;
				iO.RelateIndex = SetFilterSourceOperation.GetBindIndex(sevModule, bindingIndex);
			}
		}
		if (string.IsNullOrEmpty(text2) && iO != null)
		{
			iO.RelateIO = null;
		}
		if (iO == null)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("模块输入无法找到"), MessageIcons.Warning);
		}
	}

	private void ClearDicByCombination(Dictionary<Filter, IndexFilter> dic, Combination inputCombination)
	{
		if (inputCombination.Filters == null)
		{
			return;
		}
		for (int i = 0; i < inputCombination.Filters.Count; i++)
		{
			if (inputCombination.Filters[i] is Filter)
			{
				if (dic.Keys.Contains(inputCombination.Filters[i]))
				{
					dic[inputCombination.Filters[i] as Filter] = null;
				}
			}
			else
			{
				ClearDicByCombination(dic, inputCombination.Filters[i] as Combination);
			}
		}
	}

	private void SetDicByCombination(Dictionary<Filter, IndexFilter> dic, Combination inputCombination, Combination outputCombination, string bindingIndex = null)
	{
	}

	public void ReOperate()
	{
	}

	public void GetOriginalValue()
	{
	}
}
