using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml;
using SunEyeVision.SourceCommon.GateWay.BaseXml;
using SunEyeVision.SourceCommon.GateWay.Data;
using SunEyeVision.SourceCommon.GateWay.Data.Common;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.SourceCommon.GateWay.Server;
using SunEyeVision.SourceCommon.GateWay.Interface;
using SunEyeVision.SourceCommon.Controls;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class NameValueItem : BaseNode, INotifyPropertyChanged, IParamItem, ISaveNode, IName
{
	public delegate void CurValueChangedHandler(object sender, EventArgs e);

	public string AlgorithmIndex;

	public bool IsInitGetValue;

	public bool IsCustomWidth;

	protected double CustomParamCHAllWidth = 380.0;

	protected double CustomParamENAllWidth = 380.0;

	public double ItemWidth = 310.0;

	private string TriggerCondition = "";

	[XmlMark(true)]
	public string Name;

	[XmlMark(true)]
	public string NameSpace;

	public bool Enable = true;

	public string Description;

	public string DisplayName;

	public string Visibility;

	public string AccessMode;

	public ObservableCollection<object> Triggers;

	public ObservableCollection<object> Initers;

	public bool IsInit;

	public bool CustomVisible = true;

	public bool SupportChangeEnable;

	private string groupName;

	private ItemState _MyItemState;

	public const uint IMVS_E_MODU_CALLORDER = 2684354562u;

	private ModuleTagInfo _moduleTag;

	private object _operation;

	private PropertyInfo NamePro;

	private const int maxWaitTime = 300;

	public static EventHandler SetParamUnitExtern;

	public static EventHandler GetParamUnitExtern;

	public bool IsGetShowError = true;

	public string AlgorithmIndexA
	{
		get
		{
			return AlgorithmIndex;
		}
		set
		{
			AlgorithmIndex = value;
			OnPropertyChanged("AlgorithmIndex");
		}
	}

	public double ItemWidthA
	{
		get
		{
			if (!IsCustomWidth)
			{
				if (!(AppLocalizationService.GetLang("Language") == "English"))
				{
					return CustomParamCHAllWidth;
				}
				return CustomParamENAllWidth;
			}
			return ItemWidth;
		}
		set
		{
			ItemWidth = value;
			OnPropertyChanged("ItemWidthA");
		}
	}

	public string NameA
	{
		get
		{
			return Name;
		}
		set
		{
			Name = value;
			OnPropertyChanged("NameA");
		}
	}

	public string NameSpaceA
	{
		get
		{
			return NameSpace;
		}
		set
		{
			NameSpace = value;
			OnPropertyChanged("NameSpaceA");
		}
	}

	public virtual bool CustomVisibleA
	{
		get
		{
			return CustomVisible;
		}
		set
		{
			if (CustomVisible != value)
			{
				CustomVisible = value;
				OnPropertyChanged("CustomVisibleA");
			}
		}
	}

	public virtual bool NeedInit => true;

	public bool EnableA
	{
		get
		{
			return Enable;
		}
		set
		{
			Enable = value;
			OnPropertyChanged("EnableA");
		}
	}

	public string DescriptionA
	{
		get
		{
			return Description;
		}
		set
		{
			Description = value;
			OnPropertyChanged("DescriptionA");
		}
	}

	public virtual string DisplayNameA
	{
		get
		{
			return DisplayName;
		}
		set
		{
			DisplayName = value;
			OnPropertyChanged("DisplayNameA");
		}
	}

	public string VisibilityA
	{
		get
		{
			return Visibility;
		}
		set
		{
			Visibility = value;
			OnPropertyChanged("VisibilityA");
		}
	}

	public string AccessModeA
	{
		get
		{
			return AccessMode;
		}
		set
		{
			AccessMode = value;
			OnPropertyChanged("AccessModeA");
		}
	}

	public bool SupportChangeEnableA
	{
		get
		{
			return SupportChangeEnable;
		}
		set
		{
			SupportChangeEnable = value;
			OnPropertyChanged("SupportChangeEnableA");
		}
	}

	public ObservableCollection<object> TriggersA
	{
		get
		{
			return Triggers;
		}
		set
		{
			Triggers = value;
			OnPropertyChanged("TriggersA");
		}
	}

	public ObservableCollection<object> InitersA
	{
		get
		{
			return Initers;
		}
		set
		{
			Initers = value;
			OnPropertyChanged("InitersA");
		}
	}

	public string OldValue { get; set; }

	public virtual string Value { get; set; }

	public virtual string DisplayType
	{
		get
		{
			return GetType().Name;
		}
		set
		{
		}
	}

	public string GroupName
	{
		get
		{
			if (string.IsNullOrWhiteSpace(groupName))
			{
				bool flag = false;
				if (parentNode is Category category)
				{
					Tab tab = category.GetParentNode<Tab>();
					if (tab != null && tab.CategorysA != null)
					{
						object obj = tab.CategorysA?.FirstOrDefault((object x) => (x as Category).NameA == "Tab_PLCAddress");
						if (obj != null)
						{
							flag = true;
						}
					}
					groupName = category.Name + ";" + category.DisplayType + ";" + category.LinePartVisible + ";" + category.IsVisible + ";" + flag;
				}
			}
			return groupName;
		}
		set
		{
			if (groupName != value)
			{
				groupName = value;
				OnPropertyChanged("GroupName");
			}
		}
	}

	public virtual ItemState MyItemState
	{
		get
		{
			return _MyItemState;
		}
		set
		{
			if (_MyItemState != value)
			{
				_MyItemState = value;
				OnPropertyChanged("MyItemState");
			}
		}
	}

	public string ComTailName { get; set; }

	public string ComName => Name + ((ComTailName == null) ? "" : ComTailName);

	public object Operation
	{
		get
		{
			if (_operation == null && GetTopBaseNode() is AlgorithmTabRoot algorithmTabRoot)
			{
				_operation = algorithmTabRoot.Owner;
			}
			return _operation;
		}
		set
		{
			if (_operation != value)
			{
				_operation = value;
				OnPropertyChanged("Operation");
			}
		}
	}

	public PropertyInfo NameProA
	{
		get
		{
			if (NamePro == null)
			{
				NamePro = Operation?.GetType()?.GetProperty(Name);
			}
			return NamePro;
		}
	}

	string IName.Name
	{
		get
		{
			return Name;
		}
		set
		{
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public event EventHandler SetValueCompleted;

	public event EventHandler GetValueCompleted;

	public event CurValueChangedHandler OnCurValueChanged;

	protected virtual void OnPropertyChanged(string proName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(proName));
		}
		if (!string.IsNullOrEmpty(TriggerCondition) && TriggerCondition.Equals(proName))
		{
			return;
		}
		try
		{
			TriggerBusiness(proName);
			if ("CurValueA" == proName && OnCurValueChanged != null)
			{
				OnCurValueChanged(this, null);
			}
		}
		catch
		{
		}
	}

	protected void SetProperty<T>(ref T prop, T value, [CallerMemberName] string propertyName = null)
	{
		if (!EqualityComparer<T>.Default.Equals(prop, value))
		{
			prop = value;
			OnPropertyChanged(propertyName);
		}
	}

	private void SetTriggerDisable(string Condition)
	{
		TriggerCondition = Condition;
	}

	private void SetTriggerEnable()
	{
		TriggerCondition = "";
	}

	protected bool IsUnConnect()
	{
		return false;
	}

	public void XmlLoadedTask()
	{
		if (Triggers == null)
		{
			return;
		}
		foreach (ITrigger trigger in Triggers)
		{
			if (trigger.GetSetters() == null)
			{
				continue;
			}
			foreach (Setter setter in trigger.GetSetters())
			{
				setter.Init();
			}
		}
	}

	public void NotifyTrigger()
	{
		if (NeedInit)
		{
			IsInit = true;
			OnPropertyChanged("CurValueA");
			OnPropertyChanged("CustomVisibleA");
			IsInit = false;
		}
	}

	protected void TriggerBusiness(string proName)
	{
		if (Triggers == null)
		{
			return;
		}
		foreach (ITrigger trigger3 in Triggers)
		{
			if (trigger3.CheckProperty(proName))
			{
				trigger3.ReOnTrigger();
			}
		}
		foreach (ITrigger trigger4 in Triggers)
		{
			if (trigger4.CheckProperty(proName))
			{
				trigger4.OnTrigger(this);
			}
		}
	}

	public override BaseNode Init(XmlNode node)
	{
		base.Init(node);
		if (Initers != null && Initers.Count > 0)
		{
			foreach (Setter initer in Initers)
			{
				initer.CreatOperateInstance();
			}
		}
		return this;
	}

	public virtual void InniterBusiness()
	{
		if (Initers == null)
		{
			return;
		}
		foreach (Setter initer in Initers)
		{
			initer.Operate(null);
		}
	}

	public virtual void OnInniterBusinessFinish()
	{
	}

	public virtual void OnShownFinish()
	{
	}

	public string GetSaveString(NodePathType mode)
	{
		BaseNode baseNode = this;
		BaseNode baseNode2 = baseNode.GetParentNode() as BaseNode;
		StringBuilder stringBuilder = new StringBuilder(Name);
		while (baseNode2 != null)
		{
			FieldInfo[] fields = baseNode2.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public);
			IEnumerable<FieldInfo> enumerable = fields.Where((FieldInfo p) => typeof(IList).IsAssignableFrom(p.FieldType));
			bool flag = false;
			foreach (FieldInfo item in enumerable)
			{
				if (item.GetValue(baseNode2) is IList list && list.Contains(baseNode))
				{
					stringBuilder.Insert(0, '.').Insert(0, item.Name);
					if (baseNode2 is IName)
					{
						stringBuilder.Insert(0, '.').Insert(0, (baseNode2 as IName).Name);
					}
					baseNode = baseNode2;
					baseNode2 = baseNode.GetParentNode() as BaseNode;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return "";
			}
		}
		if (!(baseNode is IOwner))
		{
			return "";
		}
		return stringBuilder.ToString();
	}

	public virtual void SetPropertyValueByName(string Name, object value)
	{
		PropertyInfo[] properties = GetType().GetProperties();
		PropertyInfo[] array = properties;
		foreach (PropertyInfo propertyInfo in array)
		{
			if (!(propertyInfo.Name == Name))
			{
				continue;
			}
			if (value is string text)
			{
				TypeConverter converter = TypeDescriptor.GetConverter(propertyInfo.PropertyType);
				if (converter.CanConvertFrom(typeof(string)))
				{
					object value2 = converter.ConvertFromInvariantString(text);
					propertyInfo.SetValue(this, value2);
				}
				else
				{
					propertyInfo.SetValue(this, value);
				}
			}
			else
			{
				propertyInfo.SetValue(this, value);
			}
			break;
		}
	}

	public void SetPropertyValueByNameNotrigger(string Name, object value)
	{
		SetTriggerDisable(Name);
		SetPropertyValueByName(Name, value);
		SetTriggerEnable();
	}

	public virtual object GetPropertyValueByName(string Name)
	{
		PropertyInfo[] properties = GetType().GetProperties();
		PropertyInfo[] array = properties;
		foreach (PropertyInfo propertyInfo in array)
		{
			if (propertyInfo.Name == Name)
			{
				return propertyInfo.GetValue(this, null);
			}
		}
		return null;
	}

	public override string ToString()
	{
		return DisplayType + " " + Name + " " + DisplayName;
	}

	public virtual int SetParamUnit()
	{
		if (string.IsNullOrEmpty(AccessMode) || !AccessMode.ToLower().Contains("w"))
		{
			OnSetValueCompleted(success: false);
			return -2;
		}
		string value = Value;
		try
		{
			Check(value);
		}
		catch (Exception ex)
		{
			string lang = AppLocalizationService.GetLang("Lang_ParamGet");
			HikMessageBox.Show(lang + ex.Message, MessageIcons.Error);
			Value = OldValue;
			OnSetValueCompleted(success: false);
			return -2;
		}
		return SetParamUnitByZmq(value);
	}

	protected virtual void OnSetValueCompleted(bool success)
	{
		if (SetValueCompleted != null)
		{
			SetValueCompleted(this, success ? new EventArgs() : null);
		}
	}

	protected virtual void OnGetValueCompleted(bool success)
	{
		if (GetValueCompleted != null)
		{
			GetValueCompleted(this, success ? new EventArgs() : null);
		}
	}

	public int SetParamUnitByZmq()
	{
		MyItemState = ItemState.Normal;
		ModuleTagInfo moduleTagInfo = GetModuleTagInfo();
		int num = -1;
		if (num != 0)
		{
			MyItemState = ItemState.SetParamErro;
			OnSetValueCompleted(success: false);
			return num;
		}
		OnSetValueCompleted(success: true);
		return 0;
	}

	protected ModuleTagInfo GetModuleTagInfo()
	{
		if (_moduleTag != null)
		{
			return _moduleTag;
		}
		if (GetTopBaseNode() is AlgorithmTabRoot algorithmTabRoot)
		{
			_moduleTag = algorithmTabRoot.Owner as ModuleTagInfo;
		}
		return _moduleTag;
	}

	public object GetParam()
	{
		if (NameProA == null)
		{
			return null;
		}
		return NameProA.GetValue(Operation);
	}

	public void SetParam(object value)
	{
		if (!(NameProA == null))
		{
			NameProA.SetValue(Operation, value);
		}
	}

	public void SetIntParam(int value)
	{
		switch (Type.GetTypeCode(NameProA.PropertyType))
		{
		case TypeCode.Int16:
		case TypeCode.Int32:
		case TypeCode.Int64:
			SetParam(value);
			break;
		case TypeCode.UInt16:
		case TypeCode.UInt32:
		case TypeCode.UInt64:
			SetParam((uint)value);
			break;
		}
	}

	public int GetIntParam()
	{
		switch (Type.GetTypeCode(NameProA.PropertyType))
		{
		case TypeCode.Int16:
		case TypeCode.Int32:
		case TypeCode.Int64:
			return (int)GetParam();
		case TypeCode.UInt16:
		case TypeCode.UInt32:
		case TypeCode.UInt64:
			return (int)(uint)GetParam();
		default:
			throw new Exception("In_IntFail");
		}
	}

	public int SetParamUnit(string value)
	{
		if (!AccessMode.ToLower().Contains("w"))
		{
			OnSetValueCompleted(success: false);
			return -2;
		}
		return SetParamUnitByZmq(value);
	}

	public int SetParamUnitByZmq(string value)
	{
		MyItemState = ItemState.Normal;
		ModuleTagInfo moduleTagInfo = GetModuleTagInfo();
		if (moduleTagInfo == null)
		{
			return 0;
		}
		int result = -1;
		if (value == null)
		{
			return result;
		}
		result = ((moduleTagInfo.nParentNodeID >= 0) ? GatewaySdkManager.Instance.GW_SetModuleParam(moduleTagInfo.nParentNodeID, ComName, value, moduleTagInfo.nNodeID) : GatewaySdkManager.Instance.GW_SetModuleParam(moduleTagInfo.nNodeID, ComName, value));
		if (result != 0)
		{
			MyItemState = ItemState.SetParamErro;
			return result;
		}
		OldValue = value;
		OnSetValueCompleted(success: true);
		return 0;
	}

	public virtual void SetParamValue(string value)
	{
		if (SetParamUnitExtern != null)
		{
			SetParamUnitExtern(this, new ObjectEventArgs
			{
				Param = value
			});
		}
	}

	public virtual int GetParamUnit()
	{
		if (string.IsNullOrEmpty(AccessMode) || !AccessMode.ToLower().Contains("r"))
		{
			OnGetValueCompleted(success: false);
			return -2;
		}
		return GetParamUnitByZmq();
	}

	public int GetParamUnitByZmq()
	{
		MyItemState = ItemState.Normal;
		string paramValue = string.Empty;
		ModuleTagInfo moduleTagInfo = GetModuleTagInfo();
		if (moduleTagInfo == null)
		{
			GetParamValue();
		}
		else
		{
			int num = -1;
			num = ((moduleTagInfo.nParentNodeID >= 0) ? GatewaySdkManager.Instance.GW_GetModuleParam(moduleTagInfo.nParentNodeID, ComName, ref paramValue, moduleTagInfo.nNodeID) : GatewaySdkManager.Instance.GW_GetModuleParam(moduleTagInfo.nNodeID, ComName, ref paramValue));
			if (num != 0)
			{
				OnGetValueCompleted(success: true);
				if (IsGetShowError)
				{
					MyItemState = ItemState.GetParamErro;
				}
				return -1;
			}
			string text = paramValue;
			try
			{
				Check(text);
				if (Value != text)
				{
					OldValue = text;
					Value = text;
				}
			}
			catch (Exception ex)
			{
				OnGetValueCompleted(success: false);
				string lang = AppLocalizationService.GetLang("Lang_ParamGet");
				if (IsGetShowError)
				{
					HikMessageBox.Show(lang + ex.Message, MessageIcons.Error);
				}
			}
		}
		OnGetValueCompleted(success: true);
		return 0;
	}

	public virtual void GetParamValue()
	{
	}

	public virtual void Check(string value)
	{
	}
}
