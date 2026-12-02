using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.XmlUi;
using SunEyeVision.ExternalCall.Common;
using Mvvm.Commands;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.Controls.Wpf.DataForUI;

public class SevConnectionDecorator : DecoratorBase
{
	private IList<Point> pathPoints = new List<Point>();

	private int? sourceIndex;

	private int? targetIndex;

	private DelegateCommand deleteConnectionCommand = null;

	private DelegateCommand<ObjectEventArgs> insertItemCommand = null;

	/// <summary>
	/// 连线的源模块
	/// </summary>
	public object ConnectionSource { get; set; }

	/// <summary>
	/// 连线后序模块
	/// </summary>
	private ISevModule SourceSevModule => DecorateSource as ISevModule;

	/// <summary>
	/// 连线前序模块
	/// </summary>
	private ISevModule SevModule => ConnectionSource as ISevModule;

	/// <summary>
	/// 用来记录自定义连线
	/// </summary>
	public IList<Point> PathPoints
	{
		get
		{
			byte[] array = SevModule.UserData["PathPoints" + SourceSevModule.Name];
			if (array != null)
			{
				pathPoints = ExternalCallHelper.BytesToStructs<Point>(array);
			}
			return pathPoints;
		}
		set
		{
			if (value != pathPoints)
			{
				pathPoints = value;
				if (value != null && value.Count > 0)
				{
					SevModule.UserData["PathPoints" + SourceSevModule.Name] = ExternalCallHelper.StructsToBytes(value);
				}
				else
				{
					SevModule.UserData["PathPoints" + SourceSevModule.Name] = null;
				}
				OnPropertyChanged("PathPoints");
			}
		}
	}

	/// <summary>
	/// 用来记录连线锚点位置
	/// </summary>
	public int SourceIndex
	{
		get
		{
			byte[] array = null;
			string key = "SourceIndex" + SourceSevModule.Name;
			IIndexData indexData = SevModule.SourceIndexs.OfType<IIndexData>().FirstOrDefault((IIndexData p) => p.ParamKey == key);
			if (indexData != null && indexData.IsLoad)
			{
				indexData.IsLoad = false;
				array = indexData.ParamValue;
			}
			else
			{
				array = SevModule.UserData[key];
			}
			if (array != null)
			{
				sourceIndex = ExternalCallHelper.BytesToStruct<int>(array, 0, array.Length);
			}
			else
			{
				sourceIndex = 2;
				SevModule.UserData[key] = ExternalCallHelper.StructToBytes(sourceIndex);
			}
			return sourceIndex ?? 0;
		}
		set
		{
			if (value != sourceIndex)
			{
				sourceIndex = value;
				SevModule.UserData["SourceIndex" + SourceSevModule.Name] = ExternalCallHelper.StructToBytes(value);
				OnPropertyChanged("SourceIndex");
			}
		}
	}

	/// <summary>
	/// 用来记录连线锚点位置
	/// </summary>
	public int TargetIndex
	{
		get
		{
			byte[] array = null;
			string key = "TargetIndex" + SourceSevModule.Name;
			IIndexData indexData = SevModule.TargetIndexs.OfType<IIndexData>().FirstOrDefault((IIndexData p) => p.ParamKey == key);
			if (indexData != null && indexData.IsLoad)
			{
				indexData.IsLoad = false;
				array = indexData.ParamValue;
			}
			else
			{
				array = SevModule.UserData[key];
			}
			if (array != null)
			{
				targetIndex = ExternalCallHelper.BytesToStruct<int>(array, 0, array.Length);
			}
			else
			{
				SevModule.UserData[key] = ExternalCallHelper.StructToBytes(targetIndex ?? 0);
			}
			return targetIndex ?? 0;
		}
		set
		{
			if (value != targetIndex)
			{
				targetIndex = value;
				SevModule.UserData["TargetIndex" + SourceSevModule.Name] = ExternalCallHelper.StructToBytes(value);
				OnPropertyChanged("TargetIndex");
			}
		}
	}

	public ICommand DeleteConnectionCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			DelegateCommand val = deleteConnectionCommand;
			if (val == null)
			{
				DelegateCommand val2 = new DelegateCommand((Action)DeleteConnectionCommandExecute);
				DelegateCommand val3 = val2;
				deleteConnectionCommand = val2;
				val = val3;
			}
			return (ICommand)val;
		}
	}

	public ICommand InsertItemCommand => (ICommand)(insertItemCommand ?? (insertItemCommand = new DelegateCommand<ObjectEventArgs>((Action<ObjectEventArgs>)InsertItemCommandExecute)));

	private void DeleteConnectionCommandExecute()
	{
		string text = SevModule.Name + ", " + SourceSevModule.Name;
		UILogManager.logCreate("信息", AppLocalizationService.GetLang("删除连线") + AppLocalizationService.GetPunctuation("：") + text);
		if (!SevModule.IsGlobalModu && !SourceSevModule.IsGlobalModu)
		{
			Ioc.Get<IUnRedoService>()?.Register(new RootOperation(), AppLocalizationService.GetLang("删除连线") + ": " + text);
		}
		DeleteConnection(SevModule, SourceSevModule);
		PathPoints = null;
	}

	/// <summary>
	/// 断开连接
	/// </summary>
	/// <param name="source"></param>
	/// <param name="target"></param>
	public static void DeleteConnection(ISevModule source, ISevModule target)
	{
		if (DecoratorBase.CheckRunning(source as ISevRun) && DecoratorBase.CheckRunning(target as ISevRun))
		{
			LogHelper.Info("断开：" + source.FullName + "," + target.FullName);
			source.NextModules.Remove(target);
		}
	}

	private void InsertItemCommandExecute(ObjectEventArgs e)
	{
		ISevModule sevModule = (e.Param as IDecorate)?.DecorateSource as ISevModule;
		if (sevModule == null && (e.Param as IDecorate)?.DecorateSource is IToolBoxData toolBoxData)
		{
			toolBoxData.Tag = this;
		}
		else
		{
			InsertModule(sevModule);
		}
	}

	/// <summary>
	/// 插入模块
	/// </summary>
	public void InsertModule(ISevModule insertModule)
	{
		if (insertModule is ISevProcedure || insertModule == SevModule || insertModule == SourceSevModule)
		{
			return;
		}
		string text = SevModule.Name + ", " + SourceSevModule.Name;
		if (!SevModule.IsGlobalModu && !SourceSevModule.IsGlobalModu)
		{
			Ioc.Get<IUnRedoService>()?.Register(new RootOperation(), AppLocalizationService.GetLang("删除连线") + ": " + text);
		}
		int index = SourceIndex;
		int num = TargetIndex;
		if (SevModuleBaseDecorator.SevAddConnection(SevModule, insertModule, index, num, isFilterUnReDo: true))
		{
			if (!SevModuleBaseDecorator.SevAddConnection(insertModule, SourceSevModule, index, num, isFilterUnReDo: true, isAutoLink: false))
			{
				DeleteConnection(SevModule, insertModule);
			}
			else
			{
				DeleteConnection(SevModule, SourceSevModule);
			}
		}
	}
}
