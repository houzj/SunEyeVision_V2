using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Log;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.Core;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.FrontendUI.WPF.Controls;

public partial class BooleanParamControl : BaseControl, IComponentConnector
{
	private IParamItem _paramItem;

	public const string CValueType = "bool";

	public static readonly DependencyProperty TextSourceProperty = DependencyProperty.Register("DataSource", typeof(object), typeof(BooleanParamControl), new PropertyMetadata(null, OnDataSourceChanged));

	public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(bool?), typeof(BooleanParamControl), new PropertyMetadata(null, CallBack));

	public object DataSource
	{
		get
		{
			return GetValue(TextSourceProperty);
		}
		set
		{
			SetValue(TextSourceProperty, value);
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
				if (!string.IsNullOrEmpty(value))
				{
					DataSource = SevSolution.Instance?[value];
				}
				else
				{
					DataSource = null;
				}
			}
		}
	}

	public bool? Value
	{
		get
		{
			return (bool?)GetValue(ValueProperty);
		}
		set
		{
			SetValue(ValueProperty, value);
		}
	}

	public BooleanParamControl()
	{
		InitializeComponent();
		ValueType = "bool";
	}

	protected override void PreInit()
	{
		base.PreInit();
		_propertyFilters = new string[4] { "Margin", "Size", "BindingPath", "FitSize" };
	}

	protected override void OnDataContextChanged()
	{
		base.OnDataContextChanged();
		if (_paramItem != null)
		{
			_paramItem.SetValueCompleted -= SetValue_Completed;
		}
		if (BindingDataContext == null)
		{
			_paramItem = null;
			Value = false;
			return;
		}
		_paramItem = BindingDataContext.Value as IParamItem;
		if (_paramItem != null)
		{
			_paramItem.GetParamUnit();
			Value = bool.Parse(_paramItem.Value);
			_paramItem.SetValueCompleted += SetValue_Completed;
		}
	}

	private void SetValue_Completed(object sender, EventArgs e)
	{
		if (_paramItem != null)
		{
			_paramItem.GetParamUnit();
			Value = bool.Parse(_paramItem.Value);
		}
	}

	protected override void OnLoaded()
	{
		base.OnLoaded();
	}

	protected override void OnUnLoaded()
	{
		base.OnUnLoaded();
	}

	protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonUp(e);
		Value = !Value;
	}

	private void SetValue(bool value)
	{
		try
		{
			if (_paramItem != null)
			{
				_paramItem.Value = value.ToString();
				_paramItem.SetParamUnit();
				Dispatcher.Invoke(() =>
				{
					_paramItem.OnPropertyChanged("CurValueA");
				});
			}
			else
			{
				if (string.IsNullOrWhiteSpace(BindingPath))
				{
					return;
				}
				string bindingPath = BindingPath;
				string[] array = BindingPath.Split('.');
				if (array == null || array.Length < 4)
				{
					return;
				}
				int num = array.Length - 2;
				string text = "";
				for (int num2 = 0; num2 < num; num2++)
				{
					text = text + array[num2] + ".";
				}
				text = text.TrimEnd('.');
				if (string.IsNullOrWhiteSpace(text))
				{
					return;
				}
				object obj = SevSolution.Instance?[text];
				if (obj == null)
				{
					return;
				}
				string text2 = array[array.Length - 1];
				if (string.IsNullOrWhiteSpace(text2))
				{
					return;
				}
				ModuleParam obj2 = (obj as ISevModule).Params as ModuleParam;
				AlgorithmTabRoot algorithmTabRoot = ((obj2 != null) ? obj2.GetParamRoot() : null);
				if (algorithmTabRoot != null && algorithmTabRoot.FindBaseNodeByName(text2) is SunEyeVision.XmlParser.ParamTab.Boolean boolean)
				{
					boolean.GetParamUnit();
					if (boolean.CurValueA != value)
					{
						boolean.Value = value.ToString();
						boolean.SetParam();
					}
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
	}

	private void UpdateSource()
	{
		try
		{
			if (string.IsNullOrWhiteSpace(BindingPath))
			{
				return;
			}
			string bindingPath = BindingPath;
			string[] array = BindingPath.Split('.');
			if (array == null || array.Length < 4)
			{
				return;
			}
			int num = array.Length - 2;
			string text = "";
			for (int i = 0; i < num; i++)
			{
				text = text + array[i] + ".";
			}
			text = text.TrimEnd('.');
			if (string.IsNullOrWhiteSpace(text) || !(SevSolution.Instance?[text] is ISevModule { IsReady: var isReady } vmModule))
			{
				return;
			}
			WeakEventManager<ISevModule, EventArgs>.RemoveHandler(vmModule, "ModuleParamChanged", ModuleParamCallBack);
			WeakEventManager<ISevModule, EventArgs>.AddHandler(vmModule, "ModuleParamChanged", ModuleParamCallBack);
			string text2 = array[array.Length - 1];
			if (string.IsNullOrWhiteSpace(text2))
			{
				return;
			}
			AlgorithmTabRoot algorithmTabRoot = new AlgorithmTabRoot(vmModule.Params);
			if (algorithmTabRoot != null && algorithmTabRoot.FindBaseNodeByName(text2) is SunEyeVision.XmlParser.ParamTab.Boolean boolean)
			{
				boolean.GetParamUnit();
				if (boolean.CurValueA != Value)
				{
					Value = boolean.CurValueA;
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
	}

	private void ModuleParamCallBack(object sender, EventArgs e)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(BindingPath))
			{
				return;
			}
			string bindingPath = BindingPath;
			string[] array = BindingPath.Split('.');
			if (array == null || array.Length < 4)
			{
				return;
			}
			int num = array.Length - 2;
			string text = "";
			for (int i = 0; i < num; i++)
			{
				text = text + array[i] + ".";
			}
			text = text.TrimEnd('.');
			if (string.IsNullOrWhiteSpace(text) || !(SevSolution.Instance?[text] is ISevModule vmModule))
			{
				return;
			}
			string text2 = array[array.Length - 1];
			if (string.IsNullOrWhiteSpace(text2))
			{
				return;
			}
			if (e is ValueEventArgs e2)
			{
				string text3 = e2.Value as string;
				if (string.IsNullOrWhiteSpace(text3) || text2 != text3)
				{
					return;
				}
			}
			ModuleParam obj = vmModule.Params as ModuleParam;
			AlgorithmTabRoot algorithmTabRoot = ((obj != null) ? obj.GetParamRoot() : null);
			if (algorithmTabRoot != null && algorithmTabRoot.FindBaseNodeByName(text2) is SunEyeVision.XmlParser.ParamTab.Boolean { CurValueA: var curValueA } boolean && curValueA != Value)
			{
				Value = boolean.CurValueA;
			}
		}
		catch
		{
		}
	}

	private void RemoveSource()
	{
		ISevModule vmModule = GetSevModule();
		if (vmModule != null)
		{
			WeakEventManager<ISevModule, EventArgs>.RemoveHandler(vmModule, "ModuleParamChanged", ModuleParamCallBack);
			if (_paramItem != null)
			{
				_paramItem.SetValueCompleted -= SetValue_Completed;
			}
			_paramItem = null;
		}
	}

	private ISevModule GetSevModule()
	{
		ISevModule result = null;
		if (string.IsNullOrWhiteSpace(BindingPath))
		{
			return result;
		}
		string bindingPath = BindingPath;
		string[] array = BindingPath.Split('.');
		if (array == null || array.Length < 4)
		{
			return result;
		}
		int num = array.Length - 2;
		string text = "";
		for (int i = 0; i < num; i++)
		{
			text = text + array[i] + ".";
		}
		text = text.TrimEnd('.');
		if (string.IsNullOrWhiteSpace(text))
		{
			return result;
		}
		try
		{
			result = SevSolution.Instance?[text] as ISevModule;
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
		return result;
	}

	private static void OnDataSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		BooleanParamControl booleanParamControl = (BooleanParamControl)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
			booleanParamControl.RemoveSource();
		}
		if (newValue != null)
		{
			booleanParamControl._bingdingPath = newValue.ToString();
			booleanParamControl.UpdateSource();
		}
		else
		{
			booleanParamControl._bingdingPath = null;
		}
	}

	private static void CallBack(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is BooleanParamControl booleanParamControl)
		{
			bool flag = (bool)e.NewValue;
			bool? flag2 = (bool?)e.OldValue;
			if (flag2.HasValue && flag != flag2)
			{
				booleanParamControl.SetValue(flag);
			}
		}
	}
}
