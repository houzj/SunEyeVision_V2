using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.XmlParser;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.XmlUi;
using Object = SunEyeVision.XmlParser.Object;
using SunEyeVision.DynamicObjectConfigControl;
using SunEyeVision.Data;
using SunEyeVision.Core;
using SunEyeVision.Utility;

namespace SunEyeVision.DynamicObjectConfigControl.GraphicsSetModuleControl;

internal class DisplayObjectForGraphicsSetDecorate : DisplayObjectDecorate
{
	public const string RelateWay = "RelateWay";

	public const string Region = "Region";

	public const string Status = "Status";

	private IEnumerable<SevIO> _OutputIO;

	private SevIO _StatusIO;

	private Tab RelateTab = null;

	private ICommand _ConfigCommand = null;

	public string StatusIoName => AppLocalizationService.UnDoTranslate("Status_" + ((DisplayObjectDecorate)this).NoSignName);

	public IEnumerable<SevIO> OutputIO
	{
		get
		{
			if (_OutputIO == null)
			{
				_OutputIO = ((DisplayObjectDecorate)this).Owner.Owner.Outputs.Where((SevIO p) => (p.Name.EndsWith("_" + ((DisplayObjectDecorate)this).NoSignName + "%") || p.Name.EndsWith("_" + ((DisplayObjectDecorate)this).Name + "%")) && (p.Name != ((DisplayObjectDecorate)this).Name || p.Name != StatusIoName));
			}
			return _OutputIO;
		}
	}

	public SevIO StatusIO
	{
		get
		{
			if (_StatusIO == null)
			{
				_StatusIO = ((DisplayObjectDecorate)this).Owner.Owner.Outputs.FirstOrDefault((SevIO p) => p.Name == StatusIoName);
			}
			return _StatusIO;
		}
	}

	public string RelateStr
	{
		get
		{
			List<string> list = new List<string>();
			int num = 0;
			foreach (SevIO item in OutputIO)
			{
				string text = item.SubscriptionInfo;
				if (string.IsNullOrEmpty(text))
				{
					text = item.GetSubscriptionInfo();
				}
				if (!string.IsNullOrEmpty(text))
				{
					if (OutputIO.Count() > 1)
					{
						text = GetInfo(num, text);
					}
					list.Add(text);
				}
				num++;
			}
			return string.Join(",", list);
		}
	}

	public ICommand ConfigCommand => _ConfigCommand ?? (_ConfigCommand = new DelegateCommand(ConfigCommandExecute));

	private string GetInfo(int i, string info)
	{
		info = ((i == 0) ? ((info.Last() != ')') ? ("(" + info) : info.Substring(0, info.Length - 1)) : ((info.First() != '(') ? (info + ")") : info.Substring(1, info.Length - 1)));
		return info;
	}

	private void ConfigCommandExecute()
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected Obj, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		//IL_00f2: Expected Obj, but got Unknown
		if (RelateTab == null)
		{
			RelateRoot instance = RelateRoot.GetInstance();
			Tab tab = instance.Items.OfType<Tab>().FirstOrDefault((Tab p) => p.Name == ((DisplayObjectDecorate)this).DecorateSource.TypeA);
			if (tab == null)
			{
				throw new Exception("类型异常");
			}
			RelateTab = tab.Clone<Tab>();
			RelateTab.SetParentNode(((DisplayObjectDecorate)this).Owner);
			ChangeTriger();
		}
		RelateTab.InitCollection();
		RelateTab.OnXmlLoaded();
		RelateTab.DoIniter();
		int num = ((AppLocalizationService.GetLangType() == "zh-cn") ? 350 : 500);
		ConfigWin configWin = new ConfigWin
		{
			Title = AppLocalizationService.GetLang("订阅配置")
		};
		ParamListView val = new ParamListView();
		((FrameworkElement)val).Width = num;
		((FrameworkElement)val).Height = 300.0;
		configWin.MainControl = (FrameworkElement)val;
		configWin.DataContext = RelateTab;
		configWin.Loaded += ConfigWindow_Loaded;
		configWin.ShowDialog();
		((NotifyPropertyChangedBase)this).OnPropertyChanged("RelateStr");
	}

	private void ConfigWindow_Loaded(object sender, RoutedEventArgs e)
	{
		GroupDisplayParam owner = ((DisplayObjectDecorate)this).Owner;
		AlgorithmTabRoot algorithmTabRoot = ((owner == null) ? null : owner.Owner?.Params.GetParamRoot());
		if (algorithmTabRoot != null && algorithmTabRoot.IsSubscribeInWindow)
		{
			algorithmTabRoot.IsSubscribeInWindow = false;
			algorithmTabRoot.IsSubscribeInWindow = true;
		}
		if (sender is Window window)
		{
			window.Loaded -= ConfigWindow_Loaded;
		}
	}

	private void ChangeTriger()
	{
		if (RelateTab == null)
		{
			return;
		}
		List<SevIO> allIO = GetAllIO();
		if (allIO.Count < 1)
		{
			throw new Exception("IO错误");
		}
		foreach (NameValueItem item in RelateTab.Collection)
		{
			switch (item.NameA)
			{
			case "Region":
				foreach (SunEyeVision.XmlParser.ParamTab.Trigger item2 in item.TriggersA)
				{
					foreach (SunEyeVision.XmlParser.ParamTab.Setter item3 in item2.SettersA)
					{
						item3.OperationParamsA = OutputIO.First().Name;
					}
				}
				foreach (SunEyeVision.XmlParser.ParamTab.Setter item4 in item.InitersA)
				{
					item4.OperationParamsA = OutputIO.First().Name;
				}
				continue;
			case "Status":
			{
				SevIO vmIO = allIO.FirstOrDefault((SevIO p) => p.Name == AppLocalizationService.UnDoTranslate("Status_" + ((DisplayObjectDecorate)this).Name));
				string operationParamsA = ((vmIO == null) ? StatusIoName : vmIO.Name);
				foreach (SunEyeVision.XmlParser.ParamTab.Trigger item5 in item.TriggersA)
				{
					foreach (SunEyeVision.XmlParser.ParamTab.Setter item6 in item5.SettersA)
					{
						item6.OperationParamsA = operationParamsA;
					}
				}
				foreach (SunEyeVision.XmlParser.ParamTab.Setter item7 in item.InitersA)
				{
					item7.OperationParamsA = operationParamsA;
				}
				continue;
			}
			case "RelateWay":
				continue;
			}
			SevIO vmIO2 = allIO.FirstOrDefault((SevIO p) => p.Name.ToLower().Contains(item.NameA.ToLower()));
			if (vmIO2 == null)
			{
				continue;
			}
			foreach (SunEyeVision.XmlParser.ParamTab.Trigger item8 in item.TriggersA)
			{
				foreach (SunEyeVision.XmlParser.ParamTab.Setter item9 in item8.SettersA)
				{
					item9.OperationParamsA = vmIO2.Name;
				}
			}
			foreach (SunEyeVision.XmlParser.ParamTab.Setter item10 in item.InitersA)
			{
				item10.OperationParamsA = vmIO2.Name;
			}
		}
	}

	internal List<SevIO> GetAllIO()
	{
		List<SevIO> list = new List<SevIO>();
		foreach (SevIO item in OutputIO)
		{
			list.AddRange(item.GetAllIO());
		}
		return list;
	}

	protected override void DeleteIOCommandExecute()
	{
		try
		{
			base.DeleteIOCommandExecute(); // 原厂反编译经基类显式转型调用 protected 成员，C# 直接写 base
			foreach (SevIO item in OutputIO)
			{
				((DisplayObjectDecorate)this).Owner.Owner.Outputs.Remove(item);
			}
			((DisplayObjectDecorate)this).Owner.Owner.Outputs.Remove(StatusIO);
			SetIoInfo();
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error(ex.Message);
		}
	}

	private void SetIoInfo()
	{
		if (((DisplayObjectDecorate)this).Owner is GroupDisplayParamForGraphicsSet groupDisplayParamForGraphicsSet)
		{
			groupDisplayParamForGraphicsSet.SetIOInfoToModule();
		}
	}

	protected override void NameChanding(string oldVal, string newVal)
	{
		if (string.IsNullOrEmpty(oldVal) || string.IsNullOrEmpty(newVal))
		{
			LogHelper.objLog.Error("oldVal or newVal is Null");
			return;
		}
		if (oldVal != null && oldVal.Contains('%'))
		{
			oldVal = oldVal.Substring(1, oldVal.Length - 2);
		}
		if (newVal != null && newVal.Contains('%'))
		{
			newVal = newVal.Substring(1, newVal.Length - 2);
		}
		try
		{
			foreach (SevIO item in OutputIO)
			{
				ChangeIoName(item, oldVal, newVal);
			}
			if (!OutputIO.Contains(StatusIO))
			{
				ChangeIoName(StatusIO, oldVal, newVal);
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error(ex.Message);
		}
	}

	protected override void NameChanded(string oldVal, string newVal)
	{
		try
		{
			ChangeMapping();
			ChangeTriger();
			SetIoInfo();
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error(ex.Message);
		}
	}

	internal void ChangeMapping()
	{
		List<SevIO> allIO = GetAllIO();
		foreach (Feature feature in ((DisplayObjectDecorate)this).DecorateSource.FeaturesA)
		{
			feature.MappingA = allIO.FirstOrDefault((SevIO p) => p.Name.ToLower().Contains(feature.NameA.ToLower()))?.Name;
			if (((DisplayObjectDecorate)this).ValueType == "circle" && (feature.NameA == "MajorRadius" || feature.NameA == "MinorRadius"))
			{
				feature.MappingA = allIO.FirstOrDefault((SevIO p) => p.Name.ToLower().Contains("radius"))?.Name;
			}
			if (feature.NameA.ToLower() == "Status".ToLower())
			{
				feature.MappingA = StatusIO.Name;
			}
			feature.InitSevIOs();
		}
		((DisplayObjectDecorate)this).DecorateSource.InitSevIOs();
	}

	private void ChangeIoName(SevIO io, string oldVal, string newVal)
	{
		foreach (SevIO child in io.Children)
		{
			ChangeIoName(child, oldVal, newVal);
		}
		io.Name = io.Name.Replace($"_{oldVal}%", $"_{newVal}%");
	}

	protected override void SetTabItemProperty(Tab cloneTab)
	{
		if (!(((DisplayObjectDecorate)this).DecorateSource.TypeA == "text") || cloneTab.CategorysA.Count <= 0)
		{
			return;
		}
		ObservableCollection<object> observableCollection = (cloneTab.CategorysA[0] as SunEyeVision.XmlParser.ParamTab.Category)?.ItemsA;
		if (observableCollection == null)
		{
			return;
		}
		foreach (object item in observableCollection)
		{
			if (item is ButtonSelecter buttonSelecter && (buttonSelecter.Name == "PositionX" || buttonSelecter.Name == "PositionY"))
			{
				buttonSelecter.CustomVisibleA = false;
			}
		}
	}
}
