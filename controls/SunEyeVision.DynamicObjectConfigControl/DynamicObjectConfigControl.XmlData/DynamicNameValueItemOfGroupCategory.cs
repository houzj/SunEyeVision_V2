// 来源：原厂 DynamicObjectConfigControl/DynamicObjectConfigControl.XmlData/DynamicNameValueItemOfGroupCategory.cs:1-165
//   运行参数页的分组节点：名称/选中/展开/顺序，分组名变更同步写回 UserData 的分组清单。
//   未迁分支：原厂 SelectCommandExecute 里对 GlobalParamConfigItem（全局变量参数页）的判断——
//   该类依赖 IGlobalData（全局变量模块参数链），本方尚未具备基础，见主证据文档「P2 边界」。
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.DynamicObjectConfigControl;
using Mvvm.Commands;
using SunEyeVision.Data;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Controls;

namespace SunEyeVision.DynamicObjectConfigControl.XmlData;

public class DynamicNameValueItemOfGroupCategory : NotifyPropertyChangedBase
{
	public IRunParam Parent;

	public List<DynamicNameValueItemOfGroup> collection = new List<DynamicNameValueItemOfGroup>();

	private string _Name;

	private bool isSelected;

	private bool isExpanded;

	private ICommand _SelectCommand = null;

	private DelegateCommand<string> _TextChangedCommand = null;

	internal int ID;

	public List<DynamicNameValueItemOfGroup> Collection => collection;

	public string Name
	{
		get
		{
			return _Name;
		}
		set
		{
			if (_Name != value)
			{
				if (CheckName(value))
				{
					_Name = value;
				}
				OnPropertyChanged("Name");
			}
		}
	}

	public bool IsSelected
	{
		get
		{
			return isSelected;
		}
		set
		{
			if (isSelected != value)
			{
				isSelected = value;
				OnPropertyChanged("IsSelected");
			}
		}
	}

	public bool IsExpanded
	{
		get
		{
			return isExpanded;
		}
		set
		{
			if (isExpanded != value)
			{
				isExpanded = value;
				OnPropertyChanged("IsExpanded");
			}
		}
	}

	public ICommand SelectCommand => _SelectCommand ?? (_SelectCommand = (ICommand)new DelegateCommand(SelectCommandExecute));

	public ICommand TextChangedCommand => (ICommand)(_TextChangedCommand ?? (_TextChangedCommand = new DelegateCommand<string>(TextChangedExecute)));

	internal void SelectCommandExecute()
	{
		if (!IsSelected)
		{
			foreach (DynamicNameValueItemOfGroupCategory item in Parent.GroupCollection)
			{
				item.IsSelected = false;
			}
			IsSelected = true;
		}
	}

	private void TextChangedExecute(string newName)
	{
		string name = _Name;
		Name = newName;
		if (name != Name)
		{
			List<string> groupNames = GroupRunParam.GetGroupNames(Parent.Owner, Parent.GroupNamesKey);
			int index = groupNames.IndexOf(name);
			groupNames[index] = _Name;
			ChangeGroupNamesToSDK(Parent.Owner, groupNames);
		}
	}

	private void ChangeGroupNamesToSDK(SevModuleSet sevModuleSet, List<string> groupNames)
	{
		if (groupNames == null)
		{
			sevModuleSet.UserData[Parent.GroupNamesKey] = null;
			return;
		}
		string text = string.Join(";", groupNames);
		sevModuleSet.UserData[Parent.GroupNamesKey] = (string.IsNullOrEmpty(text) ? null : StringUtil.UTF8GetBytesPadZero(text));
	}

	private bool CheckName(string newName)
	{
		if (!SevIODecorate.CommonNameCheck(newName))
		{
			return false;
		}
		if (Parent.GroupCollection.Any((DynamicNameValueItemOfGroupCategory p) => p != this && p.Name == newName))
		{
			SevMessageBox.Show("Lang_SetCnfg", "Lang_PmNameExited", MessageIcons.Error, isTranslate: true);
			return false;
		}
		return true;
	}

	public override string ToString()
	{
		return Name;
	}
}
