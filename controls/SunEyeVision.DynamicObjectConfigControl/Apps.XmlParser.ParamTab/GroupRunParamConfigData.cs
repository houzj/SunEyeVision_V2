// 来源：原厂 DynamicObjectConfigControl/Apps.XmlParser.ParamTab/GroupRunParamConfigData.cs:1-355
//   运行参数配置窗的数据：左侧按类型/搜索词列参数树，勾选即增删参数；右侧按分组分组显示配置行，
//   支持分组与参数的上下移动、按组删除、全部删除；窗口关闭前校验勾选数量上限。
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using SunEyeVision.Localization;
using SunEyeVision.DynamicObjectConfigControl;
using SunEyeVision.DynamicObjectConfigControl.Common;
using SunEyeVision.DynamicObjectConfigControl.UI.Data;
using SunEyeVision.DynamicObjectConfigControl.XmlData;
using Mvvm.Commands;
using SunEyeVision.Data;
using SunEyeVision.Controls;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

public class GroupRunParamConfigData : ParamConfigDataBase, IParamList
{
	private List<string> _ParamList;

	private IList _EnumEntrysA;

	private GroupRunParamSelectableTypeItem _ComboBoxSelectedItem = ParamTypeList.DefaultItem;

	private string _SearchWord = "";

	private DelegateCommand<object> _CheckCommand = null;

	private DelegateCommand<string> _TextChangedCommand = null;

	private ICommand _DelAllCommand = null;

	private ICommand _UpCommand = null;

	private ICommand _DownCommand = null;

	private ICommand _UpGroupCommand = null;

	private ICommand _DownGroupCommand = null;

	List<string> IParamList.ParamList
	{
		get
		{
			if (_ParamList == null)
			{
				_ParamList = new List<string>();
				foreach (RunParamConfigDecorate item in Collection)
				{
					if (!item.IsForGroup)
					{
						_ParamList.Add(item.UniquePath);
					}
				}
			}
			return _ParamList;
		}
	}

	public IList EnumEntrysA
	{
		get
		{
			return _EnumEntrysA;
		}
		set
		{
			_EnumEntrysA = value;
			OnPropertyChanged("EnumEntrysA");
		}
	}

	public IList SelectedType { get; } = ParamTypeList.SelectableList;

	public GroupRunParamSelectableTypeItem ComboBoxSelectedItem
	{
		get
		{
			return _ComboBoxSelectedItem;
		}
		set
		{
			if (_ComboBoxSelectedItem != value)
			{
				_ComboBoxSelectedItem = value;
				OnPropertyChanged("ComboBoxSelectedItem");
				AsyncLoadParams();
			}
		}
	}

	public string SearchWord
	{
		get
		{
			return _SearchWord;
		}
		set
		{
			if (_SearchWord != value)
			{
				_SearchWord = value;
				OnPropertyChanged("SearchWord");
				AsyncLoadParams();
			}
		}
	}

	public ICommand CheckCommand => (ICommand)(_CheckCommand ?? (_CheckCommand = new DelegateCommand<object>(CheckCommandExecute)));

	public ICommand TextChangedCommand => (ICommand)(_TextChangedCommand ?? (_TextChangedCommand = new DelegateCommand<string>(TextChangedCommandExecute)));

	public ICommand DelAllCommand => _DelAllCommand ?? (_DelAllCommand = (ICommand)new DelegateCommand(DelAllCommandExecute));

	public ICommand UpCommand => _UpCommand ?? (_UpCommand = (ICommand)new DelegateCommand<object>(UpCommandExecute, CanUpCommandExecute, false));

	public ICommand DownCommand => _DownCommand ?? (_DownCommand = (ICommand)new DelegateCommand<object>(DownCommandExecute, CanDownCommandExecute, false));

	public ICommand UpGroupCommand => _UpGroupCommand ?? (_UpGroupCommand = (ICommand)new DelegateCommand<object>(UpGroupCommandExecute, CanUpGroupCommandExecute, false));

	public ICommand DownGroupCommand => _DownGroupCommand ?? (_DownGroupCommand = (ICommand)new DelegateCommand<object>(DownGroupCommandExecute, CanDownGroupCommandExecute, false));

	public Func<object, bool> CheckClosing => CheckClosingMethod;

	public void AsyncLoadParams()
	{
		Task.Run(() =>
		{
			RelateControl?.ShowProgressDialog("正在加载数据");
			_ParamList = null;
			RunParamPickData runParamPickData = new RunParamPickData();
			runParamPickData.Node = Owner;
			runParamPickData.ParamList = this;
			runParamPickData.FilterTypes = ComboBoxSelectedItem.TypeList;
			runParamPickData.SearchWord = SearchWord;
			runParamPickData.Init();
			int total = runParamPickData.EnumEntrysA.Count;
			int count = 0;
			int percent = 0;
			ExpendHolder.CheckedParams = new List<string>();
			runParamPickData.EnumEntrysA.OfType<ExpendHolder>().ToList().ForEach((ExpendHolder p) =>
			{
				ObservableCollection<object> enumEntrysA = p.EnumEntrysA;
				count++;
				percent = 10 + (int)((float)count / (float)total * 90f);
				RelateControl?.SetProgressValue(percent);
			});
			ExpendHolder.CheckedParams = null;
			EnumEntrysA = runParamPickData.EnumEntrysA;
			RelateControl?.CloseProgressDialog();
		});
	}

	protected void CheckCommandExecute(object source)
	{
		if (!(source is Holder { CheckEnabled: var checkEnabled } holder))
		{
			return;
		}
		if (checkEnabled.Value)
		{
			if (holder.HolderTarget is SevModule)
			{
				AddModule(holder);
			}
			else
			{
				AddParam(holder);
			}
		}
		else if (holder.HolderTarget is SevModule)
		{
			DeleteModule(holder);
		}
		else
		{
			DeleteParam(holder);
		}
	}

	private bool AddParam(Holder holder)
	{
		bool flag = false;
		if (holder != null && holder.HolderTarget is NameValueItem source)
		{
			flag = AddParam(source);
			if (!flag)
			{
				holder.CheckEnabled = false;
			}
		}
		return flag;
	}

	private bool AddModule(Holder holder)
	{
		if (holder == null)
		{
			return false;
		}
		bool flag = true;
		foreach (Holder item in holder.EnumEntrysA)
		{
			if (!flag)
			{
				item.CheckEnabled = false;
			}
			else
			{
				flag = AddParam(item);
			}
		}
		return flag;
	}

	private bool? DeleteParam(Holder holder)
	{
		if (holder == null)
		{
			return false;
		}
		bool? result = null;
		NameValueItem item = holder.HolderTarget as NameValueItem;
		if (item != null)
		{
			RunParamConfigDecorate runParamConfigDecorate = Collection.FirstOrDefault((RunParamConfigDecorate p) => !p.IsForGroup && ParamConfigDataBase.CheckParam(item, p.UniquePath));
			if (runParamConfigDecorate != null)
			{
				result = DeleteParam(runParamConfigDecorate);
				if (result.Value && !(item.ParamsSource is SevModuleSet) && item.ParamsSource is SevModule sevModule)
				{
					sevModule.UserData[SevModuleSet.HeadPathPre + item.DisplayName] = null;
				}
			}
		}
		if (result.HasValue && !result.Value)
		{
			holder.CheckEnabled = true;
		}
		return result;
	}

	private void DeleteModule(Holder holder)
	{
		if (holder == null)
		{
			return;
		}
		foreach (Holder item in holder.EnumEntrysA)
		{
			DeleteParam(item);
		}
	}

	private void TextChangedCommandExecute(string searchWord)
	{
		SearchWord = searchWord;
	}

	private void DelAllCommandExecute()
	{
		DeleteAllParams();
	}

	private bool CanUpCommandExecute(object data)
	{
		RunParamConfigDecorate runParamConfigDecorate = data as RunParamConfigDecorate;
		return runParamConfigDecorate.GroupName.Collection.IndexOf(runParamConfigDecorate.DecorateSource) > 0;
	}

	private void UpCommandExecute(object data)
	{
		UpDownParam(data, isUp: true);
	}

	private bool CanDownCommandExecute(object data)
	{
		RunParamConfigDecorate runParamConfigDecorate = data as RunParamConfigDecorate;
		return runParamConfigDecorate.GroupName.Collection.IndexOf(runParamConfigDecorate.DecorateSource) < runParamConfigDecorate.GroupName.Collection.Count - 1;
	}

	private void DownCommandExecute(object data)
	{
		UpDownParam(data, isUp: false);
	}

	private bool CanUpGroupCommandExecute(object data)
	{
		DynamicNameValueItemOfGroupCategory item = data as DynamicNameValueItemOfGroupCategory;
		if (Parent.GroupCollection == null)
		{
			return false;
		}
		return Parent.GroupCollection.IndexOf(item) > 0;
	}

	private void UpGroupCommandExecute(object data)
	{
		UpGroup(data);
	}

	private bool CanDownGroupCommandExecute(object data)
	{
		DynamicNameValueItemOfGroupCategory item = data as DynamicNameValueItemOfGroupCategory;
		if (Parent.GroupCollection == null)
		{
			return false;
		}
		return Parent.GroupCollection.IndexOf(item) < Parent.GroupCollection.Count - 1;
	}

	private void DownGroupCommandExecute(object data)
	{
		DownGroup(data);
	}

	private bool CheckClosingMethod(object data)
	{
		if (data is ModulesPickData modulesPickData)
		{
			ObservableCollection<object> observableCollection = ((modulesPickData.EnumEntrysA.Count == 0) ? null : (modulesPickData.EnumEntrysA[0] as Holder).EnumEntrysA);
			if (observableCollection != null)
			{
				bool flag = observableCollection.OfType<Holder>().Count((Holder p) => p.CheckEnabled.Value) > 128;
				if (flag)
				{
					SevMessageBox.Show(string.Format("{0}{1}", AppLocalizationService.GetLang("Lang_ExceedConfigNumLimit"), 128), MessageIcons.Warning);
				}
				return !flag;
			}
		}
		return true;
	}
}
