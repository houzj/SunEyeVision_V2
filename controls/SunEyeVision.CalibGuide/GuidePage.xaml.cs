using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Controls.Wpf.Base;
using SunEyeVision.Controls.Wpf.CalibGuide;
using SunEyeVision.Controls.Wpf.DataForUI;
using SunEyeVision.Controls.Wpf.GlobalUI;

namespace SunEyeVision.CalibGuide;

public partial class GuidePage : UserControl, INotifyPropertyChanged, IGuidePage, IDisposable, IComponentConnector
{
	public static readonly DependencyProperty CurGuideStepProperty = DependencyProperty.Register("CurGuideStep", typeof(CalibrationGuideStep), typeof(GuidePage), new PropertyMetadata(CalibrationGuideStep.ConfigureNetworkCommunication));

	private bool _IsCommunicationConfigOK = false;

	public static readonly DependencyProperty IsImageSourceConfigOKProperty = DependencyProperty.Register("IsImageSourceConfigOK", typeof(bool), typeof(GuidePage), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsMeasure, UpdateImageStatus));

	private bool _IsMethodConfigOK = false;

	private bool _CanChangeMode = false;

	public static readonly DependencyProperty CanEditProperty = DependencyProperty.Register("CanEdit", typeof(bool), typeof(GuidePage), new PropertyMetadata(false));

	public static readonly DependencyProperty OwnerProperty = DependencyProperty.Register("Owner", typeof(object), typeof(GuidePage), new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.AffectsMeasure, UpdateOwner));

	public static readonly DependencyProperty CurDiagramProperty = DependencyProperty.Register("CurDiagram", typeof(object), typeof(GuidePage), new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.AffectsMeasure, UpdateData));

	private bool isAutoLoad = false;

	public CalibrationGuideStep CurGuideStep
	{
		get
		{
			return (CalibrationGuideStep)GetValue(CurGuideStepProperty);
		}
		set
		{
			CalibrationGuideStep oldStep = (CalibrationGuideStep)GetValue(CurGuideStepProperty);
			SetValue(CurGuideStepProperty, value);
			OnPropertyChanged("CurGuideStep");
			if (isAutoLoad)
			{
				return;
			}
			Dispatcher.Invoke(() =>
			{
				SelectCalibModu(value);
				if (oldStep == CalibrationGuideStep.SelectImageSource && value == CalibrationGuideStep.SelectCalibrationMethodOrMappingMethod)
				{
					RunOnceByDefault();
				}
			});
			OnPropertyChanged("IsConfigOK");
			if (CurDiagram != null && CurDiagram is SevProcedureDecorator { DecorateSource: ISevProcedure { CalibrationData: not null, CalibrationData: CalibrationGuideData calibrationData } })
			{
				calibrationData.GuideStep = (int)GetValue(CurGuideStepProperty);
			}
		}
	}

	public bool IsConfigOK
	{
		get
		{
			bool flag = false;
			switch (CurGuideStep)
			{
			case CalibrationGuideStep.ConfigureNetworkCommunication:
				flag = _IsCommunicationConfigOK;
				gbSelectImageSource.IsEnabled = flag;
				if (!flag)
				{
					gbSelectCalibrationMethodOrMappingMethod.IsEnabled = flag;
					gbViewResults.IsEnabled = flag;
				}
				break;
			case CalibrationGuideStep.SelectImageSource:
				flag = IsImageSourceConfigOK && _IsCommunicationConfigOK;
				gbSelectCalibrationMethodOrMappingMethod.IsEnabled = flag;
				if (!flag)
				{
					gbViewResults.IsEnabled = flag;
				}
				break;
			case CalibrationGuideStep.SelectCalibrationMethodOrMappingMethod:
				flag = _IsMethodConfigOK && IsImageSourceConfigOK && _IsCommunicationConfigOK;
				gbViewResults.IsEnabled = flag;
				break;
			}
			if (gbViewResults == null)
			{
				CanChangeMode = false;
			}
			else if (gbViewResults.IsEnabled)
			{
				CanChangeMode = true;
			}
			else
			{
				CanChangeMode = false;
			}
			return flag;
		}
	}

	public bool IsCommunicationConfigOK
	{
		get
		{
			return _IsCommunicationConfigOK;
		}
		set
		{
			if (_IsCommunicationConfigOK != value)
			{
				_IsCommunicationConfigOK = value;
				OnPropertyChanged("IsCommunicationConfigOK");
				OnPropertyChanged("IsConfigOK");
			}
		}
	}

	public bool IsImageSourceConfigOK
	{
		get
		{
			return (bool)GetValue(IsImageSourceConfigOKProperty);
		}
		set
		{
			SetValue(IsImageSourceConfigOKProperty, value);
			OnPropertyChanged("IsImageSourceConfigOK");
		}
	}

	public bool IsMethodConfigOK
	{
		get
		{
			return _IsMethodConfigOK;
		}
		set
		{
			if (_IsMethodConfigOK != value)
			{
				_IsMethodConfigOK = value;
				OnPropertyChanged("IsMethodConfigOK");
				OnPropertyChanged("IsConfigOK");
			}
		}
	}

	public bool CanChangeMode
	{
		get
		{
			return _CanChangeMode;
		}
		set
		{
			if (_CanChangeMode != value)
			{
				_CanChangeMode = value;
				OnPropertyChanged("CanChangeMode");
			}
		}
	}

	public ISevProcedure CurrentDiagram { get; set; } = null;

	public bool CanEdit
	{
		get
		{
			return (bool)GetValue(CanEditProperty);
		}
		set
		{
			SetValue(CanEditProperty, value);
		}
	}

	public object Owner
	{
		get
		{
			return GetValue(OwnerProperty);
		}
		set
		{
			SetValue(OwnerProperty, value);
		}
	}

	public object CurDiagram
	{
		get
		{
			return GetValue(CurDiagramProperty);
		}
		set
		{
			SetValue(CurDiagramProperty, value);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged(string proName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(proName));
		}
	}

	public GuidePage()
	{
		InitializeComponent();
		pageCalibrationMethod.NotifyGlobalTrigger -= pageCommunicationConfig.NotifyGlobalTrigger;
		pageCalibrationMethod.NotifyGlobalTrigger += pageCommunicationConfig.NotifyGlobalTrigger;
	}

	private void SelectCalibModu(CalibrationGuideStep value)
	{
		if (value != CalibrationGuideStep.ViewResults || CurrentDiagram == null || CurrentDiagram.CalibrationData == null)
		{
			return;
		}
		ISevModule vmModule = null;
		if (!(CurrentDiagram.CalibrationData is CalibrationGuideData calibrationGuideData))
		{
			return;
		}
		switch (calibrationGuideData.CalibrationType)
		{
		case 0:
			vmModule = (from a in CurrentDiagram.Children.OfType<ISevModule>()
				where a.ModuleTypeName.Equals("IMVSCalibBoardCalibModu")
				select a).FirstOrDefault();
			break;
		case 1:
			if (calibrationGuideData.CalibrationWay == 0)
			{
				vmModule = (from a in CurrentDiagram.Children.OfType<ISevModule>()
					where a.ModuleTypeName.Equals("IMVSNImageCalibModu")
					select a).FirstOrDefault();
			}
			else if (calibrationGuideData.CalibrationWay == 1)
			{
				vmModule = (from a in CurrentDiagram.Children.OfType<ISevModule>()
					where a.ModuleTypeName.Equals("IMVSNPointCalibModu")
					select a).FirstOrDefault();
			}
			break;
		case 2:
			vmModule = (from a in CurrentDiagram.Children.OfType<ISevModule>()
				where a.ModuleTypeName.Equals("IMVSMapCalibModu")
				select a).FirstOrDefault();
			break;
		}
		if (vmModule != null && Owner != null && Owner is DiagramArea diagramArea)
		{
			diagramArea.SelectedItem = vmModule;
		}
	}

	private static void UpdateImageStatus(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as GuidePage).OnPropertyChanged("IsConfigOK");
	}

	private void Init()
	{
		CurGuideStep = CalibrationGuideStep.ConfigureNetworkCommunication;
	}

	private void GuideButton_OnClick(object sender, RoutedEventArgs e)
	{
		if (sender is GuideButton guideButton)
		{
			ModifyCurStep(guideButton);
		}
	}

	private void ModifyCurStep(GuideButton guideButton)
	{
		if (guideButton.CalibrationGuideStep != CurGuideStep)
		{
			switch (CurGuideStep)
			{
			case CalibrationGuideStep.ConfigureNetworkCommunication:
				gbConfigureNetworkCommunication.IsCurrentStep = false;
				break;
			case CalibrationGuideStep.SelectImageSource:
				gbSelectImageSource.IsCurrentStep = false;
				break;
			case CalibrationGuideStep.SelectCalibrationMethodOrMappingMethod:
				gbSelectCalibrationMethodOrMappingMethod.IsCurrentStep = false;
				break;
			case CalibrationGuideStep.ViewResults:
				gbViewResults.IsCurrentStep = false;
				break;
			}
			guideButton.IsCurrentStep = true;
			CurGuideStep = guideButton.CalibrationGuideStep;
		}
	}

	private void LastStep_OnClick(object sender, RoutedEventArgs e)
	{
		switch (CurGuideStep)
		{
		case CalibrationGuideStep.SelectImageSource:
			gbConfigureNetworkCommunication.IsCurrentStep = true;
			gbSelectImageSource.IsCurrentStep = false;
			CurGuideStep = CalibrationGuideStep.ConfigureNetworkCommunication;
			break;
		case CalibrationGuideStep.SelectCalibrationMethodOrMappingMethod:
			gbSelectImageSource.IsCurrentStep = true;
			gbSelectCalibrationMethodOrMappingMethod.IsCurrentStep = false;
			CurGuideStep = CalibrationGuideStep.SelectImageSource;
			break;
		case CalibrationGuideStep.ViewResults:
			gbSelectCalibrationMethodOrMappingMethod.IsCurrentStep = true;
			gbViewResults.IsCurrentStep = false;
			CurGuideStep = CalibrationGuideStep.SelectCalibrationMethodOrMappingMethod;
			break;
		}
	}

	private void NextStep_OnClick(object sender, RoutedEventArgs e)
	{
		switch (CurGuideStep)
		{
		case CalibrationGuideStep.ConfigureNetworkCommunication:
			gbSelectImageSource.IsEnabled = true;
			gbSelectImageSource.IsCurrentStep = true;
			gbConfigureNetworkCommunication.IsCurrentStep = false;
			CurGuideStep = CalibrationGuideStep.SelectImageSource;
			break;
		case CalibrationGuideStep.SelectImageSource:
			gbSelectCalibrationMethodOrMappingMethod.IsEnabled = true;
			gbSelectCalibrationMethodOrMappingMethod.IsCurrentStep = true;
			gbSelectImageSource.IsCurrentStep = false;
			CurGuideStep = CalibrationGuideStep.SelectCalibrationMethodOrMappingMethod;
			break;
		case CalibrationGuideStep.SelectCalibrationMethodOrMappingMethod:
			gbViewResults.IsEnabled = true;
			gbViewResults.IsCurrentStep = true;
			gbSelectCalibrationMethodOrMappingMethod.IsCurrentStep = false;
			CurGuideStep = CalibrationGuideStep.ViewResults;
			break;
		}
	}

	private void RunOnceByDefault()
	{
	}

	private void UpdateResult(string reportData)
	{
		Dispatcher.Invoke(() =>
		{
			if (CurrentDiagram != null && CurrentDiagram.CalibrationData != null)
			{
				bool? flag = false;
				CalibrationGuideData data = CurrentDiagram.CalibrationData as CalibrationGuideData;
				switch (data.CalibrationType)
				{
				case 0:
					if (reportData.Equals(data.TriggerSignal))
					{
						data.Signals.Clear();
						flag = null;
					}
					break;
				case 1:
					if (reportData.Equals(data.StartSignalInput))
					{
						data.Signals.Clear();
						flag = true;
					}
					else if (data.Signals.Count > 0)
					{
						SignalResults signalResults2 = data.Signals[data.Signals.Count - 1] as SignalResults;
						if (signalResults2.ResultStatus == "OK")
						{
							int calibTimes = GetCalibTimes();
							if (reportData.Equals(data.EndSignalInput))
							{
								flag = data.Signals.Count == calibTimes + 1 || (data.Signals.Count == calibTimes + 2 && (from SignalResults a in data.Signals
									where a.SignalContent.StartsWith(data.TeachSignalInput)
									select a).Count() == 1);
							}
							else if (reportData.StartsWith(data.TeachSignalInput))
							{
								flag = ((data.Signals.Count > calibTimes + 1 || !(data.Signals[0] as SignalResults).SignalContent.Equals(data.StartSignalInput) || (from SignalResults a in data.Signals
									where a.SignalContent.StartsWith(data.TeachSignalInput)
									select a).Count() != 0) ? new bool?(false) : ((bool?)null));
							}
							else if (reportData.StartsWith(data.CalibrationSignalInput))
							{
								flag = ((data.Signals.Count > 0 && (data.Signals.Count < calibTimes + 1 || (data.Signals.Count < calibTimes + 2 && (from SignalResults a in data.Signals
									where a.SignalContent.StartsWith(data.TeachSignalInput)
									select a).Count() == 1)) && (data.Signals[0] as SignalResults).SignalContent.Equals(data.StartSignalInput)) ? ((bool?)null) : new bool?(false));
							}
						}
					}
					break;
				case 2:
					if (reportData.StartsWith(data.CameraOneTriggerSignal))
					{
						data.Signals.Clear();
						flag = null;
					}
					else if (data.Signals.Count > 0)
					{
						SignalResults signalResults = data.Signals[data.Signals.Count - 1] as SignalResults;
						if (signalResults.ResultStatus == "OK")
						{
							if (reportData.StartsWith(data.CameraTwoTriggerSignal))
							{
								if ((data.Signals.Count == 1 && (data.Signals[0] as SignalResults).SignalContent.StartsWith(data.CameraOneTriggerSignal)) || (data.Signals.Count == 2 && (data.Signals[0] as SignalResults).SignalContent.StartsWith(data.CameraOneTriggerSignal) && (data.Signals[1] as SignalResults).SignalContent.StartsWith(data.ReflectTeachSignal)))
								{
									flag = null;
								}
							}
							else if (reportData.StartsWith(data.ReflectTeachSignal) && ((data.Signals.Count == 2 && (data.Signals[0] as SignalResults).SignalContent.StartsWith(data.CameraOneTriggerSignal) && (data.Signals[1] as SignalResults).SignalContent.StartsWith(data.CameraTwoTriggerSignal)) || (data.Signals.Count == 1 && (data.Signals[0] as SignalResults).SignalContent.StartsWith(data.CameraOneTriggerSignal))))
							{
								flag = null;
							}
						}
					}
					break;
				}
				data.Signals.Add(new SignalResults
				{
					Index = data.Signals.Count + 1,
					SignalContent = reportData,
					ResultStatus = ((!flag.HasValue) ? "" : ((flag == true) ? "OK" : "NG"))
				});
			}
		});
	}

	private int GetCalibTimes()
	{
		return pageCalibrationMethod.GetCalibTimes();
	}

	private static void UpdateOwner(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as GuidePage).Update(e.NewValue);
	}

	private void Update(object owner)
	{
		pageImageSource.Owner = owner;
		pageCalibrationMethod.Owner = owner;
	}

	private static void UpdateData(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as GuidePage).Load(e.NewValue);
	}

	private void Load(object newValue)
	{
		if (newValue == null || !(newValue is SevProcedureDecorator))
		{
			return;
		}
		CurrentDiagram = (newValue as SevProcedureDecorator).DecorateSource as ISevProcedure;
		if (CurrentDiagram == null || CurrentDiagram.CalibrationData == null)
		{
			return;
		}
		CanEdit = true;
		CalibrationGuideData data = CurrentDiagram.CalibrationData as CalibrationGuideData;
		if (data == null)
		{
			return;
		}
		CurrentDiagram.NeedGetAllModulesCallBack = data.NeedGetAllModulesCallBack;
		pageCommunicationConfig.IsLoading = true;
		(CurrentDiagram as ISevModule).ModuleResultCallBackArrived -= OnPreduceResultCallBackArrived;
		(CurrentDiagram as ISevModule).ModuleResultCallBackArrived += OnPreduceResultCallBackArrived;
		SevProcedure obj = CurrentDiagram as SevProcedure;
		obj.UpdateResult = (SevProcedure.UpdateCalibResult)Delegate.Remove(obj.UpdateResult, new SevProcedure.UpdateCalibResult(UpdateResult));
		SevProcedure obj2 = CurrentDiagram as SevProcedure;
		obj2.UpdateResult = (SevProcedure.UpdateCalibResult)Delegate.Combine(obj2.UpdateResult, new SevProcedure.UpdateCalibResult(UpdateResult));
		List<ISevModule> list = (from a in CurrentDiagram.Children.OfType<ISevModule>()
			where a.ModuleTypeName == "SendDatasModule"
			select a).ToList();
		foreach (ISevModule item2 in list)
		{
			item2.ModuleResultCallBackArrived -= OnModuleResultCallBackArrived;
			item2.ModuleResultCallBackArrived += OnModuleResultCallBackArrived;
		}
		MultiBinding multiBinding = new MultiBinding();
		List<SevModule> list2 = (from a in CurrentDiagram.Children.OfType<SevModule>()
			where a.StrModuleName == "ImageSourceModule"
			select a).ToList();
		foreach (SevModule item3 in list2)
		{
			Binding item = new Binding("IsReady")
			{
				Source = item3,
				Mode = BindingMode.OneWay
			};
			multiBinding.Bindings.Add(item);
			multiBinding.Converter = new ImageSourceConfigOKConverter();
			multiBinding.Mode = BindingMode.OneWay;
		}
		BindingOperations.ClearBinding(this, IsImageSourceConfigOKProperty);
		SetBinding(IsImageSourceConfigOKProperty, multiBinding);
		switch (data.CalibrationType)
		{
		case 0:
			tilteStatic.Visibility = Visibility.Visible;
			titleDynamic.Visibility = Visibility.Collapsed;
			titleReflect.Visibility = Visibility.Collapsed;
			break;
		case 1:
			tilteStatic.Visibility = Visibility.Collapsed;
			titleDynamic.Visibility = Visibility.Visible;
			titleReflect.Visibility = Visibility.Collapsed;
			break;
		case 2:
			tilteStatic.Visibility = Visibility.Collapsed;
			titleDynamic.Visibility = Visibility.Collapsed;
			titleReflect.Visibility = Visibility.Visible;
			break;
		}
		isAutoLoad = true;
		pageCommunicationConfig.DataContext = data;
		pageCommunicationConfig.CurDiagram = CurrentDiagram;
		pageImageSource.DataContext = data;
		pageImageSource.CurrentDiagram = CurrentDiagram;
		pageCalibrationMethod.IsAutoLoad = true;
		pageCalibrationMethod.DataContext = data;
		pageCalibrationMethod.CalibrationModules = data.CalibrationModules;
		foreach (CalibrationModule calibrationModule in pageCalibrationMethod.CalibrationModules)
		{
			calibrationModule.ModuleChanged -= pageCalibrationMethod.ModuleChanged;
			calibrationModule.ModuleChanged += pageCalibrationMethod.ModuleChanged;
		}
		pageCalibrationMethod.CurrentDiagram = CurrentDiagram;
		pageResultsView.DataContext = data;
		pageResultsView.CurrentDiagram = CurrentDiagram;
		pageResultsView.CalibrationMatrix = data.CalibrationMatrix;
		pageCommunicationConfig.preStartString = data.StartSignalInput;
		pageCommunicationConfig.preCalibrationString = data.CalibrationSignalInput;
		pageCommunicationConfig.preTeachString = data.TeachSignalInput;
		pageCommunicationConfig.preEndString = data.EndSignalInput;
		pageCommunicationConfig.preCameraOneString = data.CameraOneTriggerSignal;
		pageCommunicationConfig.preCameraTwoString = data.CameraTwoTriggerSignal;
		pageCommunicationConfig.preReflectTeachString = data.ReflectTeachSignal;
		Task.Run(() =>
		{
			while (((ISevSolution)SevSolution.Instance).IsLoading)
			{
				Thread.Sleep(100);
			}
			Dispatcher.Invoke(() =>
			{
				GlobalCommunication.UpdateGlobalCommunicationDevices = (GlobalCommunication.UpdateDevices)Delegate.Remove(GlobalCommunication.UpdateGlobalCommunicationDevices, new GlobalCommunication.UpdateDevices(pageCommunicationConfig.GetDevices));
				GlobalCommunication.UpdateGlobalCommunicationDevices = (GlobalCommunication.UpdateDevices)Delegate.Combine(GlobalCommunication.UpdateGlobalCommunicationDevices, new GlobalCommunication.UpdateDevices(pageCommunicationConfig.GetDevices));
				pageCommunicationConfig.GetDevices();
				switch (CurGuideStep)
				{
				case CalibrationGuideStep.ConfigureNetworkCommunication:
					gbConfigureNetworkCommunication.IsCurrentStep = false;
					break;
				case CalibrationGuideStep.SelectImageSource:
					gbSelectImageSource.IsCurrentStep = false;
					break;
				case CalibrationGuideStep.SelectCalibrationMethodOrMappingMethod:
					gbSelectCalibrationMethodOrMappingMethod.IsCurrentStep = false;
					break;
				case CalibrationGuideStep.ViewResults:
					gbViewResults.IsCurrentStep = false;
					break;
				}
				CurGuideStep = (CalibrationGuideStep)data.GuideStep;
				switch (CurGuideStep)
				{
				case CalibrationGuideStep.ConfigureNetworkCommunication:
					gbConfigureNetworkCommunication.IsCurrentStep = true;
					break;
				case CalibrationGuideStep.SelectImageSource:
					gbSelectImageSource.IsCurrentStep = true;
					break;
				case CalibrationGuideStep.SelectCalibrationMethodOrMappingMethod:
					gbSelectCalibrationMethodOrMappingMethod.IsCurrentStep = true;
					break;
				case CalibrationGuideStep.ViewResults:
					gbViewResults.IsCurrentStep = true;
					break;
				}
				if (gbViewResults == null)
				{
					CanChangeMode = false;
				}
				else if (gbViewResults.IsEnabled)
				{
					CanChangeMode = true;
				}
				else
				{
					CanChangeMode = false;
				}
				pageCommunicationConfig.IsLoading = false;
				isAutoLoad = false;
			});
		});
	}

	private void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		MouseWheelEventArgs e2 = new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta)
		{
			RoutedEvent = UIElement.MouseWheelEvent,
			Source = sender
		};
		scrollViewer.RaiseEvent(e2);
	}

	private void OnPreduceResultCallBackArrived(object sender, EventArgs e)
	{
		if (e is ValueEventArgs { Value: var value } && value is ImvsSdkDefine.IMVS_MODULE_WORK_STAUS { nWorkStatus: 0u })
		{
			Dispatcher.Invoke(() =>
			{
				pageResultsView.UpdateCalibrationMatrix();
			});
		}
	}

	private void OnModuleResultCallBackArrived(object sender, EventArgs e)
	{
		if (e is ValueEventArgs { Value: var value } && value is ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data)
		{
			Dispatcher.Invoke(() =>
			{
				UpdateResults(sender);
			});
		}
	}

	private void UpdateResults(object sender)
	{
		Dispatcher.Invoke(() =>
		{
			if (sender != null && sender is SevModule vmModule && CurrentDiagram != null && CurrentDiagram.CalibrationData != null && CurrentDiagram.CalibrationData is CalibrationGuideData { Signals: { Count: not 0 } signals })
			{
				object obj = signals.FirstOrDefault((object a) => a is SignalResults signalResults && signalResults.ResultStatus.Equals(""));
				if (obj != null)
				{
					if (vmModule == null)
					{
						(obj as SignalResults).ResultStatus = "NG";
					}
					else
					{
						SevIO iO = vmModule.GetIO("SendData");
						string displayValue = ((ISevIO)iO).DisplayValue;
						if (!string.IsNullOrWhiteSpace(displayValue))
						{
							string empty = string.Empty;
							try
							{
								empty = ((IUserStringData)vmModule.Params)["EndEnable"];
							}
							catch
							{
								return;
							}
							string text = string.Empty;
							if (bool.TryParse(empty, out var result))
							{
								if (result)
								{
									string empty2 = string.Empty;
									try
									{
										empty2 = ((IUserStringData)vmModule.Params)["EndInfo"];
									}
									catch
									{
										return;
									}
									if (!int.TryParse(empty2, out var result2) || result2 < 0 || result2 > 3)
									{
										return;
									}
									switch (result2)
									{
									case 1:
										text = "\r";
										break;
									case 2:
										text = "\n";
										break;
									case 3:
										text = "\r\n";
										break;
									}
								}
								string[] array = ((text == string.Empty) ? displayValue.Split(',') : displayValue.Replace(text, string.Empty).Split(','));
								if (array.Count() == 2)
								{
									if (array[1].Equals("1"))
									{
										(obj as SignalResults).ResultStatus = "OK";
									}
									else if (array[1].Equals("0"))
									{
										(obj as SignalResults).ResultStatus = "NG";
									}
								}
							}
						}
					}
				}
			}
		});
	}

	public void Dispose()
	{
		pageCommunicationConfig.IsUnLoading = true;
		(CurrentDiagram as ISevModule).ModuleResultCallBackArrived -= OnPreduceResultCallBackArrived;
		SevProcedure obj = CurrentDiagram as SevProcedure;
		obj.UpdateResult = (SevProcedure.UpdateCalibResult)Delegate.Remove(obj.UpdateResult, new SevProcedure.UpdateCalibResult(UpdateResult));
		List<ISevModule> list = (from a in CurrentDiagram.Children.OfType<ISevModule>()
			where a.ModuleTypeName == "SendDatasModule"
			select a).ToList();
		foreach (ISevModule item in list)
		{
			item.ModuleResultCallBackArrived -= OnModuleResultCallBackArrived;
		}
		BindingOperations.ClearBinding(this, IsImageSourceConfigOKProperty);
		GlobalCommunication.UpdateGlobalCommunicationDevices = (GlobalCommunication.UpdateDevices)Delegate.Remove(GlobalCommunication.UpdateGlobalCommunicationDevices, new GlobalCommunication.UpdateDevices(pageCommunicationConfig.GetDevices));
		foreach (CalibrationModule calibrationModule in pageCalibrationMethod.CalibrationModules)
		{
			calibrationModule.ModuleChanged -= pageCalibrationMethod.ModuleChanged;
		}
		pageCommunicationConfig.DataContext = null;
		pageImageSource.DataContext = null;
		pageCalibrationMethod.DataContext = null;
		pageResultsView.DataContext = null;
		CurDiagram = null;
		Owner = null;
		pageCommunicationConfig.IsUnLoading = false;
	}
}
