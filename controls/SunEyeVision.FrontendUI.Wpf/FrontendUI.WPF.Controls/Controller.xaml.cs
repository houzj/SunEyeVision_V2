using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using SunEyeVision.FrontendUI.Wpf.Editors;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.FrontendUI.Wpf.Controls;

public sealed partial class Controller : BaseControl, IComponentConnector
{
	public const string _AllProcessKey = "AllProcess";

	public static readonly DependencyProperty ControlTypeSourceProperty = DependencyProperty.Register("ControlTypeSource", typeof(object), typeof(Controller), new PropertyMetadata(null, OnControlTypeSourceChanged));

	public static readonly DependencyProperty DataSourceProperty = DependencyProperty.Register("DataSource", typeof(object), typeof(Controller), new PropertyMetadata(null, OnDataSourceChanged));

	private string dataSourceInfo;

	public static readonly DependencyProperty ControlTypeProperty = DependencyProperty.Register("ControlType", typeof(ControllerType), typeof(Controller), new PropertyMetadata(ControllerType.Both));

	public static readonly DependencyProperty ButtonColorProperty = DependencyProperty.Register("ButtonColor", typeof(Brush), typeof(Controller), new PropertyMetadata((object)null));

	public static readonly DependencyProperty IconColorProperty = DependencyProperty.Register("IconColor", typeof(Brush), typeof(Controller), new PropertyMetadata((object)null));

	public static readonly DependencyProperty ButtonVisibleProperty = DependencyProperty.Register("ButtonVisible", typeof(bool), typeof(Controller), new PropertyMetadata(false));

	public object ControlTypeSource
	{
		get
		{
			return GetValue(ControlTypeSourceProperty);
		}
		set
		{
			SetValue(ControlTypeSourceProperty, value);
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

	[Editor(typeof(CurProcessInfoEditor), typeof(string))]
	public string DataSourceInfo
	{
		get
		{
			return dataSourceInfo;
		}
		set
		{
			dataSourceInfo = value;
			if (dataSourceInfo != null)
			{
				try
				{
					DataSource = VmSolution.Instance?[(dataSourceInfo == "AllProcess") ? "" : dataSourceInfo];
					return;
				}
				catch
				{
					return;
				}
			}
			DataSource = null;
		}
	}

	public ControllerType ControlType
	{
		get
		{
			return (ControllerType)GetValue(ControlTypeProperty);
		}
		set
		{
			SetValue(ControlTypeProperty, value);
		}
	}

	public Brush ButtonColor
	{
		get
		{
			return (Brush)GetValue(ButtonColorProperty);
		}
		set
		{
			SetValue(ButtonColorProperty, value);
		}
	}

	public Brush IconColor
	{
		get
		{
			return (Brush)GetValue(IconColorProperty);
		}
		set
		{
			SetValue(IconColorProperty, value);
		}
	}

	public bool ButtonVisible
	{
		get
		{
			return (bool)GetValue(ButtonVisibleProperty);
		}
		set
		{
			SetValue(ButtonVisibleProperty, value);
		}
	}

	private static void OnControlTypeSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Controller controller = (Controller)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (e.NewValue != null)
		{
			controller.ControlType = StringToControllerTypeConverts(newValue.ToString());
		}
		else
		{
			controller.ControlType = ControllerType.Both;
		}
	}

	private static void OnDataSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Controller controller = (Controller)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (newValue != null)
		{
			controller.dataSourceInfo = (((newValue as IVmFullPath).FullPath == "") ? "AllProcess" : (newValue as IVmFullPath).FullPath);
		}
		else
		{
			controller.dataSourceInfo = null;
		}
	}

	public Controller()
	{
		InitializeComponent();
		Loaded += Controller_Loaded;
	}

	protected override void PreInit()
	{
		base.PreInit();
		_propertyFilters = new string[9] { "Margin", "ButtonColor", "IconColor", "BorderBrush", "Size", "FitSize", "CurProcessInfo", "DataSourceInfo", "ControlType" };
	}

	private void Controller_Loaded(object sender, RoutedEventArgs e)
	{
		if (string.IsNullOrWhiteSpace(DataSourceInfo))
		{
			DataSourceInfo = "AllProcess";
		}
	}

	private void RunOnce_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			ISevRun vMRun;
			if ((vMRun = DataSource as ISevRun) != null && CheckRun(DataSource))
			{
				Task.Run(() =>
				{
					vMRun.Run();
				});
			}
		}
		catch
		{
		}
	}

	private bool CheckRun(object DataSource)
	{
		string message = "";
		if (DataSource is IVmSolution vmSolution && !vmSolution.CheckBeforeRun(ref message))
		{
			SevMessageBox.Show(message, MessageIcons.Error);
			return false;
		}
		return true;
	}

	private void ContinueAndStop_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			if (DataSource is ISevRun iVMRun && CheckRun(DataSource))
			{
				iVMRun.ContinuousRunEnable = !iVMRun.ContinuousRunEnable;
			}
		}
		catch
		{
		}
	}

	public static ControllerType StringToControllerTypeConverts(string controllerType)
	{
		ControllerType result = ControllerType.Both;
		if (!(controllerType == "OnlyRunOnce"))
		{
			if (controllerType == "OnlyContinueAndStop")
			{
				result = ControllerType.OnlyContinueAndStop;
			}
		}
		else
		{
			result = ControllerType.OnlyRunOnce;
		}
		return result;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}
}
