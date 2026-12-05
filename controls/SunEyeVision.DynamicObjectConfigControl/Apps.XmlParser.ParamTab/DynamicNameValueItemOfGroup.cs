// 来源：原厂 DynamicObjectConfigControl/Apps.XmlParser.ParamTab/DynamicNameValueItemOfGroup.cs:1-173
//   运行参数页的参数行：包装原参数节点（CloneSource），提供关联状态、所属分组、编辑窗口入口与组 ID 读写。
using System;
using System.Collections.Generic;
using System.Windows.Input;
using SunEyeVision.BaseData;
using SunEyeVision.AppInterface;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.DynamicObjectConfigControl;
using SunEyeVision.DynamicObjectConfigControl.XmlData;
using Mvvm.Commands;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.XmlParser.ParamTab;

public class DynamicNameValueItemOfGroup : NameValueItem, IDynamicItemOfGroup
{
	private DynamicNameValueItemOfGroupCategory _Group;

	private ICommand _OpenDialogCommand = null;

	public NameValueItem CloneSource { get; set; }

	public bool IsRelationEnable
	{
		get
		{
			try
			{
				SevModuleSet obj = ParamsSource as SevModuleSet;
				return ((obj != null) ? obj.GetFirstParamRelationModule(Name) : null) != null;
			}
			catch (SevCoreException sevException)
			{
				ShowMessage.ShowSevExceptionMessage(sevException);
			}
			return false;
		}
	}

	public override string DisplayNameA
	{
		get
		{
			return Name;
		}
		set
		{
		}
	}

	public override string DescriptionA
	{
		get
		{
			return CloneSource?.DescriptionA ?? "";
		}
		set
		{
			if (CloneSource != null && CloneSource.Description != value)
			{
				CloneSource.DescriptionA = value;
				OnPropertyChanged("DescriptionA");
			}
		}
	}

	public override string NameA
	{
		get
		{
			return Name;
		}
		set
		{
			if (Name != value)
			{
				Name = value;
				CloneSource.Name = value;
				OnPropertyChanged("NameA");
			}
		}
	}

	public DynamicNameValueItemOfGroupCategory Group
	{
		get
		{
			return _Group;
		}
		set
		{
			if (_Group != value)
			{
				_Group = value;
				OnPropertyChanged("Group");
			}
		}
	}

	public ICommand OpenDialogCommand => _OpenDialogCommand ?? (_OpenDialogCommand = (ICommand)new DelegateCommand<DialogHandler>(OpenDialogCommandExecute));

	private bool CheckName(string value)
	{
		return true;
	}

	protected void OpenDialogCommandExecute(DialogHandler method)
	{
		if (!(CloneSource is IGroupRunParam groupRunParam))
		{
			return;
		}
		IDecorate decorate = groupRunParam.SupportDisplayForGroupData();
		if (CloneSource is IGroupRunParamWithMultiParams groupRunParamWithMultiParams)
		{
			RunParamConfigDecorate runParamConfigDecorate = new RunParamConfigDecorate();
			runParamConfigDecorate.Owner = ParamsSource as SevModuleSet;
			runParamConfigDecorate.DecorateSource = this;
			RunParamConfigDecorate runParamConfigDecorate2 = runParamConfigDecorate;
			runParamConfigDecorate2.ClearRelationLeftFirst(out var isOnlyOne, out var relation);
			method.Invoke(decorate);
			if (!isOnlyOne)
			{
				object allData = groupRunParamWithMultiParams.GetAllData();
				runParamConfigDecorate2.DeleteFirstRelationConnectAfter(relation);
				groupRunParamWithMultiParams.Clear();
				groupRunParamWithMultiParams.SetAllData(allData);
				runParamConfigDecorate2.RecoverRelation(relation);
			}
		}
		else
		{
			method.Invoke(decorate);
		}
	}

	internal int GetGroupID()
	{
		string key = SevModuleSet.GroupIDPre + Name;
		byte[] array = (ParamsSource as SevModuleSet).UserData[key];
		return (array == null) ? (-1) : int.Parse(StringUtil.UTF8GetString((ParamsSource as SevModuleSet).UserData[key]));
	}

	internal void SetGroupID(int id)
	{
		string key = SevModuleSet.GroupIDPre + Name;
		(ParamsSource as SevModuleSet).UserData[key] = StringUtil.UTF8GetBytesPadZero(id.ToString());
	}

	public static void SyncGroupRunParamWithMultiParams(IGroupRunParamWithMultiParams multiParams, SevModuleSet sevModuleSet, DynamicNameValueItemOfGroup dynamicNameValueItemOfGroup)
	{
		RunParamConfigDecorate runParamConfigDecorate = new RunParamConfigDecorate
		{
			Owner = sevModuleSet,
			DecorateSource = dynamicNameValueItemOfGroup
		};
		List<Tuple<uint, string>> relationDic = runParamConfigDecorate.GetRelationDic();
		if (relationDic != null)
		{
			object allData = multiParams.GetAllData();
			runParamConfigDecorate.DeleteFirstRelationConnectAfter(relationDic);
			multiParams.Clear();
			multiParams.SetAllData(allData);
			runParamConfigDecorate.RecoverRelation(relationDic);
		}
	}
}
