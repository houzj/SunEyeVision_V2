using System;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using System.Windows.Forms.Integration;
using System.Windows.Input;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.XmlUi;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.Frontend.Base.Interface;
using SunEyeVision.FrontendUI.Design.Common;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.FrontendUI.Design.Extension;
using SunEyeVision.FrontendUI.Design.Helper;
using SunEyeVision.FrontendUI.Design.Tool;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.Xml;
using SunEyeVision.PropertyGrid.CustomAttribute;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Controls.Wpf;

namespace SunEyeVision.FrontendUI.Design.Controls;

[ShowInGroupGrid("Data Source", 1)]
[ShowInGroupGrid("Layout", 2)]
[ShowInGroupGrid("Lang_Appearance", 3)]
public class CommandButton : BaseControl
{
	private CommonResource.CommandType _type = CommonResource.CommandType.ParameterConfiguration;

	private const string ParameterConfigurationValueType = "command";

	private const string ParameterResetValueType = "command2";

	private const int CommunicationMgrID = 11000;

	private const string ParameterConfigurationTypeKey = "ParameterSetting";

	private const string ParameterResetTypeKey = "ParameterReset";

	public static readonly DependencyProperty IsParamsEditStateProperty;

	public static readonly DependencyProperty ValueTypeSourceProperty;

	public static readonly DependencyProperty PressedProperty;

	private string _commandButtonContent = AppLocalizationService.GetLang("按钮");

	public static readonly DependencyProperty CommandButtonContentSourceProperty;

	public static readonly DependencyProperty DataSourceProperty;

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

	[ShowInPropertyGrid("CommandType", "Data Source", false, true, null, 99, 99, true)]
	public CommonResource.CommandType CommandType
	{
		get
		{
			return _type;
		}
		set
		{
			if (!object.Equals(_type, value))
			{
				_type = value;
				if (IsDesignMode)
				{
					BindingPath = null;
				}
				CommonResource.CommandType type = _type;
				if (type == CommonResource.CommandType.ParameterReset)
				{
					ValueType = "command2";
				}
				else
				{
					ValueType = "command";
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

	[ShowInPropertyGrid("CommandButtonContent", "Lang_Appearance", false, true, null, 99, 99, true)]
	[MaxLengthStringValidationRuleAttributes(1.0, 256.0, false, false, "")]
	public string CommandButtonContent
	{
		get
		{
			return _commandButtonContent;
		}
		set
		{
			if (!(_commandButtonContent == value))
			{
				_commandButtonContent = value;
				CommandButtonContentSource = value;
				OnPropertyChanged("CommandButtonContent");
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

	[ShowInPropertyGrid("BindingPath", "Data Source", false, true, null, 99, 99, true)]
	[CustomEditor(typeof(BindingPathEditor))]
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
				if (!string.IsNullOrEmpty(value))
				{
					DataSource = value;
				}
				else
				{
					DataSource = null;
				}
				if (IsDesignMode)
				{
					SetValueToXaml("BindingPath", value);
					OnPropertyChanged("BindingPath");
				}
			}
		}
	}

	static CommandButton()
	{
		IsParamsEditStateProperty = DependencyProperty.Register("IsParamsEditState", typeof(bool), typeof(CommandButton), new PropertyMetadata(true));
		ValueTypeSourceProperty = DependencyProperty.Register("ValueTypeSource", typeof(object), typeof(CommandButton), new PropertyMetadata(null, OnValueTypeSourceChanged));
		PressedProperty = DependencyProperty.Register("Pressed", typeof(bool), typeof(CommandButton), new PropertyMetadata(false));
		CommandButtonContentSourceProperty = DependencyProperty.Register("CommandButtonContentSource", typeof(object), typeof(CommandButton), new PropertyMetadata(null, OnCommandButtonContentSourceChanged));
		DataSourceProperty = DependencyProperty.Register("DataSource", typeof(object), typeof(CommandButton), new PropertyMetadata(null, OnDataSourceChanged));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(CommandButton));
	}

	public CommandButton()
	{
		ValueType = ((CommandType == CommonResource.CommandType.ParameterConfiguration) ? "command" : "command2");
		ShowPropertyLstA.Add(new FilterProperty("Background", "Background", "Lang_Appearance"));
		ShowPropertyLstA.Add(new FilterProperty("Foreground", "Foreground", "Lang_Appearance"));
		ShowPropertyLstA.Add(new FilterProperty("BorderBrush", "BorderBrush", "Lang_Appearance"));
		ShowPropertyLstA.Add(new FilterProperty("CornerRadius", "CornerRadius", "Lang_Appearance"));
		if (!this.IsInDesignMode())
		{
			SingletonBase<PermissionControlHepler>.Instance.OnPermissionControl(this);
		}
	}

	private static void OnValueTypeSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		CommandButton commandButton = (CommandButton)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (e.OldValue != null)
		{
		}
		if (e.NewValue != null)
		{
			commandButton._type = CommonResource.StringToCommandTypeConverts(newValue.ToString());
			commandButton.ValueType = ((commandButton._type == CommonResource.CommandType.ParameterConfiguration) ? "command" : "command2");
		}
		else
		{
			commandButton._type = CommonResource.CommandType.ParameterConfiguration;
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
					SevMessageBox.Show(SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("模块不存在"), MessageIcons.Warning, MessageButtons.NoButton, 1000u);
					return;
				}
				if (FrontendWindowData.Instance._paramsTabControl != null)
				{
					if (FrontendWindowData.Instance._paramsTabControl.Visibility == Visibility.Visible)
					{
						FrontendWindowData.Instance._paramsTabControl.Close();
					}
					FrontendWindowData.Instance._paramsTabControl.Closed -= ParamsConfigWithRender_Closed;
					FrontendWindowData.Instance._paramsTabControl = null;
				}
				Window parentWindow = FrontendWindowData.GetParentWindow(this);
				ParamsConfigWithRenderControlBaseShow(module, parentWindow, this);
				return;
			}
			if (BindingPath.Contains("ParameterReset"))
			{
				string text2 = BindingPath.Replace("ParameterReset", string.Empty);
				if (string.IsNullOrWhiteSpace(text2))
				{
					return;
				}
				if (!(SevSolution.Instance?[text2] is SevModule { Params: var moduleParam }))
				{
					SevMessageBox.Show(SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("模块不存在"), MessageIcons.Warning, MessageButtons.NoButton, 1000u);
					return;
				}
				AlgorithmTabRoot algorithmTabRoot = moduleParam?.GetParamRoot();
				if (algorithmTabRoot != null)
				{
					if (algorithmTabRoot.FindBaseNodeByName("CalculatorPro") is IBottomCommand bottomCommand)
					{
						bottomCommand.ExecuteFunction();
					}
					ResetLabelControlShow(text2);
				}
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
				ToolControl.CameraSet();
				return;
			}
			if (BindingPath.Equals("GlobalCommunicationManager"))
			{
				ToolControl.CommSetWithNoHide();
				return;
			}
			if (BindingPath.Equals("GlobalLightSourceManagement"))
			{
				ToolControl.LightSet();
				return;
			}
			if (BindingPath.Equals("GlobalVariableManagement"))
			{
				ToolControl.GlobalVariable();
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
			if (BindingPath.Equals("SaveSolution") && !((ISevSolution)SevSolution.Instance).IsSaving && !((ISevSolution)SevSolution.Instance).IsLoading && !SevSolution.Instance.IsRunning && !SevSolution.Instance.ContinuousRunEnable)
			{
				if (FrontendWindowData.Instance.IsCanSaveSolution())
				{
					FrontendWindowData.Instance.SaveSolutionExcute();
				}
				else
				{
					SevSolution.Save();
				}
			}
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	private static void ParamsConfigWithRenderControlBaseShow(SevModule module, Window curFrontendWindow, CommandButton commandButton = null)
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
		FrontendWindowData.Instance._paramsTabControl = paramsConfigWithResultViewControl;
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
		if (module != null && module.StrModuleName != null && module.StrModuleName.Equals("CalculatorModule"))
		{
			AlgorithmTabRoot algorithmTabRoot = module.Params?.GetParamRoot();
			if (algorithmTabRoot != null && algorithmTabRoot.FindBaseNodeByName("CalculatorPro") is IBottomCommand bottomCommand)
			{
				bottomCommand.ExecuteFunction();
			}
		}
	}

	public void OnClick(object sender, RoutedEventArgs e)
	{
		SevSolution.Instance.Run();
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
		Size = sizeInfo.NewSize;
		if (this.IsInDesignMode() && XamlObject != null)
		{
			XamlObject.XmlElement.SetAttribute("Size", string.Empty, Size.ToString());
		}
	}
}
