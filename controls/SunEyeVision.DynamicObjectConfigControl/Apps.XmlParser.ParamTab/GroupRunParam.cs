// 来源：原厂 DynamicObjectConfigControl/Apps.XmlParser.ParamTab/GroupRunParam.cs:1-379
//   组/流程「运行参数」页：参数集合来自组/流程的全部动态参数（按 UserData 索引表排序），
//   分组来自 UserData 的分组名/ID 清单；编辑按钮打开配置窗，选中项把参数或模块装饰推给右侧展示区。
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using SunEyeVision.BaseData;
using SunEyeVision.ErrorCode;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.Xml;
using SunEyeVision.DynamicObjectConfigControl;
using SunEyeVision.DynamicObjectConfigControl.XmlData;
using SunEyeVision.ExternalCall.Common;
using Mvvm.Commands;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.XmlParser.ParamTab;

public class GroupRunParam : GroupParam, IChildren, IResetConfig, IRunParam
{
	private const string _DefaultStartName = "in";

	public const string ParamGroupNamesList = "ParamGroupNamesList";

	public const string ParamGroupIDsList = "ParamGroupIDsList";

	private ObservableCollection<DynamicNameValueItemOfGroupCategory> groupCollection;

	private ObservableCollection<DynamicNameValueItemOfGroup> collection;

	private ICommand _ConfigCommand = null;

	private ISevModule selectedModule = null;

	private DelegateCommand<object> selectedCommand = null;

	public override SevIOCollection TargetSevIOs => Owner?.Inputs;

	public override string DefaultStartName => "in";

	public override string CurrentParamName => "DynamicInputParam";

	ObservableCollection<DynamicNameValueItemOfGroupCategory> IRunParam.GroupCollection => GroupCollection;

	ObservableCollection<DynamicNameValueItemOfGroup> IRunParam.Collections => Collection;

	SevModuleSet IRunParam.Owner => Owner;

	string IRunParam.GroupNamesKey => "ParamGroupNamesList";

	string IRunParam.GroupIDsKey => "ParamGroupIDsList";

	string IRunParam.ParamIndexListKey => SevModuleSet.IndexListName;

	public ObservableCollection<DynamicNameValueItemOfGroupCategory> GroupCollection
	{
		get
		{
			if (groupCollection == null)
			{
				ObservableCollection<DynamicNameValueItemOfGroup> observableCollection = Collection;
			}
			return groupCollection;
		}
	}

	public ObservableCollection<DynamicNameValueItemOfGroup> Collection
	{
		get
		{
			if (collection == null)
			{
				collection = new ObservableCollection<DynamicNameValueItemOfGroup>();
				List<string> allDynamicParam = ((ISevModuleSet)Owner).GetAllDynamicParam();
				Dictionary<string, NameValueItem> allDynamicParamUserData = GetAllDynamicParamUserData(Owner, allDynamicParam);
				if (allDynamicParamUserData != null)
				{
					foreach (KeyValuePair<string, NameValueItem> item2 in allDynamicParamUserData)
					{
						if (allDynamicParam.Contains(item2.Key))
						{
							DynamicNameValueItemOfGroup dynamicNameValueItemOfGroup = new DynamicNameValueItemOfGroup
							{
								Name = item2.Key,
								CloneSource = allDynamicParamUserData[item2.Key]
							};
							dynamicNameValueItemOfGroup.SetParentNode(this);
							dynamicNameValueItemOfGroup.CloneSource.Name = item2.Key;
							dynamicNameValueItemOfGroup.CloneSource.DisplayName = item2.Key;
							dynamicNameValueItemOfGroup.CloneSource.SetParentNode(dynamicNameValueItemOfGroup);
							collection.Add(dynamicNameValueItemOfGroup);
						}
					}
				}
				groupCollection = new ObservableCollection<DynamicNameValueItemOfGroupCategory>();
				List<string> groupNames = GetGroupNames(Owner, "ParamGroupNamesList");
				List<int> groupIDs = GetGroupIDs(Owner, "ParamGroupIDsList");
				for (int i = 0; i < groupNames.Count; i++)
				{
					DynamicNameValueItemOfGroupCategory item = new DynamicNameValueItemOfGroupCategory
					{
						Parent = this,
						Name = groupNames[i],
						ID = groupIDs[i]
					};
					groupCollection.Add(item);
				}
				if (groupCollection.Count > 0)
				{
					groupCollection.First().IsSelected = true;
				}
				foreach (DynamicNameValueItemOfGroup item3 in collection)
				{
					int groupID = item3.GetGroupID();
					DynamicNameValueItemOfGroupCategory dynamicNameValueItemOfGroupCategory = groupCollection.FirstOrDefault((DynamicNameValueItemOfGroupCategory p) => p.ID == groupID);
					if (dynamicNameValueItemOfGroupCategory != null)
					{
						dynamicNameValueItemOfGroupCategory.collection.Add(item3);
						item3.Group = dynamicNameValueItemOfGroupCategory;
					}
				}
			}
			return collection;
		}
	}

	IList IChildren.Children => Collection;

	public ICommand ConfigCommand => _ConfigCommand ?? (_ConfigCommand = (ICommand)new DelegateCommand<DialogHandler>(ConfigCommandExecute));

	public ISevModule SelectedModule
	{
		get
		{
			if (selectedModule == null)
			{
				selectedModule = Owner;
			}
			return selectedModule;
		}
		set
		{
			if (selectedModule != value)
			{
				selectedModule = value;
			}
			OnPropertyChanged("SelectedModule");
		}
	}

	public ICommand SelectedCommand => (ICommand)(selectedCommand ?? (selectedCommand = new DelegateCommand<object>(SelectedCommandExecute)));

	public event UpdateDecorateDelegate UpdateDecorateEvent;

	internal static List<string> GetGroupNames(SevModuleSet sevModuleSet, string dataKey)
	{
		byte[] res = sevModuleSet.UserData[dataKey];
		return GetGroupInfos(res);
	}

	private static List<string> GetGroupInfos(byte[] res)
	{
		List<string> result = new List<string>();
		string text = null;
		if (res != null)
		{
			text = StringUtil.UTF8GetString(res);
			result = text.Split(';').ToList();
		}
		return result;
	}

	internal static List<int> GetGroupIDs(SevModuleSet sevModuleSet, string dataKey)
	{
		byte[] res = sevModuleSet.UserData[dataKey];
		List<string> groupInfos = GetGroupInfos(res);
		return groupInfos.Select((string p) => int.Parse(p)).ToList();
	}

	private Dictionary<string, NameValueItem> GetAllDynamicParamUserData(SevModuleSet sevModuleSet, List<string> tempDic)
	{
		try
		{
			Dictionary<string, NameValueItem> dictionary = new Dictionary<string, NameValueItem>();
			string key = SevModuleSet.IndexListName ?? "";
			List<int> list = ExternalCallHelper.BytesToStructs<int>(Owner.UserData[key]);
			string[] array = new string[tempDic.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[list[i]] = tempDic[i];
			}
			string[] array2 = array;
			foreach (string text in array2)
			{
				NameValueItem value = LoadNameValueItemByName(sevModuleSet, text);
				dictionary.Add(text, value);
			}
			return dictionary;
		}
		catch (Exception ex)
		{
			LogHelper.Error("GetAllDynamicParamUserData Error:" + ex.Message);
			SevMessageBox.Show(ex.Message, MessageButtons.NoButton, MessageIcons.Error);
			return null;
		}
	}

	internal static NameValueItem LoadNameValueItemByName(SevModuleSet sevModuleSet, string name)
	{
		string key = SevModuleSet.HeadValuePre + name;
		byte[] array = sevModuleSet.UserData[key];
		if (array != null)
		{
			string result = StringUtil.UTF8GetString(array);
			string[] pathInfo = RunParamConfigDecorate.GetPathInfo(name, sevModuleSet);
			string text = pathInfo[0];
			if (!((ISevSolution)SevSolution.Instance).IsModuleTypeLoaded(text))
			{
				SevModuleSet.LoadModuleDLL(text);
			}
			return BaseNode.LoadXml(result) as NameValueItem;
		}
		try
		{
			ServerSDKManager.serverSDKManager.mModuleManager.DeleteDynamicParam(sevModuleSet.ID, name);
		}
		catch (SevCoreException ex)
		{
			int errorCode = ex.errorCode;
			string message = "DeleteDynamicParam error: " + name + ", " + AppLocalizationService.GetLang("errCode:") + errorCode.ToString("X") + Environment.NewLine + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(errorCode);
			LogHelper.Error(message);
		}
		return null;
	}

	private void ConfigCommandExecute(DialogHandler method)
	{
		GroupRunParamConfigData groupRunParamConfigData = new GroupRunParamConfigData();
		groupRunParamConfigData.Owner = Owner;
		groupRunParamConfigData.Parent = this;
		groupRunParamConfigData.Collection = new ObservableCollection<RunParamConfigDecorate>();
		foreach (DynamicNameValueItemOfGroupCategory item3 in GroupCollection)
		{
			groupRunParamConfigData.Collection.Add(ParamConfigDataBase.GetRunParamConfigDecorateForGroup(item3));
		}
		List<DynamicNameValueItemOfGroup> list = new List<DynamicNameValueItemOfGroup>();
		foreach (DynamicNameValueItemOfGroup item in Collection)
		{
			RunParamConfigDecorate runParamConfigDecorate = groupRunParamConfigData.Collection.LastOrDefault((RunParamConfigDecorate p) => p.GroupName == item.Group);
			if (runParamConfigDecorate != null)
			{
				int index = groupRunParamConfigData.Collection.IndexOf(runParamConfigDecorate);
				groupRunParamConfigData.Collection.Insert(index, new RunParamConfigDecorate
				{
					DecorateSource = item,
					Owner = Owner
				});
			}
			else
			{
				list.Add(item);
			}
		}
		list.ForEach((DynamicNameValueItemOfGroup q) =>
		{
			groupRunParamConfigData.DeleteParam(new RunParamConfigDecorate
			{
				DecorateSource = q,
				Owner = Owner
			});
		});
		Ioc.Get<IUnRedoService>()?.SetForbidRecord(isForbid: true);
		method.Invoke(groupRunParamConfigData);
		Ioc.Get<IUnRedoService>()?.SetForbidRecord(isForbid: false);
		collection = null;
		groupCollection = null;
		OnPropertyChanged("Collection");
		OnPropertyChanged("GroupCollection");
		GetParamUnit();
		IEnumerable<DynamicNameValueItemOfGroupCategory> enumerable = groupRunParamConfigData.Collection.Select((RunParamConfigDecorate p) => p.GroupName).Distinct();
		foreach (DynamicNameValueItemOfGroupCategory item2 in enumerable)
		{
			DynamicNameValueItemOfGroupCategory dynamicNameValueItemOfGroupCategory = GroupCollection.FirstOrDefault((DynamicNameValueItemOfGroupCategory p) => p.ID == item2.ID);
			if (dynamicNameValueItemOfGroupCategory != null)
			{
				dynamicNameValueItemOfGroupCategory.IsExpanded = item2.IsExpanded;
			}
		}
	}

	public override int GetParamUnit()
	{
		foreach (DynamicNameValueItemOfGroup item in Collection)
		{
			if (item.IsRelationEnable)
			{
				try
				{
					item.CloneSource.GetParamUnit();
				}
				catch (Exception ex)
				{
					LogHelper.Error(item.CloneSource.DisplayNameA + " GetParamUnit error: " + ex.Message);
				}
			}
		}
		return 0;
	}

	private void SelectedCommandExecute(object param)
	{
		if (Owner == null)
		{
			return;
		}
		ISevModule firstParamRelationModule = Owner;
		IDecorate decorate = null;
		if (param is DynamicNameValueItemOfGroup dynamicNameValueItemOfGroup)
		{
			firstParamRelationModule = Owner.GetFirstParamRelationModule(dynamicNameValueItemOfGroup.NameA);
			if (dynamicNameValueItemOfGroup.CloneSource is IGroupRunParam param2)
			{
				decorate = param2.SupportDisplayForGroupData();
				if (decorate == null)
				{
					decorate = new CommonParamDecorate
					{
						DecorateSource = dynamicNameValueItemOfGroup.CloneSource
					};
				}
			}
		}
		else
		{
			decorate = new ModuleDecorate
			{
				DecorateSource = this
			};
		}
		SelectedModule = firstParamRelationModule;
		OnUpdateDecorateEvent(decorate);
	}

	void IResetConfig.ResetModule()
	{
		if (selectedModule != Owner && selectedModule != null)
		{
			selectedModule = Owner;
		}
	}

	public void OnUpdateDecorateEvent(IDecorate decorate)
	{
		UpdateDecorateEvent?.Invoke(decorate);
	}

	public void ClearDecorateEvent()
	{
		UpdateDecorateEvent = null;
	}
}
