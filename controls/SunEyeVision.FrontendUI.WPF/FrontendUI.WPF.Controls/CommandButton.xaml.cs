using System;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using System.Windows.Forms.Integration;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.Log;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.XmlUi;
using SunEyeVision.Frontend.Base.Interface;
using SunEyeVision.Frontend.Base.Utility;
using SunEyeVision.FrontendUI.WPF.Helper;
using SunEyeVision.Xml;
using ICSharpCode.WpfDesign.XamlDom;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Controls.Wpf;
using static SunEyeVision.Frontend.Base.Utility.Resource;

namespace SunEyeVision.FrontendUI.WPF.Controls;

public partial class CommandButton : BaseControl, IComponentConnector
{
	private const int MaxLen = 255;

	private CommandType _type = (CommandType)0;

	private const string ParameterConfigurationValueType = "command";

	private const string ParameterResetValueType = "command2";

	private const int CommunicationMgrID = 11000;

	private const string ParameterConfigurationTypeKey = "ParameterSetting";

	private const string ParameterResetTypeKey = "ParameterReset";

	public static readonly DependencyProperty IsParamsEditStateProperty = DependencyProperty.Register("IsParamsEditState", typeof(bool), typeof(CommandButton), new PropertyMetadata(true));

	public static readonly DependencyProperty ValueTypeSourceProperty = DependencyProperty.Register("ValueTypeSource", typeof(object), typeof(CommandButton), new PropertyMetadata(null, OnValueTypeSourceChanged));

	public static readonly DependencyProperty PressedProperty = DependencyProperty.Register("Pressed", typeof(bool), typeof(CommandButton), new PropertyMetadata(false));

	private string _commandButtonContent;

	public static readonly DependencyProperty CommandButtonContentSourceProperty = DependencyProperty.Register("CommandButtonContentSource", typeof(object), typeof(CommandButton), new PropertyMetadata(null, OnCommandButtonContentSourceChanged));

	public static readonly DependencyProperty DataSourceProperty = DependencyProperty.Register("DataSource", typeof(object), typeof(CommandButton), new PropertyMetadata(null, OnDataSourceChanged));

	public bool IsParamsEditState
	{
		get
		{
			return (bool)GetValue(IsParamsEditStateProperty);
		}
		set
		{
			SetValue(IsParamsEditStateProperty, value);
		}
	}

	public CommandType CommandType
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			return _type;
		}
		set
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Invalid comparison between Unknown and I4
			if (!object.Equals(_type, value))
			{
				_type = value;
				if (IsDesignMode)
				{
					BindingPath = null;
				}
				CommandType type = _type;
				if ((int)type == 1)
				{
					ValueType = "command2";
				}
				else
				{
					ValueType = "command";
				}
				if (!string.IsNullOrWhiteSpace(BindingPath) && ValueType.Equals("command2"))
				{
					BindingDataContext = BindingPath.FindDataSource(this);
				}
				OnPropertyChanged("CommandType");
			}
		}
	}

	public object ValueTypeSource
	{
		get
		{
			return GetValue(ValueTypeSourceProperty);
		}
		set
		{
			SetValue(ValueTypeSourceProperty, value);
		}
	}

	public bool Pressed
	{
		get
		{
			return (bool)GetValue(PressedProperty);
		}
		set
		{
			SetValue(PressedProperty, value);
		}
	}

	public string CommandButtonContent
	{
		get
		{
			return _commandButtonContent;
		}
		set
		{
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Expected Obj, but got Unknown
			if (!(_commandButtonContent == value))
			{
				if (!string.IsNullOrEmpty(value) && value.Length >= 255)
				{
					XamlPropertyValidationFunc.OnPropertyTransValidate(new object(), new PropertyTransValidateEventArgs("CommandButtonContent"));
					SevMessageBox.Show("Lang_ParamErr", "Lang_ContentLong", MessageIcons.Warning, isTranslate: true);
				}
				else
				{
					_commandButtonContent = value;
					CommandButtonContentSource = value;
					OnPropertyChanged("CommandButtonContent");
				}
			}
		}
	}

	public object CommandButtonContentSource
	{
		get
		{
			return GetValue(CommandButtonContentSourceProperty);
		}
		set
		{
			SetValue(CommandButtonContentSourceProperty, value);
		}
	}

	public object DataSource
	{
		get
		{
			return GetValue(DataSourceProperty);
		}
		set
		{
			SetValue(DataSourceProperty, value);
		}
	}

	public override string BindingPath
	{
		get
		{
			return base.BindingPath;
		}
		set
		{
			if (base.BindingPath != value)
			{
				base.BindingPath = value;
				SetValueToXaml("BindingPath", value);
				if (!string.IsNullOrEmpty(value))
				{
					DataSource = value;
				}
				else
				{
					DataSource = null;
				}
			}
		}
	}

	public CommandButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		InitializeComponent();
		ValueType = (((int)CommandType == 0) ? "command" : "command2");
	}

	private static void OnValueTypeSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		CommandButton commandButton = (CommandButton)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (e.OldValue != null)
		{
		}
		if (e.NewValue != null)
		{
			commandButton._type = Resource.StringToCommandTypeConverts(newValue.ToString());
			commandButton.ValueType = (((int)commandButton._type == 0) ? "command" : "command2");
		}
		else
		{
			commandButton._type = (CommandType)0;
			commandButton.ValueType = "command";
		}
	}

	private static void OnCommandButtonContentSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		CommandButton commandButton = (CommandButton)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue != null)
		{
			commandButton._commandButtonContent = newValue.ToString();
			commandButton.OnPropertyChanged("CommandButtonContent");
		}
		else
		{
			commandButton._commandButtonContent = null;
		}
	}

	private static void OnDataSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		CommandButton commandButton = (CommandButton)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue != null)
		{
			commandButton.BindingPath = newValue.ToString();
		}
	}

	protected override void PreInit()
	{
		base.PreInit();
		_propertyFilters = new string[11]
		{
			"Margin", "BindingPath", "Font", "CornerRadius", "BorderBrush", "Background", "CommandType", "CommandButtonContent", "Foreground", "Size",
			"FitSize"
		};
	}

	protected override void OnValueChanged()
	{
		base.OnValueChanged();
	}

	protected override void OnDataContextChanged()
	{
		base.OnDataContextChanged();
	}

	protected virtual void OnClick()
	{
		if (string.IsNullOrWhiteSpace(BindingPath))
		{
			return;
		}
		try
		{
			if (BindingPath.Contains("ParameterSetting"))
			{
				string text = BindingPath.Replace("ParameterSetting", string.Empty);
				if (string.IsNullOrWhiteSpace(text))
				{
					return;
				}
				if (!(SevSolution.Instance?[text] is SevModule module))
				{
					SevMessageBox.Show(ResourceBinding.FindResoure("模块不存在"), MessageIcons.Warning, MessageButtons.NoButton, 1000u);
					return;
				}
				if (FrontendWindowInstanceHelper._paramsTabControl != null)
				{
					if (FrontendWindowInstanceHelper._paramsTabControl.Visibility == Visibility.Visible)
					{
						FrontendWindowInstanceHelper._paramsTabControl.Close();
					}
					FrontendWindowInstanceHelper._paramsTabControl.Closed -= ParamsConfigWithRender_Closed;
					FrontendWindowInstanceHelper._paramsTabControl = null;
				}
				FrontendWindow frontendWindow = FrontendWindowInstanceHelper.GetFrontendWindow();
				ParamsConfigWithRenderControlBaseShow(module, frontendWindow, this);
				return;
			}
			if (BindingPath.Contains("ParameterReset"))
			{
				string text2 = BindingPath.Replace("ParameterReset", string.Empty);
				if (string.IsNullOrWhiteSpace(text2))
				{
					return;
				}
				if (!(SevSolution.Instance?[text2] is SevModule vmModule))
				{
					SevMessageBox.Show(ResourceBinding.FindResoure("模块不存在"), MessageIcons.Warning, MessageButtons.NoButton, 1000u);
					return;
				}
				if (new AlgorithmTabRoot(vmModule.Params)?.FindBaseNodeByName("CalculatorPro") is IBottomCommand bottomCommand)
				{
					bottomCommand.ExecuteFunction();
				}
				ResetLabelControlShow(text2);
				return;
			}
			if (BindingPath.Equals("AllCalculators"))
			{
				foreach (SevProcedure item in SevSolution.Instance.Modules.OfType<SevProcedure>())
				{
					if (item == null || item.Modules == null || item.Modules.Count == 0)
					{
						continue;
					}
					foreach (SevModule module2 in item.Modules)
					{
						if (module2 is SevModuleSet iMVSGroup)
						{
							ResetGroupCalculators(iMVSGroup);
						}
						else
						{
							ResetOneCalculators(module2);
						}
					}
				}
				ResetLabelControlShow();
				return;
			}
			if (BindingPath.Equals("GlobalCameraManager"))
			{
				if (FrontendWindowInstanceHelper._showGlobalCameraManagerAction != null)
				{
					FrontendWindowInstanceHelper._showGlobalCameraManagerAction?.Invoke();
				}
				else
				{
					ToolControl.CameraSet();
				}
				return;
			}
			if (BindingPath.Equals("GlobalCommunicationManager"))
			{
				if (FrontendWindowInstanceHelper._showGlobalCommunicationSetAction != null)
				{
					FrontendWindowInstanceHelper._showGlobalCommunicationSetAction?.Invoke();
				}
				else
				{
					ToolControl.CommSetWithNoHide();
				}
				return;
			}
			if (BindingPath.Equals("GlobalLightSourceManagement"))
			{
				if (FrontendWindowInstanceHelper._showGlobalLightSourceManagementAction != null)
				{
					FrontendWindowInstanceHelper._showGlobalLightSourceManagementAction?.Invoke();
				}
				else
				{
					ToolControl.LightSet();
				}
				return;
			}
			if (BindingPath.Equals("GlobalVariableManagement"))
			{
				if (FrontendWindowInstanceHelper._showGlobalVariableManagementAction != null)
				{
					FrontendWindowInstanceHelper._showGlobalVariableManagementAction?.Invoke();
				}
				else
				{
					ToolControl.GlobalVariable();
				}
				return;
			}
			if (BindingPath.Equals("UILogManager"))
			{
				UILogManager uILogManager = new UILogManager();
				uILogManager.ShowDialog();
				return;
			}
			if (BindingPath.Equals("AllDataQueueModules"))
			{
				foreach (SevModule item2 in SevSolution.Instance.Modules.Where((SevModule w) => w.StrModuleName.Equals("DataQueueModule")))
				{
					ISevModule vmModule2;
					if (item2 != null && (vmModule2 = item2) != null)
					{
						((IUserStringData)vmModule2.Params)["Clear"] = "1";
					}
				}
				return;
			}
			if (BindingPath.Equals("SaveSolution") && !SevSolution.Instance.IsRunning && !SevSolution.Instance.ContinuousRunEnable)
			{
				SevSolution.Save();
			}
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
	}

	private static void ParamsConfigWithRenderControlBaseShow(SevModule module, FrontendWindow curFrontendWindow, CommandButton commandButton = null)
	{
		ParamsConfigWithResultViewControl paramsConfigWithResultViewControl = new ParamsConfigWithResultViewControl
		{
			ModuleSource = module
		};
		if (module is SevModuleSet)
		{
			AlgorithmTabRoot algorithmTabRoot = module.Params.Data as AlgorithmTabRoot;
			BaseNode source = algorithmTabRoot.FindBaseNodeByName(SevModuleExtern.GroupParamsName);
			Binding binding = new Binding("SelectedModule")
			{
				Source = source
			};
			paramsConfigWithResultViewControl.ChangeResultViewModuleSourceBinding(binding);
		}
		paramsConfigWithResultViewControl.Width = 1080.0;
		paramsConfigWithResultViewControl.Height = 600.0;
		paramsConfigWithResultViewControl.Title = module.Name;
		paramsConfigWithResultViewControl.Closed += ParamsConfigWithRender_Closed;
		if (curFrontendWindow != null)
		{
			paramsConfigWithResultViewControl.Owner = curFrontendWindow;
		}
		if (commandButton != null)
		{
			paramsConfigWithResultViewControl.SetBinding(ParamsConfigWithResultViewControl.IsParamsEditStateProperty, new Binding("IsParamsEditState")
			{
				Source = commandButton
			});
		}
		ElementHost.EnableModelessKeyboardInterop(paramsConfigWithResultViewControl);
		paramsConfigWithResultViewControl.Show();
		FrontendWindowInstanceHelper._paramsTabControl = paramsConfigWithResultViewControl;
	}

	private static void ParamsConfigWithRender_Closed(object sender, EventArgs e)
	{
		ParamsConfigWithResultViewControl paramsConfigWithResultViewControl = sender as ParamsConfigWithResultViewControl;
		ISevModule moduleSource = paramsConfigWithResultViewControl.ModuleSource;
		if (moduleSource is ISevModuleSet)
		{
			AlgorithmTabRoot algorithmTabRoot = (moduleSource as SevModule).Params.Data as AlgorithmTabRoot;
			BaseNode baseNode = algorithmTabRoot.FindBaseNodeByName(SevModuleExtern.GroupParamsName);
			(baseNode as IResetConfig)?.ResetModule();
		}
	}

	private void ResetLabelControlShow(string moduleFullName = "")
	{
		((IControlsActionHelper)ControlsActionHelper.Instance).OnControlsActionChanged("Label", "ResetLabelControlShow", moduleFullName);
	}

	protected override void OnMouseUp(MouseButtonEventArgs e)
	{
		base.OnMouseUp(e);
		if (Pressed)
		{
			Pressed = false;
			if (e.ClickCount == 1)
			{
				OnClick();
			}
		}
	}

	protected override void OnMouseDown(MouseButtonEventArgs e)
	{
		base.OnMouseDown(e);
		if (e.ChangedButton == MouseButton.Left)
		{
			Pressed = true;
		}
	}

	private void ResetGroupCalculators(SevModuleSet iMVSGroup)
	{
		if (iMVSGroup == null)
		{
			return;
		}
		foreach (SevModule module in iMVSGroup.Modules)
		{
			if (module is SevModuleSet iMVSGroup2)
			{
				ResetGroupCalculators(iMVSGroup2);
			}
			else
			{
				ResetOneCalculators(module);
			}
		}
	}

	private void ResetOneCalculators(SevModule module)
	{
		if (module != null && module.StrModuleName != null && module.StrModuleName.Equals("CalculatorModule") && new AlgorithmTabRoot(module.Params)?.FindBaseNodeByName("CalculatorPro") is IBottomCommand bottomCommand)
		{
			bottomCommand.ExecuteFunction();
		}
	}
}
