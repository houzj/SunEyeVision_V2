using DelegateCommand = SunEyeVision.SourceCommon.Mvvm.Commands.DelegateCommand;
using ConfigurationHelper = SunEyeVision.SourceCommon.Utility.ConfigurationHelper;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows.Data;
using System.Windows.Input;
using SunEyeVision.SourceCommon.Data;
using SunEyeVision.SourceCommon.Log;
using SunEyeVision.SourceCommon.Mvvm.Commands;

using SunEyeVision.SourceCommon.Utility;
using SunEyeVision.SourceCommon.Utility.SingleInstance;

namespace SunEyeVision.Plugin.Wpf.Native.Shell.ControlsData;

public class ToolBoxData : NotifyPropertyChangedBase
{
	private static object syncObj = new object();

	public static ToolBoxData instance = null;

	private DelegateCommand<object> expandCommand = null;

	private bool isInit = true;

	internal static ToolBoxItemData toolBoxSource;

	private object globleToolSource;

	private const string GlobleToolsName = "Lang_Tools";

	private object toolSource;

	public static string[] GlobalToolName = new string[3] { "ProcedureModule", "GlobalCameraModule", "DataQueueModule" };

	public static string[] RemoteNotToolName = new string[1] { "ShellModule" };

	public static ToolBoxData Instance => GetInstance();

	public ICommand ExpandCommand => (ICommand)(expandCommand ?? (expandCommand = new DelegateCommand<object>((Action<object>)ExpandCommandExecute)));

	public object GlobleToolSource => GetItems(ref globleToolSource, isGloble: true, RemoteOperate.IsRemoteMode);

	public object ToolSource => GetItems(ref toolSource, isGloble: false, RemoteOperate.IsRemoteMode);

	public static ToolBoxData GetInstance()
	{
		if (instance == null)
		{
			lock (syncObj)
			{
				if (instance == null)
				{
					instance = new ToolBoxData();
				}
			}
		}
		return instance;
	}

	private void ExpandCommandExecute(object param)
	{
		UpdateLoad(param);
	}

	public void Reload()
	{
		LogHelper.Info("ToolBoxData.Reload");
		globleToolSource = null;
		toolSource = null;
		toolBoxSource = null;
		OnPropertyChanged("GlobleToolSource");
		OnPropertyChanged("ToolSource");
	}

	public void UpdateLoad(object GroupObject)
	{
		if (GroupObject == null)
		{
			return;
		}
		ToolBoxItemData toolBoxItemData = (GroupObject as CollectionViewGroup).Name as ToolBoxItemData;
		if (toolBoxItemData.Name == "Lang_Tools" || toolBoxItemData.IsInit)
		{
			return;
		}
		toolBoxItemData.IsInit = true;
		DirectoryInfo directoryInfo = new DirectoryInfo(toolBoxItemData.DirPath);
		DirectoryInfo[] directories = directoryInfo.GetDirectories();
		ItemData itemData = (toolBoxItemData.Items as List<ItemData>).FirstOrDefault();
		if (itemData == null)
		{
			return;
		}
		toolBoxItemData.Items.Clear();
		DirectoryInfo[] array = directories;
		foreach (DirectoryInfo directoryInfo2 in array)
		{
			FileInfo fileInfo = directoryInfo2.GetFiles().SingleOrDefault((FileInfo p) => p.Name == "ToolItemInfo.xml");
			if (fileInfo != null)
			{
				ToolBoxItemData toolBoxItemData2 = new ToolBoxItemData();
				toolBoxItemData2.Info = directoryInfo2.Name;
				toolBoxItemData2.DirPath = directoryInfo2.FullName;
				toolBoxItemData2.loadXml(fileInfo.FullName);
				toolBoxItemData.items.Add(toolBoxItemData2);
				toolBoxItemData2.SetParentNode(toolBoxItemData);
			}
		}
		toolBoxItemData.items.Sort(SortItemDateCompare);
		int num = (toolSource as ObservableCollection<ToolBoxItemData>).IndexOf(itemData as ToolBoxItemData);
		foreach (ItemData item in toolBoxItemData.items)
		{
			(toolSource as ObservableCollection<ToolBoxItemData>).Insert(num, item as ToolBoxItemData);
			num++;
		}
		(toolSource as ObservableCollection<ToolBoxItemData>).Remove(itemData as ToolBoxItemData);
		OnPropertyChanged("ToolSource");
	}

	private void Refresh()
	{
		LogHelper.Info("ToolBoxData.Refresh");
		toolSource = null;
		toolBoxSource = null;
		OnPropertyChanged("ToolSource");
	}

	public static void AddToolItem(string path)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(path);
		FileInfo fileInfo = directoryInfo.GetFiles().SingleOrDefault((FileInfo p) => p.Name == "ToolItemInfo.xml");
		if (fileInfo != null)
		{
			ToolBoxItemData toolBoxItemData = new ToolBoxItemData();
			toolBoxItemData.Info = directoryInfo.Name;
			toolBoxItemData.DirPath = directoryInfo.FullName;
			toolBoxItemData.loadXml(fileInfo.FullName);
			ItemData itemData = toolBoxSource.items.FirstOrDefault((ItemData p) => p.name == "GroupTools");
			if (itemData != null)
			{
				itemData.items.Add(toolBoxItemData);
				toolBoxItemData.SetParentNode(itemData);
				GetInstance().Refresh();
			}
		}
	}

	public static void DeleteToolItem(string path, ToolBoxItemData toolItem)
	{
		if (Directory.Exists(path))
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(path);
			directoryInfo.Delete(recursive: true);
			ItemData itemData = toolBoxSource.items.FirstOrDefault((ItemData p) => p.name == "GroupTools");
			if (itemData != null)
			{
				itemData.items.Remove(toolItem);
				GetInstance().Refresh();
			}
		}
	}

	private int SortItemDateCompare(ItemData obj1, ItemData obj2)
	{
		return SortToolBoxItemCompare(obj1 as ToolBoxItemData, obj2 as ToolBoxItemData);
	}

	private int SortToolBoxItemCompare(ToolBoxItemData obj1, ToolBoxItemData obj2)
	{
		int result = 0;
		if (obj1 == null && obj2 == null)
		{
			return 0;
		}
		if (obj1 != null && obj2 == null)
		{
			return 1;
		}
		if (obj1 == null && obj2 != null)
		{
			return -1;
		}
		if (obj1.Priority > obj2.Priority)
		{
			result = 1;
		}
		else if (obj1.Priority < obj2.Priority)
		{
			result = -1;
		}
		return result;
	}

	private object GetItems(ref object source, bool isGloble, bool isRemote = false)
	{
		if (toolBoxSource == null)
		{
			LoadData();
			ChangePriorityByInfo();
		}
		if (source == null)
		{
			List<ToolBoxItemData> list = (from p in toolBoxSource.Items.OfType<ToolBoxItemData>()
				where p.Name == "Lang_Tools" == isGloble
				select p).ToList();
			list.Sort(SortToolBoxItemCompare);
			List<List<ToolBoxItemData>> list2 = list.Select((ToolBoxItemData p) => p.Items.OfType<ToolBoxItemData>().ToList()).ToList();
			list2.ForEach((List<ToolBoxItemData> p) =>
			{
				p.Sort(SortToolBoxItemCompare);
			});
			List<ToolBoxItemData> list3 = (isGloble ? (from p in list2.SelectMany((List<ToolBoxItemData> p) => p.ToArray())
				where GlobalToolName.Contains(p.Info)
				select p).ToList() : list2.SelectMany((List<ToolBoxItemData> p) => p.ToArray()).ToList());
			if (isRemote)
			{
				list3 = list3.Where((ToolBoxItemData m) => !RemoteNotToolName.Contains(m.Info)).ToList();
			}
			ObservableCollection<ToolBoxItemData> observableCollection = new ObservableCollection<ToolBoxItemData>();
			foreach (ToolBoxItemData item in list3)
			{
				observableCollection.Add(item);
			}
			source = observableCollection;
		}
		return source;
	}

	public static void ChangePriorityByInfo()
	{
		string priorityStrategyInfo = ConfigurationHelper.GetConfig("ToolBoxType");
		if (string.IsNullOrEmpty(priorityStrategyInfo))
		{
			return;
		}
		if (toolBoxSource == null)
		{
			LogHelper.Error("工具栏数据意外为空");
			throw new Exception("工具栏数据意外为空");
		}
		foreach (ToolBoxItemData groupData in from p in toolBoxSource.items.OfType<ToolBoxItemData>()
			where p.DirPath != null
			select p)
		{
			string priorityStrategyInfo2 = groupData.PriorityStrategyInfo;
			if (string.IsNullOrEmpty(priorityStrategyInfo2))
			{
				continue;
			}
			IEnumerable<Tuple<string, string>> source = from p in priorityStrategyInfo2.Split(';')
				select p.Split(':') into fp
				where fp.Length == 2
				select new Tuple<string, string>(fp[0], fp[1]);
			source.ToList().ForEach((Tuple<string, string> p) =>
			{
				if (p.Item1 == priorityStrategyInfo)
				{
					groupData.Priority = float.Parse(p.Item2);
				}
			});
		}
	}

	public static void LoadData()
	{
		LogHelper.Info("ToolBoxData.LoadData(start)");
		ToolBoxItemData toolBoxItemData = new ToolBoxItemData();
		string modulesDir = SunEyeVision.Plugin.Wpf.Native.Shell.ApplicationData.AppData.ModulesDir;
		DirectoryInfo directoryInfo = new DirectoryInfo(modulesDir);
		DirectoryInfo[] directories = directoryInfo.GetDirectories();
		DirectoryInfo[] array = directories;
		foreach (DirectoryInfo directoryInfo2 in array)
		{
			FileInfo fileInfo = directoryInfo2.GetFiles().SingleOrDefault((FileInfo p) => p.Name == "ToolGroup.xml");
			bool flag = directoryInfo2.Name == "Global";
			bool flag2 = directoryInfo2.Name == "UserTools" || directoryInfo2.Name == "GroupTools";
			if (!((fileInfo != null) | flag))
			{
				continue;
			}
			ToolBoxItemData toolBoxItemData2 = new ToolBoxItemData();
			if (!flag)
			{
				toolBoxItemData2.DirPath = directoryInfo2.FullName;
				toolBoxItemData2.loadXml(fileInfo.FullName);
			}
			else
			{
				toolBoxItemData2.Name = "Lang_Tools";
			}
			toolBoxItemData.items.Add(toolBoxItemData2);
			toolBoxItemData2.SetParentNode(toolBoxItemData);
			if (!flag && !flag2)
			{
				ToolBoxItemData toolBoxItemData3 = new ToolBoxItemData();
				toolBoxItemData3.info = "defaultProxyModule";
				toolBoxItemData2.items.Add(toolBoxItemData3);
				toolBoxItemData3.SetParentNode(toolBoxItemData2);
				continue;
			}
			DirectoryInfo[] directories2 = directoryInfo2.GetDirectories();
			DirectoryInfo[] array2 = directories2;
			foreach (DirectoryInfo directoryInfo3 in array2)
			{
				FileInfo fileInfo2 = directoryInfo3.GetFiles().SingleOrDefault((FileInfo p) => p.Name == "ToolItemInfo.xml");
				if (fileInfo2 != null)
				{
					ToolBoxItemData toolBoxItemData4 = new ToolBoxItemData();
					toolBoxItemData4.Info = directoryInfo3.Name;
					toolBoxItemData4.DirPath = directoryInfo3.FullName;
					toolBoxItemData4.loadXml(fileInfo2.FullName);
					toolBoxItemData2.items.Add(toolBoxItemData4);
					toolBoxItemData4.SetParentNode(toolBoxItemData2);
					if (!flag)
					{
						break;
					}
				}
			}
		}
		toolBoxSource = toolBoxItemData;
		LogHelper.Info("ToolBoxData.LoadData(end)");
	}
}
