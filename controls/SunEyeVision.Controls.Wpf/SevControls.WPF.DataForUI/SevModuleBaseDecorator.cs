using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using SunEyeVision.ErrorCode;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.XmlParser;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.XmlUi;
using SunEyeVision.ExternalCall.Common;
using Mvvm.Commands;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Utility.SingleInstance;
using SunEyeVision.Controls.Data;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Controls.Wpf.Base;

namespace SunEyeVision.Controls.Wpf.DataForUI;

public class SevModuleBaseDecorator : DecoratorBase
{
	/// <summary>
	/// 模块类型、模块显示类型对
	/// </summary>
	private static Dictionary<string, ModuleDisplayType> displayTypeDic;

	private ObservableCollection<DecoratorBase> decorateChildren;

	private ModuleDisplayType? displayType;

	private DiagramItemSubDisplayEnum? _targetDisplayType;

	private Point position;

	private DelegateCommand<string> keyDownCommand = null;

	private DelegateCommand copyItemCommand = null;

	private DelegateCommand<IList> copyItemsCommand = null;

	private DelegateCommand<DiagramEventArgs> copyItemsByDropCommand = null;

	private DelegateCommand<DiagramEventArgs> pasteItemsCommand = null;

	private DelegateCommand deleteItemCommand = null;

	private DelegateCommand<ObjectEventArgs> connectCommand = null;

	private static Dictionary<uint, uint> HasCheckPath;

	private DelegateCommand _RenameWindowCommand = null;

	private DelegateCommand _RenameCommand = null;

	private bool _IsReName;

	private DelegateCommand skipToModuleCommand = null;

	private DelegateCommand<ISevModule> deleteConnectionCommand = null;

	public DecoratorBase ParentDecorator { get; set; }

	public ISevModule SevModule => DecorateSource as ISevModule;

	public bool IsActive => SevModule?.IsActive ?? false;

	/// <summary>
	/// 后续模块
	/// </summary>
	public IList DisLinkTo => SevModule?.NextModules;

	/// <summary>
	/// 子项
	/// </summary>
	public IList DecorateChildren
	{
		get
		{
			if (decorateChildren == null && DecorateSource is ISevModuleSet sevModuleSet)
			{
				decorateChildren = new ObservableCollection<DecoratorBase>();
				CollectionChangedEventManager.AddHandler(sevModuleSet.Children as INotifyCollectionChanged, OnCollectionChanged);
				List<ISevModuleSet> list = sevModuleSet.Children.OfType<ISevModuleSet>().ToList();
				list.ForEach((ISevModuleSet p) =>
				{
					AddChild(p);
				});
			}
			return decorateChildren;
		}
	}

	/// <summary>
	/// 模块显示方式
	/// </summary>
	public virtual ModuleDisplayType DisplayType
	{
		get
		{
			if (!displayType.HasValue && SevModule != null)
			{
				if (displayTypeDic.ContainsKey(SevModule.ModuleTypeName))
				{
					displayType = displayTypeDic[SevModule.ModuleTypeName];
				}
				else
				{
					string text = SevModule.ModuleDir + "\\ToolItemInfo.xml";
					if (File.Exists(text))
					{
						ToolBoxItemData toolBoxItemData = new ToolBoxItemData();
						toolBoxItemData.loadXml(text);
						string value = toolBoxItemData.DisplayType.Replace("ADORNER", "");
						ModuleDisplayType result;
						if (string.IsNullOrEmpty(value))
						{
							displayType = ModuleDisplayType.NORMAL;
						}
						else if (Enum.TryParse<ModuleDisplayType>(toolBoxItemData.DisplayType.Replace("ADORNER", ""), out result))
						{
							displayType = result;
						}
						else
						{
							displayType = ModuleDisplayType.NORMAL;
						}
					}
					else
					{
						displayType = ModuleDisplayType.NORMAL;
					}
					if (!displayTypeDic.ContainsKey(SevModule.ModuleTypeName))
					{
						displayTypeDic.Add(SevModule.ModuleTypeName, displayType ?? ModuleDisplayType.NORMAL);
					}
				}
			}
			return displayType ?? ModuleDisplayType.DEFAULT;
		}
		set
		{
			if (value != displayType)
			{
				displayType = value;
				OnPropertyChanged("DisplayType");
			}
		}
	}

	public DiagramItemSubDisplayEnum TargetDisplayType
	{
		get
		{
			if (!_targetDisplayType.HasValue)
			{
				switch (DisplayType)
				{
				case ModuleDisplayType.IMAGE:
				case ModuleDisplayType.IMAGEADORNER:
				{
					DiagramItemSubDisplayEnum? diagramItemSubDisplayEnum = (_targetDisplayType = DiagramItemSubDisplayEnum.IMAGE);
					return diagramItemSubDisplayEnum.Value;
				}
				case ModuleDisplayType.IFBRANCH:
				case ModuleDisplayType.IFBRANCHADORNER:
				{
					DiagramItemSubDisplayEnum? diagramItemSubDisplayEnum = (_targetDisplayType = DiagramItemSubDisplayEnum.IFBRANCH);
					return diagramItemSubDisplayEnum.Value;
				}
				case ModuleDisplayType.FUNCTION:
				case ModuleDisplayType.FUNCTIONADORNER:
				{
					DiagramItemSubDisplayEnum? diagramItemSubDisplayEnum = (_targetDisplayType = DiagramItemSubDisplayEnum.FUNCTION);
					return diagramItemSubDisplayEnum.Value;
				}
				case ModuleDisplayType.TIMER:
				case ModuleDisplayType.TIMERADORNER:
				{
					DiagramItemSubDisplayEnum? diagramItemSubDisplayEnum = (_targetDisplayType = DiagramItemSubDisplayEnum.TIMER);
					return diagramItemSubDisplayEnum.Value;
				}
				case ModuleDisplayType.SHELL:
				case ModuleDisplayType.SHELLADORNER:
				{
					DiagramItemSubDisplayEnum? diagramItemSubDisplayEnum = (_targetDisplayType = DiagramItemSubDisplayEnum.SHELL);
					return diagramItemSubDisplayEnum.Value;
				}
				case ModuleDisplayType.COMMUNCATION:
				case ModuleDisplayType.COMMUNCATIONADORNER:
				{
					DiagramItemSubDisplayEnum? diagramItemSubDisplayEnum = (_targetDisplayType = DiagramItemSubDisplayEnum.COMMUNCATION);
					return diagramItemSubDisplayEnum.Value;
				}
				default:
					return DiagramItemSubDisplayEnum.DEFAULT;
				}
			}
			return _targetDisplayType.Value;
		}
	}

	public bool IsShowImportGroup => true;

	public bool IsSingleProcedure
	{
		get
		{
			if (SevModule.Root == null)
			{
				return false;
			}
			return true;
		}
	}

	/// <summary>
	/// 用来记录模块的位置
	/// </summary>
	public Point Position
	{
		get
		{
			if (SevModule is IMVSGroup || SevModule is SevProcedure)
			{
				byte[] array = SevModule.UserData["Position"];
				if (array != null)
				{
					position = ExternalCallHelper.BytesToStruct<Point>(array, 0, array.Length);
					SevModule.Position = position;
				}
				return position;
			}
			if (SevModule.Position is Point result)
			{
				return result;
			}
			byte[] array2 = SevModule.UserData["Position"];
			if (array2 != null)
			{
				position = ExternalCallHelper.BytesToStruct<Point>(array2, 0, array2.Length);
				SevModule.Position = position;
			}
			return position;
		}
		set
		{
			if (value != position)
			{
				SevModule.Position = (position = value);
				SevModule.UserData["Position"] = ExternalCallHelper.StructToBytes(value);
				OnPropertyChanged("Position");
			}
		}
	}

	public bool? IsLoadFailed
	{
		get
		{
			bool? value = (SevModule == null) ? new bool?(false) : SevModule.IsLoadFailed;
			// 【节点状态诊断·临时】两进程下新建节点红条（StateFlag NG 色）定位：
			// 模板绑定链 RunState←IsRunOK、IsModuleFailed←IsLoadFailed；此处记录加载失败判定值。
			if (value != false && SevModule != null)
			{
				try
				{
					SunEyeVision.Log.LogHelper.Info(
						$"[节点状态诊断] 模块={SevModule.Name} id={SevModule.ID} IsLoadFailed={value} Forbidden={SevModule.IsForbidden}");
				}
				catch (Exception ex)
				{
					SunEyeVision.Log.LogHelper.Error("节点状态诊断失败:" + ex.Message);
				}
			}
			return value;
		}
		set
		{
			if (SevModule.IsLoadFailed != value)
			{
				SevModule.IsLoadFailed = value;
				OnPropertyChanged("IsLoadFailed");
			}
		}
	}

	/// <summary>
	/// 模块是否禁用
	/// </summary>
	public bool IsForbidden
	{
		get
		{
			return SevModule?.IsForbidden ?? false;
		}
		set
		{
			if (SevModule.IsForbidden != value)
			{
				try
				{
					string displayName = (value ? string.Format("{0}:{1}, {2}", AppLocalizationService.GetLang("Lang_Forbidden"), SevModule.Name, value) : string.Format("{0}:{1}, {2}", AppLocalizationService.GetLang("Lang_Enabled"), SevModule.Name, value));
					Ioc.Get<IUnRedoService>()?.Register(new ForbidSetUnRedoOperation(SetNewForbid, SetOldForbid, new UnRedo_ForbidData(SevModule.FullName, SevModule.IsForbidden, value)), displayName);
					SevModule.IsForbidden = value;
					OnPropertyChanged("IsForbidden");
				}
				catch
				{
				}
			}
		}
	}

	public ICommand KeyDownCommand => (ICommand)(keyDownCommand ?? (keyDownCommand = new DelegateCommand<string>((Action<string>)KeyDownCommandExecute)));

	public ICommand CopyItemCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			DelegateCommand val = copyItemCommand;
			if (val == null)
			{
				DelegateCommand val2 = new DelegateCommand((Action)CopyItemCommandExecute);
				DelegateCommand val3 = val2;
				copyItemCommand = val2;
				val = val3;
			}
			return (ICommand)val;
		}
	}

	public ICommand CopyItemsCommand => (ICommand)(copyItemsCommand ?? (copyItemsCommand = new DelegateCommand<IList>((Action<IList>)CopyItemsCommandExecute)));

	public ICommand CopyItemsByDropCommand => (ICommand)(copyItemsByDropCommand ?? (copyItemsByDropCommand = new DelegateCommand<DiagramEventArgs>((Action<DiagramEventArgs>)CopyItemsByDropCommandExecute)));

	public ICommand PasteItemsCommand => (ICommand)(pasteItemsCommand ?? (pasteItemsCommand = new DelegateCommand<DiagramEventArgs>((Action<DiagramEventArgs>)PasteItemsCommandExecute)));

	public ICommand DeleteItemCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			DelegateCommand val = deleteItemCommand;
			if (val == null)
			{
				DelegateCommand val2 = new DelegateCommand((Action)DeleteItemCommandExecute);
				DelegateCommand val3 = val2;
				deleteItemCommand = val2;
				val = val3;
			}
			return (ICommand)val;
		}
	}

	public ICommand ConnectCommand => (ICommand)(connectCommand ?? (connectCommand = new DelegateCommand<ObjectEventArgs>((Action<ObjectEventArgs>)ConnectCommandExecute)));

	public string Name
	{
		get
		{
			return SevModule.Name;
		}
		set
		{
			if (SevModule.Name != value)
			{
				try
				{
					if (value.Contains('?') || value.Contains(';') || value.Contains('.') || value.Contains("[") || value.Contains("]") || value.Contains("<") || value.Contains(">") || value.Contains("(") || value.Contains(")") || value.Contains("`"))
					{
						SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ModuleNameErrorInclude") + Environment.NewLine + "                             ? ; . [ ] < > ( ) `", MessageIcons.Error);
						return;
					}
					string displayName = AppLocalizationService.GetLang("Lang_ModuRename") + ":" + SevModule.Name + ", " + value;
					Ioc.Get<IUnRedoService>()?.Register(new ReNameUnRedoOperation(SetNewName, SetOldName, new UnRedo_NameData(SevModule.FullName, SevModule.Name, value)), displayName);
					UILogManager.logCreate("信息", AppLocalizationService.GetLang("Lang_ModuRename") + AppLocalizationService.GetPunctuation("：") + SevModule.Name + " " + AppLocalizationService.GetLang("修改为") + " " + value, ifLang: false);
					SevModule.Name = value;
				}
				catch (SevCoreException ex)
				{
					if (string.IsNullOrEmpty(value))
					{
						SevMessageBox.Show(AppLocalizationService.GetLang("Lang_NameEmpty"), MessageIcons.Error);
					}
					else
					{
						ShowMessage.ShowSevExceptionMessage(ex);
					}
					UILogManager.logCreate("错误", ErrorCodeInfo.GetErrorInfo(ex.errorCode), ifLang: false);
				}
				OnPropertyChanged("Name");
				SevModule.OnPropertyChanged("FullName");
			}
			else
			{
				Ioc.Get<IUnRedoService>()?.RemoveEmptyOperation();
			}
		}
	}

	public ICommand RenameWindowCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			DelegateCommand val = _RenameWindowCommand;
			if (val == null)
			{
				DelegateCommand val2 = new DelegateCommand((Action)RenameWindowCommandExe);
				DelegateCommand val3 = val2;
				_RenameWindowCommand = val2;
				val = val3;
			}
			return (ICommand)val;
		}
	}

	public ICommand RenameCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			DelegateCommand val = _RenameCommand;
			if (val == null)
			{
				DelegateCommand val2 = new DelegateCommand((Action)RenameCommandExe);
				DelegateCommand val3 = val2;
				_RenameCommand = val2;
				val = val3;
			}
			return (ICommand)val;
		}
	}

	public bool IsReName
	{
		get
		{
			return _IsReName;
		}
		set
		{
			if (_IsReName != value)
			{
				_IsReName = value;
				if (_IsReName)
				{
					Ioc.Get<IUnRedoService>()?.Register(new RootOperation(), AppLocalizationService.GetLang("Lang_ModuRename") ?? "");
				}
				OnPropertyChanged("IsReName");
			}
		}
	}

	public ICommand SkipToModuleCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			DelegateCommand val = skipToModuleCommand;
			if (val == null)
			{
				DelegateCommand val2 = new DelegateCommand((Action)SkipToModuleCommandExecute);
				DelegateCommand val3 = val2;
				skipToModuleCommand = val2;
				val = val3;
			}
			return (ICommand)val;
		}
	}

	public ICommand DeleteConnectionCommand => (ICommand)(deleteConnectionCommand ?? (deleteConnectionCommand = new DelegateCommand<ISevModule>((Action<ISevModule>)DeleteConnectionCommandExecute)));

	static SevModuleBaseDecorator()
	{
		displayTypeDic = new Dictionary<string, ModuleDisplayType>();
		HasCheckPath = new Dictionary<uint, uint>();
		LogHelper.Info("------yytest----------displaytype获取前");
		string text = "";
		string currentPath = CurrentPathHelper.Instance.GetCurrentPath();
		using (StreamReader streamReader = new StreamReader(currentPath + "ModulePathGenerate.txt"))
		{
			while ((text = streamReader.ReadLine()) != null)
			{
				string[] array = text.Split(new string[1] { " # " }, StringSplitOptions.None);
				if (!displayTypeDic.ContainsKey(array[0]))
				{
					ModuleDisplayType value = ModuleDisplayType.NORMAL;
					string value2 = array[2].Replace("ADORNER", "");
					ModuleDisplayType result;
					if (string.IsNullOrEmpty(value2))
					{
						value = ModuleDisplayType.NORMAL;
					}
					else if (Enum.TryParse<ModuleDisplayType>(value2, out result))
					{
						value = result;
					}
					displayTypeDic.Add(array[0], value);
				}
			}
		}
		LogHelper.Info("------yytest----------displaytype获取后");
	}

	private void AddChild(object item)
	{
		if (item is ISevProcedure)
		{
			decorateChildren.Add(new SevProcedureDecorator
			{
				DecorateSource = item,
				ParentDecorator = this
			});
		}
		else if (item is ISevGroup)
		{
			decorateChildren.Add(new SevGroupDecorator
			{
				DecorateSource = item,
				ParentDecorator = this
			});
		}
	}

	private void RemoveChild(object item)
	{
		if (item is ISevModuleSet)
		{
			DecoratorBase item2 = decorateChildren.Single((DecoratorBase p) => p.DecorateSource == item);
			decorateChildren.Remove(item2);
		}
	}

	private void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
			e.NewItems.OfType<object>().ToList().ForEach((object p) =>
			{
				AddChild(p);
			});
			break;
		case NotifyCollectionChangedAction.Remove:
			e.OldItems.OfType<object>().ToList().ForEach((object p) =>
			{
				RemoveChild(p);
			});
			break;
		case NotifyCollectionChangedAction.Reset:
			decorateChildren.Clear();
			break;
		default:
			throw new Exception("未实现");
		}
	}

	protected T GetParent<T>() where T : class
	{
		SevModuleBaseDecorator sevModuleBaseDecorator = ParentDecorator as SevModuleBaseDecorator;
		if (!(sevModuleBaseDecorator is T result))
		{
			return (sevModuleBaseDecorator != null) ? sevModuleBaseDecorator.GetParent<T>() : null;
		}
		return result;
	}

	private void KeyDownCommandExecute(string str)
	{
		switch (str)
		{
		case "M":
			try
			{
				Process.Start("explorer.exe", Path.GetFullPath(Path.GetDirectoryName(SevModule.Params.XmlPath)));
				break;
			}
			catch
			{
				break;
			}
		case "C":
			if (DecoratorBase.CheckRunning(DecorateSource as ISevRun))
			{
				string obj = (this?.DecorateSource as ISevFrameBase)?.FullName;
				Clipboard.instance.ClearCopyInfo();
				Clipboard.instance.AddCopyInfo(obj);
				Clipboard.instance.Position = Position;
			}
			break;
		case "F":
			if (SevModule.ModuleTypeName != "DataQueueModule" && SevModule.ModuleTypeName != "GlobalCameraModule")
			{
				IsForbidden = true;
			}
			break;
		case "A":
			if (SevModule.ModuleTypeName != "DataQueueModule" && SevModule.ModuleTypeName != "GlobalCameraModule")
			{
				IsForbidden = false;
			}
			break;
		case "LevelT":
		{
			ISevModule sevModule7 = DecorateSource as ISevModule;
			ServerSDKAPI.IMVS_SetParamValue(CSevObjectBase.mhandle, sevModule7.ID, "LogLevel", "0");
			break;
		}
		case "LevelD":
		{
			ISevModule sevModule6 = DecorateSource as ISevModule;
			ServerSDKAPI.IMVS_SetParamValue(CSevObjectBase.mhandle, sevModule6.ID, "LogLevel", "1");
			break;
		}
		case "LevelI":
		{
			ISevModule sevModule5 = DecorateSource as ISevModule;
			ServerSDKAPI.IMVS_SetParamValue(CSevObjectBase.mhandle, sevModule5.ID, "LogLevel", "2");
			break;
		}
		case "LevelW":
		{
			ISevModule sevModule4 = DecorateSource as ISevModule;
			ServerSDKAPI.IMVS_SetParamValue(CSevObjectBase.mhandle, sevModule4.ID, "LogLevel", "3");
			break;
		}
		case "LevelE":
		{
			ISevModule sevModule3 = DecorateSource as ISevModule;
			ServerSDKAPI.IMVS_SetParamValue(CSevObjectBase.mhandle, sevModule3.ID, "LogLevel", "4");
			break;
		}
		case "LevelC":
		{
			ISevModule sevModule2 = DecorateSource as ISevModule;
			ServerSDKAPI.IMVS_SetParamValue(CSevObjectBase.mhandle, sevModule2.ID, "LogLevel", "5");
			break;
		}
		case "LevelO":
		{
			ISevModule sevModule = DecorateSource as ISevModule;
			ServerSDKAPI.IMVS_SetParamValue(CSevObjectBase.mhandle, sevModule.ID, "LogLevel", "6");
			break;
		}
		}
	}

	private void CopyItemCommandExecute()
	{
		if (DecoratorBase.CheckRunning(DecorateSource as ISevRun))
		{
			ISevModule sevModule = DecorateSource as ISevModule;
			if (sevModule.IsGlobalModu)
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_UnCopyTips") + ":" + sevModule.Name, MessageIcons.Error);
				return;
			}
			string fullName = sevModule.FullName;
			Clipboard.instance.ClearCopyInfo();
			Clipboard.instance.AddCopyInfo(fullName);
		}
	}

	private void CopyItemsCommandExecute(IList obj)
	{
		if (!DecoratorBase.CheckRunning(DecorateSource as ISevRun))
		{
			return;
		}
		foreach (object item in obj)
		{
			if ((item as IDecorate).DecorateSource is ISevModule sevModule)
			{
				(sevModule as SevModule)?.Params.GetParamRoot();
				if (sevModule.IsGlobalModu)
				{
					SevMessageBox.Show(AppLocalizationService.GetLang("Lang_UnCopyTips") + ":" + sevModule.Name, MessageIcons.Error);
					return;
				}
				if (sevModule.IsLoadFailed ?? true)
				{
					SevMessageBox.Show(AppLocalizationService.GetLang("Lang_UnCopyTips") + ":" + sevModule.Name, MessageIcons.Error);
					return;
				}
			}
		}
		Clipboard.instance.ClearCopyInfo();
		bool flag = true;
		foreach (object item2 in obj)
		{
			if (item2 is IDecorate { DecorateSource: ISevFrameBase decorateSource } decorate)
			{
				Clipboard.instance.AddCopyInfo(decorateSource.FullName);
				if (flag)
				{
					Clipboard.instance.Position = (decorate as SevModuleBaseDecorator).Position;
					flag = false;
				}
			}
		}
	}

	private void CopyItemsByDropCommandExecute(DiagramEventArgs ts)
	{
		Clipboard.instance.ClearCopyInfo();
		List<object[]> list = ts.Param as List<object[]>;
		bool flag = true;
		foreach (object[] item in ts.Param as IList)
		{
			SevModuleBaseDecorator sevModuleBaseDecorator = item[0] as SevModuleBaseDecorator;
			Point point = (Point)item[1];
			Clipboard.instance.AddCopyInfo((sevModuleBaseDecorator.DecorateSource as ISevFrameBase).FullName);
			if (flag)
			{
				Clipboard.instance.Position = point;
				flag = false;
			}
		}
	}

	private void PasteItemsCommandExecute(DiagramEventArgs ts)
	{
		if (!DecoratorBase.CheckRunning(DecorateSource as ISevRun))
		{
			return;
		}
		UILogManager.logCreate("信息", "粘贴");
		ISevModuleSet sevModuleSet = DecorateSource as ISevModuleSet;
		Ioc.Get<IUnRedoService>()?.Register(new RootOperation
		{
			RootOperType = "CopyModule"
		}, AppLocalizationService.GetLang("复制模块") ?? "");
		try
		{
			object obj = sevModuleSet.ProcedurePaste(Clipboard.instance.CopyInfos);
			string text = "";
			if (obj != null)
			{
				Dictionary<object, object> dictionary = obj as Dictionary<object, object>;
				Point point = new Point(0.0, 0.0);
				bool flag = true;
				int num = 0;
				foreach (KeyValuePair<object, object> item in dictionary)
				{
					SevModuleDecorator sevModuleDecorator = new SevModuleDecorator
					{
						DecorateSource = item.Key
					};
					SevModuleDecorator sevModuleDecorator2 = new SevModuleDecorator
					{
						DecorateSource = item.Value
					};
					if (flag)
					{
						flag = false;
						point = sevModuleDecorator.Position;
						if (ts.Point.X == 0.0 && ts.Point.Y == 0.0)
						{
							Point point2 = Clipboard.instance.Position;
							point2.X += 100.0;
							point2.Y += 100.0;
							point2.X = Math.Round(Math.Min(point2.X, DiagramPage.DiagramPageWidth - 150.0) / 5.0) * 5.0;
							point2.Y = Math.Round(Math.Min(point2.Y, DiagramPage.DiagramPageWidth - 150.0) / 5.0) * 5.0;
							point2.X = ((point2.X < 0.0) ? 5.0 : point2.X);
							point2.Y = ((point2.Y < 0.0) ? 5.0 : point2.Y);
							ts.Point = point2;
						}
						Point point3 = ts.Point;
						point3.X = Math.Round(point3.X / 5.0) * 5.0;
						point3.Y = Math.Round(point3.Y / 5.0) * 5.0;
						point3.X = ((point3.X < 0.0) ? 5.0 : point3.X);
						point3.Y = ((point3.Y < 0.0) ? 5.0 : point3.Y);
						sevModuleDecorator2.Position = point3;
					}
					else
					{
						Point point4 = ts.Point + (sevModuleDecorator.Position - point);
						point4.X = Math.Round(Math.Min(point4.X, DiagramPage.DiagramPageWidth - 150.0) / 5.0) * 5.0;
						point4.Y = Math.Round(Math.Min(point4.Y, DiagramPage.DiagramPageWidth - 150.0) / 5.0) * 5.0;
						point4.X = ((point4.X < 0.0) ? 5.0 : point4.X);
						point4.Y = ((point4.Y < 0.0) ? 5.0 : point4.Y);
						sevModuleDecorator2.Position = point4;
					}
					if (num < 3)
					{
						text = text + (item.Key as ISevFrameBase).Name + ",";
						if (num == 2)
						{
							text = text.Substring(0, text.Length - 1);
							text += "...";
						}
						num++;
					}
				}
			}
			Ioc.Get<IUnRedoService>()?.ModifyDisplayInfo(text);
		}
		catch (SevCoreException ex)
		{
			ShowMessage.ShowSevExceptionMessage(ex);
			UILogManager.logCreate("错误", ErrorCodeInfo.GetErrorInfo(ex.errorCode), ifLang: false);
			LogHelper.Error(ex.errorMessage);
			Ioc.Get<IUnRedoService>()?.DeleteLastOperation();
		}
		catch (Exception ex2)
		{
			SevMessageBox.Show(ex2.Message, MessageIcons.Error);
			UILogManager.logCreate("错误", ex2.Message, ifLang: false);
			LogHelper.Error(ex2.Message);
			Ioc.Get<IUnRedoService>()?.DeleteLastOperation();
		}
	}

	private void DeleteItemCommandExecute()
	{
		DeleteItemCommandExecute(isShowWarn: true);
	}

	public virtual void DeleteItemCommandExecute(bool isShowWarn)
	{
		ISevModule sevModule = DecorateSource as ISevModule;
		try
		{
			if (!DecoratorBase.CheckRunning(sevModule as ISevRun))
			{
				return;
			}
			if (isShowWarn)
			{
				if (SevModule is ISevModuleSet && SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ConfirmDelete"), "", MessageButtons.YesOrNo, MessageIcons.Question) != DialogResult.Yes)
				{
					return;
				}
				if (this is SevProcedureDecorator)
				{
					UILogManager.logCreate("信息", AppLocalizationService.GetLang("删除流程") + AppLocalizationService.GetPunctuation("：") + sevModule.FullName);
				}
				else if (this is SevGroupDecorator)
				{
					UILogManager.logCreate("信息", AppLocalizationService.GetLang("删除Group") + AppLocalizationService.GetPunctuation("：") + sevModule.FullName);
				}
				else
				{
					UILogManager.logCreate("信息", AppLocalizationService.GetLang("删除模块") + AppLocalizationService.GetPunctuation("：") + sevModule.FullName);
				}
			}
			Clipboard.instance.ClearByModuleName(sevModule.FullName);
			if (!sevModule.IsGlobalModu & isShowWarn)
			{
				Ioc.Get<IUnRedoService>()?.Register(new RootOperation
				{
					ForbidBuild = (sevModule.IsLoadFailed ?? true),
					RootOperType = ((sevModule is ISevProcedure) ? "" : "DeleteModule")
				}, (sevModule is ISevProcedure) ? (AppLocalizationService.GetLang("删除流程") + ": ") : (AppLocalizationService.GetLang("删除模块") + ": " + sevModule.Name));
			}
			try
			{
				if (SevSolution.Instance[(sevModule as ISevFullPath).FullPath + ".[Display]"] is ParamRoot paramRoot)
				{
					IList<object> displayList = paramRoot.GetDisplayList();
					if (displayList != null)
					{
						foreach (SunEyeVision.XmlParser.Object item in displayList)
						{
							if (item.Type != "image" && item.Type != "pixelinfoimage")
							{
								item.RemoveOutputFilter();
							}
							if (item.FeaturesB == null)
							{
								continue;
							}
							foreach (FeatureBase item2 in item.FeaturesB)
							{
								item2.RemoveOutputFilter();
							}
						}
					}
				}
			}
			catch
			{
			}
			CheckAndClearDisplayObjectFromParent(sevModule);
			IList preModules = sevModule.PreModules;
			IList nextModules = sevModule.NextModules;
			if (preModules.Count > 0 && nextModules.Count > 0)
			{
				foreach (object item3 in nextModules)
				{
					foreach (object item4 in preModules)
					{
						SevConnectionDecorator sevConnectionDecorator = new SevConnectionDecorator
						{
							ConnectionSource = item4,
							DecorateSource = sevModule
						};
						SevConnectionDecorator sevConnectionDecorator2 = new SevConnectionDecorator
						{
							ConnectionSource = sevModule,
							DecorateSource = item3
						};
						SevAddConnection(item4 as ISevModule, item3 as ISevModule, sevConnectionDecorator.SourceIndex, sevConnectionDecorator2.TargetIndex, isFilterUnReDo: true, isAutoLink: false);
					}
				}
			}
			sevModule.Dispose();
		}
		catch (SevCoreException ex)
		{
			ShowMessage.ShowSevExceptionMessage(ex);
			UILogManager.logCreate("错误", ErrorCodeInfo.GetErrorInfo(ex.errorCode), ifLang: false);
			LogHelper.Error(ex.errorMessage);
			Ioc.Get<IUnRedoService>()?.DeleteLastOperation();
		}
		catch (Exception ex2)
		{
			SevMessageBox.Show(ex2.Message, MessageIcons.Error);
			UILogManager.logCreate("错误", ex2.Message, ifLang: false);
			// 【诊断·临时】删除节点空引用定位：保留完整堆栈，取证后恢复为 ex2.Message
			LogHelper.Error(ex2.ToString());
			Ioc.Get<IUnRedoService>()?.DeleteLastOperation();
		}
		finally
		{
			if (isShowWarn)
			{
				Ioc.Get<IUnRedoService>()?.RemoveEmptyOperation();
			}
		}
	}

	/// <summary>
	/// 清理上层和本模块相关的显示
	/// </summary>
	/// <param name="module"></param>
	private void CheckAndClearDisplayObjectFromParent(ISevModule module)
	{
		if (!(module.Parent is ISevModuleSet sevModuleSet))
		{
			return;
		}
		List<SevIO> outputs = (module.Outputs as SevIOCollection).GetAllIO();
		if (!(SevSolution.Instance[(sevModuleSet as ISevFullPath).FullPath + ".[Display]"] is ParamRoot paramRoot))
		{
			return;
		}
		IEnumerable<DynamicObject> enumerable = paramRoot.GetDisplayList().OfType<DynamicObject>();
		foreach (DynamicObject item in enumerable)
		{
			IEnumerable<SevIO> source = from p in item.GetAllTopMappingIO()
				select p.RelateIO;
			if (source.Any((SevIO p) => outputs.Contains(p)))
			{
				ClearModuleInfoFromObject(item);
			}
		}
	}

	public static void ClearModuleInfoFromObject(SunEyeVision.XmlParser.Object sourceObject)
	{
		IEnumerable<DynamicSevIO> enumerable = sourceObject.GetAllTopMappingIO().OfType<DynamicSevIO>();
		SevModule sevModule = sourceObject.Owner as SevModule;
		foreach (DynamicSevIO item in enumerable)
		{
			if (!item.Visible)
			{
				item.RemoveSelf();
			}
		}
		foreach (FeatureBase item2 in sourceObject.FeaturesB)
		{
			IEnumerable<DynamicSevIO> enumerable2 = item2.sevIOs.OfType<DynamicSevIO>();
			bool flag = true;
			foreach (DynamicSevIO item3 in enumerable2)
			{
				if (!item3.Visible)
				{
					item3.RemoveSelf();
					flag = false;
				}
			}
			if (!flag)
			{
				item2.MappingA = null;
				item2.ValueA = null;
				item2.InitSevIOs();
			}
		}
		(sourceObject as DynamicObject).SaveExternInfo("OriSelectedObj", null);
		if (sourceObject.Owner is ISevGroup ioParams)
		{
			SetIoParams(ioParams);
		}
	}

	public static void SetIoParams(ISevProcedure group)
	{
		try
		{
			group.SetIoParams();
		}
		catch (SevCoreException sevException)
		{
			ShowMessage.ShowSevExceptionMessage(sevException);
		}
	}

	public static void SetIoParams(ISevGroup group)
	{
		try
		{
			group.SetIoParams();
		}
		catch (SevCoreException sevException)
		{
			ShowMessage.ShowSevExceptionMessage(sevException);
		}
	}

	private void ConnectCommandExecute(ObjectEventArgs ts)
	{
		object[] array = (ts.Param as IList) as object[];
		SevModuleBaseDecorator sevModuleBaseDecorator = array[0] as SevModuleBaseDecorator;
		int index = (int)array[1];
		int targetIndex = (int)array[2];
		try
		{
			SevAddConnection(DecorateSource as ISevModule, sevModuleBaseDecorator.DecorateSource as ISevModule, index, targetIndex);
		}
		catch (SevCoreException sevException)
		{
			ShowMessage.ShowSevExceptionMessage(sevException);
		}
	}

	public static bool SevAddConnection(ISevModule source, ISevModule target, int index, int targetIndex, bool isFilterUnReDo = false, bool isAutoLink = true)
	{
		if (source == null || target == null)
		{
			return false;
		}
		if (!DecoratorBase.CheckRunning(source as ISevRun) || !DecoratorBase.CheckRunning(target as ISevRun))
		{
			return false;
		}
		string text = source.Name + ", " + target.Name;
		UILogManager.logCreate("信息", AppLocalizationService.GetLang("增加连线") + AppLocalizationService.GetPunctuation("：") + source.FullName + "," + target.FullName, ifLang: false);
		if (!source.IsGlobalModu && !target.IsGlobalModu && !isFilterUnReDo)
		{
			Ioc.Get<IUnRedoService>()?.Register(new RootOperation(), AppLocalizationService.GetLang("增加连线") + AppLocalizationService.GetPunctuation("：") + text);
		}
		LogHelper.Info("连接：" + source.FullName + "," + target.FullName);
		if (source.NextModules.Contains(target))
		{
			SevConnectionDecorator sevConnectionDecorator = new SevConnectionDecorator
			{
				ConnectionSource = source,
				DecorateSource = target
			};
			sevConnectionDecorator.SourceIndex = index;
			sevConnectionDecorator.TargetIndex = targetIndex;
			target.OnPropertyChanged("SourceIndex");
			target.OnPropertyChanged("TargetIndex");
		}
		else
		{
			HasCheckPath = new Dictionary<uint, uint>();
			if (CheckPathByModule(target, source))
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ModuLink"), AppLocalizationService.GetLang("Lang_FlowNoLoop"), MessageIcons.Warning);
				return false;
			}
			if (!source.SpModuleCheck(true))
			{
				return false;
			}
			AddConnection(source, target, isAutoLink);
			SevConnectionDecorator sevConnectionDecorator2 = new SevConnectionDecorator
			{
				ConnectionSource = source,
				DecorateSource = target
			};
			sevConnectionDecorator2.SourceIndex = index;
			sevConnectionDecorator2.TargetIndex = targetIndex;
		}
		return true;
	}

	/// <summary>
	/// 增加连接
	/// </summary>
	public static void AddConnection(ISevModule source, ISevModule target, bool isAutoLink = true)
	{
		if (source.NextModules.Count >= source.MaxConnecion)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("Connection Exceed UL"), MessageIcons.Warning);
		}
		else if (!source.NextModules.Contains(target))
		{
			source.NextModules.Add(target);
			if (isAutoLink && !(target is ISevProcedure))
			{
				DecoratorBase.AutoLinkData(source, target);
			}
		}
	}

	/// <summary>
	/// 判断是否存在StartItem到EndItem的路径
	/// </summary>
	/// <param name="hotItem"></param>
	/// <param name="item"></param>
	protected static bool CheckPathByModule(ISevModule StartItem, ISevModule EndItem)
	{
		if (HasCheckPath.ContainsKey(StartItem.ID))
		{
			return false;
		}
		HasCheckPath.Add(StartItem.ID, 0u);
		foreach (ISevModule item in StartItem.NextModules.OfType<ISevModule>())
		{
			if (item == EndItem)
			{
				return true;
			}
			if (CheckPathByModule(item, EndItem))
			{
				return true;
			}
		}
		return false;
	}

	private void RenameWindowCommandExe()
	{
		IsReName = true;
		ModifyName modifyName = new ModifyName(this);
		modifyName.ShowDialog();
	}

	private void RenameCommandExe()
	{
		IsReName = true;
	}

	private void SetOldForbid(UnRedo_ForbidData data, IUnRedoParams unRedoParams)
	{
		object obj = SevSolution.Instance[data.ModuleName];
		if (obj != null)
		{
			(obj as ISevModule).IsForbidden = data.OldValue;
		}
	}

	private void SetNewForbid(UnRedo_ForbidData data, IUnRedoParams unRedoParams)
	{
		object obj = SevSolution.Instance[data.ModuleName];
		if (obj != null)
		{
			(obj as ISevModule).IsForbidden = data.NewValue;
		}
	}

	private void SetOldName(UnRedo_NameData nameData, IUnRedoParams unRedoParams)
	{
		string moduleFullName = nameData.ModuleFullName;
		string text = moduleFullName.Substring(0, moduleFullName.LastIndexOf('.'));
		string sub = text + "." + nameData.NewName;
		object obj = SevSolution.Instance[sub];
		(obj as ISevModule).Name = nameData.OldName;
	}

	private void SetNewName(UnRedo_NameData nameData, IUnRedoParams unRedoParams)
	{
		object obj = SevSolution.Instance[nameData.ModuleFullName];
		(obj as ISevModule).Name = nameData.NewName;
	}

	private void SkipToModuleCommandExecute()
	{
		if (this is SevProcedureDecorator sevProcedureDecorator)
		{
			sevProcedureDecorator.OpenGroupCommandExecute(this);
		}
		else
		{
			GetParent<SevProcedureDecorator>()?.OpenGroupCommandExecute(this);
		}
	}

	private void DeleteConnectionCommandExecute(ISevModule module)
	{
		string text = SevModule.Name + ", " + module.Name;
		if (!SevModule.IsGlobalModu && !module.IsGlobalModu)
		{
			Ioc.Get<IUnRedoService>()?.Register(new RootOperation(), AppLocalizationService.GetLang("删除连线") + ": " + text);
		}
		SevConnectionDecorator.DeleteConnection(SevModule, module);
	}
}
