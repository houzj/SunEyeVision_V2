using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SunEyeVision.AppInterface;
using SunEyeVision.Controls;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Core;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 脚本变量容器（原厂 ShellModuleDynamicIO，反编译
/// ShellModuleControl / PyShellModuleControl 同名文件）。
///
/// 体系迁移：继承 <see cref="DynamicIOContainer{T}"/>，ItemsA / AddCommand / MaxItemCount /
/// HiddenCount 全部由基类 + 少量原厂 override 提供 —— in0/out0 在 ItemsA 首次构造时由
/// 基类 IsInitAdd + DefaultName("in"/"out") + GetUniqueName 自然生成，非脚本侧补丁。
///
/// 保留的脚本特有语义：DisplayValueTypeA 顺序/类型写回 UserData（ChangeItemsAOrder /
/// LoadChangedItemsOrder / SaveDisplayValueType / LoadDisplayValueType）、IMAGE 输出联动显示对象。
/// 原厂依赖上层 ShellHelper.ChangeRecordObject 的记录对象刷新无法迁移（XmlParser 不可反向引用控件层，见报告）。
/// </summary>
public class ShellModuleDynamicIO : DynamicIOContainer<ShellDynamicIO>
{
	private IList<object> _targetObjects;

	/// <summary>本语言变量类型白名单（原厂两个 ShellDynamicIO 类各硬编码一份，本仓由参数项下发）。</summary>
	public IList<string> ValueTypes { get; set; }

	/// <summary>所属脚本参数项（容器 SetParentNode 指向它）。</summary>
	internal ShellScriptParamItemBase OwnerParamItem => GetParentNode() as ShellScriptParamItemBase;

	/// <summary>原厂 ShellModuleDynamicIO.HiddenCount。</summary>
	public int HiddenCount => ItemsA.Count(x => !(x as ShellDynamicIO).CustomVisibleA);

	/// <summary>原厂 ShellModuleDynamicIO.TargetObjects：模块 [Display] 参数根的显示列表。</summary>
	public IList<object> TargetObjects
	{
		get
		{
			if (_targetObjects == null)
			{
				_targetObjects = ((Owner as SevModule)?["[Display]"] as ParamRoot)?.GetDisplayList();
			}
			return _targetObjects;
		}
	}

	/// <summary>原厂 IsInitAdd => true：无可见 IO 时由基类 ItemsA 自动 AddIO 生成 in0/out0。</summary>
	public override bool IsInitAdd => true;

	/// <summary>
	/// 原厂脚本参数页的变量列表只含用户变量：图像通道（ShellModule.xml 里 Style=IMAGE 的
	/// Combination 端口，如 InputImage）是固定数据端口，不作为可编辑变量 —— 原厂 ShellRun
	/// 参数页的输入变量只有 in0（没有 InputImage）。
	/// 基类 DynamicIOContainer.TargetSevIOs 会把 DataSource.Inputs/Outputs 全量变成行，
	/// 图像通道一旦计入，ItemsA 的「可见行数==0 才补 in0/out0」条件就不成立（in0 不生成）。
	/// 故仅在脚本模块过滤图像通道端口；其他工具不受影响。
	/// </summary>
	public override SevIOCollection TargetSevIOs
	{
		get
		{
			SevIOCollection all = base.TargetSevIOs;
			if (all == null)
			{
				return null;
			}
			SevIOCollection filtered = new SevIOCollection();
			foreach (SevIO io in all)
			{
				if (!string.Equals(io.TypeName, "IMAGE", StringComparison.OrdinalIgnoreCase))
				{
					filtered.Add(io);
				}
			}
			return filtered;
		}
	}

	/// <summary>原厂 MaxItemCount => 65535。</summary>
	public override int MaxItemCount => 65535;

	public ShellModuleDynamicIO()
	{
	}

	public ShellModuleDynamicIO(string name, IOwner dataSource)
		: base(name, dataSource)
	{
	}

	private object BaseAddIO(string name = null, string type = null, int index = -1)
	{
		if (DataSource == null)
		{
			return null;
		}
		if (ItemsA.Count(x => (x as ShellDynamicIO).CustomVisibleA) >= MaxItemCount)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("最多添加") + " :" + MaxItemCount,
				MessageButtons.Normal, MessageIcons.Warning);
			return null;
		}
		string typeName = type ?? DefaultTypeName;
		// 体系建端口：叶子/组合（含组合子端口）全部走 AddIoByType（原厂 AddIO 同口径）。
		SevIO sevIO = AddIoByType(typeName, name,
			(index > -1) ? (ItemsA.Count(x => !(x as ShellDynamicIO).CustomVisibleA) + index - 1) : (-1));
		if (sevIO == null)
		{
			return null;
		}
		ShellDynamicIO row = new ShellDynamicIO
		{
			IoDataSource = sevIO,
			CustomVisibleA = true
		};
		if (index > -1)
		{
			row.IndexA = index.ToString();
			row.SetParentNode(this);
			int num = ItemsA.Count(x => !(x as ShellDynamicIO).CustomVisibleA);
			ItemsA.Insert(index - 1 + num, row);
		}
		else
		{
			row.IndexA = (ItemsA.Count(x => (x as ShellDynamicIO).CustomVisibleA) + 1).ToString();
			row.SetParentNode(this);
			ItemsA.Add(row);
		}
		UpdateCanDelete();
		row.SetParamUnit();
		return row;
	}

	/// <summary>原厂 AddIO(name, type, index, dispalyValue) 重载：组合/数组类型回写显示类型。</summary>
	public void AddIO(string name, string type, int index, string dispalyValue)
	{
		object obj = AddIO(name, type, index);
		if (obj is ShellDynamicIO row && !string.IsNullOrEmpty(dispalyValue) && dispalyValue.Contains("[]"))
		{
			row.DisplayValueTypeA = dispalyValue;
		}
	}

	public override object AddIO(string name = null, string type = null, int index = -1)
	{
		object obj = BaseAddIO(name, type, index);
		if (obj is ShellDynamicIO row && row.IoDataSource.TypeName == "IMAGE" && IsOutput)
		{
			row.IsDisplayForImage = true;
		}
		if (obj != null)
		{
			WriteIoParams();
		}
		return obj;
	}

	public override void RemoveIO(object dymaicIO)
	{
		ShellDynamicIO row = dymaicIO as ShellDynamicIO;
		if (row != null && row.IsDisplayForImage)
		{
			row.IsDisplayForImage = false;
		}
		base.RemoveIO(dymaicIO);
		WriteIoParams();
	}

	/// <summary>
	/// 原厂 ChangeRemoveIO：类型变化时移除旧端口但不触发普通 RemoveIO 的显示对象分支
	/// （原厂同名录；上层 ChangeRecordObject 不可迁移）。
	/// </summary>
	public void ChangeRemoveIO(object dymaicIO)
	{
		ShellDynamicIO row = dymaicIO as ShellDynamicIO;
		if (row == null)
		{
			return;
		}
		row.IoDataSource.RemoveSelf();
		ItemsA.Remove(dymaicIO);
		UpdateCanDelete();
		try
		{
			((ISevIO)row.IoDataSource).UnBindingGlobalVariable();
		}
		catch (Exception ex)
		{
			LogHelper.Error("解除全局变量绑定关系失败：" + ex.Message);
		}
		row.SetParamUnit();
		if (row.IsDisplayForImage)
		{
			row.IsDisplayForImage = false;
		}
	}

	/// <summary>原厂 UpdateDisplayObjectName / ChangeName：输出 IMAGE 改名时同步显示对象。</summary>
	public void UpdateDisplayObjectName(SevIO io, string oldName, string newName)
	{
		if (!IsOutput || io == null)
		{
			return;
		}
		DynamicObject dynamicObject = TargetObjects?.OfType<DynamicObject>()
			.FirstOrDefault(x => x.NameA == oldName);
		if (dynamicObject != null)
		{
			dynamicObject.NameA = ChangeName(newName);
		}
	}

	private static string ChangeName(string tmpName)
	{
		if (string.IsNullOrEmpty(tmpName))
		{
			return tmpName;
		}
		if (tmpName.First() == '%' && tmpName.Last() == '%' && tmpName.Length > 1)
		{
			return tmpName.Substring(1, tmpName.Length - 2);
		}
		return tmpName;
	}

	/// <summary>原厂 ChangeItemsAOrder：上下移并写回 UserData 顺序键。</summary>
	public void ChangeItemsAOrder(string type, int index, string orderType)
	{
		int index2 = orderType == "Up" ? index - 1 : (orderType == "Down" ? index + 1 : -1);
		if (index2 < 0 || index2 >= ItemsA.Count || index < 0 || index >= ItemsA.Count)
		{
			return;
		}
		if (ItemsA[index2] is ShellDynamicIO a && ItemsA[index] is ShellDynamicIO b)
		{
			string indexA = a.IndexA;
			a.IndexA = b.IndexA;
			b.IndexA = indexA;
		}
		object value = ItemsA[index];
		ItemsA[index] = ItemsA[index2];
		ItemsA[index2] = value;
		StringBuilder builder = new StringBuilder();
		foreach (object item in ItemsA)
		{
			if (item is ShellDynamicIO row)
			{
				builder.Append(row.NameA).Append(':').Append(row.IndexA).Append(',');
			}
		}
		string text = builder.ToString();
		if (text.EndsWith(",", StringComparison.Ordinal))
		{
			text = text.Substring(0, text.Length - 1);
		}
		if (DataSource != null && !string.IsNullOrEmpty(type))
		{
			DataSource.UserData[type] = StringUtil.UTF8GetBytesPadZero(text);
		}
		WriteIoParams();
	}

	/// <summary>原厂 LoadChangedItemsOrder。</summary>
	public void LoadChangedItemsOrder(string type)
	{
		if (DataSource == null || string.IsNullOrEmpty(type))
		{
			return;
		}
		byte[] raw = DataSource.UserData[type];
		if (raw == null || raw.Length == 0)
		{
			return;
		}
		foreach (string text in StringUtil.UTF8GetString(raw).Split(','))
		{
			string[] nameList = text.Split(':');
			if (nameList.Length == 2 && ItemsA.FirstOrDefault(x => (x as ShellDynamicIO).NameA == nameList[0]) is ShellDynamicIO row)
			{
				row.IndexA = nameList[1];
			}
		}
	}

	/// <summary>原厂 SaveDisplayValueType：显示类型（含 []）写回 UserData。</summary>
	public void SaveDisplayValueType(string type)
	{
		if (DataSource == null || string.IsNullOrEmpty(type))
		{
			return;
		}
		StringBuilder builder = new StringBuilder();
		foreach (object item in ItemsA)
		{
			if (item is ShellDynamicIO row && row.DisplayValueTypeA.Contains("[]"))
			{
				builder.Append(row.NameA).Append(':').Append(row.DisplayValueTypeA).Append(',');
			}
		}
		string text = builder.ToString();
		if (text.EndsWith(",", StringComparison.Ordinal))
		{
			text = text.Substring(0, text.Length - 1);
		}
		DataSource.UserData[type] = StringUtil.UTF8GetBytesPadZero(text);
	}

	/// <summary>原厂 LoadDisplayValueType。</summary>
	public void LoadDisplayValueType(string type)
	{
		if (DataSource == null || string.IsNullOrEmpty(type))
		{
			return;
		}
		byte[] raw = DataSource.UserData[type];
		if (raw == null || raw.Length == 0)
		{
			return;
		}
		foreach (string text in StringUtil.UTF8GetString(raw).Split(','))
		{
			string[] nameList = text.Split(':');
			if (nameList.Length == 2 && ItemsA.FirstOrDefault(x => (x as ShellDynamicIO).NameA == nameList[0]) is ShellDynamicIO row)
			{
				row.DisplayValueTypeA = nameList[1];
			}
		}
	}

	/// <summary>
	/// 脚本特有的落库：把体系行集合按 AddInputParam / AddOutputParam 格式
	/// （<c>名称:显示类型:叶子1\r叶子2\n</c>）序列化到模块参数。
	/// 由行 SetParamUnit（增删改/改名/改类型）与 AddIO/RemoveIO 统一触发。
	/// </summary>
	public void WriteIoParams()
	{
		OwnerParamItem?.WriteIoParams(this);
	}
}
