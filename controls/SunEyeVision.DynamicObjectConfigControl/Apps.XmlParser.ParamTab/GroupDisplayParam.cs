// 来源：原厂 DynamicObjectConfigControl/Apps.XmlParser.ParamTab/GroupDisplayParam.cs:1-314
//   组/流程显示参数页：列出 Owner 的 [Display] 显示对象，按类型多选或按 ObjectTypeEnum 直加，
//   每个显示对象把颜色/线型/特征从 DisplayRoot 模板复制过来，并接通与源显示对象的映射。
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Windows.Input;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.XmlParser;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.DynamicObjectConfigControl;
using SunEyeVision.DynamicObjectConfigControl.Common;
using SunEyeVision.DynamicObjectConfigControl.UI.Data;
using Mvvm.Commands;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.Controls.Interface;
// 原厂显示对象类型名与 System.Object 同名，按原件写法显式指向 XmlParser 的实现。
using Object = SunEyeVision.XmlParser.Object;

namespace SunEyeVision.XmlParser.ParamTab;

public class GroupDisplayParam : CommonParam, IUpdateGroupItems
{
	private SevModule owner;

	private IList<object> targetObjects;

	private IList _DisplayItemsA;

	private object selectedType = obj;

	private static object obj = new object();

	protected IList _DisplayTypes;

	private DelegateCommand _AddCommand = null;

	public SevModule Owner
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

	public IList<object> TargetObjects
	{
		get
		{
			if (targetObjects == null)
			{
				targetObjects = (Owner["[Display]"] as ParamRoot).GetDisplayList();
			}
			return targetObjects;
		}
	}

	public IList DisplayItemsA
	{
		get
		{
			if (_DisplayItemsA == null && TargetObjects != null)
			{
				List<DisplayObjectDecorate> list = new List<DisplayObjectDecorate>(from p in TargetObjects.OfType<DynamicObject>()
					where p.TypeA != "datarecord"
					select CreatNewDecorate(p));
				_DisplayItemsA = new ObservableCollection<DisplayObjectDecorate>(list);
			}
			return _DisplayItemsA;
		}
	}

	public object SelectedType
	{
		get
		{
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

	public virtual IList DisplayTypes
	{
		get
		{
			if (_DisplayTypes == null)
			{
				object[] first = new object[1]
				{
					new Tuple<string, object>("多选", obj)
				};
				IEnumerable<Tuple<string, object>> second = from p in Enum.GetValues(typeof(ObjectTypeEnum)).OfType<ObjectTypeEnum>()
					select new Tuple<string, object>(GetDefaultObjectName(p), p);
				_DisplayTypes = first.Concat(second).ToList();
			}
			return _DisplayTypes;
		}
	}

	public bool IsShowAccumulatedDisplay => Owner is ISevGroup;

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

	public string CurrentParamName => "DynamicDisplayParam";

	public override IList CommonItems => DisplayItemsA;

	// 原厂 GroupDisplayParam.cs:136-140（集成报告缺失的方法）。
	public void UpdateDisplayItems()
	{
		_DisplayItemsA = null;
		OnPropertyChanged("DisplayItemsA");
	}

	protected static string GetDefaultObjectName(ObjectTypeEnum type)
	{
		Type type2 = type.GetType();
		return ((type2.GetField(type.ToString())?.GetCustomAttribute(typeof(DisplayAttribute)) is DisplayAttribute displayAttribute) ? displayAttribute.Name : null) ?? "Shape";
	}

	protected virtual void AddCommandCmdExecute()
	{
		if (SelectedType == obj)
		{
			DisplayPickData displayPickData = new DisplayPickData();
			displayPickData.Node = Owner;
			displayPickData.Init();
			Picker picker = new Picker
			{
				DataContext = displayPickData
			};
			picker.ShowDialog();
			if (picker.DialogResult != true)
			{
				return;
			}
			int num = Enumerable.Count(owner.Outputs.GetAllLeafIO());
			int newIoCount = 0;
			picker.CheckedLeafNodeList.OfType<Object>().ToList().ForEach((Object p) =>
			{
				newIoCount += p.GetAllTopMappingIO().Sum((SevIO m) => Enumerable.Count(m.GetAllLeafIO()));
			});
			if (num + newIoCount > 1024)
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("Io数量超出最大限制！"));
				LogHelper.Error(AppLocalizationService.GetLang("Io数量超出最大限制！") + " Existed output io count: " + num + ", add new io count: " + newIoCount);
				return;
			}
			{
				foreach (Object checkedLeafNode in picker.CheckedLeafNodeList)
				{
					DynamicObject dynamicObject = AddDynamicObject(Owner, (ObjectTypeEnum)Enum.Parse(typeof(ObjectTypeEnum), checkedLeafNode.Type), checkedLeafNode, picker.IsNeedIncludeModuleName);
					DisplayItemsA.Add(new DisplayObjectDecorate
					{
						DecorateSource = dynamicObject,
						Owner = this
					});
					SetInternalObjectToParentObjectOperation.SetRalationObject(dynamicObject, checkedLeafNode);
				}
				return;
			}
		}
		Object obj2 = DisplayRoot.GetInstance().Items.OfType<Object>().FirstOrDefault((Object p) => p.TypeA == Convert.ToString(selectedType));
		if (obj2 == null)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("操作不支持"));
			LogHelper.Error("Get display object failed, type: " + Convert.ToString(selectedType));
			return;
		}
		int num2 = Enumerable.Count(owner.Outputs.GetAllLeafIO());
		int count = obj2.FeaturesB.Count;
		if (num2 + count > 1024)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("Io数量超出最大限制！"));
			LogHelper.Error(AppLocalizationService.GetLang("Io数量超出最大限制！") + " Existed output io count: " + num2 + ", add new io count: " + count);
		}
		else
		{
			DynamicObject newObject = AddDynamicObject(Owner, (ObjectTypeEnum)selectedType);
			DisplayObjectDecorate displayObjectDecorate = CreatNewDecorate(newObject);
			DisplayItemsA.Add(displayObjectDecorate);
			AddExcutedAfter(displayObjectDecorate);
		}
	}

	protected virtual void AddExcutedAfter(DisplayObjectDecorate item)
	{
	}

	protected virtual DisplayObjectDecorate CreatNewDecorate(DynamicObject newObject)
	{
		return new DisplayObjectDecorate
		{
			DecorateSource = newObject,
			Owner = this
		};
	}

	public static DynamicObject AddDynamicObject(SevModule sevModule, ObjectTypeEnum type, Object relateObj = null, bool IsNeedIncludeModuleName = false)
	{
		ParamRoot paramRoot = sevModule["[Display]"] as ParamRoot;
		DynamicObject newObject = new DynamicObject();
		newObject.SetParentNode(paramRoot.CategorysA.First());
		string name = ((relateObj == null) ? AppLocalizationService.GetLang(GetDefaultObjectName(type)) : ((IsNeedIncludeModuleName ? ((relateObj.Owner as ISevModule).Name + "_") : "") + AppLocalizationService.GetLang(relateObj.Name)));
		GroupParam.FixName(ref name);
		newObject.Name = GetUniqueName(sevModule, name);
		newObject.TypeA = type.ToString();
		newObject.IsDisplayA = true;
		Object obj = DisplayRoot.GetInstance().Items.OfType<Object>().FirstOrDefault((Object p) => p.TypeA == newObject.TypeA);
		newObject.Features = new ObservableCollection<FeatureBase>();
		newObject.okcolorA = obj.okcolor;
		newObject.ngcolorA = obj.ngcolor;
		newObject.hotcolor = obj.hotcolor;
		newObject.opacityA = obj.opacity;
		newObject.linetype = obj.linetype;
		newObject.linewidth = obj.linewidth;
		foreach (FeatureBase item in obj.FeaturesB)
		{
			newObject.Features.Add(item.Clone<Feature>());
			newObject.Features.Last().SetParentNode(newObject);
		}
		paramRoot.GetDisplayList().Add(newObject);
		return newObject;
	}

	public static DynamicObject AddDynamicObject(SevIO sevIO, ObjectTypeEnum type)
	{
		if (sevIO == null || sevIO.Root == null)
		{
			return null;
		}
		SevModule root = sevIO.Root;
		ParamRoot paramRoot = root["[Display]"] as ParamRoot;
		DynamicObject newObject = new DynamicObject();
		newObject.SetParentNode(paramRoot.CategorysA.First());
		string name = AppLocalizationService.GetLang(GetDefaultObjectName(type));
		GroupParam.FixName(ref name);
		newObject.Name = GetUniqueName(root, name);
		newObject.TypeA = type.ToString();
		newObject.IsDisplayA = true;
		Object obj = DisplayRoot.GetInstance().Items.OfType<Object>().FirstOrDefault((Object p) => p.TypeA == newObject.TypeA);
		newObject.Features = new ObservableCollection<FeatureBase>();
		newObject.okcolorA = obj.okcolor;
		newObject.ngcolorA = obj.ngcolor;
		newObject.hotcolor = obj.hotcolor;
		newObject.opacityA = obj.opacity;
		newObject.linetype = obj.linetype;
		newObject.linewidth = obj.linewidth;
		foreach (FeatureBase item in obj.FeaturesB)
		{
			newObject.Features.Add(item.Clone<Feature>());
			newObject.Features.Last().SetParentNode(newObject);
		}
		DynamicObjectManager.SetObjectMapByIO(newObject, sevIO);
		newObject.InitSevIOs();
		paramRoot.GetDisplayList().Add(newObject);
		return newObject;
	}

	private static string GetUniqueName(SevModule sevModule, string startName)
	{
		IEnumerable<string> source = from p in (sevModule["[Display]"] as ParamRoot).GetDisplayList().OfType<Object>()
			select p.NameA;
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

	void IUpdateGroupItems.SetItemsNull()
	{
		_DisplayItemsA = null;
		targetObjects = null;
	}
}
