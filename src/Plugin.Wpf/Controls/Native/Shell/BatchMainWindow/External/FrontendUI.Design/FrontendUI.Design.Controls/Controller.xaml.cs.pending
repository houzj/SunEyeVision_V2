using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using Apps.Log;
using DesignerModifyDataSource;
using FrontendUI.Design.Editors;
using HandyControl.Interface;
using HnadyControl.CustomAttribute;
using VM.Controls;
using VM.Core;
using VMControls.Interface;

namespace FrontendUI.Design.Controls;

[ShowInDesignerAsDataSource("运行控制", "基础", IndexGroup = 3)]
[ShowInGroupGrid("Data Source", 1)]
[ShowInGroupGrid("Layout", 2)]
[ShowInGroupGrid("Lang_Appearance", 3)]
[ShowInPropertyGrid(CategoryNameA = "Data Source", PropertyNameA = "DataSourceInfo", DisplayNameA = "DataSourceInfo", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Data Source", PropertyNameA = "ControlType", DisplayNameA = "ControlType", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "ButtonColor", DisplayNameA = "ButtonColor", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "BorderBrush", DisplayNameA = "BorderBrush", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "IconColor", DisplayNameA = "IconColor", SortNumberA = 2)]
public sealed partial class Controller : BaseControl, IComponentConnector
{
	public const string _AllProcessKey = "AllProcess";

	public static readonly DependencyProperty DataSourceInfoProperty = DependencyProperty.Register("DataSourceInfo", typeof(string), typeof(Controller), new PropertyMetadata(string.Empty, OnDataSourceInfoChanged));

	public static readonly DependencyProperty ControlTypeProperty = DependencyProperty.Register("ControlType", typeof(ControllerType), typeof(Controller), new PropertyMetadata(ControllerType.Both));

	public static readonly DependencyProperty ButtonColorProperty = DependencyProperty.Register("ButtonColor", typeof(Brush), typeof(Controller), new PropertyMetadata((object)null));

	public static readonly DependencyProperty IconColorProperty = DependencyProperty.Register("IconColor", typeof(Brush), typeof(Controller), new PropertyMetadata((object)null));

	public static readonly DependencyProperty ControlTypeSourceProperty = DependencyProperty.Register("ControlTypeSource", typeof(object), typeof(Controller), new PropertyMetadata(null, OnControlTypeSourceChanged));

	public static readonly DependencyProperty DataSourceProperty = DependencyProperty.Register("DataSource", typeof(object), typeof(Controller), new PropertyMetadata(null, OnDataSourceChanged));

	[CustomEditor(typeof(ProcessInfoEditor))]
	public string DataSourceInfo
	{
		get
		{
			return (string)GetValue(DataSourceInfoProperty);
		}
		set
		{
			SetValue(DataSourceInfoProperty, value);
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

	public Controller()
	{
		InitializeComponent();
		Loaded += Controller_Loaded;
		HidePropertyLstA.Add(new FilterProperty("Font", "Font", "Lang_Appearance"));
	}

	private static void OnDataSourceInfoChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Controller controller = (Controller)d;
		string text = e.OldValue as string;
		if (e.NewValue is string text2)
		{
			try
			{
				string text3 = ((text2 == "AllProcess") ? "" : text2);
				controller.DataSource = VmSolution.Instance?[text3];
				controller.SetValueToXaml("DataSourceInfo", text3);
				return;
			}
			catch
			{
				return;
			}
		}
		controller.DataSource = null;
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
		object newValue = e.NewValue;
		if (newValue != null)
		{
			controller.DataSourceInfo = (((newValue as IVmFullPath).FullPath == "") ? "AllProcess" : (newValue as IVmFullPath).FullPath);
		}
		else
		{
			controller.DataSourceInfo = null;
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

	public override void CleanBindingInfo()
	{
		base.CleanBindingInfo();
		if (IsDesignMode && DataSourceInfo != null)
		{
			DataSourceInfo = null;
			SetValueToXaml("DataSourceInfo", null);
		}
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
			IVMRun vMRun;
			if ((vMRun = DataSource as IVMRun) != null && CheckRun(DataSource))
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
			HikMessageBox.Show(message, MessageIcons.Error);
			return false;
		}
		return true;
	}

	private void ContinueAndStop_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			if (DataSource is IVMRun iVMRun && CheckRun(DataSource))
			{
				iVMRun.ContinuousRunEnable = !iVMRun.ContinuousRunEnable;
			}
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}
}
