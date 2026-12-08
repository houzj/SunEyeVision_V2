using System;
using System.Collections.Generic;
using System.Windows.Input;
using Mvvm.Commands;
using SunEyeVision.Localization;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 数据排序一条排序规则（原厂 SortItem，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/DataSortModuleControl/Apps.XmlParser.ParamTab/SortItem.cs）。
/// 订阅参数只允许本模块「数据输入」页里的端口（原厂 Group SubscriptionFilterSortByIO，
/// 操作 GetFrontSingleCombineVmIOTreeSortOperation），排序类型 0=顺序/顺时针、1=倒序/逆时针。
/// </summary>
public class DataSortRule : NameValueItem
{
	private string _typeName = "int";

	private int _sortTypeIndex;

	private int _ruleId;

	private string _ruleName;

	private ButtonSelecter _keySelecter;

	private DelegateCommand _deleteCommand;

	private bool _writing;

	public int RuleId
	{
		get => _ruleId;
		set
		{
			if (_ruleId != value)
			{
				_ruleId = value;
				OnPropertyChanged("RuleId");
			}
		}
	}

	public string RuleName
	{
		get => _ruleName;
		set
		{
			if (_ruleName != value)
			{
				_ruleName = value;
				OnPropertyChanged("RuleName");
			}
		}
	}

	public string TypeName
	{
		get => _typeName;
		set
		{
			if (_typeName != value)
			{
				_typeName = value;
				OnPropertyChanged("TypeName");
				OnPropertyChanged("KeySelecter");
			}
		}
	}

	public int SortTypeIndex
	{
		get => _sortTypeIndex;
		set
		{
			if (_sortTypeIndex != value)
			{
				_sortTypeIndex = value;
				OnPropertyChanged("SortTypeIndex");
				(GetParentNode() as DataSortConfig)?.WriteSortText();
			}
		}
	}

	/// <summary>排序规则候选（int/float 顺序-倒序，point 顺时针-逆时针，原厂 FloatTypeSource/PointTypeSource）。</summary>
	public List<string> SortRuleNames => TypeName == "point"
		? new List<string> { AppLocalizationService.GetLang("Clockwise"), AppLocalizationService.GetLang("Anticlockwise") }
		: new List<string> { AppLocalizationService.GetLang("Lang_顺序"), AppLocalizationService.GetLang("Lang_倒序") };

	public ButtonSelecter KeySelecter
	{
		get
		{
			if (_keySelecter == null)
			{
				_keySelecter = CreateKeySelecter();
			}
			return _keySelecter;
		}
	}

	/// <summary>还原时静默设置订阅路径（不走属性通知，避免加载期反复写回 SortText）。</summary>
	internal void SetKeySilently(string path)
	{
		KeySelecter.CurValue = path ?? string.Empty;
	}

	public ICommand DeleteCommand => _deleteCommand ?? (_deleteCommand = new DelegateCommand(() => (GetParentNode() as DataSortConfig)?.RemoveRule(this)));

	private ButtonSelecter CreateKeySelecter()
	{
		ButtonSelecter selecter = null;
		if (GroupsRoot.GetInstance()["SubscriptionFilterSortByIO"] is GroupInfoItem group)
		{
			GroupInfoItem clone = group.Clone<GroupInfoItem>();
			if (clone?.Items != null)
			{
				using (IEnumerator<object> enumerator = clone.Items.GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						selecter = enumerator.Current as ButtonSelecter;
					}
				}
			}
		}
		if (selecter == null)
		{
			throw new InvalidOperationException("数据排序规则订阅选择器缺失（Group.xml 里没有 SubscriptionFilterSortByIO）");
		}
		selecter.SetParentNode(this);
		// 只按类型过滤本模块自身的输出端口；CurValue 就是 SortText 里的订阅路径。
		selecter.DropOpenSetter.OperationParams = TypeName.ToLowerInvariant();
		selecter.InniterBusiness();
		selecter.OnCurValueChanged -= KeySelecterChanged;
		selecter.OnCurValueChanged += KeySelecterChanged;
		// 选择器取值是直接改 CurValueA（原厂靠 Trigger 落库），这里订阅属性变化把 SortText 写回。
		selecter.PropertyChanged -= KeySelecterPropertyChanged;
		selecter.PropertyChanged += KeySelecterPropertyChanged;
		return selecter;
	}

	private void KeySelecterPropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "CurValueA")
		{
			KeySelecterChanged(sender, EventArgs.Empty);
		}
	}

	private void KeySelecterChanged(object sender, EventArgs e)
	{
		if (_writing)
		{
			return;
		}
		_writing = true;
		try
		{
			(GetParentNode() as DataSortConfig)?.WriteSortText();
		}
		finally
		{
			_writing = false;
		}
	}
}
