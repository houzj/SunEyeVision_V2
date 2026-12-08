using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Core;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.Util;
using SunEyeVision.Xml;
using SunEyeVision.XmlParser.ParamTab;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 输出图像模块的显示对象订阅逻辑（原厂 SaveImageCs.SaveImageHelper，托管 dll 内，非原生）。
///
/// 迁入本层的原因：参数页控件在原厂 SaveImageControl.dll 中直接引用工具壳 SaveImageCs.dll；
/// 本方框架层不得引用工具工程，故按职责（模块参数与显示对象订阅）落到参数页侧，行为逐项照搬。
///
/// 证据：artifacts/decomp/saveimage/cs/SaveImageCs/SaveImageHelper.cs（580 行）
///   CheckObject :20           白名单 14 类显示元素 + 可选 IsDisplayA 过滤
///   SetSaveStatus :239        写 Params["SetSaveStatus"] = "&lt;目标ID&gt;-&lt;对象名&gt;:0/1"
///   RemoveDisplayInfo :256    写 Params["DisplayInfo"] = "Remove;&lt;ID&gt;[ -对象名:类型];"
///   AddDisplayInfo :341       写 Params["DisplayInfo"] = "Add;&lt;ID&gt;-&lt;对象名&gt;:类型;[,字段,值;…]"
///   SetModuleInputList :116   按 [Display] 增删 "%&lt;目标ID&gt;_&lt;参数名&gt;" 动态输入并写 Params["InputListInfo"]
///   GetRelateModuleId :530    读 Params["InfoConfig"]（模块 ID 空格分隔）
///   CheckObjectIsDisplay :563 读 UserData["&lt;对象名&gt;IsDisplay"]，缺省可见
/// </summary>
internal static class SaveImageDisplayHelper
{
	/// <summary>可保存的显示元素类型（SaveImageHelper.cs:20）。</summary>
	private const string ObjectTypes = "circle;point;line;rect;text;outlinepoint;micropoint;coordinate;group;polygon;annularsector;path;LineAngle;ellipse";

	/// <summary>参与订阅明细比对的字段（SaveImageHelper.cs:354）。</summary>
	private static readonly List<string> DetailFields = new List<string>
	{
		"okcolor", "ngcolor", "linewidth", "StrokeThickness", "IsFill", "Mapping", "Value", "IsMultiMappingFlag"
	};

	/// <summary>白名单校验：类型必须在 14 类内；bCheckDisplay 时还要求对象当前可见（:218-230）。</summary>
	public static bool CheckObject(Object obj, bool bCheckDisplay = true)
	{
		if (!ObjectTypes.Split(';').Contains(obj.TypeA))
		{
			return false;
		}
		if (bCheckDisplay && !obj.IsDisplayA)
		{
			return false;
		}
		return true;
	}

	/// <summary>
	/// 设置对象在保存图中的可见性（原厂 :239-247 的单条命令格式 "&lt;目标ID&gt;-&lt;对象名&gt;:0/1"）。
	///
	/// 本方差异：原厂把这条命令发给平台、由平台维护状态并写回 ModuleDisplayStatus；
	/// 本方平台没有该消费者，且 ModuleDisplayStatus/ModuleId 未在声明包中注册（读取会抛「参数不存在」），
	/// 故把同一条目累积成集合体 "&lt;ID&gt;-&lt;名&gt;:0/1;…" 存进已声明的 SetSaveStatus，
	/// 关闭方案后随参数持久化，重开时由 GetModuleDisplayList_FrontDisplayOperation 恢复勾选。
	/// </summary>
	public static void SetSaveStatus(Object item, SevModule node, SevModule target, bool isVis)
	{
		string key = target.ID + "-" + item.Name;
		Dictionary<string, string> states = ReadSaveStatus(node);
		states[key] = isVis ? "1" : "0";
		WriteSaveStatus(node, states);
		LogHelper.objLog.Info("SetSaveStatus:" + key + ":" + (isVis ? 1 : 0));
	}

	/// <summary>读取全部保存状态（集合体："&lt;ID&gt;-&lt;名&gt;:0/1;" 重复项）。</summary>
	public static Dictionary<string, string> ReadSaveStatus(SevModule node)
	{
		Dictionary<string, string> states = new Dictionary<string, string>();
		byte[] raw = ((IUserBytesData)node.Params)["SetSaveStatus"];
		string text = (raw == null || raw.Length == 0) ? string.Empty : Encoding.UTF8.GetString(raw).TrimEnd('\0');
		foreach (string pair in text.Split(';'))
		{
			int split = pair.LastIndexOf(':');
			if (split <= 0 || split == pair.Length - 1)
			{
				continue;
			}
			states[pair.Substring(0, split)] = pair.Substring(split + 1);
		}
		return states;
	}

	/// <summary>按目标模块与对象名取保存状态；无记录视为可见（与原厂 CheckObject 的缺省一致）。</summary>
	public static bool IsSaveVisible(Dictionary<string, string> states, uint targetId, string objectName)
	{
		if (states != null && states.TryGetValue(targetId + "-" + objectName, out string value))
		{
			return value != "0";
		}
		return true;
	}

	private static void WriteSaveStatus(SevModule node, Dictionary<string, string> states)
	{
		StringBuilder builder = new StringBuilder();
		// 按 key 排序输出，避免字典遍历顺序让方案文件产生无意义 diff（读取按 key 匹配，顺序无关）。
		foreach (KeyValuePair<string, string> pair in states.OrderBy(p => p.Key, StringComparer.Ordinal))
		{
			builder.Append(pair.Key).Append(':').Append(pair.Value).Append(';');
		}
		((IUserBytesData)node.Params)["SetSaveStatus"] = StringUtil.UTF8GetBytesPadZero(builder.ToString());
	}

	/// <summary>移除单个对象订阅（:256-277）。</summary>
	public static int RemoveDisplayInfo(Object obj, uint targetId, SevModule node)
	{
		StringBuilder builder = new StringBuilder("Remove;");
		builder.Append(targetId);
		if (obj != null)
		{
			builder.Append("-").Append(obj.Name).Append(":").Append(obj.Type);
		}
		builder.Append(";");
		LogHelper.objLog.Info("DisplayInfo:" + builder);
		((IUserBytesData)node.Params)["DisplayInfo"] = StringUtil.UTF8GetBytesPadZero(builder.ToString());
		return 0;
	}

	/// <summary>
	/// 新增对象订阅明细（:341-509）。以 DisplayRoot 模板为基准，逐字段比对对象实际值，
	/// 差异项追加到 "Add;<ID>-<名>:<类型>;" 之后；line 额外补 IsThroughLine。
	/// </summary>
	public static int AddDisplayInfo(Object obj, SevModule source, SevModule target)
	{
		if (!CheckObject(obj))
		{
			return -1;
		}

		Object template = DisplayRoot.GetInstance().Items.OfType<Object>().FirstOrDefault(p => p.Type == obj.Type);
		if (template == null)
		{
			return -1;
		}

		bool isText = obj.Type == "text";
		StringBuilder builder = new StringBuilder("Add;");
		builder.Append(source.ID).Append("-").Append(obj.Name).Append(":").Append(obj.Type).Append(";");

		foreach (string diff in CheckAndReplace(template, obj, DetailFields))
		{
			builder.Append(',').Append(diff).Append(';');
		}

		foreach (FeatureBase templateFeature in template.Features)
		{
			if (templateFeature.Name == "Tips")
			{
				continue;
			}
			FeatureBase actualFeature = obj.Features?.FirstOrDefault(p => p.Name == templateFeature.Name);
			if (actualFeature == null)
			{
				continue;
			}

			foreach (string diff in CheckAndReplace(templateFeature, actualFeature, DetailFields))
			{
				int kind = 0;
				if (isText)
				{
					switch (templateFeature.Name)
					{
						case "Content":
							if (diff.StartsWith("Value,"))
							{
								kind = 1;
							}
							else if (diff.StartsWith("Mapping,"))
							{
								kind = 3;
							}
							break;
						case "PositionX":
						case "PositionY":
							if (diff.StartsWith("Value,"))
							{
								kind = 2;
							}
							else if (diff.StartsWith("Mapping,"))
							{
								kind = 3;
							}
							break;
					}
				}

				switch (kind)
				{
					case 0:
						if (diff.EndsWith("NULL"))
						{
							builder.Append(templateFeature.Name).Append(',').Append("Value,")
								.Append(templateFeature.MapValueA ?? templateFeature.Value).Append(';');
						}
						else
						{
							builder.Append(templateFeature.Name).Append(',').Append(diff).Append(';');
						}
						break;
					case 1:
					{
						string text = templateFeature.Value.Contains("{ModuleDisplayName}")
							? AppLocalizationService.GetLang(templateFeature.Value).Replace("{ModuleDisplayName}", source.Name)
							: templateFeature.MapValueA ?? templateFeature.Value;
						builder.Append(templateFeature.Name).Append(',').Append("Value,").Append(text).Append(';');
						break;
					}
					case 2:
					{
						SevIO mappedIo = GetMapIo(target.Root, templateFeature.MappingA);
						string text = mappedIo == null
							? templateFeature.ValueA
							: (mappedIo.Root == source ? mappedIo.Name : mappedIo.Root.ID + mappedIo.Root.StrModuleName + mappedIo.Name);
						builder.Append(templateFeature.Name).Append(',').Append("Value,").Append(text).Append(';');
						break;
					}
					case 3:
					{
						string[] maps = templateFeature.MappingA.Split(',');
						List<string> values = new List<string>();
						if (templateFeature.Name.Equals("Content"))
						{
							foreach (string map in maps)
							{
								SevIO mappedIo = GetMapIo(target.Root, map);
								values.Add(mappedIo == null ? map : mappedIo.Root.ID + mappedIo.Root.StrModuleName + mappedIo.Name);
							}
						}
						else
						{
							values = maps.ToList();
						}
						builder.Append(templateFeature.Name).Append(',').Append("Mapping,")
							.Append(string.Join(",", values)).Append(';');
						break;
					}
				}
			}
		}

		if (obj.Type == "line")
		{
			FeatureBase throughLine = obj.Features?.FirstOrDefault(p => p.Name == "IsThroughLine");
			if (throughLine != null)
			{
				builder.Append(throughLine.Name).Append(",Value,")
					.Append(throughLine.ValueA ?? throughLine.Value).Append(';');
			}
		}

		((IUserBytesData)target.Params)["DisplayInfo"] = StringUtil.UTF8GetBytesPadZero(builder.ToString());
		LogHelper.objLog.Info("DisplayInfo:" + builder);
		return 0;
	}

	/// <summary>逐字段比对并把实际值写回模板（:312-332）；返回 "字段,值" 差异项。</summary>
	internal static List<string> CheckAndReplace(object newObj, object obj, List<string> includeString)
	{
		List<string> result = new List<string>();
		IEnumerable<FieldInfo> fields = newObj.GetType()
			.GetFields(BindingFlags.Instance | BindingFlags.Public)
			.Where(p => !typeof(IList).IsAssignableFrom(p.FieldType));
		foreach (FieldInfo field in fields)
		{
			if (!includeString.Contains(field.Name))
			{
				continue;
			}
			object actual = field.GetValue(obj);
			object current = field.GetValue(newObj);
			if (!CompareObject(current, actual, Type.GetTypeCode(field.FieldType)))
			{
				field.SetValue(newObj, actual);
				result.Add(field.Name + "," + actual);
			}
		}
		return result;
	}

	/// <summary>按 TypeCode 比较值（:285-303）。</summary>
	public static bool CompareObject(object obj1, object obj2, TypeCode tc)
	{
		return tc switch
		{
			TypeCode.String => (string)obj1 == (string)obj2,
			TypeCode.DateTime => (DateTime)obj1 == (DateTime)obj2,
			TypeCode.Int32 => (int)obj1 == (int)obj2,
			TypeCode.Single => (float)obj1 == (float)obj2,
			TypeCode.Boolean => (bool)obj1 == (bool)obj2,
			TypeCode.Byte => (byte)obj1 == (byte)obj2,
			TypeCode.Int16 => (short)obj1 == (short)obj2,
			TypeCode.UInt16 => (ushort)obj1 == (ushort)obj2,
			TypeCode.UInt32 => (uint)obj1 == (uint)obj2,
			TypeCode.Int64 => (long)obj1 == (long)obj2,
			TypeCode.UInt64 => (ulong)obj1 == (ulong)obj2,
			TypeCode.Double => (double)obj1 == (double)obj2,
			_ => true
		};
	}

	/// <summary>按映射路径取协议（:511-523）：先按名字，再按路径。</summary>
	public static SevIO GetMapIo(SevModuleSet set, string map)
	{
		if (set == null)
		{
			return null;
		}
		return (set[map] as SevIO) ?? set.GetIoByPath(map);
	}

	/// <summary>读取已订阅模块 ID（:530-555，InfoConfig 为空格分隔的模块 ID）。</summary>
	public static List<uint> GetRelateModuleId(SevModule module)
	{
		List<uint> result = new List<uint>();
		if (module.StrModuleName != "SaveImage")
		{
			return result;
		}
		string text = module.Params["InfoConfig"];
		if (string.IsNullOrEmpty(text))
		{
			return result;
		}
		foreach (string part in text.Split(' '))
		{
			if (uint.TryParse(part, out uint id))
			{
				result.Add(id);
			}
		}
		return result;
	}

	/// <summary>读取对象可见性（:563-579），缺省可见。</summary>
	public static bool CheckObjectIsDisplay(SevModule module, string objectName)
	{
		byte[] value = module.UserData[objectName + "IsDisplay"];
		if (value == null)
		{
			return true;
		}
		return Convert.ToBoolean(Encoding.UTF8.GetString(value));
	}

	/// <summary>订阅目标模块：勾选可见对象、写明细、增动态输入（:34-67）。</summary>
	public static bool Add(SevModule node, SevModule target)
	{
		ParamRoot paramRoot = GetDisplayRoot(target);
		bool any = false;
		foreach (Object display in paramRoot.GetDisplayList())
		{
			if (CheckObject(display))
			{
				SetSaveStatus(display, node, target, isVis: true);
				AddDisplayInfo(display, target, node);
				any = true;
			}
		}
		if (!any)
		{
			return false;
		}
		SetModuleInputList(node, target, isAdd: true, paramRoot, target.ID);
		AppendInfoConfig(node, target.ID);
		return true;
	}

	/// <summary>
	/// 把订阅的目标模块 ID 追加进 InfoConfig（空格分隔）。
	/// 原厂由工具壳 ImportProcess 处理 UpdateConfig 时维护该参数；本方没有该壳，
	/// 在参数页订阅成功时直接写字符串参数，执行侧与参数页读的是同一张字符串参数表。
	/// </summary>
	private static void AppendInfoConfig(SevModule node, uint targetId)
	{
		List<uint> ids = GetRelateModuleId(node);
		if (ids.Contains(targetId))
		{
			return;
		}
		ids.Add(targetId);
		node.Params["InfoConfig"] = string.Join(" ", ids);
	}

	/// <summary>从 InfoConfig 移除目标模块 ID（取消订阅时调用）。</summary>
	private static void RemoveInfoConfig(SevModule node, uint targetId)
	{
		List<uint> ids = GetRelateModuleId(node);
		if (!ids.Remove(targetId))
		{
			return;
		}
		node.Params["InfoConfig"] = string.Join(" ", ids);
	}

	/// <summary>取消订阅（:74-83）。</summary>
	public static void Remove(SevModule node, SevModule target)
	{
		ParamRoot paramRoot = GetDisplayRoot(target);
		RemoveDisplayInfo(null, target.ID, node);
		SetModuleInputList(node, target, isAdd: false, paramRoot, target.ID);
		RemoveSaveStatus(node, target.ID);
		RemoveInfoConfig(node, target.ID);
	}

	/// <summary>按模块 ID 取消订阅（:90-94）。</summary>
	public static void Remove(SevModule node, uint moduleId)
	{
		RemoveDisplayInfo(null, moduleId, node);
		SetModuleInputList(node, null, isAdd: false, null, moduleId);
		RemoveSaveStatus(node, moduleId);
		RemoveInfoConfig(node, moduleId);
	}

	/// <summary>清掉某个目标模块的全部保存状态（取消订阅时调用，避免重订阅沿用旧勾选）。</summary>
	private static void RemoveSaveStatus(SevModule node, uint targetId)
	{
		Dictionary<string, string> states = ReadSaveStatus(node);
		string prefix = targetId + "-";
		List<string> keys = states.Keys.Where(p => p.StartsWith(prefix, StringComparison.Ordinal)).ToList();
		if (keys.Count == 0)
		{
			return;
		}
		foreach (string key in keys)
		{
			states.Remove(key);
		}
		WriteSaveStatus(node, states);
	}

	/// <summary>刷新订阅（:101-106）。</summary>
	public static void UpdateModuleInputList(SevModule source, SevModule target)
	{
		ParamRoot paramRoot = GetDisplayRoot(target);
		SetModuleInputList(source, target, isAdd: false, paramRoot, target.ID);
		SetModuleInputList(source, target, isAdd: true, paramRoot, target.ID);
	}

	/// <summary>
	/// 增删动态输入并回写 InputListInfo（:116-210）。
	/// 新增时按目标模块 [Display] 的字段映射拼 "%目标ID_参数名"，端口不存在则建动态输入并挂 RelateIO；
	/// 移除时按 "%目标ID_" 前缀删端口。协议串形如 "Add;名:名,类型;"。
	/// </summary>
	public static void SetModuleInputList(SevModule node, SevModule target, bool isAdd, ParamRoot paramRoot = null, uint targetId = 0)
	{
		StringBuilder builder = new StringBuilder(isAdd ? "Add;" : "Remove;");

		if (isAdd)
		{
			if (paramRoot == null)
			{
				return;
			}
			foreach (Object display in paramRoot.GetDisplayList())
			{
				if (!CheckObject(display, bCheckDisplay: false))
				{
					continue;
				}
				foreach (FeatureBase feature in display.Features)
				{
					string[] maps = Array.Empty<string>();
					if (!string.IsNullOrEmpty(feature.MappingA) && feature.MappingA != "NULL")
					{
						maps = feature.MappingA.Split(',');
					}
					else if (!string.IsNullOrEmpty(feature.MapValueA))
					{
						maps = feature.MapValueA.Split(',');
					}

					foreach (string map in maps)
					{
						string paramName = string.Empty;
						SevIO io = target[map] as SevIO;
						if (io != null)
						{
							paramName = AppLocalizationService.UnDoTranslate(target.ID + "_" + map);
						}
						else
						{
							io = GetMapIo(node.Root, map);
							if (io != null)
							{
								paramName = AppLocalizationService.UnDoTranslate(target.ID + "_" + io.Root.ID + io.Root.StrModuleName + io.Name);
							}
						}

						if (string.IsNullOrEmpty(paramName) || node.Inputs.GetAllIO().Any(p => p.Name == paramName))
						{
							continue;
						}

						SevIO existing = node.Inputs.FirstOrDefault(p => p.Name == paramName);
						if (existing == null)
						{
							existing = node.AddIOByNameType("Input", paramName, io.TypeName);
							existing.RelateIO = io;
						}
						builder.Append(paramName).Append(":").Append(paramName)
							.Append(',').Append(existing.TypeName).Append(';');
					}
				}
			}
		}
		else
		{
			List<SevIO> targets = node.Inputs.GetAllIO().Where(p => p.Name.StartsWith("%" + targetId + "_")).ToList();
			foreach (SevIO io in targets)
			{
				node.RemoveIo("Input", io);
				builder.Append(io.Name).Append(":").Append(io.Name)
					.Append(',').Append(io.TypeName).Append(';');
			}
		}

		((IUserBytesData)node.Params)["InputListInfo"] = StringUtil.UTF8GetBytesPadZero(builder.ToString());
		LogHelper.objLog.Info("InputListInfo:" + builder);
	}

	/// <summary>取目标模块的 [Display] 参数根（:39、:76、:103）。</summary>
	private static ParamRoot GetDisplayRoot(SevModule target)
	{
		return SevSolution.Instance[(target as ISevFullPath).FullPath + ".[Display]"] as ParamRoot;
	}
}
