using System.Windows.Markup;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.Controls.Wpf.GlobalUI;

/// <summary>
/// 全局触发模块
/// GloablTiggleConfigeUI.xaml 的交互逻辑
/// </summary>
/// <summary>
/// GloablTriggleConfigUI
/// </summary>
public partial class GloablTriggleConfigUI : BaseWindow, IComponentConnector
{
	private AlgorithmTabRoot _paramConfig = null;

	private object _decorateSource;

	public AlgorithmTabRoot ParamsConfig
	{
		get
		{
			if (_paramConfig == null && _decorateSource != null)
			{
				_paramConfig = new AlgorithmTabRoot((_decorateSource as ISevModule).Params);
				_paramConfig.GetItemsValueUnit();
			}
			return _paramConfig;
		}
		set
		{
			if (_paramConfig != value)
			{
				_paramConfig = value;
				OnPropertyChanged("ParamsConfig");
			}
		}
	}

	public object DecorateSource
	{
		get
		{
			return _decorateSource;
		}
		set
		{
			if (_decorateSource != value)
			{
				_decorateSource = value;
				OnPropertyChanged("DecorateSource");
			}
		}
	}

	/// <summary>
	/// 初始化
	/// </summary>
	public GloablTriggleConfigUI(SevModule sevModule)
	{
		InitializeComponent();
		DecorateSource = sevModule;
	}

	public override void Close()
	{
		GlobalTriggerConfig.CacheTabRoot.Clear();
		base.Close();
	}
}
