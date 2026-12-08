using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Input;
using Mvvm.Commands;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.Log;
using SunEyeVision.Util;
using SunEyeVision.XmlParser;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 点集的一行（原厂 PointSetMODU_STDControl/Apps.XmlParser.ParamTab/PointSet.cs）。
///
/// 两种输入方式（手册 13.14.12「点输入：按点 / 按坐标」）：
/// 按点 = 选一个上游 POINT 组合端口（CurValue 走 SetCombinationSourceOperation）；
/// 按坐标 = 分别选两个 float 参数（XCoordButtonSelecter / YCoordButtonSelecter）。
///
/// 落库格式（PointSet.cs:409-446 SetParamUnit）：
/// 字符串参数 DataN = <c>Name#PointN#0|1</c>（第 2 段为输入组合端口名，第 3 段为是否启用）；
/// 另写 UserData[DataN] = <c>"vis,isPoint,displayIndex"</c>（PointSet.cs:139-170），
/// 用于界面恢复显示顺序；两者都与原厂同键。
/// </summary>
public class PointSet : ButtonSelecter
{
	private new string CurValue;

	public bool CanDelete = true;

	public int DisplayIndex;

	public bool IsPointCoordinate;

	public bool IsPoint = true;

	public ButtonSelecter XCoordButtonSelecter;

	public ButtonSelecter YCoordButtonSelecter;

	/// <summary>从模块参数回填时不写回 UserData（原厂 isGet 同义）。</summary>
	public bool isGet;

	private DelegateCommand _DeleteCommand;

	public int DisplayIndexA
	{
		get
		{
			return DisplayIndex;
		}
		set
		{
			DisplayIndex = value;
			OnPropertyChanged("DisplayIndexA");
		}
	}

	public bool IsPointCoordinateA
	{
		get
		{
			return IsPointCoordinate;
		}
		set
		{
			IsPointCoordinate = value;
			OnPropertyChanged("IsPointCoordinateA");
		}
	}

	public bool IsPointA
	{
		get
		{
			return IsPoint;
		}
		set
		{
			IsPoint = value;
			OnPropertyChanged("IsPointA");
		}
	}

	public ButtonSelecter XCoordButtonSelecterA
	{
		get
		{
			return XCoordButtonSelecter;
		}
		set
		{
			XCoordButtonSelecter = value;
			OnPropertyChanged("XCoordButtonSelecterA");
		}
	}

	public ButtonSelecter YCoordButtonSelecterA
	{
		get
		{
			return YCoordButtonSelecter;
		}
		set
		{
			YCoordButtonSelecter = value;
			OnPropertyChanged("YCoordButtonSelecterA");
		}
	}

	public bool CanDeleteA
	{
		get
		{
			return CanDelete;
		}
		set
		{
			CanDelete = value;
			OnPropertyChanged("CanDeleteA");
		}
	}

	public override string CurValueA
	{
		get
		{
			return CurValue;
		}
		set
		{
			CurValue = value;
			// 按坐标模式下清空「按点」选择时，必须把两个坐标选择器一起清空，
			// 否则界面上会残留上一次的 X/Y（PointSet.cs:115-137 同义）。
			if (IsPointCoordinateA && string.IsNullOrWhiteSpace(CurValue))
			{
				XCoordButtonSelecter?.SetPropertyValueByNameNotrigger("CurValueA", null);
				YCoordButtonSelecter?.SetPropertyValueByNameNotrigger("CurValueA", null);
			}
			OnPropertyChanged("CurValueA");
		}
	}

	public ICommand DeleteCommand
	{
		get
		{
			if (_DeleteCommand == null)
			{
				_DeleteCommand = new DelegateCommand((Action)DeleteCommandCmdExecute);
			}
			return _DeleteCommand;
		}
	}

	/// <summary>
	/// 启用/停用一行。启用时重排显示序号并写回参数与 UserData（PointSet.cs:139-170）。
	/// </summary>
	public override bool CustomVisibleA
	{
		get
		{
			return CustomVisible;
		}
		set
		{
			if (CustomVisible == value)
			{
				return;
			}
			CustomVisible = value;
			OnPropertyChanged("CustomVisibleA");
			ModifyDisplayIndex(isDelete: false);
			ModifyDeleteBtnVisibility();
			SetParamUnit();
			SevModule module = GetSevModule();
			if (module != null && !isGet)
			{
				string kind = IsPointA ? "1" : "0";
				module.UserData[Name] = Encoding.UTF8.GetBytes(
					(CustomVisible ? "1," + kind + "," + DisplayIndexA : "0," + kind + ",0"));
			}
		}
	}

	public override void InniterBusiness()
	{
		base.InniterBusiness();
		XCoordButtonSelecter?.InniterBusiness();
		YCoordButtonSelecter?.InniterBusiness();
	}

	private void ModifyDisplayIndex(bool isDelete)
	{
		if (!(GetParentNode() is Category { ItemsA: var itemsA }))
		{
			return;
		}
		PointSet[] visible = itemsA.OfType<PointSet>().Where(p => p.CustomVisibleA).ToArray();
		SevModule module = GetSevModule();
		if (isDelete)
		{
			for (int i = 0; i < visible.Length; i++)
			{
				visible[i].DisplayIndexA = i + 1;
				if (module != null)
				{
					string kind = visible[i].IsPointA ? "1" : "0";
					module.UserData[visible[i].Name] = Encoding.UTF8.GetBytes("1," + kind + "," + visible[i].DisplayIndexA);
				}
			}
			return;
		}
		DisplayIndexA = visible.Length;
	}

	private void ModifyDeleteBtnVisibility()
	{
		if (!(GetParentNode() is Category { ItemsA: var itemsA }))
		{
			return;
		}
		PointSet[] visible = itemsA.OfType<PointSet>().Where(p => p.CustomVisibleA).ToArray();
		if (visible.Length > 1)
		{
			foreach (PointSet item in visible)
			{
				item.CanDeleteA = true;
			}
		}
		else if (visible.Length == 1)
		{
			visible[0].CanDeleteA = false;
		}
	}

	/// <summary>
	/// 删除一行并把后面的行整体前移（PointSet.cs:266-351 逐句同义）。
	/// 前移会连参数源、坐标选择器与显示序号一起搬，保证 DataN 与 PointN 始终一一对应。
	/// </summary>
	private void DeleteCommandCmdExecute()
	{
		if (!(GetParentNode() is Category { ItemsA: var itemsA }))
		{
			return;
		}
		PointSet[] visible = itemsA.OfType<PointSet>().Where(p => p.CustomVisibleA).ToArray();
		if (DisplayIndexA != visible.Length)
		{
			for (int i = DisplayIndexA; i < visible.Length; i++)
			{
				PointSet target = visible[i - 1];
				PointSet source = visible[i];
				if (target.XCoordButtonSelecterA != null && target.XCoordButtonSelecterA.CurValueA != null)
				{
					target.XCoordButtonSelecterA.CurValueA = null;
				}
				if (target.YCoordButtonSelecterA != null && target.YCoordButtonSelecterA.CurValueA != null)
				{
					target.YCoordButtonSelecterA.CurValueA = null;
				}
				target.CustomVisibleA = false;
				target.CurValueA = null;
				target.IsPointA = true;
				target.IsPointCoordinateA = false;
				target.IsPointA = source.IsPointA;
				target.IsPointCoordinateA = source.IsPointCoordinateA;
				target.DisplayIndexA = source.DisplayIndexA;
				target.CurValueA = target.IsPointA ? source.CurValueA : null;

				string x = source.XCoordButtonSelecterA?.CurValueA;
				string y = source.YCoordButtonSelecterA?.CurValueA;
				if (target.XCoordButtonSelecterA == null)
				{
					target.XCoordButtonSelecterA = new ButtonSelecter(this, "float", "PointX" + i);
					target.XCoordButtonSelecterA.AccessModeA = "O";
					target.XCoordButtonSelecterA.ReadOnlyA = false;
				}
				if (target.YCoordButtonSelecterA == null)
				{
					target.YCoordButtonSelecterA = new ButtonSelecter(this, "float", "PointY" + i);
					target.YCoordButtonSelecterA.AccessModeA = "O";
					target.YCoordButtonSelecterA.ReadOnlyA = false;
				}
				target.XCoordButtonSelecterA.CurValueA = x;
				target.YCoordButtonSelecterA.CurValueA = y;
				target.CustomVisibleA = true;

				if (source.XCoordButtonSelecterA != null)
				{
					source.XCoordButtonSelecterA.CurValueA = null;
				}
				if (source.YCoordButtonSelecterA != null)
				{
					source.YCoordButtonSelecterA.CurValueA = null;
				}
				source.CurValueA = null;
				source.IsPointA = true;
				source.IsPointCoordinateA = false;
				source.CustomVisibleA = false;
				source.DisplayIndexA = 0;
			}
		}
		else
		{
			if (XCoordButtonSelecterA != null)
			{
				XCoordButtonSelecterA.CurValueA = null;
			}
			if (YCoordButtonSelecterA != null)
			{
				YCoordButtonSelecterA.CurValueA = null;
			}
			CustomVisibleA = false;
			CurValueA = null;
			IsPointA = true;
			IsPointCoordinateA = false;
		}
		ModifyDisplayIndex(isDelete: true);
		SetParamUnit();
	}

	/// <summary>
	/// 从方案恢复（PointSet.cs:358-407）：
	/// 优先 UserData（界面维护的启用位/序号），其次参数串第 3 段。
	/// </summary>
	public override int GetParamUnit()
	{
		SevModule module = GetSevModule();
		byte[] raw = module?.UserData[NameA];
		string text = raw == null ? null : StringUtil.UTF8GetString(raw);
		if (!string.IsNullOrEmpty(text))
		{
			string[] parts = text.Split(',');
			if (parts.Length >= 3 && int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int index))
			{
				if (index > 0)
				{
					isGet = true;
					CustomVisibleA = true;
					IsPointA = parts[1] == "1";
					IsPointCoordinateA = !IsPointA;
					DisplayIndexA = index;
					isGet = false;
					return 0;
				}
				CustomVisibleA = false;
				return 0;
			}
		}

		string param = ((IUserStringData)GetModuleTagInfo())?[NameA];
		if (!string.IsNullOrEmpty(param) && param.Contains("#"))
		{
			string[] parts = param.Split('#');
			CustomVisibleA = parts.Length >= 3 && parts[2] == "1";
			return 0;
		}
		CustomVisibleA = false;
		return 0;
	}

	/// <summary>
	/// 写回参数（PointSet.cs:409-446）：DataN = <c>Name#PointN#0|1</c>，
	/// 第 2 段取第一个 Trigger 的 Setter 参数（= 输入组合端口名，界面 XML 声明）。
	/// </summary>
	public override int SetParamUnit()
	{
		string text = Name + "#";
		try
		{
			if (Triggers == null || Triggers.Count == 0)
			{
				return -2;
			}
			if (!(Triggers[0] is Trigger trigger) || trigger.SettersA == null || trigger.SettersA.Count == 0)
			{
				return -2;
			}
			text += (trigger.SettersA[0] as Setter)?.OperationParams;
			text += CustomVisible ? "#1" : "#0";
		}
		catch (Exception ex)
		{
			LogHelper.Error("点集参数拼装失败:" + ex.Message);
			return -2;
		}
		MyItemState = ItemState.Normal;
		IParamsConfig moduleTagInfo = GetModuleTagInfo();
		if (moduleTagInfo == null)
		{
			return -1;
		}
		try
		{
			((IUserStringData)moduleTagInfo)[NameA] = text;
		}
		catch (Exception ex)
		{
			LogHelper.Error("点集参数写入失败:" + ex.Message);
			return -1;
		}
		return 0;
	}
}
