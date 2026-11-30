using System.Windows.Markup;
using SunEyeVision.SourceParameter.ParamTab;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.Plugin.Wpf.Native.Numeric.Presentation.Controls;
using SunEyeVision.SourceModel.Model;
using SunEyeVision.SourceContracts;
using SunEyeVision.SourceCommon.Interface;

namespace SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls.GlobalUI;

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
				_paramConfig = new AlgorithmTabRoot((_decorateSource as IVmModule).Params);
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
	public GloablTriggleConfigUI(VmModule vmModule)
	{
		InitializeComponent();
		DecorateSource = vmModule;
	}

	public override void Close()
	{
		GlobalTriggerConfig.CacheTabRoot.Clear();
		base.Close();
	}
}
