using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using SunEyeVision.AppInterface;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Core;
using SunEyeVision.Log;
using SunEyeVision.Xml;
using SunEyeVision.XmlParser;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 订阅模块列表（原厂 AddList_SaveImage.cs:13-140）。
///
/// 每行 = 一个上游模块选择按钮 + 一个编辑按钮；新增行时把模块 ID 记进 ModuleIds，
/// 供删除时按 ID 清理动态输入。DoAdd 构造两个按钮及其下拉/触发操作。
///
/// 取值来源是模块参数（GetModuleTagInfo），序列为空格分隔的模块 ID：
/// 未订阅满的模块留在 ModuleIds，已全量订阅的模块直接建成行（原厂 ParseValue :97-139）。
/// </summary>
public class AddList_SaveImage : AddList
{
	private const string DisplayObjectTypes = "circle;point;line;rect;text;outlinepoint;micropoint;coordinate;group;polygon;annularsector;path;LineAngle;ellipse";

	public override string DisplayType => "AddList";

	/// <summary>已记入列表但尚未建成完整订阅的模块 ID（原厂 :17、:126）。</summary>
	public List<int> ModuleIds { get; set; } = new List<int>();

	public override void DoAdd(string value = null, string hashCode = null, int moduleId = -1)
	{
		if (value != null)
		{
			foreach (SubData subData in EnumEntrysA)
			{
				ButtonSelecter_SaveImageDisplayObject existing = subData.EnumEntrysA
					.OfType<ButtonSelecter_SaveImageDisplayObject>()
					.FirstOrDefault(p => p.CurValueA == value);
				if (existing != null)
				{
					return;
				}
			}
		}

		ButtonSelecter_SaveImageDisplayObject selector = new ButtonSelecter_SaveImageDisplayObject();
		selector.SetPropertyValueByNameNotrigger("CurValueA", value);
		selector.DropOpenSetter = new Setter
		{
			TargetName = "EnumEntrys",
			OperationName = "GetFrontDisplayModuleOperation",
			OperationParams = DisplayObjectTypes
		};
		selector.DropOpenSetter.SetParentNode(selector);
		selector.Triggers = new ObservableCollection<object>();

		Trigger trigger = new Trigger
		{
			Property = "CurValue"
		};
		Setter setter = new Setter
		{
			OperationName = "SetFrontDisplayOperation",
			OperationParams = DisplayObjectTypes
		};
		setter.CreatOperateInstance();
		trigger.Setters = new ObservableCollection<object>();
		trigger.Setters.Add(setter);
		setter.SetParentNode(trigger);
		selector.Triggers.Add(trigger);
		trigger.SetParentNode(selector);

		if (moduleId > -1)
		{
			selector.ModuleId = moduleId;
		}

		ButtonSelecter_Edit_DisplayObject editor = new ButtonSelecter_Edit_DisplayObject
		{
			DropOpenSetter = new Setter
			{
				TargetName = "EnumEntrys",
				OperationName = "GetModuleDisplayList_FrontDisplayOperation",
				OperationParams = DisplayObjectTypes
			}
		};
		editor.DropOpenSetter.SetParentNode(editor);

		SubData row = new SubData
		{
			EnumEntrysA = new ObservableCollection<object> { selector, editor }
		};
		selector.SetParentNode(row);
		editor.SetParentNode(row);
		row.SetParentNode(this);
		EnumEntrysA.Add(row);
	}

	public override int GetParamUnit()
	{
		try
		{
			// 原厂同处用 IUserStringData（AddList_SaveImage.cs:84-85），InfoConfig 是字符串参数，
			// 不能走 IUserBytesData 的二进制参数表（两张表不同源）。
			IUserStringData moduleTagInfo = GetModuleTagInfo();
			Value = moduleTagInfo[ComName] ?? string.Empty;
			LogHelper.objLog.Info("ComName：" + ComName + " Value--" + Value);
			ParseValue();
			return 0;
		}
		catch (Exception ex)
		{
			LogHelper.Error("获取参数：" + ComName + "失败：" + ex.Message);
			return -1;
		}
	}

	/// <summary>按已存的模块 ID 重建列表（原厂 :97-139）：全量订阅的模块直接成行，未全量订阅的留在 ModuleIds。</summary>
	private void ParseValue()
	{
		ModuleIds.Clear();
		EnumEntrysA.Clear();
		if (string.IsNullOrEmpty(Value) || !(GetTopBaseNode() is AlgorithmTabRoot { Owner: SevModule owner }))
		{
			return;
		}

		foreach (string part in Value.Split(' '))
		{
			if (!int.TryParse(part, out int moduleId))
			{
				continue;
			}
			SevModule module = owner.Root.GetModuleByID((uint)moduleId);
			if (module == null)
			{
				continue;
			}

			List<SevIO> inputs = owner.Inputs.GetAllIO()
				.Where(p => p.Name.StartsWith("%" + moduleId + "_"))
				.ToList();
			if (inputs.Count > 0 && inputs.All(p => p.RelateIO != null))
			{
				DoAdd(module.GetIdName());
				continue;
			}
			if (inputs.Count > 0 && inputs.All(p => p.RelateIO == null))
			{
				ModuleIds.Add(moduleId);
				continue;
			}
			DoAdd(module.GetIdName());
		}
	}
}
