// 来源：原厂 DynamicObjectConfigControl/Apps.XmlParser.ParamTab/GroupParam.cs:1-414
//   组/流程动态参数页基类：按 Owner 的输入或输出集合列出动态 IO，支持按类型直加与多选添加，
//   增删改名后回调组/流程刷新 IO 参数，并通过 ChangedCommandSetter 触发模块自身的变更命令。
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.XmlParser;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.DynamicObjectConfigControl;
using SunEyeVision.DynamicObjectConfigControl.UI.Data;
using Mvvm.Commands;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.XmlParser.ParamTab;

public class GroupParam : CommonParam, IChildren, IUpdateGroupItems
{
	private SevModuleSet owner;

	private object selectedType;

	private static object obj = new object();

	protected IList _InputOutputTypes;

	private IList _ItemsA;

	private DelegateCommand _AddCommand = null;

	public Setter ChangedCommandSetter;

	internal SevModuleSet Owner
	{
		get
		{
			if (owner == null)
			{
				owner = (GetTopBaseNode() as AlgorithmTabRoot).Owner as SevModuleSet;
			}
			return owner;
		}
	}

	public virtual SevIOCollection TargetSevIOs => null;

	public virtual string DefaultStartName => null;

	public virtual object SelectedType
	{
		get
		{
			if (selectedType == null)
			{
				selectedType = (InputOutputTypes[0] as Tuple<string, object>).Item2;
			}
			return selectedType;
		}
		set
		{
			if (selectedType != value)
			{
				selectedType = value;
				OnPropertyChanged("SelectedType");
			}
		}
	}

	public virtual IList InputOutputTypes
	{
		get
		{
			if (_InputOutputTypes == null)
			{
				object[] first = new object[1]
				{
					new Tuple<string, object>("多选", obj)
				};
				IEnumerable<Tuple<string, object>> first2 = from p in Enum.GetValues(typeof(LeafIOTypeEnum)).OfType<LeafIOTypeEnum>()
					where p.ToString() != "image" && p.ToString() != "DOUBLE"
					select new Tuple<string, object>("%" + p.ToString().ToLower() + "%", p);
				IEnumerable<Tuple<string, object>> enumerable = from p in (from x in Enum.GetValues(typeof(CombinationIOTypeEnum)).OfType<CombinationIOTypeEnum>()
						where x.ToString() != "CIRCLE"
						select x).Except(new List<CombinationIOTypeEnum> { CombinationIOTypeEnum.ANNULUS })
					select new Tuple<string, object>("%" + DynamicIO.GetDefaultObjectName(p) + "%", p);
				if (CheckAdditionExist.IsExistAddition)
				{
					IEnumerable<Tuple<string, object>> second = from p in Enum.GetValues(typeof(CombinationIOTypeEnumEx)).OfType<CombinationIOTypeEnumEx>()
						where p.ToString() != "CIRCLE"
						select new Tuple<string, object>("%" + DynamicIO.GetDefaultObjectName(p) + "%", p);
					_InputOutputTypes = first.Concat(first2.Concat(enumerable.Concat(second))).ToList();
				}
				else
				{
					_InputOutputTypes = first.Concat(first2.Concat(enumerable)).ToList();
				}
			}
			return _InputOutputTypes;
		}
	}

	public IList ItemsA
	{
		get
		{
			if (_ItemsA == null)
			{
				_ItemsA = new ObservableCollection<SevIODecorate>(from p in TargetSevIOs.OfType<DynamicSevIO>()
					where p.Visible
					select new SevIODecorate
					{
						DecorateSource = p,
						Owner = this
					});
			}
			return _ItemsA;
		}
	}

	public bool IsShowAccumulatedOutput => (Owner is ISevGroup && CurrentParamName.Equals("DynamicOutputParam")) ? true : false;

	public ICommand AddCommand
	{
		get
		{
			DelegateCommand val = _AddCommand;
			if (val == null)
			{
				DelegateCommand val2 = new DelegateCommand((Action)AddCommandCmdExecute);
				DelegateCommand val3 = val2;
				_AddCommand = val2;
				val = val3;
			}
			return (ICommand)val;
		}
	}

	public Setter ChangedCommandSetterA
	{
		get
		{
			return ChangedCommandSetter;
		}
		set
		{
			ChangedCommandSetter = value;
			OnPropertyChanged("ChangedCommandSetterA");
		}
	}

	IList IChildren.Children => ItemsA;

	public override IList CommonItems => ItemsA;

	public virtual string CurrentParamName => null;

	private void AddCommandCmdExecute()
	{
		if (Owner == null)
		{
			return;
		}
		if (ItemsA.Count >= 1024)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("最多添加") + " :" + 1024, MessageButtons.Normal, MessageIcons.Warning);
			return;
		}
		if (SelectedType == obj)
		{
			IOPickData iOPickData = new IOPickData();
			iOPickData.TargetSevIOs = TargetSevIOs;
			iOPickData.Node = Owner;
			iOPickData.Init();
			Picker picker = new Picker
			{
				DataContext = iOPickData
			};
			picker.ShowDialog();
			if (picker.DialogResult == true)
			{
				int newIoCount = 0;
				picker.CheckedLeafNodeList.OfType<SevIO>().ToList().ForEach((SevIO p) =>
				{
					newIoCount += p.GetAllLeafIO().Count;
				});
				if (CurrentParamName.Equals("DynamicInputParam"))
				{
					int num = Enumerable.Count(owner.Inputs.GetAllLeafIO());
					if (num + newIoCount > 1024)
					{
						SevMessageBox.Show(AppLocalizationService.GetLang("Io数量超出最大限制！"));
						LogHelper.Error(AppLocalizationService.GetLang("Io数量超出最大限制！") + " Existed input io count: " + num + ", add new io count: " + newIoCount);
						return;
					}
				}
				else if (CurrentParamName.Equals("DynamicOutputParam"))
				{
					int num2 = Enumerable.Count(owner.Outputs.GetAllLeafIO());
					if (num2 + newIoCount > 1024)
					{
						SevMessageBox.Show(AppLocalizationService.GetLang("Io数量超出最大限制！"));
						LogHelper.Error(AppLocalizationService.GetLang("Io数量超出最大限制！") + " Existed output io count: " + num2 + ", add new io count: " + newIoCount);
						return;
					}
				}
				foreach (SevIO checkedLeafNode in picker.CheckedLeafNodeList)
				{
					SevIO source = null;
					if (checkedLeafNode.IsLeafNode)
					{
						source = AddLeafIO(checkedLeafNode.TypeName, Owner, TargetSevIOs, checkedLeafNode, picker.IsNeedIncludeModuleName);
					}
					else
					{
						source = AddCombinationIO(checkedLeafNode.TypeName, Owner, TargetSevIOs, checkedLeafNode, picker.IsNeedIncludeModuleName);
					}
					if (source != null)
					{
						source.RelateIO = checkedLeafNode;
						ItemsA.OfType<SevIODecorate>().FirstOrDefault((SevIODecorate p) => p.DecorateSource == source)?.FilterSelecter.InniterBusiness();
					}
					else
					{
						if (checkedLeafNode.IsLeafNode)
						{
							continue;
						}
						foreach (SevIO item in checkedLeafNode.GetAllLeafIO())
						{
							SevIO subSource = AddLeafIO(item.TypeName, Owner, TargetSevIOs, item, picker.IsNeedIncludeModuleName);
							subSource.RelateIO = item;
							ItemsA.OfType<SevIODecorate>().FirstOrDefault((SevIODecorate p) => p.DecorateSource == subSource)?.FilterSelecter.InniterBusiness();
						}
					}
				}
			}
		}
		else if (SelectedType is LeafIOTypeEnum leafIOTypeEnum)
		{
			AddLeafIO(leafIOTypeEnum.ToString().ToLower(), Owner, TargetSevIOs);
			if (Enumerable.Count(owner.Inputs.GetAllLeafIO()) > 1024 || Enumerable.Count(owner.Outputs.GetAllLeafIO()) > 1024)
			{
				TargetSevIOs.Last().RemoveSelf();
				ItemsA.RemoveAt(ItemsA.Count - 1);
				SevMessageBox.Show(AppLocalizationService.GetLang("Io数量超出最大限制！"));
				return;
			}
		}
		else if (SelectedType is CombinationIOTypeEnum || SelectedType is CombinationIOTypeEnumEx)
		{
			AddCombinationIO(SelectedType.ToString(), Owner, TargetSevIOs);
			if (Enumerable.Count(owner.Inputs.GetAllLeafIO()) > 1024 || Enumerable.Count(owner.Outputs.GetAllLeafIO()) > 1024)
			{
				TargetSevIOs.Last().RemoveSelf();
				ItemsA.RemoveAt(ItemsA.Count - 1);
				SevMessageBox.Show(AppLocalizationService.GetLang("Io数量超出最大限制！"));
				return;
			}
		}
		SetIoParams();
	}

	public void SetIoParams()
	{
		try
		{
			(Owner as ISevGroup)?.SetIoParams();
			(Owner as ISevProcedure)?.SetIoParams();
		}
		catch (SevCoreException sevException)
		{
			ShowMessage.ShowSevExceptionMessage(sevException);
		}
	}

	public static void FixName(ref string name)
	{
		if (name.Length > 32)
		{
			name = name.Substring(0, 32);
		}
	}

	private SevIO AddLeafIO(string typeName, object parent, IList parentList, SevIO relateIO = null, bool IsNeedIncludeModuleName = false, string suggestName = null)
	{
		string name = ((relateIO == null) ? (suggestName + DefaultStartName) : ((IsNeedIncludeModuleName ? (relateIO.Root.Name + "_") : "") + AppLocalizationService.GetLang(relateIO.Name)));
		FixName(ref name);
		DynamicSevIO dynamicSevIO = new DynamicSevIO
		{
			Name = GetUniqueName(name),
			Root = Owner,
			Parent = parent,
			TypeName = typeName
		};
		parentList.Add(dynamicSevIO);
		if (parent is ISevModuleSet)
		{
			ItemsA.Add(new SevIODecorate
			{
				DecorateSource = dynamicSevIO,
				Owner = this
			});
		}
		return dynamicSevIO;
	}

	private SevIO AddCombinationIO(string typeName, object parent, IList parentList, SevIO relateIO = null, bool IsNeedIncludeModuleName = false)
	{
		CombinRoot instance = CombinRoot.GetInstance();
		Combination combination = instance.Items.OfType<Combination>().FirstOrDefault((Combination p) => p.Style == typeName);
		if (combination == null)
		{
			return null;
		}
		SevIO res = AddIOFromCombination(combination, parent, parentList, relateIO, IsNeedIncludeModuleName);
		SevIODecorate sevIODecorate = ItemsA.OfType<SevIODecorate>().Single((SevIODecorate p) => p.DecorateSource == res);
		if (res.TypeName == "IMAGE" || res.TypeName == "PIXELIMAGE")
		{
			sevIODecorate.IsDisplayForImage = true;
		}
		return res;
	}

	private SevIO AddIOFromCombination(object obj, object parent, IList parentList, SevIO relateIO = null, bool IsNeedIncludeModuleName = false)
	{
		if (obj is Combination combination)
		{
			string name = ((relateIO == null) ? combination.Name : ((IsNeedIncludeModuleName ? (relateIO.Root.Name + "_") : "") + AppLocalizationService.GetLang(combination.Name)));
			FixName(ref name);
			DynamicSevIO dynamicSevIO = new DynamicSevIO
			{
				Name = GetUniqueName(name),
				Root = Owner,
				Parent = parent,
				TypeName = combination.Style
			};
			parentList.Add(dynamicSevIO);
			if (parent is SevModule)
			{
				ItemsA.Add(new SevIODecorate
				{
					DecorateSource = dynamicSevIO,
					Owner = this
				});
			}
			foreach (object filter2 in combination.Filters)
			{
				AddIOFromCombination(filter2, dynamicSevIO, dynamicSevIO.Childs);
			}
			return dynamicSevIO;
		}
		if (obj is Filter filter)
		{
			AddLeafIO(filter.ValueTypeA, parent, parentList, relateIO, IsNeedIncludeModuleName, filter.NameA);
		}
		return null;
	}

	private string GetUniqueName(string startName)
	{
		IEnumerable<string> source = from p in Owner.Inputs.GetAllIO().Concat(Owner.Outputs.GetAllIO())
			select p.Name;
		string text = startName;
		if (!source.Contains("%" + text + "%"))
		{
			return text;
		}
		int num = 0;
		while (true)
		{
			text = startName + num;
			if (!source.Contains("%" + text + "%"))
			{
				break;
			}
			num++;
		}
		return text;
	}

	internal void ChangedCommandExecute()
	{
		if (ChangedCommandSetter != null)
		{
			if (ChangedCommandSetter.Operation == null)
			{
				ChangedCommandSetter.CreatOperateInstance();
			}
			if (ChangedCommandSetter.Operation != null)
			{
				ChangedCommandSetter.Operate(null);
			}
		}
	}

	public override void XmlLoadedTask()
	{
		base.XmlLoadedTask();
		ChangedCommandSetter?.Init();
	}

	void IUpdateGroupItems.SetItemsNull()
	{
		_ItemsA = null;
	}
}
