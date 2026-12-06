using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Input;
using SunEyeVision.Data;
using SunEyeVision.Util;
using Mvvm.Commands;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.Controls.Data;

public class ToolBoxItemData : ItemData, IToolBoxData
{
	public string info;

	private static double _defaultWidth = 52.0;

	private static double _defaultHeight = 50.0;

	public bool IsInit = false;

	public bool UnFoldIsInit = false;

	public string displayType;

	public string groupTypeName;

	public int toolItemType;

	private bool _isOpenExpander;

	public bool radioboxcheck2d = true;

	public bool radioboxcheck3d;

	public float priority;

	public string priorityStrategyInfo;

	public string toolTip;

	public string customInstanceFullName;

	private const string DefaultClassName = "SunEyeVision.Core.SevModule";

	private DelegateCommand deleteItemCommand = null;

	public object GroupName => GetParentNode();

	public string Info
	{
		get
		{
			return info;
		}
		set
		{
			if (info != value)
			{
				info = value;
				OnPropertyChanged("Info");
			}
		}
	}

	public string DisplayType
	{
		get
		{
			if (string.IsNullOrEmpty(displayType))
			{
				return "NORMALADORNER";
			}
			return displayType + "ADORNER";
		}
		set
		{
			if (displayType != value)
			{
				displayType = value;
				OnPropertyChanged("DisplayType");
			}
		}
	}

	public string GroupTypeName
	{
		get
		{
			return groupTypeName;
		}
		set
		{
			if (groupTypeName != value)
			{
				groupTypeName = value;
				OnPropertyChanged("GroupTypeName");
			}
		}
	}

	public ToolItemTypeEnum ToolItemType
	{
		get
		{
			return (ToolItemTypeEnum)toolItemType;
		}
		set
		{
			if (toolItemType != (int)value)
			{
				toolItemType = (int)value;
				OnPropertyChanged("ToolItemType");
			}
		}
	}

	public bool IsOpenExpander
	{
		get
		{
			return _isOpenExpander;
		}
		set
		{
			_isOpenExpander = value;
			OnPropertyChanged("IsOpenExpander");
		}
	}

	public bool Radioboxcheck2d
	{
		get
		{
			return radioboxcheck2d;
		}
		set
		{
			if (radioboxcheck2d != value)
			{
				radioboxcheck2d = value;
				OnPropertyChanged("Radioboxcheck2d");
				OnPropertyChangedToolBoxItemChild();
			}
		}
	}

	public bool Radioboxcheck3d
	{
		get
		{
			return radioboxcheck3d;
		}
		set
		{
			if (radioboxcheck3d != value)
			{
				radioboxcheck3d = value;
				OnPropertyChanged("Radioboxcheck3d");
				OnPropertyChangedToolBoxItemChild();
			}
		}
	}

	public Visibility ToolItemTypeVisibility
	{
		get
		{
			if ((GroupName as ToolBoxItemData).Radioboxcheck3d && ToolItemType == ToolItemTypeEnum._3D)
			{
				return Visibility.Visible;
			}
			if ((GroupName as ToolBoxItemData).Radioboxcheck2d && ToolItemType == ToolItemTypeEnum._2D)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public bool IsGroupTool => (GroupName as ToolBoxItemData).Name == "GroupTools";

	public string ImageEnablePath
	{
		get
		{
			if (IsGroupTool)
			{
				int length = DirPath.Split(Path.DirectorySeparatorChar).Last().Length;
				string path = DirPath.Substring(0, DirPath.Length - length);
				return Path.Combine(path, "ImageEnable.png");
			}
			return Path.Combine(DirPath, DirPath.Split(Path.DirectorySeparatorChar).Last() + "ImageEnable.png");
		}
	}

	public double ImageEnableSourceHeight => _defaultHeight;

	public double ImageEnableSourceWidth => _defaultWidth;

	public string ImageHoverPath => Path.Combine(DirPath, DirPath.Split(Path.DirectorySeparatorChar).Last() + "ImageHover.png");

	public float Priority
	{
		get
		{
			return priority;
		}
		set
		{
			if (priority != value)
			{
				priority = value;
				OnPropertyChanged("Priority");
			}
		}
	}

	public string PriorityStrategyInfo => priorityStrategyInfo;

	public string ToolTip
	{
		get
		{
			return toolTip;
		}
		set
		{
			if (toolTip != value)
			{
				toolTip = value;
				OnPropertyChanged("ToolTip");
			}
		}
	}

	public string DirPath { get; internal set; }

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

	public void OnPropertyChangedToolBoxItemChild()
	{
		if (!(ToolBoxData.Instance.ToolSource is ObservableCollection<ToolBoxItemData> observableCollection))
		{
			return;
		}
		foreach (ToolBoxItemData item in observableCollection)
		{
			item.OnPropertyChanged("ToolItemTypeVisibility");
		}
	}

	public override string ToString()
	{
		return Name;
	}

	public object AddNewItem(object param)
	{
		if (!string.IsNullOrEmpty(customInstanceFullName))
		{
			return ActivatorWrap.CreateInstance(customInstanceFullName, new object[2] { param, Name });
		}
		Assembly assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly p) => string.Equals(p.GetName().Name, $"{Info}Cs"));
		Assembly assembly2 = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly p) => string.Equals(p.GetName().Name, $"{Info}Control"));
		if (assembly == null)
		{
			ActivatorWrap.LoadAssembly($"{DirPath}\\{Info}Cs.dll");
			assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly p) => string.Equals(p.GetName().Name, $"{Info}Cs"));
		}
		if (assembly2 == null)
		{
			// 原厂 ToolBoxItemData.cs:299-313：只有 {Info}Control 尚未加载时才按包内
			// Librarys.Config 逐项装载依赖，然后再装载控件程序集；不是每次创建都装载。
			LoadPackageAssemblies();
			if (File.Exists($"{DirPath}\\{Info}Control.dll"))
			{
				ActivatorWrap.LoadAssembly($"{DirPath}\\{Info}Control.dll");
			}
		}
		// 原厂由包内 {Info}Cs.dll 提供 ISEvModule 实现类（原件 AddNewItem 的最后两行）。
		// 本产品的工具包只部署声明 XML，模块类统一在框架层：由容器提供的建模块入口创建
		// （ISevModuleSet.AddModuleByName，走 IMVS_SyncAddOneModule 分配 ID 并挂到父容器）。
		// 此前在控件层反射 Core 类型，包内没有 {Info}Cs.dll 时直接空引用，工具箱拖入对所有工具都失败。
		if (assembly == null)
		{
			if (param is ISevModuleSet moduleSet)
			{
				return moduleSet.AddModuleByName(Info);
			}
			throw new InvalidOperationException($"工具「{Info}」的父容器不支持建模块：{param?.GetType().FullName ?? "null"}");
		}
		Type type = assembly.GetTypes().FirstOrDefault((Type p) => typeof(ISevModule).IsAssignableFrom(p));
		return ActivatorWrap.CreateInstance(type, new object[1] { param });
	}

	/// <summary>
	/// 装载包内 <c>Librarys.Config</c> 列出的程序集（原厂按包按需装载）。
	/// 包目录里没有该文件时不做任何事（不是所有包都需要额外程序集）。
	/// </summary>
	private void LoadPackageAssemblies()
	{
		string config = $"{DirPath}\\Librarys.Config";
		if (!File.Exists(config))
		{
			return;
		}
		foreach (string lib in GetLibs(config))
		{
			string path = $"{DirPath}\\{lib}";
			if (File.Exists(path))
			{
				ActivatorWrap.LoadAssembly(path);
			}
		}
	}

	private string[] GetLibs(string libPath)
	{
		TextReader textReader = null;
		string text = null;
		try
		{
			textReader = File.OpenText(libPath);
			text = textReader.ReadToEnd();
		}
		catch (Exception ex)
		{
			throw new Exception("加载动态库配置文件异常:" + ex.Message + "\r\n配置文件:" + libPath);
		}
		finally
		{
			textReader?.Close();
		}
		text = text.Trim().Replace("\n", "");
		return text.Split('\r');
	}

	private void DeleteItemCommandExecute()
	{
		if (!string.IsNullOrEmpty(DirPath))
		{
			ToolBoxData.DeleteToolItem(DirPath, this);
		}
	}
}
