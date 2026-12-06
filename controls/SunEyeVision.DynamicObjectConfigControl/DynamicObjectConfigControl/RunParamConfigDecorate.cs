// 来源：原厂 DynamicObjectConfigControl/DynamicObjectConfigControl/RunParamConfigDecorate.cs:1-524
//   运行参数的配置行/配置对象：改名（同步 SDK 与 UserData）、显示路径与唯一路径、
//   参数与来源模块的关联增删（SDK 关系表）、同步值、关联模块多选入口。
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using SunEyeVision.BaseData;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.DynamicObjectConfigControl.Common;
using SunEyeVision.DynamicObjectConfigControl.UI.Data;
using SunEyeVision.DynamicObjectConfigControl.XmlData;
using Mvvm.Commands;
using SunEyeVision.Data;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.DynamicObjectConfigControl;

public class RunParamConfigDecorate : NotifyPropertyChangedBase, IDecorate
{
	internal SevModuleSet Owner;

	private bool _IsForGroup;

	private string _TypeName;

	private DynamicNameValueItemOfGroupCategory _GroupName;

	private DynamicNameValueItemOfGroup _DecorateSource;

	private ICommand _RelationModulesConfigCommand = null;

	private ICommand _SyncCommand = null;

	private DelegateCommand<string> _TextChangedCommand = null;

	public bool IsForGroup
	{
		get
		{
			return _IsForGroup;
		}
		set
		{
			_IsForGroup = value;
		}
	}

	public string Name
	{
		get
		{
			return DecorateSource.Name;
		}
		set
		{
			if (!SevIODecorate.CommonNameCheck(value))
			{
				OnPropertyChanged("Name");
				return;
			}
			string text = null;
			text = ((!value.StartsWith("%")) ? AppLocalizationService.UnDoTranslate(value) : value);
			if (!(DecorateSource.Name != text))
			{
				return;
			}
			if (CheckName(text))
			{
				try
				{
					ServerSDKManager.serverSDKManager.mModuleManager.ModifyDynamicParam(Owner.ID, Name, text);
					ChangeUserDataName(Name, text);
					DecorateSource.NameA = text;
				}
				catch (SevCoreException sevException)
				{
					ShowMessage.ShowSevExceptionMessage(sevException);
					OnPropertyChanged("Name");
				}
			}
			OnPropertyChanged("Name");
		}
	}

	public string Path => GetPath(Name, Owner);

	public string UniquePath => GetUniquePath(Name, Owner);

	public string TypeName
	{
		get
		{
			if (_TypeName == null)
			{
				_TypeName = ParamTypeList.SelectableList.Where((GroupRunParamSelectableTypeItem p) => p.TypeList.Contains(DecorateSource.CloneSource.GetType().Name)).Last().Name;
			}
			return _TypeName;
		}
	}

	public DynamicNameValueItemOfGroupCategory GroupName
	{
		get
		{
			if (DecorateSource != null)
			{
				return DecorateSource.Group;
			}
			return _GroupName;
		}
		set
		{
			if (DecorateSource != null)
			{
				if (DecorateSource.Group != value)
				{
					DecorateSource.Group = value;
					OnPropertyChanged("GroupName");
				}
			}
			else if (_GroupName != value)
			{
				_GroupName = value;
				OnPropertyChanged("GroupName");
			}
		}
	}

	public Dictionary<SevModule, List<string>> RelationModules { get; } = new Dictionary<SevModule, List<string>>();

	public string RelationModulesStr
	{
		get
		{
			List<SevModule> list = new List<SevModule>();
			RelationModules.Clear();
			try
			{
				ImvsSdkDefine.IMVS_DYNAMIC_PARAM_RELATION_LIST? dynamicParamRelationByKey = ServerSDKManager.serverSDKManager.mModuleManager.GetDynamicParamRelationByKey(Owner.ID, Name);
				if (dynamicParamRelationByKey.HasValue)
				{
					ImvsSdkDefine.IMVS_DYNAMIC_PARAM_RELATION_LIST value = dynamicParamRelationByKey.Value;
					for (int i = 0; i < value.nNum; i++)
					{
						ImvsSdkDefine.IMVS_DYNAMIC_PARAM_RELATION iMVS_DYNAMIC_PARAM_RELATION = value.stRelationList[i];
						uint id = iMVS_DYNAMIC_PARAM_RELATION.nObjectID;
						string item = StringUtil.UTF8GetString(iMVS_DYNAMIC_PARAM_RELATION.strName);
						SevModule sevModule = Owner.Modules.FirstOrDefault((SevModule p) => p.ID == id);
						if (sevModule != null && !list.Contains(sevModule))
						{
							list.Add(sevModule);
						}
						if (RelationModules.TryGetValue(sevModule, out var value2))
						{
							value2.Add(item);
							continue;
						}
						RelationModules.Add(sevModule, new List<string> { item });
					}
				}
			}
			catch
			{
			}
			return string.Join(",", list);
		}
	}

	public DynamicNameValueItemOfGroup DecorateSource
	{
		get
		{
			return _DecorateSource;
		}
		set
		{
			if (value != _DecorateSource)
			{
				_DecorateSource = value;
			}
		}
	}

	object IDecorate.DecorateSource
	{
		get
		{
			return DecorateSource;
		}
		set
		{
			DecorateSource = value as DynamicNameValueItemOfGroup;
		}
	}

	public ICommand RelationModulesConfigCommand => _RelationModulesConfigCommand ?? (_RelationModulesConfigCommand = (ICommand)new DelegateCommand<DialogHandler>(RelationModulesConfigCommandExecute));

	public ICommand SyncCommand => _SyncCommand ?? (_SyncCommand = (ICommand)new DelegateCommand(SyncCommandExcute));

	public ICommand TextChangedCommand => (ICommand)(_TextChangedCommand ?? (_TextChangedCommand = new DelegateCommand<string>(TextChangedExecute)));

	public static string[] GetPathInfo(string name, SevModuleSet moduleSet)
	{
		string key = SevModuleSet.HeadPathPre + name;
		return StringUtil.UTF8GetString(moduleSet.UserData[key]).Split('.');
	}

	public static string GetPath(string name, SevModuleSet moduleSet)
	{
		string[] pathInfo = GetPathInfo(name, moduleSet);
		string text = pathInfo[0];
		string text2 = pathInfo[2];
		return text + "." + text2;
	}

	public static string GetUniquePath(string name, SevModuleSet moduleSet)
	{
		string[] pathInfo = GetPathInfo(name, moduleSet);
		string text = pathInfo[0];
		string text2 = pathInfo[2];
		string text3 = "";
		if (pathInfo.Length >= 4)
		{
			for (int num = pathInfo.Length - 1; num > 2; num--)
			{
				text3 += pathInfo[num];
				if (num != 3)
				{
					text3 += ".";
				}
			}
		}
		return text3 + text + "." + text2;
	}

	internal List<Tuple<uint, string>> GetRelationDic()
	{
		List<Tuple<uint, string>> list = null;
		ImvsSdkDefine.IMVS_DYNAMIC_PARAM_RELATION_LIST? dynamicParamRelationByKey = ServerSDKManager.serverSDKManager.mModuleManager.GetDynamicParamRelationByKey(Owner.ID, Name);
		if (dynamicParamRelationByKey.HasValue)
		{
			ImvsSdkDefine.IMVS_DYNAMIC_PARAM_RELATION_LIST value = dynamicParamRelationByKey.Value;
			if (value.nNum >= 1)
			{
				list = new List<Tuple<uint, string>>();
				for (int i = 0; i < value.nNum; i++)
				{
					ImvsSdkDefine.IMVS_DYNAMIC_PARAM_RELATION iMVS_DYNAMIC_PARAM_RELATION = value.stRelationList[i];
					uint nObjectID = iMVS_DYNAMIC_PARAM_RELATION.nObjectID;
					string item = StringUtil.UTF8GetString(iMVS_DYNAMIC_PARAM_RELATION.strName);
					list.Add(new Tuple<uint, string>(nObjectID, item));
				}
			}
		}
		return list;
	}

	internal void ClearRelationLeftFirst(out bool isOnlyOne, out List<Tuple<uint, string>> relation)
	{
		ImvsSdkDefine.IMVS_DYNAMIC_PARAM_RELATION_LIST? dynamicParamRelationByKey = ServerSDKManager.serverSDKManager.mModuleManager.GetDynamicParamRelationByKey(Owner.ID, Name);
		if (dynamicParamRelationByKey.HasValue)
		{
			ImvsSdkDefine.IMVS_DYNAMIC_PARAM_RELATION_LIST value = dynamicParamRelationByKey.Value;
			if (value.nNum <= 1)
			{
				isOnlyOne = true;
				relation = null;
				return;
			}
			isOnlyOne = false;
			relation = new List<Tuple<uint, string>>();
			for (int i = 0; i < value.nNum; i++)
			{
				ImvsSdkDefine.IMVS_DYNAMIC_PARAM_RELATION iMVS_DYNAMIC_PARAM_RELATION = value.stRelationList[i];
				uint nObjectID = iMVS_DYNAMIC_PARAM_RELATION.nObjectID;
				string text = StringUtil.UTF8GetString(iMVS_DYNAMIC_PARAM_RELATION.strName);
				relation.Add(new Tuple<uint, string>(nObjectID, text));
				if (i > 0)
				{
					ServerSDKManager.serverSDKManager.mModuleManager.DeleteDynamicParamRelation(Owner.ID, Name, nObjectID, text);
				}
			}
		}
		else
		{
			isOnlyOne = false;
			relation = null;
		}
	}

	internal void SetGroupID(int id)
	{
		DecorateSource.SetGroupID(id);
	}

	internal void DeleteFirstRelationConnectAfter(List<Tuple<uint, string>> dic)
	{
		bool flag = true;
		foreach (Tuple<uint, string> item in dic)
		{
			if (flag)
			{
				flag = false;
				ServerSDKManager.serverSDKManager.mModuleManager.DeleteDynamicParamRelation(Owner.ID, Name, item.Item1, item.Item2);
			}
			else
			{
				ServerSDKManager.serverSDKManager.mModuleManager.AddDynamicParamRelation(Owner.ID, Name, item.Item1, item.Item2);
			}
		}
	}

	internal void RecoverRelation(List<Tuple<uint, string>> dic)
	{
		bool flag = true;
		foreach (Tuple<uint, string> item in dic)
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				ServerSDKManager.serverSDKManager.mModuleManager.DeleteDynamicParamRelation(Owner.ID, Name, item.Item1, item.Item2);
			}
		}
		foreach (Tuple<uint, string> item2 in dic)
		{
			ServerSDKManager.serverSDKManager.mModuleManager.AddDynamicParamRelation(Owner.ID, Name, item2.Item1, item2.Item2);
		}
	}

	private bool CheckName(string newName)
	{
		if (DecorateSource.GetParentNode() is IRunParam runParam && runParam.Collections.Any((DynamicNameValueItemOfGroup p) => p.Name == newName))
		{
			SevMessageBox.Show("Lang_SetCnfg", "Lang_PmNameExited", MessageIcons.Error, isTranslate: true);
			return false;
		}
		return true;
	}

	private void RelationModulesConfigCommandExecute(DialogHandler method)
	{
		string key = SevModuleSet.HeadPathPre + Name;
		string[] array = StringUtil.UTF8GetString(Owner.UserData[key]).Split('.');
		string strModuleName = array[0];
		string text = array[1];
		ModulesPickData modulesPickData = new ModulesPickData();
		modulesPickData.Node = Owner;
		modulesPickData.StrModuleName = strModuleName;
		modulesPickData.ParamName = text;
		modulesPickData.ParamDisplayName = DecorateSource.CloneSource.DisplayName;
		modulesPickData.Init();
		ObservableCollection<object> observableCollection = ((modulesPickData.EnumEntrysA.Count == 0) ? null : (modulesPickData.EnumEntrysA[0] as Holder).EnumEntrysA);
		List<Holder> list = new List<Holder>();
		if (observableCollection != null)
		{
			foreach (Holder item in observableCollection.OfType<Holder>())
			{
				NameValueItem nameValueItem = item.HolderTarget as NameValueItem;
				SevModule sevModule = nameValueItem.ParamsSource as SevModule;
				if (!RelationModules.ContainsKey(sevModule))
				{
					continue;
				}
				if (sevModule is ISevModuleSet)
				{
					if (RelationModules[sevModule].Contains(nameValueItem.Name))
					{
						item.CheckEnabled = true;
						list.Add(item);
					}
				}
				else
				{
					item.CheckEnabled = true;
					list.Add(item);
				}
			}
		}
		if (method.Invoke(modulesPickData) != true)
		{
			return;
		}
		if (observableCollection != null)
		{
			foreach (Holder item2 in observableCollection.OfType<Holder>())
			{
				if (!item2.CheckEnabled.Value)
				{
					continue;
				}
				list.Remove(item2);
				NameValueItem nameValueItem2 = item2.HolderTarget as NameValueItem;
				SevModule sevModule2 = nameValueItem2.ParamsSource as SevModule;
				if (sevModule2 is ISevModuleSet)
				{
					if (!RelationModules.TryGetValue(sevModule2, out var value))
					{
						value = new List<string>();
						RelationModules.Add(sevModule2, value);
					}
					if (!value.Contains(nameValueItem2.Name))
					{
						value.Add(nameValueItem2.Name);
						ServerSDKManager.serverSDKManager.mModuleManager.AddDynamicParamRelation(Owner.ID, Name, sevModule2.ID, nameValueItem2.Name);
					}
				}
				else if (!RelationModules.ContainsKey(sevModule2))
				{
					RelationModules.Add(sevModule2, new List<string> { text });
					ServerSDKManager.serverSDKManager.mModuleManager.AddDynamicParamRelation(Owner.ID, Name, sevModule2.ID, nameValueItem2.Name);
				}
			}
			foreach (Holder item3 in list)
			{
				NameValueItem nameValueItem3 = item3.HolderTarget as NameValueItem;
				SevModule sevModule3 = nameValueItem3.ParamsSource as SevModule;
				if (sevModule3 is ISevModuleSet)
				{
					RelationModules[sevModule3].Remove(nameValueItem3.Name);
					if (RelationModules[sevModule3].Count == 0)
					{
						RelationModules.Remove(sevModule3);
					}
				}
				else
				{
					RelationModules.Remove(sevModule3);
				}
				ServerSDKManager.serverSDKManager.mModuleManager.DeleteDynamicParamRelation(Owner.ID, Name, sevModule3.ID, nameValueItem3.Name);
			}
		}
		OnPropertyChanged("RelationModulesStr");
	}

	private void SyncCommandExcute()
	{
		ImvsSdkDefine.IMVS_DYNAMIC_PARAM_RELATION_LIST? dynamicParamRelationByKey = ServerSDKManager.serverSDKManager.mModuleManager.GetDynamicParamRelationByKey(Owner.ID, Name);
		if (dynamicParamRelationByKey.HasValue && dynamicParamRelationByKey.Value.nNum <= 1)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_SyncCheck") ?? "");
			return;
		}
		try
		{
			if (DecorateSource.CloneSource is IGroupRunParamWithMultiParams multiParams)
			{
				DynamicNameValueItemOfGroup.SyncGroupRunParamWithMultiParams(multiParams, Owner, DecorateSource);
			}
			else
			{
				string value = DecorateSource.CloneSource.Value;
				DecorateSource.CloneSource.SetParamUnitDirect(value);
			}
		}
		catch (SevCoreException sevException)
		{
			ShowMessage.ShowSevExceptionMessage(sevException);
			return;
		}
		catch (Exception ex)
		{
			LogHelper.Error(ex.StackTrace.ToString());
			SevMessageBox.Show(ex.Message);
			return;
		}
		SevMessageBox.Show(AppLocalizationService.GetLang("Data_Sync") + ((AppLocalizationService.GetLangType() == "zh-cn") ? "" : " ") + AppLocalizationService.GetLang("成功"));
	}

	private void ChangeUserDataName(string oldName, string newName)
	{
		string key = SevModuleSet.HeadValuePre + newName;
		string key2 = SevModuleSet.HeadValuePre + oldName;
		Owner.UserData[key] = Owner.UserData[key2];
		Owner.UserData[key2] = null;
		string key3 = SevModuleSet.HeadPathPre + newName;
		string key4 = SevModuleSet.HeadPathPre + oldName;
		Owner.UserData[key3] = Owner.UserData[key4];
		Owner.UserData[key4] = null;
		string key5 = SevModuleSet.GroupIDPre + newName;
		string key6 = SevModuleSet.GroupIDPre + oldName;
		Owner.UserData[key5] = Owner.UserData[key6];
		Owner.UserData[key6] = null;
	}

	private void TextChangedExecute(string newName)
	{
		Name = newName;
	}

	public override string ToString()
	{
		if (_DecorateSource == null)
		{
			return null;
		}
		return Name;
	}
}
