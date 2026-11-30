using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Input;
using System.Xml.Serialization;
using SunEyeVision.SourceCommon.GateWay.Data;
using SunEyeVision.SourceCommon.GateWay.Localization;
using SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;
using SunEyeVision.SourceCommon.GateWay.CommonLib;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceCommon.Mvvm.Commands;

using SunEyeVision.SourceCommon.VMUtility.SingleInstance;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class AddComunicateDevice : NotifyPropertyChangedBaseNode
{
	private string strDllName = CurrentPathHelper.Instance.GetCurrentPath();

	private ObservableCollection<EnumEntry> commTypes;

	private string deviceName = "Device";

	private int selectedDeviceIndex;

	private AlgorithmTabRoot deviceAlgorithmTabItems;

	private object CurSelectComTye;

	private DelegateCommand<object> _AddCommand;

	private DelegateCommand<object> _selectedChangedCommand;

	public ComunicateType Type { get; set; }

	private ComunicateType LastType { get; set; }

	public ObservableCollection<EnumEntry> CommType
	{
		get
		{
			if (commTypes == null || LastType != Type)
			{
				commTypes = new ObservableCollection<EnumEntry>(from d in GetAllDveice()
					where d.Type == (int)Type
					select d);
				if (commTypes != null && commTypes.Count > 0)
				{
					SelectedDeviceIndex = 0;
					string displayName = commTypes[0].DisplayName;
					DeviceName = displayName;
					CurSelectComTye = commTypes[0];
					LoadAlgorithmTabItems(commTypes[0].ReservedProperty.ToString());
				}
				LastType = Type;
			}
			return commTypes;
		}
	}

	public string DeviceName
	{
		get
		{
			return deviceName;
		}
		set
		{
			if (deviceName != value)
			{
				deviceName = value;
				OnPropertyChanged("DeviceName");
			}
		}
	}

	public int SelectedDeviceIndex
	{
		get
		{
			return selectedDeviceIndex;
		}
		set
		{
			if (selectedDeviceIndex != value)
			{
				selectedDeviceIndex = value;
				OnPropertyChanged("SelectedDeviceIndex");
			}
		}
	}

	public AlgorithmTabRoot DeviceAlgorithmTabItems
	{
		get
		{
			return deviceAlgorithmTabItems;
		}
		set
		{
			deviceAlgorithmTabItems = value;
			OnPropertyChanged("DeviceAlgorithmTabItems");
		}
	}

	public ICommand AddCommand
	{
		get
		{
			if (_AddCommand == null)
			{
				_AddCommand = new DelegateCommand<object>((Action<object>)AddCmdExecute);
			}
			return (ICommand)_AddCommand;
		}
	}

	public ICommand SelectedChangedCommand
	{
		get
		{
			if (_selectedChangedCommand == null)
			{
				_selectedChangedCommand = new DelegateCommand<object>((Action<object>)SelectChangedExecute);
			}
			return (ICommand)_selectedChangedCommand;
		}
	}

	private void AddCmdExecute(object obj)
	{
		if (string.IsNullOrEmpty(DeviceName))
		{
			HikMessageBox.Show("In_NonameEmpty", MessageButtons.Normal, MessageIcons.Error);
		}
		else if (Encoding.UTF8.GetByteCount(DeviceName) >= 128)
		{
			HikMessageBox.Show("Lang_NameLong", MessageButtons.Normal, MessageIcons.Error);
		}
		else
		{
			if (obj == null || !(obj is BaseWindow baseWindow))
			{
				return;
			}
			if (CurSelectComTye != null && CurSelectComTye is EnumEntry enumEntry)
			{
				string path = strDllName + "\\Module\\" + enumEntry.Name + "\\" + enumEntry.Name + "AddressParam.xml";
				string path2 = strDllName + "\\GateWay\\Module\\" + enumEntry.Name + "\\" + enumEntry.Name + "AddressParam.xml";
				bool isAddAddress = File.Exists(path) || File.Exists(path2);
				CommunicationDevice communicationDevice = new CommunicationDevice
				{
					ModuleName = enumEntry.Name,
					Name = DeviceName,
					AlgorithmItems = DeviceAlgorithmTabItems,
					IsAddAddress = isAddAddress,
					ComunicateType = Type
				};
				try
				{
					int num = CommunicationDeviceMgr.Instance.AddCommunicateDevice(communicationDevice);
					if (num != 0)
					{
						HikMessageBox.Show("添加模块失败:" + ErrorCodeInfo.GetErrorInfo(num), MessageButtons.Normal, MessageIcons.Error);
						return;
					}
				}
				catch (Exception ex)
				{
					HikMessageBox.Show("添加模块失败,异常信息:" + ex.ToString(), MessageButtons.Normal, MessageIcons.Error);
					LogHelper.objLog.Error("添加模块失败,异常信息:" + ex.ToString());
				}
				SetPlcParamVisiable(communicationDevice.AlgorithmItems, isVisible: true);
			}
			baseWindow.Close();
		}
	}

	private void SelectChangedExecute(object obj)
	{
		if (obj != null && obj is EnumEntry enumEntry)
		{
			CurSelectComTye = enumEntry;
			string displayName = enumEntry.DisplayName;
			DeviceName = displayName;
			LoadAlgorithmTabItems(enumEntry.ReservedProperty.ToString());
		}
	}

	private bool JudgeNameRepeat(string devname)
	{
		try
		{
			if (string.IsNullOrEmpty(devname))
			{
				return false;
			}
			if (CommunicationDeviceMgr.Instance.ItemsA.FirstOrDefault((object x) => (x as CommunicationDevice).Name == devname) != null)
			{
				return true;
			}
			return false;
		}
		catch (Exception)
		{
			return true;
		}
	}

	private void LoadAlgorithmTabItems(string strAlgoXmlPath)
	{
		try
		{
			if (!string.IsNullOrEmpty(strAlgoXmlPath))
			{
				DeviceAlgorithmTabItems = AlgorithmTabRoot.GetInstance(strAlgoXmlPath);
				SetPlcParamVisiable(DeviceAlgorithmTabItems, isVisible: false);
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("load AlgorithmTabItems file is error," + ex.ToString());
		}
	}

	private void SetPlcParamVisiable(AlgorithmTabRoot root, bool isVisible)
	{
		if (root == null)
		{
			return;
		}
		ObservableCollection<object> categorysA = (root.TabsA?[0] as Tab).CategorysA;
		object obj;
		if (categorysA == null)
		{
			obj = null;
		}
		else
		{
			IEnumerable<object> enumerable = categorysA.Where((object x) => (x as Category).NameA == "Tab_PLCAddress" || (x as Category).IsSuppressConciseDisplayA);
			obj = ((enumerable != null) ? enumerable.Cast<Category>() : null);
		}
		IEnumerable<Category> enumerable2 = (IEnumerable<Category>)obj;
		if (enumerable2 == null)
		{
			return;
		}
		if (enumerable2 != null)
		{
			IEnumerable<Category> enumerable3 = enumerable2;
			foreach (Category item in enumerable3)
			{
				foreach (object item2 in item.ItemsA)
				{
					if (item2 is NameValueItem nameValueItem)
					{
						nameValueItem.CustomVisibleA = isVisible;
						nameValueItem.GroupName = "";
						OnPropertyChanged("GroupName");
					}
				}
			}
		}
		if (isVisible)
		{
			CommunicationDeviceMgr.Instance.SetPlcParamEvent(root, old: false, 0, 0);
		}
	}

	private T deserialize_from_xml<T>(string path)
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
		using StreamReader textReader = new StreamReader(path);
		return (T)xmlSerializer.Deserialize(textReader);
	}

	private void serialize_to_xml<T>(string path, T obj)
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
		using StreamWriter textWriter = new StreamWriter(path);
		xmlSerializer.Serialize(textWriter, obj);
	}

	private ObservableCollection<EnumEntry> GetAllDveice()
	{
		ObservableCollection<EnumEntry> observableCollection = new ObservableCollection<EnumEntry>();
		string text = strDllName + "\\Module\\";
		if (!Directory.Exists(text))
		{
			text = strDllName + "\\GateWay\\Module\\";
		}
		try
		{
			if (!Directory.Exists(text))
			{
				return null;
			}
			string[] array = new string[0];
			int[] array2 = new int[0];
			string path = text + "DeviceItemInfo.xml";
			if (File.Exists(path))
			{
				DeviceItems deviceItems = deserialize_from_xml<DeviceItems>(path);
				array = deviceItems.Items.Select((DeviceItemData x) => x.Name).ToArray();
				array2 = deviceItems.Items.Select((DeviceItemData x) => x.Type).ToArray();
			}
			else
			{
				array = Directory.GetDirectories(text);
				array2 = new int[array.Length];
			}
			if (array != null && array.Length != 0)
			{
				for (int num = 0; num < array.Length; num++)
				{
					string text2 = array[num].Substring(array[num].LastIndexOf("\\") + 1);
					EnumEntry enumEntry = new EnumEntry();
					enumEntry.Name = text2;
					enumEntry.DisplayName = AppLocalizationService.GetLang(text2);
					enumEntry.Value = num;
					enumEntry.ReservedProperty = text + text2 + "\\" + text2 + "AlgorithmTab.xml";
					enumEntry.Type = array2[num];
					EnumEntry enumEntry2 = enumEntry;
					enumEntry2.Description = enumEntry2.DisplayName;
					observableCollection.Add(enumEntry2);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("get device file is error," + ex.ToString());
		}
		return observableCollection;
	}
}
