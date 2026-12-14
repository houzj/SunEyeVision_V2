using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Input;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.UIHelper.Extern;
using Mvvm.Commands;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.XmlParser.ParamTab;

public class DataClassificationBaseParam : NameValueItem, IChildren, IUpdateGroupItems
{
	private SevModule owner;

	public SevModule _SelectedModule;

	private object selectedType;

	public string[] SingleCombinationIOTypeList = new string[7] { "ROIBOX", "POINT", "LINE", "Rect", "ROIPOLYGON", "ELLIPSE", "ROIANNULUS" };

	private static object obj = new object();

	protected IList _InputOutputTypes;

	private IList _ItemsA;

	private DelegateCommand _AddCommand = null;

	public Setter ChangedCommandSetter;

	internal SevModule Owner
	{
		get
		{
			if (owner == null)
			{
				owner = (GetTopBaseNode() as AlgorithmTabRoot).Owner as SevModule;
			}
			return owner;
		}
	}

	public SevModule SelectedModule
	{
		get
		{
			if (_SelectedModule == null)
			{
				byte[] array = Owner.UserData["SelectedModuleID"];
				if (array != null)
				{
					uint num = Convert.ToUInt32(Encoding.ASCII.GetString(array));
					foreach (object frontModule in Owner.FrontModules)
					{
						if (frontModule is SevModule vmModule && vmModule.ID == num)
						{
							_SelectedModule = vmModule;
						}
					}
				}
			}
			return _SelectedModule;
		}
		set
		{
			if (_SelectedModule != value)
			{
				if (value != null)
				{
					// 本方适配：SevModule 无原厂 SetPropertyValueByName；SelectedModuleID 用户数据保留即可。
					Owner.UserData["SelectedModuleID"] = Encoding.ASCII.GetBytes(value.ID.ToString());
				}
				_SelectedModule = value;
				OnPropertyChanged("SelectedModule");
			}
		}
	}

	public virtual SevIOCollection TargetVmIOs => null;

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
					where p.ToString() == "INT" || p.ToString() == "FLOAT"
					select new Tuple<string, object>("%" + p.ToString().ToLower() + "%", p);
				IEnumerable<Tuple<string, object>> second = from p in Enum.GetValues(typeof(CombinationIOTypeEnum)).OfType<CombinationIOTypeEnum>()
					where SingleCombinationIOTypeList.Contains(p.ToString())
					select new Tuple<string, object>("%" + DynamicIO.GetDefaultObjectName(p) + "%", p);
				_InputOutputTypes = first.Concat(first2.Concat(second)).ToList();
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
				if (TargetVmIOs == null)
				{
					return null;
				}
				// 本方适配：原厂筛 DynamicVmIO；本仓以 DataClassificationDynamicVmIO 作为等价桥接类型，
				// 避免把模块普通输入 IO 也当成数据分类行。
				_ItemsA = new ObservableCollection<VmIODecorate>(from p in TargetVmIOs.OfType<DynamicSevIO>()
					where p.Visible
					select new VmIODecorate
					{
						DecorateSource = p,
						Owner = this
					});
			}
			return _ItemsA;
		}
	}

	public ICommand AddCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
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

	public IList CommonItems => ItemsA;

	public virtual string CurrentParamName => null;

	public string GetDefaultStartName(bool isOutput)
	{
		if (isOutput)
		{
			return "out";
		}
		return "in";
	}

	public override void InniterBusiness()
	{
		base.InniterBusiness();
		foreach (IButtonSelecter item in CommonItems.OfType<IButtonSelecter>())
		{
			if (item?.Selecter == null)
			{
				break;
			}
			item.Selecter.InniterBusiness();
		}
	}

	private void AddCommandCmdExecute()
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected Obj, but got Unknown
		//IL_00bd: Expected Obj, but got Unknown
		if (Owner == null || TargetVmIOs == null)
		{
			return;
		}
		if (ItemsA.Count >= 10)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("最多添加") + " :" + 10, MessageButtons.Normal, MessageIcons.Warning);
			return;
		}
		if (SelectedType == obj)
		{
			// 原厂调用点：IOFilterPickData 作为 DataContext 传给 Picker，按 DialogResult 取勾选结果。
			// 本方适配：Picker / CheckBoxConfigTreeView 按原厂控件树照搬到解析层（XmlParser 不能反向引用 XmlUi）。
			IOFilterPickData iOFilterPickData = new IOFilterPickData();
			iOFilterPickData.TargetVmIOs = TargetVmIOs;
			iOFilterPickData.SelectedModule = SelectedModule;
			iOFilterPickData.Node = Owner;
			iOFilterPickData.Init();
			Picker val = new Picker();
			((FrameworkElement)val).DataContext = iOFilterPickData;
			Picker val2 = val;
			((BaseWindow)(object)val2).ShowDialog();
			if (val2.DialogResult ?? false)
			{
				int num = 0;
				num = val2.CheckedLeafNodeList.Count;
				if (CurrentParamName.Equals("DynamicInputParam"))
				{
					int count = ItemsA.Count;
					if (count + num > 10)
					{
						SevMessageBox.Show(AppLocalizationService.GetLang("最多添加") + " :" + 10, MessageButtons.Normal, MessageIcons.Warning);
						LogHelper.Error(string.Format("{0} Existed input io count: {1}, add new io count: {2}", AppLocalizationService.GetLang("Io数量超出最大限制！"), count.ToString(), num.ToString()));
						return;
					}
				}
				else if (CurrentParamName.Equals("DynamicOutputParam"))
				{
					int count2 = ItemsA.Count;
					if (count2 + num > 10)
					{
						SevMessageBox.Show(AppLocalizationService.GetLang("最多添加") + " :" + 10, MessageButtons.Normal, MessageIcons.Warning);
						LogHelper.Error(string.Format("{0} Existed output io count: {1}, add new io count: {2}", AppLocalizationService.GetLang("Io数量超出最大限制！"), count2.ToString(), num.ToString()));
						return;
					}
				}
				foreach (SevIO checkedLeafNode in val2.CheckedLeafNodeList)
				{
					bool flag = false;
					foreach (object inputOutputType in _InputOutputTypes)
					{
						string text = (inputOutputType as Tuple<string, object>).Item2.ToString();
						if (text.ToLower() == checkedLeafNode.TypeName.ToLower())
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						SevMessageBox.Show(string.Format("{0}:{1}", AppLocalizationService.GetLang("不支持当前类型"), checkedLeafNode.TypeName));
						continue;
					}
					SevIO source = null;
					if (checkedLeafNode.IsLeafNode)
					{
						source = AddLeafIO(checkedLeafNode.TypeName, Owner, TargetVmIOs, checkedLeafNode, val2.IsNeedIncludeModuleName);
					}
					else
					{
						source = AddCombinationIO(checkedLeafNode.TypeName, Owner, TargetVmIOs, checkedLeafNode, val2.IsNeedIncludeModuleName);
					}
					source.RelateIO = checkedLeafNode;
					ItemsA.OfType<VmIODecorate>().FirstOrDefault((VmIODecorate p) => p.DecorateSource == source)?.ClassificationSelecter.InniterBusiness();
				}
			}
		}
		else if (SelectedType is LeafIOTypeEnum leafIOTypeEnum)
		{
			AddLeafIO(leafIOTypeEnum.ToString().ToLower(), Owner, TargetVmIOs);
			if (Enumerable.Count(owner.Inputs.GetAllLeafIO()) > 1024 || Enumerable.Count(owner.Outputs.GetAllLeafIO()) > 1024)
			{
				TargetVmIOs.Last().RemoveSelf();
				ItemsA.RemoveAt(ItemsA.Count - 1);
				SevMessageBox.Show(AppLocalizationService.GetLang("最多添加") + " :" + 10, MessageButtons.Normal, MessageIcons.Warning);
				return;
			}
		}
		else if (SelectedType is CombinationIOTypeEnum combinationIOTypeEnum)
		{
			AddCombinationIO(combinationIOTypeEnum.ToString(), Owner, TargetVmIOs);
			if (Enumerable.Count(owner.Inputs.GetAllLeafIO()) > 1024 || Enumerable.Count(owner.Outputs.GetAllLeafIO()) > 1024)
			{
				TargetVmIOs.Last().RemoveSelf();
				ItemsA.RemoveAt(ItemsA.Count - 1);
				SevMessageBox.Show(AppLocalizationService.GetLang("最多添加") + " :" + 10, MessageButtons.Normal, MessageIcons.Warning);
				return;
			}
		}
		SetInputText();
	}

	public void SetInputText()
	{
		DataClassificationConfig dataClassificationConfig = ((Owner.Params.Data as AlgorithmTabRoot).Tabs[1] as Tab).Collection[0] as DataClassificationConfig;
		dataClassificationConfig.UpdateOuputIO();
		dataClassificationConfig.SetInputText();
	}

	public void SetIoParams()
	{
		try
		{
			(Owner as ISevGroup)?.SetIoParams();
			(Owner as ISevProcedure)?.SetIoParams();
		}
		catch (Exception ex)
		{
			// 本方适配：本仓 SevException 不实现 ISevException，ShowMessage 无对应重载。
			LogHelper.Error(ex.ToString());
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
		DataClassificationDynamicVmIO dataClassificationDynamicVmIO = new DataClassificationDynamicVmIO
		{
			Name = GetUniqueName(name),
			SelectedModule = SelectedModule,
			Root = Owner,
			IsResultShow = true,
			Parent = parent,
			TypeName = typeName
		};
		parentList.Add(dataClassificationDynamicVmIO);
		if (parent is ISevModule)
		{
			ItemsA.Add(new VmIODecorate
			{
				DecorateSource = dataClassificationDynamicVmIO,
				Owner = this
			});
		}
		return dataClassificationDynamicVmIO;
	}

	private SevIO AddCombinationIO(string typeName, object parent, IList parentList, SevIO relateIO = null, bool IsNeedIncludeModuleName = false)
	{
		CombinRoot instance = CombinRoot.GetInstance();
		Combination combination = instance.Items.OfType<Combination>().FirstOrDefault((Combination p) => p.Style == typeName);
		SevIO res = AddIOFromCombination(combination, parent, parentList, relateIO, IsNeedIncludeModuleName);
		if (res == null)
		{
			return null;
		}
		VmIODecorate vmIODecorate = ItemsA.OfType<VmIODecorate>().Single((VmIODecorate p) => p.DecorateSource == res);
		if (res.TypeName == "IMAGE" || res.TypeName == "PIXELIMAGE")
		{
			vmIODecorate.IsDisplayForImage = true;
		}
		return res;
	}

	private SevIO AddIOFromCombination(object obj, object parent, IList parentList, SevIO relateIO = null, bool IsNeedIncludeModuleName = false)
	{
		if (obj is Combination combination)
		{
			string name = ((relateIO == null) ? combination.Name : ((IsNeedIncludeModuleName ? (relateIO.Root.Name + "_") : "") + AppLocalizationService.GetLang(combination.Name)));
			FixName(ref name);
			// 本方适配：组合 IO 根节点也用桥接类型，保证 ItemsA 能识别为新行。
			DataClassificationDynamicVmIO dynamicVmIO = new DataClassificationDynamicVmIO
			{
				Name = GetUniqueName(name),
				Root = Owner,
				Parent = parent,
				IsResultShow = true,
				TypeName = combination.Style
			};
			parentList.Add(dynamicVmIO);
			if (parent is SevModule)
			{
				ItemsA.Add(new VmIODecorate
				{
					DecorateSource = dynamicVmIO,
					Owner = this
				});
			}
			foreach (object filter2 in combination.Filters)
			{
				AddIOFromCombination(filter2, dynamicVmIO, dynamicVmIO.Childs);
			}
			return dynamicVmIO;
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
