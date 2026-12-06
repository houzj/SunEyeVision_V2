using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.Log;
using SunEyeVision.Util;
using SunEyeVision.ExternalCall.Common;
using Mvvm.Commands;
using SunEyeVision.Core;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Controls.Wpf.Base;
using SunEyeVision.Controls.Wpf.CalibGuide;

namespace SunEyeVision.CalibGuide;

public partial class CalibrationMethod : UserControl, INotifyPropertyChanged, IComponentConnector
{
	public delegate void UpdateGlobalTrigger(ISevModule modu);

	public static readonly DependencyProperty IsConfigOKProperty = DependencyProperty.Register("IsConfigOK", typeof(bool), typeof(CalibrationMethod), new PropertyMetadata(false));

	public ObservableCollection<object> _CalibrationModules = new ObservableCollection<object>();

	public List<AddModuleButton> AddItemTemplates = new List<AddModuleButton>
	{
		new AddModuleButton
		{
			ItemName = "IMVSHPFeatureMatchModu"
		},
		new AddModuleButton
		{
			ItemName = "IMVSFastFeatureMatchModu"
		},
		new AddModuleButton
		{
			ItemName = "IMVSGrayMatchModuVA"
		},
		new AddModuleButton
		{
			ItemName = "IMVSMarkFindModu"
		},
		new AddModuleButton
		{
			ItemName = "IMVSCircleFindModu"
		},
		new AddModuleButton
		{
			ItemName = "IMVSLineFindModu"
		},
		new AddModuleButton
		{
			ItemName = "IMVSBlobFindModu"
		},
		new AddModuleButton
		{
			ItemName = "IMVSCaliperModu"
		},
		new AddModuleButton
		{
			ItemName = "IMVSCaliperEdgeModu"
		},
		new AddModuleButton
		{
			ItemName = "IMVSPeakFindModu"
		},
		new AddModuleButton
		{
			ItemName = "IMVSEdgeWidthFindModu"
		},
		new AddModuleButton
		{
			ItemName = "IMVSFixtureModu"
		},
		new AddModuleButton
		{
			ItemName = "IMVSRectFindModu"
		},
		new AddModuleButton
		{
			ItemName = "IMVSCaliperCornerModu"
		},
		new AddModuleButton
		{
			ItemName = "IMVSPairLineModu"
		},
		new AddModuleButton
		{
			ItemName = "IMVSQuadrangleFindModu"
		},
		new AddModuleButton
		{
			ItemName = "IMVSLineFindGroupModu"
		},
		new AddModuleButton
		{
			ItemName = "IMVSMultiLineFindModu"
		},
		new AddModuleButton
		{
			ItemName = "IMVSBlobFindLabelsModu"
		}
	};

	private DelegateCommand<string> _ClickCommand = null;

	private Point CurPoint = new Point(10.0, 10.0);

	public bool IsAutoLoad = false;

	public bool IsConfigOK
	{
		get
		{
			return (bool)GetValue(IsConfigOKProperty);
		}
		set
		{
			SetValue(IsConfigOKProperty, value);
		}
	}

	public ObservableCollection<object> CalibrationModules
	{
		get
		{
			return _CalibrationModules;
		}
		set
		{
			if (_CalibrationModules != value)
			{
				_CalibrationModules = value;
				OnPropertyChanged("CalibrationModules");
			}
		}
	}

	public IList Operators => AddItemTemplates;

	public ICommand ClickCommand
	{
		get
		{
			if (_ClickCommand == null)
			{
				_ClickCommand = new DelegateCommand<string>((Action<string>)ClickCommandCmdExecute);
			}
			return (ICommand)_ClickCommand;
		}
	}

	public ISevProcedure CurrentDiagram { get; set; } = null;

	public object Owner { get; set; } = null;

	public event PropertyChangedEventHandler PropertyChanged;

	public event UpdateGlobalTrigger NotifyGlobalTrigger;

	protected virtual void OnPropertyChanged(string proName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(proName));
		}
	}

	public CalibrationMethod()
	{
		InitializeComponent();
	}

	private void ClickCommandCmdExecute(string moduleName)
	{
		Dispatcher.Invoke(() =>
		{
			int num = Enumerable.Count(CalibrationModules) - 1;
			LogHelper.objLog.Info($"Want to insert into {num}.");
			ISevModule vmModule = null;
			if (CurrentDiagram == null)
			{
				LogHelper.objLog.Error("CurrentDiagram empty.");
			}
			else
			{
				if (num >= 0)
				{
					LogHelper.objLog.Info($"CalibrationModules has items, count={CalibrationModules.Count}");
					CalibrationModule lastCalibModule = CalibrationModules[num] as CalibrationModule;
					vmModule = (from a in CurrentDiagram.Children.OfType<ISevModule>()
						where a.Name.Equals(lastCalibModule.ModuleDisplayName)
						select a).FirstOrDefault();
					if (vmModule == null)
					{
						LogHelper.objLog.Error("Last module not found.");
						return;
					}
					LogHelper.objLog.Info("Try to get target position.");
					Point point = new Point(0.0, 0.0);
					try
					{
						byte[] array = vmModule.UserData["Position"];
						if (array != null)
						{
							point = ExternalCallHelper.BytesToStruct<Point>(array, 0, array.Length);
						}
					}
					catch (Exception ex)
					{
						LogHelper.objLog.Error($"Get position error:{ex.Message}.");
					}
					CurPoint.X = point.X;
					CurPoint.Y = point.Y + 50.0;
					LogHelper.objLog.Info($"Target position:x={CurPoint.X},y={CurPoint.Y}");
				}
				else
				{
					LogHelper.objLog.Info("CalibrationModules has no items,use imagesourcemopdule as lastmodule.");
					vmModule = (from a in CurrentDiagram.Children.OfType<ISevModule>()
						where a.ModuleTypeName.Equals("ImageSourceModule")
						select a).FirstOrDefault();
					if (vmModule == null)
					{
						LogHelper.objLog.Error("Last module not found.");
						return;
					}
					LogHelper.objLog.Info("Try to get target position.");
					Point point2 = new Point(0.0, 0.0);
					try
					{
						byte[] array2 = vmModule.UserData["Position"];
						if (array2 != null)
						{
							point2 = ExternalCallHelper.BytesToStruct<Point>(array2, 0, array2.Length);
						}
					}
					catch (Exception ex2)
					{
						LogHelper.objLog.Error($"Get position error:{ex2.Message}.");
					}
					CurPoint.X = point2.X - 100.0;
					CurPoint.Y = point2.Y + 50.0;
					LogHelper.objLog.Info($"Target position:x={CurPoint.X},y={CurPoint.Y}");
				}
				ISevModule vmModule2 = AddOneModule(moduleName, CurPoint);
				if (vmModule2 == null)
				{
					LogHelper.objLog.Error("Curmodule create fail.");
				}
				else
				{
					LogHelper.objLog.Info("Try to add link.");
					if (vmModule.NextModules.Count > 0)
					{
						LogHelper.objLog.Info("Delete old link.");
						vmModule.NextModules.RemoveAt(0);
					}
					vmModule.NextModules.Add(vmModule2);
					vmModule2.AutoLinkData(vmModule);
					ISevModule vmModule3 = (from a in CurrentDiagram.Children.OfType<ISevModule>()
						where a.ModuleTypeName.Equals("IMVSNPointCalibModu")
						select a).FirstOrDefault();
					if (vmModule3 != null)
					{
						vmModule2.NextModules.Add(vmModule3);
						vmModule3.AutoLinkData(vmModule2);
						UpdateRelation(CurrentDiagram, vmModule3 as SevModule, isNPoint: true);
						UpdateDataAssembleData("IMVSNPointCalibModu");
					}
					LogHelper.objLog.Info("Add link done.Try add new module to collection.");
					CalibrationModule calibrationModule = new CalibrationModule
					{
						ModuleDisplayName = vmModule2.Name,
						ModuleName = vmModule2.ModuleTypeName,
						ModuleDir = vmModule2.ModuleDir,
						ModuleId = (int)vmModule2.ID,
						Index = CalibrationModules.Count
					};
					calibrationModule.ModuleChanged -= ModuleChanged;
					calibrationModule.ModuleChanged += ModuleChanged;
					CalibrationModules.Add(calibrationModule);
					LogHelper.objLog.Info("Add new module to collection done.Try to update status of all modules in collection.");
					UpdateCalibModules();
					GetStatus();
					LogHelper.objLog.Info("Insert module done.");
				}
			}
		});
	}

	public void ModuleChanged(CalibrationModule calibrationModule, string operation)
	{
		LogHelper.objLog.Info("Try to modify module.");
		if (CurrentDiagram == null || calibrationModule == null)
		{
			LogHelper.objLog.Error("CurrentDiagram empty or calibrationModule empty.");
			return;
		}
		SevModule vmModule = (from a in CurrentDiagram.Children.OfType<SevModule>()
			where a.StrModuleName == "IMVSNPointCalibModu"
			select a).FirstOrDefault();
		if (vmModule == null)
		{
			LogHelper.objLog.Error("NPointModu empty.");
			return;
		}
		int index = calibrationModule.Index;
		LogHelper.objLog.Info($"NPointModu index={index},operation={operation}.");
		switch (operation)
		{
		case "MoveUp":
			if (CalibrationModules.Contains(calibrationModule))
			{
				CalibrationModules.Remove(calibrationModule);
				CalibrationModules.Insert(--index, calibrationModule);
				ChangeLink(index, index + 1);
				UpdateCalibModules();
				UpdateRelation(CurrentDiagram, vmModule, isNPoint: true);
				UpdateDataAssembleData("IMVSNPointCalibModu");
			}
			break;
		case "MoveDown":
			if (CalibrationModules.Contains(calibrationModule))
			{
				CalibrationModules.Remove(calibrationModule);
				CalibrationModules.Insert(++index, calibrationModule);
				ChangeLink(index, index - 1);
				UpdateCalibModules();
				UpdateRelation(CurrentDiagram, vmModule, isNPoint: true);
				UpdateDataAssembleData("IMVSNPointCalibModu");
			}
			break;
		case "OpenConfigWindow":
			OpenConfigWindow(calibrationModule.ModuleId);
			break;
		case "DeleteModule":
			DeleteModuleByModuleId(calibrationModule.ModuleId);
			ReConnect(index);
			if (CalibrationModules.Contains(calibrationModule))
			{
				CalibrationModules.Remove(calibrationModule);
			}
			UpdateCalibModules();
			UpdateRelation(CurrentDiagram, vmModule, isNPoint: true);
			UpdateDataAssembleData("IMVSNPointCalibModu");
			GetStatus();
			break;
		}
		LogHelper.objLog.Info("Modify module done.");
	}

	private void ChangeLink(int index, int indexBefore)
	{
		if (CurrentDiagram == null)
		{
			LogHelper.objLog.Error("CurrentDiagram empty.");
			return;
		}
		ISevModule vmModule = null;
		ISevModule vmModule2 = null;
		ISevModule vmModule3 = null;
		ISevModule vmModule4 = null;
		CalibrationModule currentModule = CalibrationModules[index] as CalibrationModule;
		if (currentModule == null)
		{
			LogHelper.objLog.Error("CurrentModule empty.");
			return;
		}
		if (index == indexBefore)
		{
			LogHelper.objLog.Info("No need to move.");
			return;
		}
		if (index > indexBefore)
		{
			LogHelper.objLog.Info("Try to move down.");
			vmModule3 = (from a in CurrentDiagram.Children.OfType<ISevModule>()
				where a.ID == currentModule.ModuleId
				select a).FirstOrDefault();
			if (vmModule3 == null)
			{
				LogHelper.objLog.Error("SecondModule empty.");
				return;
			}
			CalibrationModule targetModule = CalibrationModules[indexBefore] as CalibrationModule;
			if (targetModule == null)
			{
				LogHelper.objLog.Error("TargetModule empty.");
				return;
			}
			vmModule2 = (from a in CurrentDiagram.Children.OfType<ISevModule>()
				where a.ID == targetModule.ModuleId
				select a).FirstOrDefault();
			if (vmModule2 == null)
			{
				LogHelper.objLog.Error("FirstModule empty.");
				return;
			}
			if (indexBefore == 0)
			{
				vmModule = (from a in CurrentDiagram.Children.OfType<ISevModule>()
					where a.ModuleTypeName.Equals("ImageSourceModule")
					select a).FirstOrDefault();
			}
			else
			{
				CalibrationModule lastCalibrationModule = CalibrationModules[indexBefore - 1] as CalibrationModule;
				if (lastCalibrationModule == null)
				{
					LogHelper.objLog.Error("LastCalibrationModule empty.");
					return;
				}
				vmModule = (from a in CurrentDiagram.Children.OfType<ISevModule>()
					where a.ID == lastCalibrationModule.ModuleId
					select a).FirstOrDefault();
			}
			if (index == CalibrationModules.Count - 1)
			{
				vmModule4 = (from a in CurrentDiagram.Children.OfType<ISevModule>()
					where a.ModuleTypeName.Equals("IMVSNPointCalibModu")
					select a).FirstOrDefault();
			}
			else
			{
				CalibrationModule nextCalibrationModule = CalibrationModules[index + 1] as CalibrationModule;
				if (nextCalibrationModule == null)
				{
					LogHelper.objLog.Error("NextCalibrationModule empty.");
					return;
				}
				vmModule4 = (from a in CurrentDiagram.Children.OfType<ISevModule>()
					where a.ID == nextCalibrationModule.ModuleId
					select a).FirstOrDefault();
			}
			if (vmModule == null)
			{
				LogHelper.objLog.Error("LastModule empty.");
				return;
			}
			if (vmModule4 == null)
			{
				LogHelper.objLog.Error("NextModule empty.");
				return;
			}
		}
		else
		{
			vmModule2 = (from a in CurrentDiagram.Children.OfType<ISevModule>()
				where a.ID == currentModule.ModuleId
				select a).FirstOrDefault();
			if (vmModule2 == null)
			{
				LogHelper.objLog.Error("FirstModule empty.");
				return;
			}
			CalibrationModule calibrationModule = CalibrationModules[indexBefore] as CalibrationModule;
			if (calibrationModule == null)
			{
				LogHelper.objLog.Error("CalibrationModule empty.");
				return;
			}
			vmModule3 = (from a in CurrentDiagram.Children.OfType<ISevModule>()
				where a.ID == calibrationModule.ModuleId
				select a).FirstOrDefault();
			if (vmModule3 == null)
			{
				LogHelper.objLog.Error("SecondModule empty.");
				return;
			}
			if (index == 0)
			{
				vmModule = (from a in CurrentDiagram.Children.OfType<ISevModule>()
					where a.ModuleTypeName.Equals("ImageSourceModule")
					select a).FirstOrDefault();
			}
			else
			{
				CalibrationModule lastCalibrationModule2 = CalibrationModules[index - 1] as CalibrationModule;
				if (lastCalibrationModule2 == null)
				{
					LogHelper.objLog.Error("LastCalibrationModule empty.");
					return;
				}
				vmModule = (from a in CurrentDiagram.Children.OfType<ISevModule>()
					where a.ID == lastCalibrationModule2.ModuleId
					select a).FirstOrDefault();
			}
			if (indexBefore == CalibrationModules.Count - 1)
			{
				vmModule4 = (from a in CurrentDiagram.Children.OfType<ISevModule>()
					where a.ModuleTypeName.Equals("IMVSNPointCalibModu")
					select a).FirstOrDefault();
			}
			else
			{
				CalibrationModule nextCalibrationModule2 = CalibrationModules[indexBefore + 1] as CalibrationModule;
				if (nextCalibrationModule2 == null)
				{
					LogHelper.objLog.Error("NextCalibrationModule empty.");
					return;
				}
				vmModule4 = (from a in CurrentDiagram.Children.OfType<ISevModule>()
					where a.ID == nextCalibrationModule2.ModuleId
					select a).FirstOrDefault();
			}
			if (vmModule == null)
			{
				LogHelper.objLog.Error("LastModule empty.");
				return;
			}
			if (vmModule4 == null)
			{
				LogHelper.objLog.Error("NextModule empty.");
				return;
			}
		}
		LogHelper.objLog.Info("Try to delete link.");
		if (vmModule.NextModules.Count > 0)
		{
			vmModule.NextModules.RemoveAt(0);
		}
		if (vmModule2.NextModules.Count > 0)
		{
			vmModule2.NextModules.RemoveAt(0);
		}
		if (vmModule3.NextModules.Count > 0)
		{
			vmModule3.NextModules.RemoveAt(0);
		}
		LogHelper.objLog.Info("Delete link done. Try to swap position.");
		Point point = default;
		Point point2 = default;
		try
		{
			byte[] array = vmModule2.UserData["Position"];
			if (array != null)
			{
				point = ExternalCallHelper.BytesToStruct<Point>(array, 0, array.Length);
			}
			byte[] array2 = vmModule3.UserData["Position"];
			if (array2 != null)
			{
				point2 = ExternalCallHelper.BytesToStruct<Point>(array2, 0, array2.Length);
			}
			vmModule2.UserData["Position"] = ExternalCallHelper.StructToBytes(point2);
			vmModule3.UserData["Position"] = ExternalCallHelper.StructToBytes(point);
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error($"Swap position error:{ex.Message}");
		}
		LogHelper.objLog.Info("Swap position down.Try to add link.");
		vmModule.NextModules.Add(vmModule2);
		vmModule2.NextModules.Add(vmModule3);
		vmModule3.NextModules.Add(vmModule4);
		vmModule2.AutoLinkData(vmModule);
		vmModule3.AutoLinkData(vmModule2);
		vmModule4.AutoLinkData(vmModule3);
		LogHelper.objLog.Info("Add link done.");
	}

	private void ReConnect(int index)
	{
		if (CurrentDiagram == null)
		{
			LogHelper.objLog.Error("CurrentDiagram empty.");
			return;
		}
		ISevModule vmModule = (from a in CurrentDiagram.Children.OfType<ISevModule>()
			where a.ModuleTypeName.Equals("IMVSNPointCalibModu")
			select a).FirstOrDefault();
		if (vmModule == null)
		{
			LogHelper.objLog.Error("NPointModu empty.");
			return;
		}
		ISevModule vmModule2 = null;
		ISevModule vmModule3 = null;
		if (index == CalibrationModules.Count - 1)
		{
			vmModule3 = vmModule;
		}
		else
		{
			CalibrationModule nextCalibrationModule = CalibrationModules[index + 1] as CalibrationModule;
			if (nextCalibrationModule == null)
			{
				LogHelper.objLog.Error("NextCalibrationModule not found.");
				return;
			}
			vmModule3 = (from a in CurrentDiagram.Children.OfType<ISevModule>()
				where a.ID == nextCalibrationModule.ModuleId
				select a).FirstOrDefault();
		}
		if (vmModule3 == null)
		{
			LogHelper.objLog.Error("NextModule not found.");
			return;
		}
		if (index == 0)
		{
			vmModule2 = (from a in CurrentDiagram.Children.OfType<ISevModule>()
				where a.ModuleTypeName.Equals("ImageSourceModule")
				select a).FirstOrDefault();
		}
		else
		{
			CalibrationModule lastCalibModule = CalibrationModules[index - 1] as CalibrationModule;
			vmModule2 = (from a in CurrentDiagram.Children.OfType<ISevModule>()
				where a.ID == lastCalibModule.ModuleId
				select a).FirstOrDefault();
		}
		if (vmModule2 == null)
		{
			LogHelper.objLog.Error("LastModule not found.");
			return;
		}
		vmModule2.NextModules.Add(vmModule3);
		vmModule3.AutoLinkData(vmModule2);
	}

	private void UpdateCalibModules()
	{
		foreach (CalibrationModule calibrationModule in CalibrationModules)
		{
			int num = CalibrationModules.IndexOf(calibrationModule);
			calibrationModule.UpEnable = num > 0;
			calibrationModule.DownEnable = num < CalibrationModules.Count - 1;
			calibrationModule.Index = num;
		}
	}

	protected ISevModule AddOneModule(string moduleName, Point point)
	{
		LogHelper.objLog.Info($"Want to add module,type={moduleName}");
		if (string.IsNullOrWhiteSpace(moduleName) || CurrentDiagram == null)
		{
			LogHelper.objLog.Error("ModuleName empty or CurrentDiagram empty.");
			return null;
		}
		Assembly assembly = SevModuleSet.LoadModuleDLL(moduleName);
		Type type = assembly.GetTypes().FirstOrDefault((Type p) => typeof(ISevModule).IsAssignableFrom(p));
		ISevModule vmModule = ActivatorWrap.CreateInstance(type, new object[1] { CurrentDiagram }) as ISevModule;
		vmModule.UserData["Position"] = ExternalCallHelper.StructToBytes(point);
		LogHelper.objLog.Info("Add module done.");
		return vmModule;
	}

	protected void DeleteModuleByModuleId(int moduleId)
	{
		LogHelper.objLog.Info($"Want to delete module,id={moduleId}");
		if (CurrentDiagram == null)
		{
			LogHelper.objLog.Error("CurrentDiagram empty.");
			return;
		}
		ISevModule vmModule = (from a in CurrentDiagram.Children.OfType<ISevModule>()
			where a.ID == moduleId
			select a).FirstOrDefault();
		if (vmModule == null)
		{
			LogHelper.objLog.Error("Module not found.");
			return;
		}
		vmModule.Dispose();
		LogHelper.objLog.Info("Delete module by id done.");
	}

	protected Point DeleteModuleByModuleName(string moduleName)
	{
		LogHelper.objLog.Info($"Want to delete module,modulename={moduleName}");
		Point result = new Point(0.0, 0.0);
		if (CurrentDiagram == null)
		{
			LogHelper.objLog.Error("CurrentDiagram empty.");
			return result;
		}
		ISevModule vmModule = (from a in CurrentDiagram.Children.OfType<ISevModule>()
			where a.ModuleTypeName.Equals(moduleName)
			select a).FirstOrDefault();
		if (vmModule != null)
		{
			try
			{
				byte[] array = vmModule.UserData["Position"];
				if (array != null)
				{
					result = ExternalCallHelper.BytesToStruct<Point>(array, 0, array.Length);
				}
			}
			catch (Exception ex)
			{
				LogHelper.objLog.Error($"Get position error:{ex.Message}.");
			}
			vmModule.Dispose();
		}
		LogHelper.objLog.Info("Delete module by name done.");
		return result;
	}

	private void btnNPic_Click(object sender, RoutedEventArgs e)
	{
		OpenConfigWindow("IMVSNImageCalibModu");
	}

	private void btnReflect_Click(object sender, RoutedEventArgs e)
	{
		OpenConfigWindow("IMVSMapCalibModu");
	}

	private void btnCalibBoard_Click(object sender, RoutedEventArgs e)
	{
		OpenConfigWindow("IMVSCalibBoardCalibModu");
	}

	private void btnNPoint_Click(object sender, RoutedEventArgs e)
	{
		OpenConfigWindow("IMVSNPointCalibModu");
	}

	private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		GetStatus();
	}

	private void cbCalibBorad_Selected(object sender, RoutedEventArgs e)
	{
		LogHelper.objLog.Info("Select calibboard start.");
		Dispatcher.Invoke(() =>
		{
			if (CurrentDiagram == null || CurrentDiagram.CalibrationData == null)
			{
				LogHelper.objLog.Error("CurrentDiagram empty or CalibrationData empty.");
			}
			else if ((CurrentDiagram.CalibrationData as CalibrationGuideData).CalibrationType == 1)
			{
				if (IsAutoLoad)
				{
					IsAutoLoad = false;
					LogHelper.objLog.Info("Auto load, no need to change.");
				}
				else
				{
					if (CalibrationModules.Count > 0)
					{
						foreach (CalibrationModule calibrationModule in CalibrationModules)
						{
							DeleteModuleByModuleId(calibrationModule.ModuleId);
						}
						CalibrationModules.Clear();
					}
					CalibrationModules.Clear();
					Point point = DeleteModuleByModuleName("IMVSNPointCalibModu");
					if (point.X == 0.0 && point.Y == 0.0)
					{
						LogHelper.objLog.Error("Point error.");
					}
					else
					{
						ISevModule vmModule = AddOneModule("IMVSNImageCalibModu", point);
						if (vmModule == null)
						{
							LogHelper.objLog.Error("Module not found.");
						}
						else
						{
							ISevModule vmModule2 = (from a in CurrentDiagram.Children.OfType<ISevModule>()
								where a.ModuleTypeName.Equals("ImageSourceModule")
								select a).FirstOrDefault();
							if (vmModule2 == null)
							{
								LogHelper.objLog.Error("LastModule not found.");
							}
							else
							{
								vmModule2.NextModules.Add(vmModule);
								ISevModule vmModule3 = (from a in CurrentDiagram.Children.OfType<ISevModule>()
									where a.ModuleTypeName.Equals("DataAssembleModule")
									select a).FirstOrDefault();
								if (vmModule3 == null)
								{
									LogHelper.objLog.Error("NextModule not found.");
								}
								else
								{
									vmModule.NextModules.Add(vmModule3);
									vmModule.AutoLinkData(vmModule2);
									try
									{
										vmModule.UserData["Param.CalibPointInput"] = StringUtil.UTF8GetBytesPadZero("1");
										((IUserStringData)vmModule.Params)["RefreshFileEnable"] = "True";
									}
									catch (Exception ex)
									{
										LogHelper.objLog.Error($"Set CalibPointInput error:{ex.Message}.");
									}
									UpdateRelation(CurrentDiagram, vmModule as SevModule, isNPoint: false);
									UpdateDataAssembleData("IMVSNImageCalibModu");
									NotifyGlobalTrigger?.Invoke(vmModule);
								}
							}
						}
					}
				}
			}
		});
		LogHelper.objLog.Info("Select calibboard done.");
	}

	private void cbFeaturePiont_Selected(object sender, RoutedEventArgs e)
	{
		LogHelper.objLog.Info("Select featurePiont start.");
		Dispatcher.Invoke(() =>
		{
			if (CurrentDiagram == null || CurrentDiagram.CalibrationData == null)
			{
				LogHelper.objLog.Error("CurrentDiagram empty or CalibrationData empty.");
			}
			else if (IsAutoLoad)
			{
				IsAutoLoad = false;
				LogHelper.objLog.Info("Auto load, no need to change.");
			}
			else
			{
				Point point = DeleteModuleByModuleName("IMVSNImageCalibModu");
				if (point.X == 0.0 && point.Y == 0.0)
				{
					LogHelper.objLog.Error("Point error.");
				}
				else
				{
					ISevModule vmModule = AddOneModule("IMVSNPointCalibModu", point);
					if (vmModule == null)
					{
						LogHelper.objLog.Error("Module not found.");
					}
					else
					{
						ISevModule vmModule2 = (from a in CurrentDiagram.Children.OfType<ISevModule>()
							where a.ModuleTypeName.Equals("ImageSourceModule")
							select a).FirstOrDefault();
						if (vmModule2 == null)
						{
							LogHelper.objLog.Error("LastModule not found.");
						}
						else
						{
							vmModule2.NextModules.Add(vmModule);
							ISevModule vmModule3 = (from a in CurrentDiagram.Children.OfType<ISevModule>()
								where a.ModuleTypeName.Equals("DataAssembleModule")
								select a).FirstOrDefault();
							if (vmModule3 == null)
							{
								LogHelper.objLog.Error("NextModule not found.");
							}
							else
							{
								vmModule.NextModules.Add(vmModule3);
								vmModule.AutoLinkData(vmModule2);
								try
								{
									vmModule.UserData["Param.CalibPointInput"] = StringUtil.UTF8GetBytesPadZero("1");
									((IUserStringData)vmModule.Params)["RefreshFileEnable"] = "True";
									((IUserStringData)vmModule.Params)["TeachEnable"] = "True";
									SevIO vmIO = (vmModule as SevModule).Inputs.Where((SevIO a) => a.Name.Equals("TeachFlagInput") || a.Name.Equals("%TeachFlagInput%")).FirstOrDefault();
									if (vmIO == null)
									{
										return;
									}
									vmIO.RelateIO = new SevConstantIO
									{
										Name = (CurrentDiagram.CalibrationData as CalibrationGuideData).TeachSignalInput,
										Root = (vmModule as SevModule)
									};
								}
								catch (Exception ex)
								{
									LogHelper.objLog.Error($"Set CalibPointInput error:{ex.Message}.");
								}
								UpdateRelation(CurrentDiagram, vmModule as SevModule, isNPoint: true);
								UpdateDataAssembleData("IMVSNPointCalibModu");
								NotifyGlobalTrigger?.Invoke(vmModule);
							}
						}
					}
				}
			}
		});
		LogHelper.objLog.Info("Select featurePiont end.");
	}

	public void GetStatus()
	{
		Dispatcher.Invoke(() =>
		{
			if (CurrentDiagram != null)
			{
				bool flag = true;
				if (CurrentDiagram.CalibrationData is CalibrationGuideData calibrationGuideData)
				{
					if (calibrationGuideData.CalibrationType == 1 && calibrationGuideData.CalibrationWay == 1)
					{
						bool flag2 = CalibrationModules.Count > 0;
						IsConfigOK = flag & flag2;
					}
					else
					{
						IsConfigOK = flag;
					}
				}
			}
		});
	}

	protected void OpenConfigWindow(string moduleName)
	{
		if (CurrentDiagram != null)
		{
			ISevModule module = (from a in CurrentDiagram.Children.OfType<ISevModule>()
				where a.ModuleTypeName.Equals(moduleName)
				select a).FirstOrDefault();
			OpenConfigWindow(module);
		}
	}

	protected void OpenConfigWindow(int id)
	{
		if (CurrentDiagram != null)
		{
			ISevModule module = (from a in CurrentDiagram.Children.OfType<ISevModule>()
				where a.ID == id
				select a).FirstOrDefault();
			OpenConfigWindow(module);
		}
	}

	protected void OpenConfigWindow(ISevModule module)
	{
		LogHelper.objLog.Info($"Try to open config window.Module id={module?.ID}.");
		if (module == null)
		{
			LogHelper.objLog.Error("Module empty.");
			return;
		}
		if (Owner == null || !(Owner is DiagramArea diagramArea))
		{
			LogHelper.objLog.Error("Owner empty or type error.");
			return;
		}
		diagramArea.SelectedItem = module;
		diagramArea.ConfigParamsCommand.Execute(module);
		LogHelper.objLog.Info("Open config window done.");
	}

	public int GetCalibTimes()
	{
		int result = 0;
		if (CurrentDiagram == null || CurrentDiagram.CalibrationData == null || !(CurrentDiagram.CalibrationData is CalibrationGuideData { CalibrationType: var calibrationType } calibrationGuideData))
		{
			return result;
		}
		if (calibrationType == 1)
		{
			ISevModule vmModule = null;
			vmModule = ((calibrationGuideData.CalibrationWay != 0) ? (from a in CurrentDiagram.Children.OfType<ISevModule>()
				where a.ModuleTypeName.Equals("IMVSNPointCalibModu")
				select a).FirstOrDefault() : (from a in CurrentDiagram.Children.OfType<ISevModule>()
				where a.ModuleTypeName.Equals("IMVSNImageCalibModu")
				select a).FirstOrDefault());
			if (vmModule == null)
			{
				return result;
			}
			string empty = string.Empty;
			int result2 = 0;
			try
			{
				empty = ((IUserStringData)vmModule.Params)["CalibPointTotalNum"];
				if (!int.TryParse(empty, out result2))
				{
					return result;
				}
			}
			catch
			{
				return result;
			}
			string empty2 = string.Empty;
			int result3 = 0;
			try
			{
				empty2 = ((IUserStringData)vmModule.Params)["RotPointTotalNum"];
				if (!int.TryParse(empty2, out result3))
				{
					return result;
				}
			}
			catch
			{
				return result;
			}
			result = result2 + result3;
		}
		return result;
	}

	private void UpdateDataAssembleData(string moduleType)
	{
		if (CurrentDiagram == null)
		{
			return;
		}
		SevModule vmModule = (from a in CurrentDiagram.Children.OfType<SevModule>()
			where a.StrModuleName == moduleType
			select a).FirstOrDefault();
		if (vmModule == null)
		{
			return;
		}
		SevModule vmModule2 = (from a in CurrentDiagram.Children.OfType<SevModule>()
			where a.StrModuleName == "DataAnalysisModule"
			select a).FirstOrDefault();
		if (vmModule2 == null)
		{
			return;
		}
		SevModule vmModule3 = (from a in CurrentDiagram.Children.OfType<SevModule>()
			where a.StrModuleName.Equals("DataAssembleModule")
			select a).FirstOrDefault();
		if (vmModule3 != null)
		{
			SevIO iO = vmModule2.GetIO("%C%");
			SevIO iO2 = vmModule3.GetIO("%in0%");
			if (iO != null && iO2 != null)
			{
				iO2.RelateIO = iO;
			}
			SevIO iO3 = vmModule.GetIO("ModuStatus");
			SevIO iO4 = vmModule3.GetIO("%in1%");
			if (iO3 != null && iO4 != null)
			{
				iO4.RelateIO = iO3;
			}
		}
	}

	public void UpdateRelation(ISevProcedure curDiagram, SevModule modu, bool isNPoint)
	{
		if (curDiagram == null || modu == null)
		{
			return;
		}
		SevModule vmModule = (from a in curDiagram.Children.OfType<SevModule>()
			where a.StrModuleName.Equals("DataAnalysisModule")
			select a).FirstOrDefault();
		if (vmModule == null)
		{
			return;
		}
		if (isNPoint)
		{
			SevIO iO = modu.GetIO("PhysicalPointX");
			SevIO iO2 = vmModule.GetIO("%X%");
			if (iO != null && iO2 != null)
			{
				iO.RelateIO = iO2;
			}
			SevIO iO3 = modu.GetIO("PhysicalPointY");
			SevIO iO4 = vmModule.GetIO("%Y%");
			if (iO3 != null && iO4 != null)
			{
				iO3.RelateIO = iO4;
			}
			SevIO iO5 = modu.GetIO("WorldRotateAngle");
			SevIO iO6 = vmModule.GetIO("%R%");
			if (iO5 != null && iO6 != null)
			{
				iO5.RelateIO = iO6;
			}
			SevIO iO7 = modu.GetIO("Trigger");
			SevIO iO8 = vmModule.GetIO("%C%");
			if (iO7 != null && iO8 != null)
			{
				iO7.RelateIO = iO8;
			}
		}
		else
		{
			SevIO iO9 = modu.GetIO("MovePhysicalPointX");
			SevIO iO10 = vmModule.GetIO("%X%");
			if (iO9 != null && iO10 != null)
			{
				iO9.RelateIO = iO10;
			}
			SevIO iO11 = modu.GetIO("MovePhysicalPointY");
			SevIO iO12 = vmModule.GetIO("%Y%");
			if (iO11 != null && iO12 != null)
			{
				iO11.RelateIO = iO12;
			}
			SevIO iO13 = modu.GetIO("RotateAngle");
			SevIO iO14 = vmModule.GetIO("%R%");
			if (iO13 != null && iO14 != null)
			{
				iO13.RelateIO = iO14;
			}
		}
	}
}
