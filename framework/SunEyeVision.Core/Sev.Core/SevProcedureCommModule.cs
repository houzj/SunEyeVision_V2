using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Core;

/// <summary>
/// 流程通信模块（原厂 <c>Module(sp)\x64\Global\ProcedureComm\ProcedureComm.dll</c>）。
///
/// 原厂该模块是原生实现，参数不是 XML 声明的，而是模块自有的「一组发送项 + 当前选中项」：
/// 读取按名字分发（REA 反编译 <c>ProcedureComm.dll</c> FUN_1800144b0，参数串地址
/// 0x18001d1c0..0x18001d258）：
/// <list type="bullet">
/// <item><c>GetTimerItems</c>：遍历内部项，挑 <c>Mode==1</c> 的项输出 (id, 间隔) 对；</item>
/// <item><c>AllItemsId</c>：遍历内部项，每项追加「id + ';'」，末尾带分号（分隔符 ';' 位于 0x18001d1dc，
///   调用方 <c>DynamicObjectConfigControl/Apps.XmlParser.ParamTab/ProcedureCommDynamicIO.cs:110</c>
///   就是 <c>TrimEnd(';').Split(';')</c>）；</item>
/// <item><c>ItemMode</c> / <c>Interval</c> / <c>TargetDevice</c> / <c>IODeviceID</c> / <c>AddressIndex</c> /
///   <c>ControllerOK</c> / <c>ControllerNG</c> / <c>ControllerTimeout</c>：读「当前选中项」的字段。</item>
/// </list>
/// 写入口在同程序集 FUN_180014e10（字符串 0x18001d358=AddItem、0x18001d360=DeleteItem、
/// 0x18001d370=SelectItem、0x18001d430=DeleteAllItems），命令项本身不是持久状态。
///
/// 本产品没有原生模块，按层职责用本类承载同一协议：命令在 <see cref="OnParamChanged"/> 里消费成项状态，
/// 读取键始终是项状态的投影，避免参数页因「参数不存在」抛错（原缺陷见任务 #69）。
/// </summary>
public class SevProcedureCommModule : SevModule
{
	/// <summary>读取键：全部发送项的 ID 串（末尾带 ';'）。</summary>
	internal const string AllItemsIdKey = "AllItemsId";

	/// <summary>读取键：当前选中项的模式（1=定时发送，2=流程结束时发送）。</summary>
	internal const string ItemModeKey = "ItemMode";

	/// <summary>读取键：当前选中项的间隔（毫秒）。</summary>
	internal const string IntervalKey = "Interval";

	/// <summary>读取键：当前选中项的发送对象。</summary>
	internal const string TargetDeviceKey = "TargetDevice";

	/// <summary>读取键：当前选中项的 IO 设备号。</summary>
	internal const string IODeviceIDKey = "IODeviceID";

	/// <summary>读取键：当前选中项的地址索引。</summary>
	internal const string AddressIndexKey = "AddressIndex";

	/// <summary>读取键：当前选中项 OK 时发送的通信项（<c>-1</c> 表示不发送）。</summary>
	internal const string ControllerOKKey = "ControllerOK";

	/// <summary>读取键：当前选中项 NG 时发送的通信项。</summary>
	internal const string ControllerNGKey = "ControllerNG";

	/// <summary>读取键：当前选中项超时后发送的通信项。</summary>
	internal const string ControllerTimeoutKey = "ControllerTimeout";

	/// <summary>读取键：定时发送项清单（原厂按 (id, 间隔) 成对返回，本产品由执行侧按需读取）。</summary>
	internal const string GetTimerItemsKey = "GetTimerItems";

	/// <summary>命令：新增一个发送项，值为新项 ID，命令后选中项切到新项（后续字段写入落在它上面）。</summary>
	internal const string AddItemKey = "AddItem";

	/// <summary>命令：删除值为 ID 的发送项。</summary>
	internal const string DeleteItemKey = "DeleteItem";

	/// <summary>命令：清空全部发送项。</summary>
	internal const string DeleteAllItemsKey = "DeleteAllItems";

	/// <summary>命令：把当前选中项切到值为 ID 的项，之后的字段读写都指向它。</summary>
	internal const string SelectItemKey = "SelectItem";

	private static readonly string[] ProjectionKeys =
	{
		ItemModeKey, IntervalKey, TargetDeviceKey, IODeviceIDKey,
		AddressIndexKey, ControllerOKKey, ControllerNGKey, ControllerTimeoutKey
	};

	private readonly List<TransmitItem> _items = new List<TransmitItem>();

	private TransmitItem _selected;

	public SevProcedureCommModule()
	{
		SeedReadKeys();
	}

	public SevProcedureCommModule(ImvsSdkDefine.IMVS_MODULE_INFO module)
		: base(module)
	{
		SeedReadKeys();
		RefreshItemsId();
	}

	/// <summary>一项发送配置。字段名与原厂参数同名，值按参数表口径保存为字符串。</summary>
	private sealed class TransmitItem
	{
		public int Id;
		public string Mode = string.Empty;
		public string Interval = string.Empty;
		public string TargetDevice = string.Empty;
		public string IODeviceID = string.Empty;
		public string AddressIndex = string.Empty;
		public string ControllerOK = string.Empty;
		public string ControllerNG = string.Empty;
		public string ControllerTimeout = string.Empty;
	}

	/// <summary>
	/// 读取键先以空串占位：原厂由模块自己应答任意名字的读取，本产品参数表是字典，
	/// 缺少键时 <c>ModuleManager.GetParamValue</c> 会按原厂「参数不存在」抛异常，
	/// 参数页在读 <c>AllItemsId</c> 时就会中断（本次修复的缺陷）。
	/// </summary>
	private void SeedReadKeys()
	{
		foreach (string key in ProjectionKeys)
		{
			ParamValues.TryAdd(key, string.Empty);
		}
		ParamValues.TryAdd(AllItemsIdKey, string.Empty);
		ParamValues.TryAdd(GetTimerItemsKey, string.Empty);
	}

	/// <summary>
	/// 命令参数消费：与原厂模块把参数写入解释成项状态一致。命令项不落盘（<see cref="IsTransientParam"/>）。
	/// </summary>
	protected override void OnParamChanged(string key, string value)
	{
		switch (key)
		{
			case AddItemKey:
				AddItem(value);
				return;
			case DeleteItemKey:
				DeleteItem(value);
				return;
			case DeleteAllItemsKey:
				_items.Clear();
				_selected = null;
				RefreshItemsId();
				RefreshProjection();
				return;
			case SelectItemKey:
				SelectItem(value);
				return;
			case AllItemsIdKey:
			case GetTimerItemsKey:
				// 读取键不参与写入；命令式写入按原厂忽略。
				return;
		}

		if (!ProjectionKeys.Contains(key))
		{
			return;
		}
		// 字段写入：落到当前选中项（无选中项时原厂也只在有选中项后才应答）。
		if (_selected != null)
		{
			AssignField(_selected, key, value);
		}
	}

	/// <summary>新增项并选中；ID 已存在时按原厂不重复建项，只切选中。</summary>
	private void AddItem(string value)
	{
		if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int id))
		{
			return;
		}
		TransmitItem item = _items.FirstOrDefault(p => p.Id == id);
		if (item == null)
		{
			item = new TransmitItem { Id = id };
			_items.Add(item);
		}
		_selected = item;
		RefreshItemsId();
		RefreshProjection();
	}

	private void DeleteItem(string value)
	{
		if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int id))
		{
			return;
		}
		TransmitItem item = _items.FirstOrDefault(p => p.Id == id);
		if (item == null)
		{
			return;
		}
		_items.Remove(item);
		if (ReferenceEquals(_selected, item))
		{
			_selected = null;
		}
		RefreshItemsId();
		RefreshProjection();
	}

	private void SelectItem(string value)
	{
		if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int id))
		{
			return;
		}
		_selected = _items.FirstOrDefault(p => p.Id == id);
		RefreshProjection();
	}

	/// <summary>全部项 ID 串：每项「id;」，末尾带分号（同原厂 getter）。</summary>
	private void RefreshItemsId()
	{
		StringBuilder builder = new StringBuilder();
		foreach (TransmitItem item in _items)
		{
			builder.Append(item.Id.ToString(CultureInfo.InvariantCulture)).Append(';');
		}
		SetParamValue(AllItemsIdKey, builder.ToString());
	}

	/// <summary>把选中项字段投影到读取键；无选中项时读为空串。</summary>
	private void RefreshProjection()
	{
		foreach (string key in ProjectionKeys)
		{
			SetParamValue(key, _selected == null ? string.Empty : ReadField(_selected, key));
		}
	}

	private static string ReadField(TransmitItem item, string key)
	{
		switch (key)
		{
			case ItemModeKey:
				return item.Mode;
			case IntervalKey:
				return item.Interval;
			case TargetDeviceKey:
				return item.TargetDevice;
			case IODeviceIDKey:
				return item.IODeviceID;
			case AddressIndexKey:
				return item.AddressIndex;
			case ControllerOKKey:
				return item.ControllerOK;
			case ControllerNGKey:
				return item.ControllerNG;
			case ControllerTimeoutKey:
				return item.ControllerTimeout;
			default:
				throw new ArgumentOutOfRangeException(nameof(key), key, "不是通信项字段");
		}
	}

	private static void AssignField(TransmitItem item, string key, string value)
	{
		string text = value ?? string.Empty;
		switch (key)
		{
			case ItemModeKey:
				item.Mode = text;
				return;
			case IntervalKey:
				item.Interval = text;
				return;
			case TargetDeviceKey:
				item.TargetDevice = text;
				return;
			case IODeviceIDKey:
				item.IODeviceID = text;
				return;
			case AddressIndexKey:
				item.AddressIndex = text;
				return;
			case ControllerOKKey:
				item.ControllerOK = text;
				return;
			case ControllerNGKey:
				item.ControllerNG = text;
				return;
			case ControllerTimeoutKey:
				item.ControllerTimeout = text;
				return;
			default:
				throw new ArgumentOutOfRangeException(nameof(key), key, "不是通信项字段");
		}
	}

	/// <summary>
	/// 命令参数只承载一次性语义（原厂服务端写入时即消费），不落盘：
	/// 落盘会让方案带上「添加/删除/选中」的历史动作。
	/// </summary>
	protected override bool IsTransientParam(string key)
	{
		return key == AddItemKey || key == DeleteItemKey || key == DeleteAllItemsKey || key == SelectItemKey;
	}
}
