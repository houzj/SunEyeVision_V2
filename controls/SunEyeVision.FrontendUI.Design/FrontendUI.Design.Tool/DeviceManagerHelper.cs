using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using SunEyeVision.Data;
using SunEyeVision.Localization;
using SunEyeVision.XmlParser.ParamTab;
using Mvvm.Commands;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.Controls.Wpf.GlobalUI;

namespace SunEyeVision.FrontendUI.Design.Tool;

public class DeviceManagerHelper
{
	public enum DeviceTypeEnum
	{
		ModuleDevice,
		GateWayDevice
	}

	public class CameraDeviceDecorator : DeviceDecorator
	{
	}

	public class GateWayDeviceDecorator : DeviceDecorator
	{
		public override string Path => $"{DeviceTypeEnum.GateWayDevice.ToString()}_{ID}";
	}

	public class DeviceDecorator : NotifyPropertyChangedBase
	{
		private bool isChecked;

		private ICommand isCheckedChangedCommand = null;

		private ICommand dataContextChangedCommand = null;

		private bool isInited = false;

		public virtual string Path => ID;

		public string ID { get; set; }

		public string Name { get; set; }

		public string DisplayName { get; set; }

		public bool IsChecked
		{
			get
			{
				return isChecked;
			}
			set
			{
				if (isChecked != value)
				{
					isChecked = value;
					OnPropertyChanged("IsChecked");
				}
			}
		}

		public object Source { get; internal set; }

		public ICommand IsCheckedChangedCommand
		{
			get
			{
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_001e: Expected Obj, but got Unknown
				//IL_0023: Expected Obj, but got Unknown
				ICommand command = isCheckedChangedCommand;
				if (command == null)
				{
					DelegateCommand val = new DelegateCommand((Action)IsCheckedChangedCommandExecute);
					ICommand command2 = (ICommand)val;
					isCheckedChangedCommand = (ICommand)val;
					command = command2;
				}
				return command;
			}
		}

		public ICommand DataContextChangedCommand => dataContextChangedCommand ?? (dataContextChangedCommand = (ICommand)new DelegateCommand<object>((Action<object>)DataContextChangedCommandExecute));

		public DeviceManagerHelper Parent { get; internal set; }

		private void IsCheckedChangedCommandExecute()
		{
			Parent.ChangePath(this);
		}

		private void DataContextChangedCommandExecute(object obj)
		{
			if (!isInited)
			{
				isInited = true;
			}
			if (((DependencyPropertyChangedEventArgs)obj).NewValue is string text)
			{
				string[] source = text.Split(';');
				IsChecked = source.Contains(Path);
			}
		}

		public override string ToString()
		{
			return DisplayName;
		}
	}

	private const char SpilteChar = ';';

	private const char TypeSpilteChar = '_';

	private const int MaxDeviceNum = 20;

	private IList<object> ls;

	public IEnumerable<object> DeviceItems
	{
		get
		{
			if (ls == null)
			{
				ls = GetCameras().Concat(GetGateWayDevice()).ToList();
			}
			return ls;
		}
	}

	public event EventHandler<string> SelectedDeviceChanged;

	public static List<object> GetRealDeviceByPathBinding(string pathBinding)
	{
		List<object> list = new List<object>();
		if (pathBinding != null)
		{
			string[] array = pathBinding.Split(';');
			IEnumerable<object> enumerable = null;
			IEnumerable<object> enumerable2 = null;
			string[] array2 = array;
			foreach (string item in array2)
			{
				switch (GetDeviceType(item))
				{
				case DeviceTypeEnum.ModuleDevice:
				{
					if (enumerable == null)
					{
						enumerable = GetCameras(null);
					}
					DeviceDecorator deviceDecorator2 = enumerable.OfType<DeviceDecorator>().FirstOrDefault((DeviceDecorator p) => p.Path == item);
					if (deviceDecorator2 != null)
					{
						list.Add(deviceDecorator2);
					}
					break;
				}
				case DeviceTypeEnum.GateWayDevice:
				{
					if (enumerable2 == null)
					{
						enumerable2 = GetGateWayDevice(null);
					}
					DeviceDecorator deviceDecorator = enumerable2.OfType<DeviceDecorator>().FirstOrDefault((DeviceDecorator p) => p.Path == item);
					if (deviceDecorator != null)
					{
						list.Add(deviceDecorator);
					}
					break;
				}
				}
			}
		}
		return list;
	}

	private static DeviceTypeEnum GetDeviceType(string item)
	{
		string[] source = item.Split('_');
		if (source.Count() < 2)
		{
			return DeviceTypeEnum.ModuleDevice;
		}
		return DeviceTypeEnum.GateWayDevice;
	}

	private void ChangePath(DeviceDecorator deviceDecorator)
	{
		IEnumerable<DeviceDecorator> source = from p in ls.OfType<DeviceDecorator>()
			where p.IsChecked
			select p;
		if (source.Count() > 20)
		{
			deviceDecorator.IsChecked = false;
			SevMessageBox.Show(string.Format("{0}{1}", AppLocalizationService.GetLang("Lang_NumOutErr"), 20), MessageIcons.Warning);
		}
		else
		{
			SelectedDeviceChanged?.Invoke(this, string.Join(";", source.Select((DeviceDecorator p) => p.Path)));
		}
	}

	internal static IEnumerable<object> GetCameras(DeviceManagerHelper parent)
	{
		return from p in SevSolution.Instance.Modules
			where GlobalCameraManager.Instance.FilterCameraModule(p.StrModuleName)
			select new CameraDeviceDecorator
			{
				ID = p.FullGUID,
				Name = p.Name,
				DisplayName = p.Name,
				Parent = parent
			};
	}

	internal static IEnumerable<object> GetGateWayDevice(DeviceManagerHelper parent)
	{
		return from p in CommunicationMgrHelper.GetAllCommunicationDevices(true, false, (string[])null).OfType<EnumEntry>()
			select new GateWayDeviceDecorator
			{
				ID = p.Tag.ToString(),
				Name = p.Name,
				DisplayName = p.DisplayName,
				Parent = parent,
				Source = p
			};
	}

	internal IEnumerable<object> GetCameras()
	{
		return GetCameras(this);
	}

	internal IEnumerable<object> GetGateWayDevice()
	{
		return GetGateWayDevice(this);
	}
}
