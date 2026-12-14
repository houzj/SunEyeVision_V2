using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using SunEyeVision.Data;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.Xml;
using Mvvm.Commands;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.XmlParser.ParamTab;

public class DataFilterVmIODecorate : NotifyPropertyChangedBase, IDecorate, IButtonSelecter
{
	private SevIO _DecorateSource;

	private bool isDisplayForImage;

	private static Dictionary<string, ObjectTypeEnum> OutputDisplayDic = new Dictionary<string, ObjectTypeEnum>
	{
		{
			"IMAGE",
			ObjectTypeEnum.image
		},
		{
			"PIXELIMAGE",
			ObjectTypeEnum.pixelinfoimage
		},
		{
			"CIRCLE",
			ObjectTypeEnum.circle
		},
		{
			"POINT",
			ObjectTypeEnum.point
		},
		{
			"ROIBOX",
			ObjectTypeEnum.rect
		},
		{
			"Rect",
			ObjectTypeEnum.rect
		},
		{
			"LINE",
			ObjectTypeEnum.line
		},
		{
			"CONTOURPOINTS",
			ObjectTypeEnum.outlinepoint
		},
		{
			"ROIPOLYGON",
			ObjectTypeEnum.polygon
		},
		{
			"ROIANNULUS",
			ObjectTypeEnum.annularsector
		},
		{
			"ELLIPSE",
			ObjectTypeEnum.ellipse
		},
		{
			"pointset",
			ObjectTypeEnum.outlinepoint
		},
		{
			"STRING".ToLower(),
			ObjectTypeEnum.text
		}
	};

	private const string ConnectInfo = "ObjectConnectWithIOInfo_";

	private ButtonSelecter _FilterSelecter;

	private DelegateCommand<string> _TextChangedCommand = null;

	private DelegateCommand deeteIOCommand = null;

	private DelegateCommand displayChildrenCommand = null;

	public DataFilterBaseParam Owner { get; set; }

	public SevIO DecorateSource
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
			DecorateSource = value as SevIO;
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
			if (DecorateSource.Name != AppLocalizationService.UnDoTranslate(value))
			{
				if (CheckName(value))
				{
					DecorateSource.Name = value;
					_FilterSelecter = null;
					OnPropertyChanged("FilterSelecter");
				}
				OnPropertyChanged("Name");
			}
		}
	}

	public string ValueType
	{
		get
		{
			if (Enum.TryParse<CombinationIOTypeEnum>(DecorateSource.TypeName, out var result))
			{
				return DynamicIO.GetDefaultObjectName(result);
			}
			if (CheckAdditionExist.IsExistAddition && Enum.TryParse<CombinationIOTypeEnumEx>(DecorateSource.TypeName, out var result2))
			{
				return DynamicIO.GetDefaultObjectName(result2);
			}
			return DecorateSource.TypeName;
		}
	}

	public bool IsShowDisplayCheckBox => OutputDisplayDic.Keys.Contains(DecorateSource.TypeName);

	public bool IsDisplayForImage
	{
		get
		{
			// 本方降级：显示对象构造已移除（本模板 IsShowDisplayCheckBox 的 ContentControl 恒为 Collapsed）。
			return isDisplayForImage;
		}
		set
		{
			if (isDisplayForImage != value)
			{
				isDisplayForImage = value;
				if (value)
				{
					AddDisplayObject(DecorateSource);
				}
				else
				{
					RemoveDisplayObject(DecorateSource);
				}
				Owner.ChangedCommandExecute();
				OnPropertyChanged("IsDisplayForImage");
			}
		}
	}

	public bool IsShowChildButton => false;

	public ButtonSelecter FilterSelecter
	{
		get
		{
			if (_FilterSelecter == null)
			{
				_FilterSelecter = GetButtonSelecter(DecorateSource, Owner);
			}
			return _FilterSelecter;
		}
	}

	ButtonSelecter IButtonSelecter.Selecter => FilterSelecter;

	public ICommand TextChangedCommand => (ICommand)(_TextChangedCommand ?? (_TextChangedCommand = new DelegateCommand<string>((Action<string>)TextChangedExecute)));

	public ICommand DeleteCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			DelegateCommand val = deeteIOCommand;
			if (val == null)
			{
				DelegateCommand val2 = new DelegateCommand((Action)DeleteIOCommandExecute);
				DelegateCommand val3 = val2;
				deeteIOCommand = val2;
				val = val3;
			}
			return (ICommand)val;
		}
	}

	public object LeafIOs => from p in _DecorateSource.GetAllLeafIO()
		select p.Name;

	public ICommand DisplayChildrenCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			DelegateCommand val = displayChildrenCommand;
			if (val == null)
			{
				DelegateCommand val2 = new DelegateCommand((Action)DisplayChildrenCommandExecute);
				DelegateCommand val3 = val2;
				displayChildrenCommand = val2;
				val = val3;
			}
			return (ICommand)val;
		}
	}

	private bool CheckName(string newName)
	{
		if (!CommonNameCheck(newName))
		{
			return false;
		}
		if (Owner.Owner.Inputs.Any((SevIO p) => p.Name == AppLocalizationService.UnDoTranslate(newName)) || Owner.Owner.Outputs.Any((SevIO p) => p.Name == AppLocalizationService.UnDoTranslate(newName)))
		{
			SevMessageBox.Show("Lang_SetCnfg", "Lang_PmNameExited", MessageIcons.Error, isTranslate: true);
			return false;
		}
		return true;
	}

	public static bool CommonNameCheck(string newName)
	{
		if (string.IsNullOrWhiteSpace(newName))
		{
			SevMessageBox.Show("Lang_SetCnfg", "Lang_PmNameEmpty", MessageIcons.Error, isTranslate: true);
			return false;
		}
		if (newName.Count() > 32)
		{
			SevMessageBox.Show("Lang_SetCnfg", "Lang_PmNameLength", MessageIcons.Error, isTranslate: true);
			return false;
		}
		if (newName.Contains('?') || newName.Contains(';') || newName.Contains('.') || newName.Contains('/') || newName.Contains('\\') || newName.Contains('`') || newName.Contains('{') || newName.Contains('}') || newName.Contains('[') || newName.Contains(']') || newName.Contains('<') || newName.Contains('>') || newName.Contains('(') || newName.Contains(')'))
		{
			SevMessageBox.Show("Lang_SetCnfg", "Lang_Containsillegal", MessageIcons.Error, isTranslate: true);
			return false;
		}
		return true;
	}

	private void AddDisplayObject(SevIO decorateSource)
	{
		// 本方适配/降级：原厂 GROUP 显示对象构造依赖 DynamicObjectConfigControl.GroupDisplayParam /
		// SetInternalObjectToParentObjectOperation（该程序集反向引用 XmlParser，不能在此引用）。
		// 本模板 IsShowDisplayCheckBox 的 ContentControl 恒为 Visibility=Collapsed，用户不可见该勾选；
		// 仅保留 IsDisplayForImage 状态字段，不构造显示对象。
		if (!OutputDisplayDic.Keys.Contains(decorateSource.TypeName))
		{
			return;
		}
		isDisplayForImage = true;
	}

	private void SetObjectMapByIO(Object displayObj, SevIO io)
	{
		List<SevIO> allLeafIO = io.GetAllLeafIO();
		if (io.TypeName == "CIRCLE")
		{
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "CenterX").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("centerx")).Name;
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "CenterY").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("centery")).Name;
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "MajorRadius").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("radius")).Name;
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "MinorRadius").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("radius")).Name;
		}
		else if (io.TypeName == "POINT")
		{
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "CenterX").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("pointx")).Name;
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "CenterY").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("pointy")).Name;
		}
		else if (io.TypeName == "ROIBOX")
		{
			displayObj.okcolorA = "#0000ff";
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "CenterX").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("roicenterx")).Name;
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "CenterY").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("roicentery")).Name;
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "Width").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("roiwidth")).Name;
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "Height").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("roiheight")).Name;
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "Angle").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("roiangle")).Name;
		}
		else if (io.TypeName == "Rect")
		{
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "CenterX").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("BlobRectX")).Name;
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "CenterY").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("BlobRectY")).Name;
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "Width").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("BlobRectWidth")).Name;
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "Height").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("BlobRectHeight")).Name;
		}
		else if (io.TypeName == "LINE")
		{
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "StartLineX").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("LineStartPointX")).Name;
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "StartLineY").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("LineStartPointY")).Name;
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "EndLineX").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("LineEndPointX")).Name;
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "EndLineY").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("LineEndPointY")).Name;
		}
		else if (io.TypeName == "CONTOURPOINTS")
		{
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "OutLineInfo").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("ContourInfo")).Name;
		}
		else if (io.TypeName == "ROIPOLYGON")
		{
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "PointNum").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("BlindPolygonPointNum")).Name;
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "PointXArray").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("BlindPolygonPointsX")).Name;
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "PointYArray").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("BlindPolygonPointsY")).Name;
		}
		else if (io.TypeName == "ROIANNULUS")
		{
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "CenterX").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("DetectAnnulusCenterX")).Name;
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "CenterY").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("DetectAnnulusCenterY")).Name;
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "OuterRadius").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("DetectAnnulusOuterRadius")).Name;
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "InnerRadius").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("DetectAnnulusInnerRadius")).Name;
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "StartAngle").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("DetectAnnulusStartAngle")).Name;
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "AngleRange").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("DetectAnnulusAngleExtend")).Name;
		}
		else if (io.TypeName == "ELLIPSE")
		{
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "CenterX").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("CenterX")).Name;
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "CenterY").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("CenterY")).Name;
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "MajorRadius").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("MajorRadius")).Name;
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "MinorRadius").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("MinorRadius")).Name;
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "Angle").MappingA = allLeafIO.Single((SevIO p) => p.Name.Contains("Angle")).Name;
		}
		else if (io.TypeName == "pointset")
		{
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "OutLineInfo").MappingA = io.Name;
		}
		else if (io.TypeName == "STRING".ToLower())
		{
			displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "Content").MappingA = io.Name;
		}
		try
		{
			if (!(io.TypeName != "CONTOURPOINTS") || !(io.TypeName != "pointset") || io.RelateIO == null)
			{
				return;
			}
			SevIO vmIO = io.RelateIO.Root.Outputs.FirstOrDefault((SevIO x) => x.Name == "ModuStatus");
			SevIO vmIO2 = io.Root.Outputs.FirstOrDefault((SevIO x) => x.Name.Contains("ModuStatus"));
			if (vmIO2 == null || vmIO2.RelateIO.ModulePathName != vmIO.ModulePathName)
			{
				// 本方适配：显示对象构造已降级，此处仅沿用已有 ModuStatus IO（方法当前不可达）。
				SevIO vmIO3 = vmIO ?? vmIO2;
				displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "Status").MappingA = vmIO3?.Name;
			}
			else
			{
				displayObj.FeaturesB.Single((FeatureBase p) => p.Name == "Status").MappingA = vmIO2.Name;
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error("Add status io error: " + ex.Message);
		}
	}

	private void ConnectObjectWithIO(SevModule root, DynamicObject newObject, SevIO decorateSource)
	{
		newObject.RelateIO = decorateSource;
	}

	private void RemoveDisplayObject(SevIO decorateSource)
	{
		// 本方降级：未构造显示对象，无需移除。
		isDisplayForImage = false;
	}

	private void RemoveConnectObjectWithIO(SevModule root, SevIO decorateSource)
	{
		ParamRoot paramRoot = root["[Display]"] as ParamRoot;
		DynamicObject dynamicObject = paramRoot.GetDisplayList().OfType<DynamicObject>().Single((DynamicObject p) => p.RelateIO == decorateSource);
		dynamicObject.RemoveSelf();
	}

	public ButtonSelecter GetButtonSelecter(SevIO vmIO, object owner)
	{
		ButtonSelecter buttonSelecter = null;
		BaseNode baseNode = null;
		baseNode = ((!vmIO.IsLeafNode) ? GroupsRoot.GetInstance()["SubscriptionCombinationDataFilter"] : GroupsRoot.GetInstance()["SubscriptionFilterDataFilter"]);
		if (baseNode is GroupInfoItem)
		{
			GroupInfoItem groupInfoItem = (baseNode as GroupInfoItem).Clone<GroupInfoItem>();
			if (groupInfoItem != null && groupInfoItem.Items != null)
			{
				using IEnumerator<object> enumerator = groupInfoItem.Items.GetEnumerator();
				if (enumerator.MoveNext())
				{
					BaseNode baseNode2 = (BaseNode)enumerator.Current;
					buttonSelecter = baseNode2 as ButtonSelecter;
				}
			}
		}
		if (buttonSelecter != null)
		{
			buttonSelecter.SetParentNode(owner);
			buttonSelecter.DropOpenSetter.OperationParams = vmIO.TypeName;
			if (vmIO.IsLeafNode)
			{
				buttonSelecter.DropOpenSetter.OperationParams = vmIO.Name;
			}
			buttonSelecter.Triggers.OfType<Trigger>().First().Setters.OfType<Setter>().First().OperationParams = vmIO.Name;
			buttonSelecter.Initers.OfType<Setter>().First().OperationParams = vmIO.Name;
			buttonSelecter.InniterBusiness();
			buttonSelecter.OnCurValueChanged -= FilterSelecterParamValueChanged;
			buttonSelecter.OnCurValueChanged += FilterSelecterParamValueChanged;
			return buttonSelecter;
		}
		return null;
	}

	public void FilterSelecterParamValueChanged(object sender, EventArgs e)
	{
		DataFilterConfig dataFilterConfig = ((Owner.Owner.Params.Data as AlgorithmTabRoot).Tabs[1] as Tab).Collection[0] as DataFilterConfig;
		dataFilterConfig.SetParamUnitInput();
	}

	private void SetIoParams()
	{
		Owner.SetIoParams();
	}

	private void TextChangedExecute(string newName)
	{
		try
		{
			if (newName.Contains("%"))
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_UnSptChar") + "%");
			}
			else
			{
				if (!CommonNameCheck(newName))
				{
					return;
				}
				DataFilterConfig dataFilterConfig = ((Owner.Owner.Params.Data as AlgorithmTabRoot).Tabs[1] as Tab).Collection[0] as DataFilterConfig;
				foreach (DataFilterConditionGroupItem conditionGroup in dataFilterConfig.ConditionGroups)
				{
					foreach (DataFilterConditionItem conditionItem in conditionGroup.ConditionItems)
					{
						if (conditionItem?.FilterSelecter == null)
						{
							continue;
						}
						string curValue = conditionItem.FilterSelecter.CurValue;
						if (!string.IsNullOrEmpty(curValue) && curValue.Length >= 2)
						{
							curValue = curValue.Substring(0, curValue.Length - 2);
							if (DecorateSource != null && curValue == DecorateSource.ModulePathName)
							{
								conditionItem.FilterSelecter.CurValue = curValue.Split('.')[0] + "." + newName + "[]";
							}
						}
					}
				}
				Name = newName;
				SetIoParams();
				dataFilterConfig.SetParamUnitInput();
				dataFilterConfig.SetParamUnitCondition();
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error(ex.ToString());
		}
	}

	private void UpdateIOName()
	{
	}

	private void DeleteIOCommandExecute()
	{
		DeleteIO();
	}

	public void DeleteIO()
	{
		try
		{
			List<SevIO> allIO = DecorateSource.GetAllIO();
			DataFilterConfig dataFilterConfig = ((Owner.Owner.Params.Data as AlgorithmTabRoot).Tabs[1] as Tab).Collection[0] as DataFilterConfig;
			List<DataFilterConditionItem> list = new List<DataFilterConditionItem>();
			foreach (DataFilterConditionGroupItem conditionGroup in dataFilterConfig.ConditionGroups)
			{
				foreach (DataFilterConditionItem conditionItem in conditionGroup.ConditionItems)
				{
					if (conditionItem?.FilterSelecter != null)
					{
						string subStr = conditionItem.FilterSelecter.CurValue;
						if (subStr.Length > 2 && allIO.Where((SevIO c) => c.ModulePathName == subStr.Substring(0, subStr.Length - 2)).Count() > 0)
						{
							list.Add(conditionItem);
						}
					}
				}
			}
			foreach (DataFilterConditionItem item in list)
			{
				item.DeleteConditionItemCommandExe(item);
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error(ex.ToString());
		}
		try
		{
			DataFilterConfig dataFilterConfig2 = ((Owner.Owner.Params.Data as AlgorithmTabRoot).Tabs[1] as Tab).Collection[0] as DataFilterConfig;
			Owner.ItemsA.Remove(this);
			DecorateSource.RemoveSelf();
			dataFilterConfig2.SetParamUnitInput();
		}
		catch (Exception ex2)
		{
			LogHelper.Error(ex2.ToString());
		}
	}

	private void DisplayChildrenCommandExecute()
	{
		// 本方适配：原厂 ShowChildWin 属于 DynamicObjectConfigControl（引用方向不可反转），
		// 且本类 IsShowChildButton 恒为 false、界面不绑定该命令。这里用等价的只读叶子列表窗口保留命令行为。
		Window window = new Window
		{
			Title = AppLocalizationService.GetLang("LeafIOs"),
			Width = 360,
			Height = 420,
			Owner = System.Windows.Application.Current?.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive)
		};
		window.Content = new System.Windows.Controls.ListBox
		{
			ItemsSource = LeafIOs as System.Collections.IEnumerable
		};
		window.ShowDialog();
	}
}
