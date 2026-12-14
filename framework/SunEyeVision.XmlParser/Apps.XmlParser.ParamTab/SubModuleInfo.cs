using System;
using System.Windows.Input;
using System.Xml;
using SunEyeVision.Localization;
using SunEyeVision.Xml;
using Mvvm.Commands;
using SunEyeVision.Controls;

namespace SunEyeVision.XmlParser.ParamTab;

public class SubModuleInfo : NameValueItem
{
	[XmlMark(true)]
	public new string Name;

	public string TypeName;

	public string ItemName;

	public SubAlgorithmTabRoot AlgorithmRoot;

	public SubParamRoot ModuleParamRoot;

	private Mvvm.Commands.DelegateCommand<object> _ClickCommand = null;

	public new string NameA => Name;

	public string TypeNameA
	{
		get
		{
			if (IsHasIndex)
			{
				return "%" + AppLocalizationService.GetLang(TypeName) + IndexA + "%";
			}
			return TypeName;
		}
	}

	public string ItemNameA => AppLocalizationService.GetLang(ItemName);

	public SubAlgorithmTabRoot AlgorithmItems => AlgorithmRoot;

	public SubParamRoot ModuleParams => ModuleParamRoot;

	public ICommand ClickCommand
	{
		get
		{
			if (_ClickCommand == null)
			{
				_ClickCommand = new Mvvm.Commands.DelegateCommand<object>((Action<object>)ClickCommandCmdExecute);
			}
			return (ICommand)_ClickCommand;
		}
	}

	public bool IsHasIndex { get; set; } = false;

	public string IndexA { get; set; }

	public string HashCode { get; set; }

	public override BaseNode Init(XmlNode node)
	{
		base.Init(node);
		return this;
	}

	private void ClickCommandCmdExecute(object obj)
	{
		if (GetParentNode() is AddList addList && obj is string)
		{
			int num = 32;
			if (addList.EnumEntrysA.Count >= num)
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("最多添加") + ":" + num, MessageButtons.Normal, MessageIcons.Warning);
			}
			else
			{
				addList.DoAdd((string)obj);
			}
		}
	}
}
