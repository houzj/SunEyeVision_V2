// 来源：原厂 DynamicObjectConfigControl/DynamicObjectConfigControl/DisplayObjectDecorate.cs:1-355
//   显示参数页的行装饰：改名（含外部信息搬迁）、按组显示对象过滤、累积显示开关、删除、形状属性配置。
//   与 VmIODecorate 同属「组/流程动态参数页」程序集。
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using SunEyeVision.ErrorCode;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.XmlParser;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.DynamicObjectConfigControl.UI;
using SunEyeVision.Data;
using Mvvm.Commands;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Controls.Interface;
// 原厂 Apps.XmlParser 与本方同名类型 Object/Boolean 与 System 同名，按原件写法显式指向 XmlParser 的实现。
using Object = SunEyeVision.XmlParser.Object;
using Boolean = SunEyeVision.XmlParser.ParamTab.Boolean;

namespace SunEyeVision.DynamicObjectConfigControl;

public class DisplayObjectDecorate : NotifyPropertyChangedBase, IButtonSelecter
{
	private DynamicObject _DecorateSource;

	protected ButtonSelecter _imageFilterSelecter;

	private GroupOutputParam groupOutputParam = null;

	private Boolean isAccumulatedDisplay;

	private DelegateCommand deeteIOCommand = null;

	private DelegateCommand<string> _TextChangedCommand = null;

	private DelegateCommand _ConfigShapeCommand = null;

	public GroupDisplayParam Owner { get; set; }

	public DynamicObject DecorateSource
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

	public string Name
	{
		get
		{
			return DecorateSource.NameA;
		}
		set
		{
			if (DecorateSource.NameA != AppLocalizationService.UnDoTranslate(value))
			{
				if (CheckName(value))
				{
					string nameA = DecorateSource.NameA;
					NameChanding(nameA, AppLocalizationService.UnDoTranslate(value));
					DecorateSource.NameA = value;
					NameChanded(nameA, AppLocalizationService.UnDoTranslate(value));
					_imageFilterSelecter = null;
					((NotifyPropertyChangedBase)this).OnPropertyChanged("ImageFilterSelecter");
				}
				((NotifyPropertyChangedBase)this).OnPropertyChanged("Name");
			}
		}
	}

	public bool IsDisplayForIO => DecorateSource.RelateIO != null;

	public string RelateIOPre => "(" + AppLocalizationService.GetLang(DecorateSource.RelateIO.Root.Inputs.Contains(DecorateSource.RelateIO) ? "输入" : "Output") + ")";

	public object RelateIO => DecorateSource.RelateIO;

	public string ValueType
	{
		get
		{
			if (DecorateSource.TypeA.Equals("outlinepoint"))
			{
				return "pointset";
			}
			if (DecorateSource.TypeA.Equals("annularsector"))
			{
				return "annulus";
			}
			return DecorateSource.TypeA;
		}
	}

	public virtual ButtonSelecter ImageFilterSelecter
	{
		get
		{
			if (_imageFilterSelecter == null)
			{
				_imageFilterSelecter = DecorateSource.GetButtonSelecterFromGroup(Owner);
				if (_imageFilterSelecter != null && IsShowAccumulatedDisplay)
				{
					_imageFilterSelecter.OnCurValueChanged += ParamValueChanged;
				}
			}
			return _imageFilterSelecter;
		}
	}

	ButtonSelecter IButtonSelecter.Selecter => ImageFilterSelecter;

	internal GroupOutputParam GroupOutputParam
	{
		get
		{
			if (groupOutputParam == null)
			{
				groupOutputParam = (Owner.GetTopBaseNode() as AlgorithmTabRoot).FindBaseNodeByName("GroupOutputParam") as GroupOutputParam;
			}
			return groupOutputParam;
		}
	}

	public Boolean IsAccumulatedDisplay
	{
		get
		{
			if (isAccumulatedDisplay == null)
			{
				isAccumulatedDisplay = new Boolean
				{
					DisplayName = AppLocalizationService.GetLang("Lang_AccumulatedDisplay"),
					Description = AppLocalizationService.GetLang("Lang_AccumulatedDisplay"),
					AccessMode = "O",
					DefaultValue = false
				};
				if (GroupOutputParam != null && GroupOutputParam.IOModes != null)
				{
					foreach (FeatureBase item in DecorateSource.FeaturesB)
					{
						if (item.sevIOs.Count > 0)
						{
							string name = item.sevIOs.First().Name;
							if (groupOutputParam.IOModes.Keys.Contains(name))
							{
								isAccumulatedDisplay.CurValue = groupOutputParam.IOModes[name] == 0;
								break;
							}
						}
					}
				}
				else
				{
					isAccumulatedDisplay.CurValue = false;
				}
				isAccumulatedDisplay.OnCurValueChanged += ParamValueChanged;
			}
			return isAccumulatedDisplay;
		}
	}

	public bool IsShowAccumulatedDisplay => (Owner.Owner is ISevGroup && !ValueType.Equals("image") && !ValueType.Equals("pixelinfoimage")) ? true : false;

	public ICommand DeleteCommand
	{
		get
		{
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

	public ICommand TextChangedCommand => (ICommand)(_TextChangedCommand ?? (_TextChangedCommand = new DelegateCommand<string>((Action<string>)TextChangedExecute)));

	public ICommand ConfigShapeCommand
	{
		get
		{
			DelegateCommand val = _ConfigShapeCommand;
			if (val == null)
			{
				DelegateCommand val2 = new DelegateCommand((Action)ConfigShapeCommandExecute);
				DelegateCommand val3 = val2;
				_ConfigShapeCommand = val2;
				val = val3;
			}
			return (ICommand)val;
		}
	}

	public string NoSignName
	{
		get
		{
			string name = Name;
			if (name != null && name.Contains('%'))
			{
				return Name.Substring(1, Name.Length - 2);
			}
			return Name;
		}
	}

	protected virtual void NameChanding(string oldVal, string newVal)
	{
	}

	protected virtual void NameChanded(string oldVal, string newVal)
	{
	}

	private bool CheckName(string newName)
	{
		if (!SevIODecorate.CommonNameCheck(newName))
		{
			return false;
		}
		IEnumerable<string> source = from p in (Owner.Owner["[Display]"] as ParamRoot).GetDisplayList().OfType<Object>()
			select p.NameA;
		if (source.Any((string p) => p == AppLocalizationService.UnDoTranslate(newName)))
		{
			SevMessageBox.Show("Lang_SetCnfg", "Lang_PmNameExited", MessageIcons.Error, isTranslate: true);
			return false;
		}
		return true;
	}

	private void ParamValueChanged(object sender, EventArgs e)
	{
		ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO_LIST groupIOReportMode = new ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO_LIST
		{
			nGroupId = Owner.Owner.ID,
			stGroupIOMode = new ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO[1024]
		};
		uint num = 0u;
		foreach (FeatureBase item in DecorateSource.FeaturesB)
		{
			foreach (SevIO sevIO in item.sevIOs)
			{
				uint nMode = ((!IsAccumulatedDisplay.CurValueA) ? 1u : 0u);
				if (num < 1024)
				{
					ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO iMVS_GROUP_IO_REPORT_MODE_INFO = new ImvsSdkDefine.IMVS_GROUP_IO_REPORT_MODE_INFO
					{
						nMode = nMode,
						strParamName = StringUtil.UTF8GetFixLenBytes(sevIO.Name, 128)
					};
					groupIOReportMode.stGroupIOMode[num++] = iMVS_GROUP_IO_REPORT_MODE_INFO;
				}
			}
		}
		groupIOReportMode.nIONum = num;
		try
		{
			if (num != 0)
			{
				ServerSDKManager.serverSDKManager.mModuleManager.SetGroupIOReportMode(groupIOReportMode);
			}
		}
		catch (SevCoreException ex)
		{
			int errorCode = ex.errorCode;
			string text = AppLocalizationService.GetLang("errCode:") + errorCode.ToString("X") + Environment.NewLine + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(errorCode);
			LogHelper.Error(text);
			SevMessageBox.Show(text, MessageIcons.Error);
		}
	}

	protected virtual void DeleteIOCommandExecute()
	{
		Owner.DisplayItemsA.Remove(this);
		List<SevIO> allTopMappingIO = DecorateSource.GetAllTopMappingIO();
		foreach (SevIO item in allTopMappingIO)
		{
			item.RemoveSelf();
		}
		if (allTopMappingIO.Count > 0)
		{
			(Owner.Owner as ISevGroup)?.SetIoParams();
			(Owner.Owner as ISevProcedure)?.SetIoParams();
		}
		DecorateSource.RemoveSelf();
		AlgorithmTabRoot algorithmTabRoot = Owner.Owner?.Params.GetParamRoot();
		if (algorithmTabRoot != null)
		{
			algorithmTabRoot.SelectedSubscribeParam = null;
		}
	}

	private void TextChangedExecute(string newName)
	{
		Name = newName;
	}

	private void ConfigShapeCommandExecute()
	{
		ShapePropertyConfigRoot instance = ShapePropertyConfigRoot.GetInstance();
		Tab tab = instance.Items.OfType<Tab>().FirstOrDefault((Tab p) => p.Name == DecorateSource.TypeA) ?? instance.Items.OfType<Tab>().Single((Tab p) => p.Name == "default");
		Tab tab2 = tab.Clone<Tab>();
		tab2.SetParentNode(DecorateSource);
		tab2.InitCollection();
		tab2.OnXmlLoaded();
		tab2.DoIniter();
		SetTabItemProperty(tab2);
		ShapePropertyConfigWin shapePropertyConfigWin = new ShapePropertyConfigWin();
		shapePropertyConfigWin.DataContext = tab2;
		shapePropertyConfigWin.TargetObj = DecorateSource;
		shapePropertyConfigWin.Loaded += ShapePropertyConfigWin_Loaded;
		shapePropertyConfigWin.ShowDialog();
	}

	private void ShapePropertyConfigWin_Loaded(object sender, RoutedEventArgs e)
	{
		if (sender is ShapePropertyConfigWin shapePropertyConfigWin)
		{
			shapePropertyConfigWin.Loaded -= ShapePropertyConfigWin_Loaded;
			object obj = DecorateSource?.GetTopBaseNode();
			if (obj is ParamRoot)
			{
				obj = ((obj as ParamRoot).Owner as SevModule)?.Params?.GetParamRoot();
			}
			if (obj is AlgorithmTabRoot { IsSubscribeInWindow: not false } algorithmTabRoot)
			{
				algorithmTabRoot.IsSubscribeInWindow = false;
				algorithmTabRoot.IsSubscribeInWindow = true;
			}
		}
	}

	protected virtual void SetTabItemProperty(Tab cloneTab)
	{
	}
}
