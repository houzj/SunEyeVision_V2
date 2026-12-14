using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Input;
using Mvvm.Commands;
using SunEyeVision.AppInterface;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.Localization;
using SunEyeVision.XmlParser.ItemInterface;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 计时统计参数页（原厂 TimeConfig，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/TimeStatisticModuleControl/Apps.XmlParser.ParamTab/TimeConfig.cs）。
///
/// 参数通道：二进制参数 TimeStatisticText，每行 "%名称%:起始模块ID:结束模块ID;"，UTF-8 后补 0 字节
/// （原厂 SetTimeParam）。每行对应一个 float 动态输出（默认名 时间N / TimeN）。
/// 本实现的行选择用「模块 ID 输入框」代替原厂的前序模块下拉，落库格式与执行语义不变。
/// </summary>
public class TimeConfig : NameValueItem
{
	public const string ParamKey = "TimeStatisticText";

	private ObservableCollection<TimeStatisticItem> _items;

	private DelegateCommand _addCommand;

	private readonly HashSet<string> _createdOutputs = new HashSet<string>(StringComparer.Ordinal);

	public ObservableCollection<TimeStatisticItem> TimeStatisticItems
	{
		get
		{
			if (_items == null)
			{
				_items = new ObservableCollection<TimeStatisticItem>();
			}
			return _items;
		}
		set
		{
			if (_items != value)
			{
				_items = value;
				OnPropertyChanged("TimeStatisticItems");
			}
		}
	}

	public ICommand AddCommond => _addCommand ?? (_addCommand = new DelegateCommand(AddCmdExecute));

	public override void InniterBusiness()
	{
		base.InniterBusiness();
		GetParam();
	}

	/// <summary>按原厂 SetTimeParam：可见行序列化为 "%名称%:起始ID:结束ID;" 并写回参数。</summary>
	public override int SetParamUnit()
	{
		SevModule module = GetSevModule();
		if (module == null)
		{
			return 0;
		}
		StringBuilder builder = new StringBuilder();
		foreach (TimeStatisticItem item in TimeStatisticItems)
		{
			builder.Append('%');
			builder.Append(item.TimeName);
			builder.Append("%:");
			builder.Append(item.StartModuleId);
			builder.Append(':');
			builder.Append(item.EndModuleId);
			builder.Append(';');
		}
		byte[] bytes = Encoding.UTF8.GetBytes(builder.ToString());
		byte[] buffer = new byte[bytes.Length + 1];
		Buffer.BlockCopy(bytes, 0, buffer, 0, bytes.Length);
		((IUserBytesData)module.Params)[ParamKey] = buffer;
		SyncOutputs(module);
		UpdateDisplayIndex();
		return 0;
	}

	public void GetParam()
	{
		TimeStatisticItems.Clear();
		SevModule module = GetSevModule();
		if (module == null)
		{
			return;
		}
		byte[] raw = null;
		try
		{
			raw = ((IUserBytesData)module.Params)[ParamKey];
		}
		catch (Exception)
		{
			// 参数尚未写入（新建模块）：按空表显示，不把参数行标成读取失败。
			raw = null;
		}
		MyItemState = ItemState.Normal;
		if (raw == null || raw.Length == 0)
		{
			return;
		}
		string text = Encoding.UTF8.GetString(raw);
		int zero = text.IndexOf('\0');
		if (zero >= 0)
		{
			text = text.Substring(0, zero);
		}
		foreach (string line in text.Split(';'))
		{
			if (line.Length == 0)
			{
				continue;
			}
			string[] parts = line.Split(':');
			if (parts.Length != 3)
			{
				continue;
			}
			string name = parts[0].Replace("%", string.Empty);
			if (name.Length == 0)
			{
				continue;
			}
			AddItem(name, parts[1], parts[2]);
		}
		SyncOutputs(module);
		UpdateDisplayIndex();
	}

	public void RemoveItem(TimeStatisticItem item)
	{
		if (item == null || !TimeStatisticItems.Remove(item))
		{
			return;
		}
		SetParamUnit();
	}

	public void UpdateDisplayIndex()
	{
		for (int i = 0; i < TimeStatisticItems.Count; i++)
		{
			TimeStatisticItems[i].DisplayIndexA = (i + 1).ToString(CultureInfo.InvariantCulture);
		}
	}

	private void AddCmdExecute()
	{
		if (TimeStatisticItems.Count >= 64)
		{
			throw new InvalidOperationException("计时统计最多配置 64 个计时项");
		}
		string prefix = AppLocalizationService.GetLang("Lang_Time");
		int seq = 0;
		while (TimeStatisticItems.Any(p => p.TimeName == prefix + seq.ToString(CultureInfo.InvariantCulture)))
		{
			seq++;
		}
		AddItem(prefix + seq.ToString(CultureInfo.InvariantCulture), "-1", "-1");
		SetParamUnit();
	}

	private void AddItem(string name, string startId, string endId)
	{
		TimeStatisticItem item = new TimeStatisticItem
		{
			TimeName = name,
			StartModuleId = string.IsNullOrEmpty(startId) ? "-1" : startId,
			EndModuleId = string.IsNullOrEmpty(endId) ? "-1" : endId
		};
		item.SetParentNode(this);
		TimeStatisticItems.Add(item);
	}

	/// <summary>每行对应一个 float 动态输出（原厂 TimeConfig.AddIO → DynamicVmIO(TypeName=float)）。</summary>
	private void SyncOutputs(SevModule module)
	{
		HashSet<string> wanted = new HashSet<string>(TimeStatisticItems.Select(p => p.TimeName), StringComparer.Ordinal);
		foreach (TimeStatisticItem item in TimeStatisticItems)
		{
			if (module.Outputs[item.TimeName] != null)
			{
				_createdOutputs.Add(item.TimeName);
				continue;
			}
			DynamicSevIO io = new DynamicSevIO
			{
				Name = item.TimeName,
				Root = module,
				Parent = module,
				TypeName = "float",
				IsResultShow = true
			};
			module.Outputs.Add(io);
			_createdOutputs.Add(item.TimeName);
		}
		foreach (string name in _createdOutputs.Where(p => !wanted.Contains(p)).ToList())
		{
			SevIO io = module.Outputs[name];
			io?.RemoveSelf();
			_createdOutputs.Remove(name);
		}
	}
}
