using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Mvvm.Commands;
using SunEyeVision.Controls.BaseInterface;

namespace SunEyeVision.XmlParser.ParamTab;

public class AddList : NameValueItem
{
	/// <summary>列表项两段顺序：与子类 ParseValue 的解析口径一致（AddList_EdgeInspGroup 为 Hash_模板名）。</summary>
	protected virtual AddListEntryOrder ListEntryOrder => AddListEntryOrder.HashFirst;

	/// <summary>Add 命令载荷里序号前的固定段（AddList_ImageStitch 为模板名 ImageRoi），无则 null。</summary>
	protected virtual string ListAddPayloadValuePrefix => null;

	public ObservableCollection<HeadItem> Headers;

	private ObservableCollection<SubData> EnumEntrys = new ObservableCollection<SubData>();

	private DelegateCommand _ClickCommand = null;

	public ObservableCollection<HeadItem> HeadersA
	{
		get
		{
			return Headers;
		}
		set
		{
			if (Headers != value)
			{
				Headers = value;
				OnPropertyChanged("HeadersA");
			}
		}
	}

	public ObservableCollection<SubData> EnumEntrysA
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

	public ICommand ClickCommand
	{
		get
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			if (_ClickCommand == null)
			{
				_ClickCommand = new DelegateCommand((Action)ClickCommandCmdExecute);
			}
			return (ICommand)_ClickCommand;
		}
	}

	public override void InniterBusiness()
	{
		base.InniterBusiness();
	}

	private void ClickCommandCmdExecute()
	{
		DoAdd();
	}

	public virtual void DoAdd(string value = null, string hashCode = null, int moduleId = -1)
	{
	}

	/// <summary>
	/// 把一条列表命令（Add:/Delete:）落成参数值。
	///
	/// 命令本身按原厂口径写二进制表（由子类在 <see cref="ApplyListCommand"/> 里完成），
	/// 这里额外把命令归一到字符串表：本产品字符串参数与二进制参数是两张独立的表
	/// （<c>SevEngineWorld.Parameters</c> / <c>BinaryParameters</c>），控件 <c>GetParamUnit</c> 读的是字符串表，
	/// 只写二进制表会让参数页重开后看不到子项（多条 Add/Delete 只剩最后一条）。
	/// 原厂由服务端在消费命令后回写字符串参数，本产品没有该环节，故在控件层补齐。
	/// </summary>
	protected void TrackListCommand(string command)
	{
		IParamsConfig tag = GetModuleTagInfo();
		if (tag == null)
		{
			return;
		}
		string current = null;
		try
		{
			current = ((IUserStringData)tag)[ComName];
		}
		catch (Exception)
		{
			// 首次 Add 时该键尚未建立（参数表只有声明过的键）按空列表处理。
			current = null;
		}
		((IUserStringData)tag)[ComName] =
			AddListCommandValue.Apply(current, command, ListEntryOrder, ListAddPayloadValuePrefix);
	}

	/// <summary>
	/// 把一条列表命令落到参数表并返回 0/-1；子类覆盖后先写二进制表（原厂命令通道），
	/// 再转调 <see cref="TrackListCommand"/> 维护字符串表。
	/// </summary>
	protected internal virtual int ApplyListCommand(string command)
	{
		TrackListCommand(command);
		return 0;
	}

	/// <summary>删除行后清理由该行追加的动态输入（子类覆盖：AddList_EdgeInspGroup / AddList_ImageStitch 的 DeleteIo）。</summary>
	protected internal virtual void RemoveListItemIo(string hashCode)
	{
	}

	public override int GetParamUnit()
	{
		return 0;
	}

	public override int SetParamUnit()
	{
		return 0;
	}

	protected void SetEnumEntrysNull()
	{
		EnumEntrys = new ObservableCollection<SubData>();
	}
}
