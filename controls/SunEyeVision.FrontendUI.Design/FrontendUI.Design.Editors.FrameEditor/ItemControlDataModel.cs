using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using SunEyeVision.Localization;
using SunEyeVision.Frontend.Data;
using Mvvm.Commands;
using SunEyeVision.Controls;

namespace SunEyeVision.FrontendUI.Design.Editors.FrameEditor;

public abstract class ItemControlDataModel : NotifyPropertyChangedBaseNode
{
	private DelegateCommand addCommand = null;

	private ObservableCollection<SingleItemDataModel> _sourceList;

	public ICommand AddCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			DelegateCommand val = addCommand;
			if (val == null)
			{
				DelegateCommand val2 = new DelegateCommand((Action)AddCommandExecute);
				DelegateCommand val3 = val2;
				addCommand = val2;
				val = val3;
			}
			return (ICommand)val;
		}
	}

	public ObservableCollection<SingleItemDataModel> SourceListA
	{
		get
		{
			if (_sourceList == null)
			{
				_sourceList = new ObservableCollection<SingleItemDataModel>();
			}
			return _sourceList;
		}
	}

	private void AddCommandExecute()
	{
		if (Enumerable.Count(SourceListA) >= 10)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("添加") + AppLocalizationService.GetLang("超限") + ":" + 10, MessageIcons.Warning, MessageButtons.Normal, 1000u);
			return;
		}
		SingleItemDataModel singleItemDataModel = createNewItemData();
		singleItemDataModel.SetParentNode(this);
		SourceListA.Add(singleItemDataModel);
	}

	protected virtual SingleItemDataModel createNewItemData()
	{
		return null;
	}
}
