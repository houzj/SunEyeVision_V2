using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 订阅树构造（数据排序/数据分类的规则订阅选择器共用）。
/// 只列本模块自身的端口（原厂 GetFrontSingleCombineVmIOTreeSortOperation /
/// GetFrontSingleCombineVmIOTreeClassificationOperation 都用 module 自身的 IO 集合），
/// 并剔除 ModuStatus / ModuRunTime / 时间戳端口。
/// </summary>
internal static class SubscriptionTreeBuilder
{
	private static readonly string[] ExcludedNames = { "ModuStatus", "ModuRunTime", "DataNum" };

	internal static List<Holder> Build(SevModule module, IEnumerable<SevIO> leaves, string[] typeNames)
	{
		List<Holder> result = new List<Holder>();
		if (module == null || leaves == null || typeNames == null || typeNames.Length == 0)
		{
			return result;
		}
		string[] types = typeNames.Select(p => (p ?? string.Empty).Trim().ToLowerInvariant()).ToArray();
		List<SevIO> list = leaves
			.Where(p => p != null
				&& p.Visible
				&& p.CustomVisibleA
				&& types.Contains((p.TypeName ?? string.Empty).ToLowerInvariant())
				&& !ExcludedNames.Contains(p.Name)
				&& !SevModule.fTimeStamp.Contains(p.Name))
			.ToList();
		if (list.Count == 0)
		{
			return result;
		}
		Holder root = new Holder
		{
			DisplayNameA = "%" + module.Name + "%",
			HolderTarget = module
		};
		List<Holder> forShown = new List<Holder>();
		Stack stack = new Stack();
		foreach (SevIO io in list)
		{
			Holder cursor = root;
			io.BuildFilterTreePath(forShown, stack);
			while (stack.Count > 0)
			{
				Holder pathNode = stack.Pop() as Holder;
				if (pathNode == null)
				{
					continue;
				}
				if (!cursor.EnumEntrysA.Contains(pathNode))
				{
					pathNode.ParentTree = cursor;
					cursor.EnumEntrysA.Add(pathNode);
				}
				cursor = pathNode;
			}
			Holder leaf = new Holder
			{
				DisplayNameA = io.Name,
				HolderTarget = io,
				ParentTree = cursor
			};
			cursor.EnumEntrysA.Add(leaf);
		}
		result.Add(root);
		return result;
	}
}
