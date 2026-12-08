using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Input;
using Mvvm.Commands;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 数据分类一条判断条件（原厂 ConditionItem，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/DataClassificationModuleControl/Apps.XmlParser.ParamTab/ConditionItem.cs）。
/// 订阅参数只允许本模块「数据输入」页里的端口（原厂 Group SubscriptionFilterDataClassificationByIO，
/// 操作 GetFrontSingleCombineVmIOTreeClassificationOperation）；判定为闭区间 [Low, High]。
/// </summary>
public class ClassificationConditionItem : NameValueItem
{
	private string _typeName = "int";

	private double _low = 1.0;

	private double _high = 1000.0;

	private int _conditionId;

	private ButtonSelecter _keySelecter;

	private DelegateCommand _deleteCommand;

	private bool _writing;

	public ClassificationConditionGroupItem Owner { get; set; }

	private DataClassificationConfig Config => Owner?.Owner?.Config;

	public int ConditionId
	{
		get => _conditionId;
		set
		{
			if (_conditionId != value)
			{
				_conditionId = value;
				OnPropertyChanged("ConditionId");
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
				Config?.WriteAll();
			}
		}
	}

	public double Low
	{
		get => _low;
		set
		{
			if (Math.Abs(_low - value) > double.Epsilon)
			{
				_low = value;
				OnPropertyChanged("Low");
				Config?.WriteAll();
			}
		}
	}

	public double High
	{
		get => _high;
		set
		{
			if (Math.Abs(_high - value) > double.Epsilon)
			{
				_high = value;
				OnPropertyChanged("High");
				Config?.WriteAll();
			}
		}
	}

	/// <summary>判断条件类型候选（原厂 ConditionGroupItem.SelectTypeIndex：0=int、1=float）。</summary>
	public List<string> TypeNames => new List<string> { "int", "float" };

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

	/// <summary>还原时静默设置订阅路径（不走属性通知，避免加载期反复写回 ConditionText）。</summary>
	internal void SetKeySilently(string path)
	{
		KeySelecter.CurValue = path ?? string.Empty;
	}

	public ICommand DeleteCommand => _deleteCommand
		?? (_deleteCommand = new DelegateCommand(() => Owner?.RemoveCondition(this)));

	/// <summary>数值编辑框失焦提交（整表写回 ConditionText）。</summary>
	public ICommand CommitCommand => new DelegateCommand(() => Config?.WriteAll());

	private ButtonSelecter CreateKeySelecter()
	{
		ButtonSelecter selecter = null;
		if (GroupsRoot.GetInstance()["SubscriptionFilterDataClassificationByIO"] is GroupInfoItem group)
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
			throw new InvalidOperationException("数据分类判断条件订阅选择器缺失（Group.xml 里没有 SubscriptionFilterDataClassificationByIO）");
		}
		selecter.SetParentNode(this);
		selecter.DropOpenSetter.OperationParams = TypeName;
		selecter.InniterBusiness();
		selecter.OnCurValueChanged -= KeySelecterChanged;
		selecter.OnCurValueChanged += KeySelecterChanged;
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
			Config?.WriteAll();
		}
		finally
		{
			_writing = false;
		}
	}

	internal string FormatValue(double value)
	{
		return value.ToString("0.####", CultureInfo.InvariantCulture);
	}
}
