using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows.Input;
using Mvvm.Commands;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.Localization;
using SunEyeVision.Xml;
using SunEyeVision.XmlParser;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 发送数据参数页控件（原厂 Communication/SendDatasModule 的 Control 程序集，
/// artifacts/decompile/Communication-SendDatas/SendDatasModuleControl.decompiled.cs）。
///
/// 本文件只做加法：类名、基类与行值格式照原厂，供 BaseNode.LoadNodeListE 解析
/// modules/Communication/SendDatasModule/SendDatasModuleAlgorithmTab.xml。逐项取证：
///   · BooleanTip : Boolean（Control:1313-1315）
///   · ComboxEditSendData : NameValueItem（Control:1316-1500，Value 里 \\r/\\n 与真实控制符互转）
///   · EnumerationLightForSendData : EnumerationLight（Control:1501-1513）
///   · RefreshLightDeviceTypeOperation（Control:99-135）按所选视觉控制器回填 VisionDeviceType
///   · QueueItemIn（Control:4099-4910）行值 <c>名称#对象#启用#下标</c>
///   · GlobalVarItemIn（Control:1514-2262）行值再加 <c>#模块ID+变量名</c>
///   · ModbusItemSend / PLCItemSend（Control:2351-3004 / :3608-4098）行值第 4 段是地址序号
///   · BasicItemSend（Control:474-1020）行值 <c>名称#对象#启用</c>
///   · AddButton_QueueItem / AddButton_GlobalVar（Control:254-375 / :136-253）MaxCount=16
///
/// 未迁移（登记在交付报告）：IOSendData4/7/8/16/20、GateWaySendEventItem、ModbusItemsSend、
/// BasicItemsSend 在原厂是「按设备 IO 口/发送事件/地址表动态建行」的复合控件（Control:5184-7008、
/// :4911-5177、:3005-3524、:1021-1312），本仓没有对应 IO/事件/寄存器地址列表通道，
/// 这里只保留同名节点（BridgeItemBase 形态，不写参数、不伪造行），参数值原样留在方案里。
/// </summary>
public class BooleanTip : Boolean
{
}

public class ComboxEditSendData : NameValueItem
{
	public ObservableCollection<object> EnumEntrys;

	public string CurValue;

	public int RejectType;

	public int LengthA => 32;

	public virtual ObservableCollection<object> EnumEntrysA
	{
		get
		{
			return EnumEntrys;
		}
		set
		{
			if (EnumEntrys != value)
			{
				EnumEntrys = value;
				OnPropertyChanged("EnumEntrysA");
			}
		}
	}

	public int RejectTypeA
	{
		get
		{
			return RejectType;
		}
		set
		{
			RejectType = value;
		}
	}

	/// <summary>
	/// 参数里存转义文本（AlgorithmTab.xml:860-872 的 <c>\r</c>/<c>\n</c>/<c>\r\n</c>），
	/// 界面显示与落库按原厂 ComboxEditSendData.Value 互转（Control:1382-1412）。
	/// </summary>
	public override string Value
	{
		get
		{
			return UnescapeSeparator(CurValue ?? string.Empty);
		}
		set
		{
			if (value != null)
			{
				CurValue = EscapeSeparator(value);
			}
		}
	}

	private static string UnescapeSeparator(string text)
	{
		return text.Replace("\\r", "\r").Replace("\\n", "\n");
	}

	private static string EscapeSeparator(string text)
	{
		return text.Replace("\r", "\\r").Replace("\n", "\\n");
	}
}

/// <summary>视觉控制器设备下拉（原厂 EnumerationLightForSendData，Control:1501-1513）。</summary>
public class EnumerationLightForSendData : EnumerationLight
{
}

/// <summary>
/// 按当前选中的视觉控制器回填 IOControllerType（原厂 RefreshLightDeviceTypeOperation，Control:99-135）。
/// 只读 UI 行为：设备值的第 3 段就是设备类型码。
/// </summary>
public class RefreshLightDeviceTypeOperation : IOperation
{
	public string TargetName = string.Empty;

	private bool _Working;

	public Setter Executor { get; set; }

	public bool Working => _Working;

	public RefreshLightDeviceTypeOperation(string TName)
	{
		TargetName = TName;
	}

	public void GetOriginalValue()
	{
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		EnumerationLightForSendData parent = Executor.GetParentNode<EnumerationLightForSendData>();
		Enumeration target = (parent?.GetTopBaseNode() is AlgorithmTabRoot root
			? root.FindBaseNodeByName(TargetName)
			: null) as Enumeration;
		if (parent == null || target == null || parent.CurValueA == 0)
		{
			return;
		}
		string[] parts = parent.Value?.Split('#');
		if (parts != null && parts.Length == 4
			&& int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int deviceType))
		{
			target.CurValueA = deviceType;
		}
	}

	public void ReOperate()
	{
	}
}

/// <summary>
/// 发送数据行基类：原厂 QueueItemBase / ModbusItemBase / PLCItemBase 的公共部分
/// （Control:4099-4219 / :2263-2350 / :3525-3607），行值由派生类按各自字段数生成。
/// </summary>
public abstract class SendDataRowBase : ButtonSelecter
{
	public bool IsAdded;

	public bool CanDelete = true;

	public int DisplayIndex;

	private DelegateCommand _DeleteCommand;

	public virtual bool IsAddedA
	{
		get
		{
			return IsAdded;
		}
		set
		{
			if (IsAdded != value)
			{
				IsAdded = value;
				OnPropertyChanged("IsAddedA");
			}
		}
	}

	public virtual bool CanDeleteA
	{
		get
		{
			return CanDelete;
		}
		set
		{
			if (CanDelete != value)
			{
				CanDelete = value;
				OnPropertyChanged("CanDeleteA");
			}
		}
	}

	public int DisplayIndexA
	{
		get
		{
			return DisplayIndex;
		}
		set
		{
			if (DisplayIndex != value)
			{
				DisplayIndex = value;
				OnPropertyChanged("DisplayIndexA");
			}
		}
	}

	public virtual ICommand DeleteCommand =>
		(ICommand)(_DeleteCommand ??= new DelegateCommand((Action)DeleteCommandCmdExecute));

	public virtual void DeleteCommandCmdExecute()
	{
		CustomVisibleA = false;
		IsAddedA = false;
		CurValueA = null;
	}

	/// <summary>本行对应的输入端口名：取触发器里写死的对象名，缺省按行号补 SendData&lt;n&gt;。</summary>
	protected string ResolveFilter()
	{
		if (Triggers != null && Triggers.Count > 0 && Triggers[0] is Trigger trigger
			&& trigger.Setters != null && trigger.Setters.Count > 0 && trigger.Setters[0] is Setter setter
			&& !string.IsNullOrEmpty(setter.OperationParams))
		{
			return setter.OperationParams;
		}
		int ordinal = RowOrdinal(Name);
		return ordinal == int.MaxValue ? "SendData1" : "SendData" + ordinal.ToString(CultureInfo.InvariantCulture);
	}

	/// <summary>行名尾部数字（Data3 → 3）；无数字返回 int.MaxValue。</summary>
	protected static int RowOrdinal(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return int.MaxValue;
		}
		int start = name.Length;
		while (start > 0 && char.IsDigit(name[start - 1]))
		{
			start--;
		}
		return start < name.Length
			&& int.TryParse(name.Substring(start), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
			? value
			: int.MaxValue;
	}

	/// <summary>整表里当前可见行的删除按钮可见性（原厂 ModifyDeleteBtnVisibility）。</summary>
	public void ModifyDeleteBtnVisibility()
	{
		if (!(GetParentNode() is Category { ItemsA: var items }))
		{
			return;
		}
		SendDataRowBase[] rows = items.OfType<SendDataRowBase>().Where(row => row.CustomVisibleA).ToArray();
		if (rows.Length > 1)
		{
			foreach (SendDataRowBase row in rows)
			{
				row.CanDeleteA = true;
			}
		}
		else if (rows.Length == 1)
		{
			rows[0].CanDeleteA = false;
		}
	}

	/// <summary>可见行重新编号（原厂 ModifyDisplayIndex，Control:4199-4211）。</summary>
	public void ModifyDisplayIndex()
	{
		if (!(GetParentNode() is Category { ItemsA: var items }))
		{
			return;
		}
		SendDataRowBase[] rows = items.OfType<SendDataRowBase>().Where(row => row.CustomVisibleA).ToArray();
		for (int i = 0; i < rows.Length; i++)
		{
			rows[i].DisplayIndexA = i + 1;
		}
	}

	protected int CurrentOutputType()
	{
		if (GetTopBaseNode() is AlgorithmTabRoot root && root.FindBaseNodeByName("OutputType") is RadioSelecterEx3 selector)
		{
			return selector.CurValueA;
		}
		return -1;
	}

	/// <summary>由派生类决定本行只在哪个 OutputType 下显示（原厂 AnalyseGetMsg 里的 num 比较）。</summary>
	protected abstract int VisibleOutputType { get; }
}

/// <summary>
/// 数据队列行（Data1..16）。行值 <c>名称#SendData&lt;n&gt;#启用#下标</c>
/// （原厂 QueueItemIn.GenerateSetMsg，Control:4812-4836；原生解析格式 <c>%*[^#]#%[^#]#%d#%d</c>）。
/// </summary>
public class QueueItemIn : SendDataRowBase
{
	private string _indexValue = "0";

	protected override int VisibleOutputType => 0;

	public string IndexValueA
	{
		get
		{
			return _indexValue;
		}
		set
		{
			if (_indexValue != value)
			{
				_indexValue = value;
				OnPropertyChanged("IndexValueA");
			}
		}
	}

	public override string Value =>
		Name + "#" + ResolveFilter() + "#" + (IsAdded ? "1" : "0") + "#" + (string.IsNullOrEmpty(_indexValue) ? "0" : _indexValue);

	public override int GetParamUnit()
	{
		MyItemState = ItemState.Normal;
		string text = string.Empty;
		try
		{
			SevModule module = GetSevModule();
			if (module != null)
			{
				text = module.Params[Name];
			}
			Apply(text);
			return 0;
		}
		catch (Exception)
		{
			MyItemState = ItemState.GetParamErro;
			return -1;
		}
	}

	public override int SetParamUnit()
	{
		return SetParamUnitByZmq(Value);
	}

	private void Apply(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			IsAddedA = false;
			CustomVisibleA = false;
			return;
		}
		string[] parts = text.Split('#');
		if (parts.Length < 4 || !int.TryParse(parts[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out int index))
		{
			throw new InvalidOperationException($"发送数据行 {Name} 值格式不正确（需要 \"名称#对象#启用#下标\"）：{text}");
		}
		_indexValue = index.ToString(CultureInfo.InvariantCulture);
		IsAddedA = parts[2].Trim() == "1";
		CustomVisibleA = CurrentOutputType() == VisibleOutputType && IsAddedA;
	}
}

/// <summary>
/// 变量行（GlobalVar1..16）。行值 <c>名称#对象#启用#变量序号[#模块ID+变量名]</c>
/// （原厂 GlobalVarItemIn.GenerateSetMsg，Control:1993-2021）。
/// </summary>
public class GlobalVarItemIn : SendDataRowBase
{
	private string _indexValue = "0";

	protected override int VisibleOutputType => 2;

	/// <summary>变量所属模块与变量名（原厂第 5 段，Control:2044-2063）。</summary>
	public string VariableAddress { get; private set; }

	public string IndexValueA
	{
		get
		{
			return _indexValue;
		}
		set
		{
			if (_indexValue != value)
			{
				_indexValue = value;
				OnPropertyChanged("IndexValueA");
			}
		}
	}

	public override string Value
	{
		get
		{
			string text = Name + "#" + ResolveFilter() + "#" + (IsAdded ? "1" : "0") + "#"
				+ (string.IsNullOrEmpty(_indexValue) ? "0" : _indexValue);
			return string.IsNullOrWhiteSpace(VariableAddress) ? text : text + "#" + VariableAddress;
		}
	}

	public override int GetParamUnit()
	{
		MyItemState = ItemState.Normal;
		string text = string.Empty;
		try
		{
			SevModule module = GetSevModule();
			if (module != null)
			{
				text = module.Params[Name];
			}
			Apply(text);
			return 0;
		}
		catch (Exception)
		{
			MyItemState = ItemState.GetParamErro;
			return -1;
		}
	}

	public override int SetParamUnit()
	{
		return SetParamUnitByZmq(Value);
	}

	private void Apply(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			IsAddedA = false;
			CustomVisibleA = false;
			return;
		}
		string[] parts = text.Split('#');
		if (parts.Length < 4 || !int.TryParse(parts[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out int index))
		{
			throw new InvalidOperationException($"发送数据行 {Name} 值格式不正确（需要 \"名称#对象#启用#变量序号[#模块ID+变量名]\"）：{text}");
		}
		_indexValue = index.ToString(CultureInfo.InvariantCulture);
		VariableAddress = parts.Length > 4 ? parts[4] : null;
		IsAddedA = parts[2].Trim() == "1";
		CustomVisibleA = CurrentOutputType() == VisibleOutputType && IsAddedA;
	}
}

/// <summary>Modbus 地址行（ModbusItem1..16，原厂 ModbusItemSend，Control:2742-2766）。</summary>
public class ModbusItemBase : SendDataRowBase
{
	protected override int VisibleOutputType => 1;
}

public class ModbusItemSend : ModbusItemBase
{
	private string _addressValue = "0";

	public string AddressValueA
	{
		get
		{
			return _addressValue;
		}
		set
		{
			if (_addressValue != value)
			{
				_addressValue = value;
				OnPropertyChanged("AddressValueA");
			}
		}
	}

	public override string Value =>
		Name + "#" + ResolveFilter() + "#" + (IsAdded ? "1" : "0") + "#" + (string.IsNullOrEmpty(_addressValue) ? "0" : _addressValue);

	public override int GetParamUnit()
	{
		MyItemState = ItemState.Normal;
		try
		{
			SevModule module = GetSevModule();
			Apply(module?.Params[Name]);
			return 0;
		}
		catch (Exception)
		{
			MyItemState = ItemState.GetParamErro;
			return -1;
		}
	}

	public override int SetParamUnit()
	{
		return SetParamUnitByZmq(Value);
	}

	private void Apply(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			IsAddedA = false;
			CustomVisibleA = false;
			return;
		}
		string[] parts = text.Split('#');
		if (parts.Length < 4 || !int.TryParse(parts[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out int address))
		{
			throw new InvalidOperationException($"发送数据行 {Name} 值格式不正确（需要 \"名称#对象#启用#地址\"）：{text}");
		}
		_addressValue = address.ToString(CultureInfo.InvariantCulture);
		IsAddedA = parts[2].Trim() == "1";
		CustomVisibleA = CurrentOutputType() == VisibleOutputType && IsAddedA;
	}
}

/// <summary>PLC 地址行（PLCItem1..16，原厂 PLCItemSend，Control:3925-3949）。</summary>
public class PLCItemBase : SendDataRowBase
{
	protected override int VisibleOutputType => 1;
}

public class PLCItemSend : PLCItemBase
{
	private string _addressValue = "0";

	public string AddressValueA
	{
		get
		{
			return _addressValue;
		}
		set
		{
			if (_addressValue != value)
			{
				_addressValue = value;
				OnPropertyChanged("AddressValueA");
			}
		}
	}

	public override string Value =>
		Name + "#" + ResolveFilter() + "#" + (IsAdded ? "1" : "0") + "#" + (string.IsNullOrEmpty(_addressValue) ? "0" : _addressValue);

	public override int GetParamUnit()
	{
		MyItemState = ItemState.Normal;
		try
		{
			SevModule module = GetSevModule();
			Apply(module?.Params[Name]);
			return 0;
		}
		catch (Exception)
		{
			MyItemState = ItemState.GetParamErro;
			return -1;
		}
	}

	public override int SetParamUnit()
	{
		return SetParamUnitByZmq(Value);
	}

	private void Apply(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			IsAddedA = false;
			CustomVisibleA = false;
			return;
		}
		string[] parts = text.Split('#');
		if (parts.Length < 4 || !int.TryParse(parts[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out int address))
		{
			throw new InvalidOperationException($"发送数据行 {Name} 值格式不正确（需要 \"名称#对象#启用#地址\"）：{text}");
		}
		_addressValue = address.ToString(CultureInfo.InvariantCulture);
		IsAddedA = parts[2].Trim() == "1";
		CustomVisibleA = CurrentOutputType() == VisibleOutputType && IsAddedA;
	}
}

/// <summary>透传行（基础设备）。行值 <c>名称#对象#启用</c>（原厂 BasicItemSend，Control:474-1020）。</summary>
public class BasicItemSend : SendDataRowBase
{
	protected override int VisibleOutputType => 1;

	public override string Value => Name + "#" + ResolveFilter() + "#" + (IsAdded ? "1" : "0");

	public override int GetParamUnit()
	{
		MyItemState = ItemState.Normal;
		try
		{
			SevModule module = GetSevModule();
			Apply(module?.Params[Name]);
			return 0;
		}
		catch (Exception)
		{
			MyItemState = ItemState.GetParamErro;
			return -1;
		}
	}

	public override int SetParamUnit()
	{
		return SetParamUnitByZmq(Value);
	}

	private void Apply(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			IsAddedA = false;
			CustomVisibleA = false;
			return;
		}
		string[] parts = text.Split('#');
		if (parts.Length < 3)
		{
			throw new InvalidOperationException($"发送数据行 {Name} 值格式不正确（需要 \"名称#对象#启用\"）：{text}");
		}
		IsAddedA = parts[2].Trim() == "1";
		CustomVisibleA = CurrentOutputType() == VisibleOutputType && IsAddedA;
	}
}

/// <summary>
/// 「添加」按钮公共实现（原厂 AddButton_QueueItem / AddButton_GlobalVar，Control:254-375 / :136-253）：
/// 按 <see cref="MaxCount"/> 取第一行未启用行，移到自己前面并置为启用。
/// 节点本身不落库（原厂同样不写参数）。
/// </summary>
public abstract class SendDataAddButton : NameValueItem
{
	private List<string> _relatedItemsName;

	private List<SendDataRowBase> _rows;

	public int MaxCount;

	public string RelatedItems;

	private DelegateCommand _clickCommand;

	public List<SendDataRowBase> Rows
	{
		get
		{
			if (_rows == null)
			{
				_rows = new List<SendDataRowBase>();
				if (GetParentNode(2u) is Tab tab && _relatedItemsName != null)
				{
					foreach (string item in _relatedItemsName)
					{
						if (tab.FindBaseNodeByName(item) is SendDataRowBase row)
						{
							_rows.Add(row);
						}
					}
				}
			}
			return _rows;
		}
	}

	public ICommand ClickCommand => (ICommand)(_clickCommand ??= new DelegateCommand((Action)ClickCommandCmdExecute));

	public override BaseNode Init(System.Xml.XmlNode node)
	{
		base.Init(node);
		if (!string.IsNullOrEmpty(RelatedItems))
		{
			RelatedItems = RelatedItems.Replace("\r", string.Empty)
				.Replace("\n", string.Empty)
				.Replace("\t", string.Empty)
				.Replace(" ", string.Empty);
			_relatedItemsName = RelatedItems.Split(',').ToList();
		}
		return this;
	}

	private void ClickCommandCmdExecute()
	{
		int count = Rows.FindAll(row => row.CustomVisibleA).Count;
		if (count >= MaxCount)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("最多添加") + ":" + MaxCount, MessageButtons.Normal, MessageIcons.Warning);
			return;
		}
		SendDataRowBase row = Rows.FirstOrDefault(item => !item.CustomVisibleA);
		if (row == null)
		{
			return;
		}
		row.CurValueA = null;
		if (GetParentNode() is Category category)
		{
			category.ItemsA.Remove(row);
			category.ItemsA.Insert(category.ItemsA.IndexOf(this), row);
		}
		if (GetParentNode(2u) is Tab tab)
		{
			tab.Collection.Remove(row);
			tab.Collection.Insert(tab.Collection.IndexOf(this), row);
		}
		row.IsAddedA = true;
		row.CustomVisibleA = true;
	}
}

/// <summary>数据队列行的「添加」按钮（AlgorithmTab.xml:1892-1900，MaxCount=16）。</summary>
public class AddButton_QueueItem : SendDataAddButton
{
}

/// <summary>变量行的「添加」按钮（AlgorithmTab.xml:2816-2824，MaxCount=16）。</summary>
public class AddButton_GlobalVar : SendDataAddButton
{
}
