using SunEyeVision.AppInterface;
using SunEyeVision.Core;
using SunEyeVision.XmlParser;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 显示元素勾选行（原厂 FrontDisplayItem.cs:9-101）。
///
/// 每个实例代表"某上游模块的一个可保存显示元素"：Source 是显示对象，Requester 是订阅方（输出图像模块），
/// Owner 是显示元素所属模块。勾选/取消时把状态写回订阅方的 SetSaveStatus 参数。
/// </summary>
public class FrontDisplayItem : BaseParamNode, IOwner
{
	private object _source;

	private object _requester;

	private object _owner;

	public bool IsDisplay = true;

	public object Source
	{
		get
		{
			return _source;
		}
		set
		{
			if (_source != value)
			{
				_source = value;
				OnPropertyChanged("Source");
			}
		}
	}

	public object Requester
	{
		get
		{
			return _requester;
		}
		set
		{
			if (_requester != value)
			{
				_requester = value;
				OnPropertyChanged("Requester");
			}
		}
	}

	public bool IsDisplayA
	{
		get
		{
			return IsDisplay;
		}
		set
		{
			if (IsDisplay == value)
			{
				return;
			}
			if (Source == null || Requester == null)
			{
				IsDisplay = false;
				return;
			}
			SaveImageDisplayHelper.SetSaveStatus(Source as Object, Requester as SevModule, Owner as SevModule, isVis: value);
			IsDisplay = value;
			OnPropertyChanged("IsDisplayA");
		}
	}

	public object Owner
	{
		get
		{
			return _owner;
		}
		set
		{
			_owner = value;
		}
	}
}
