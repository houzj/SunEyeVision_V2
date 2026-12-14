using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SunEyeVision.AppInterface;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 逻辑运算数据行容器（原厂 AndModuleDynamicIO，反编译同目录）。
/// 职责：
/// 1) 管理若干 int 动态输入，默认名称前缀为 AndInput（原厂执行按 AndInput0..AndInput31 取名，
///    见 AndModule.dll FUN_180007890 的 "AndInput%d"）；
/// 2) 可见行名称以 ';' 连接写入参数 AndText（原厂 AndDynamicIO.SetParamUnit）；
/// 3) NOT 仅允许单行：行数 &gt; 1 时禁用 NOT，模式为 NOT 时禁止添加行（原厂 GetParam/SetParamUnit）。
/// </summary>
public class AndModuleDynamicIO : DynamicIOContainer<AndDynamicIO>
{
	private bool _isAllowAdd = true;

	public bool IsAllowAdd
	{
		get => _isAllowAdd;
		set
		{
			if (_isAllowAdd != value)
			{
				_isAllowAdd = value;
				OnPropertyChanged("IsAllowAdd");
			}
		}
	}

	public override bool IsInitAdd => true;

	public override string DefaultTypeName => "int";

	public override string DefaultName => "AndInput";

	public AndModuleDynamicIO()
	{
	}

	public AndModuleDynamicIO(string name, IOwner dataSource)
		: base(name, dataSource)
	{
	}

	public override object AddIO(string name = null, string type = null, int index = -1)
	{
		// NOT 只作用于单行（原厂 GetParam -> IsAllowAdd=false 时页面按钮不显示，这里再兜一层）。
		if (!IsAllowAdd)
		{
			return null;
		}
		object added = base.AddIO(name, type, index);
		if (added == null)
		{
			return null;
		}
		ModifyDisplayIndex();
		WriteAndText();
		return added;
	}

	public override void RemoveIO(object dymaicIO)
	{
		base.RemoveIO(dymaicIO);
		ModifyDisplayIndex();
		WriteAndText();
	}

	public void InitSource()
	{
		GetParam();
		ModifyDisplayIndex();
	}

	/// <summary>按当前 LogicalMode 与可见行数刷新 NOT 可用性与添加按钮可用性（原厂 GetParam）。</summary>
	public void GetParam()
	{
		EnumerationLogicType modeItem = (GetTopBaseNode() as AlgorithmTabRoot)?.FindBaseNodeByName("LogicalMode")
			as EnumerationLogicType;
		if (modeItem == null)
		{
			return;
		}
		int count = VisibleRows().Count;
		if (modeItem.GetLogicType("NOT") is EnumEntry_LogicType not)
		{
			not.IsEnableA = count <= 1;
		}
		IsAllowAdd = modeItem.CurValueA != 5;
	}

	private void ModifyDisplayIndex()
	{
		List<AndDynamicIO> visible = VisibleRows();
		for (int i = 0; i < visible.Count; i++)
		{
			visible[i].DisplayIndexA = (i + 1).ToString();
		}
	}

	/// <summary>整表写回 AndText：可见行名称以 ';' 结尾逐个拼接；空表不写（原厂返回 -1）。</summary>
	public void WriteAndText()
	{
		SevModule module = DataSource;
		if (module == null)
		{
			return;
		}
		StringBuilder builder = new StringBuilder();
		foreach (AndDynamicIO item in VisibleRows())
		{
			builder.Append(item.NameA);
			builder.Append(";");
		}
		if (builder.Length == 0)
		{
			return;
		}
		module.Params["AndText"] = builder.ToString();
		GetParam();
	}

	private List<AndDynamicIO> VisibleRows()
	{
		return ItemsA.OfType<AndDynamicIO>().Where(p => p.CustomVisibleA).ToList();
	}
}
