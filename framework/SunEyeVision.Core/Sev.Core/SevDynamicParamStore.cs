using System.Collections.Generic;

namespace SunEyeVision.Core;

/// <summary>
/// 动态参数登记表（原厂 IMVS_*DynamicParam* 系列的宿主侧状态）。
///
/// 原厂把「某对象的某些参数是动态的」以及「动态参数之间的来源关系」存在服务端的对象模型里；
/// 本产品没有服务端，把这两类登记放在进程内：
/// <list type="bullet">
/// <item>参数名集合：objectId → 参数名集合；</item>
/// <item>来源关系：目标(objectId,name) ← 源(objectId,name)。</item>
/// </list>
/// 参数值本身不在这里存：动态参数的值就是模块的运行/二进制/界面参数，
/// 读写直接落到模块对象，避免出现「动态值」和「真实参数值」两份互相打架。
/// </summary>
internal static class SevDynamicParamStore
{
	/// <summary>一条动态参数来源关系：目标参数由源参数提供。</summary>
	internal sealed class Relation
	{
		internal uint DestId;
		internal string DestName;
		internal uint SourceId;
		internal string SourceName;
	}

	private static readonly object SyncRoot = new object();

	private static readonly Dictionary<uint, HashSet<string>> Params =
		new Dictionary<uint, HashSet<string>>();

	private static readonly List<Relation> Relations = new List<Relation>();

	/// <summary>登记一个动态参数；已存在视为成功（幂等）。</summary>
	internal static bool Add(uint objectId, string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		lock (SyncRoot)
		{
			if (!Params.TryGetValue(objectId, out HashSet<string> names))
			{
				names = new HashSet<string>();
				Params[objectId] = names;
			}
			names.Add(name);
		}
		return true;
	}

	/// <summary>改名：参数本身改名，引用它的关系两端同步改名，避免关系指向不存在的名字。</summary>
	internal static bool Modify(uint objectId, string oldName, string newName)
	{
		if (string.IsNullOrEmpty(oldName) || string.IsNullOrEmpty(newName))
		{
			return false;
		}
		lock (SyncRoot)
		{
			if (!Params.TryGetValue(objectId, out HashSet<string> names) || !names.Contains(oldName))
			{
				return false;
			}
			names.Remove(oldName);
			names.Add(newName);
			foreach (Relation relation in Relations)
			{
				if (relation.DestId == objectId && relation.DestName == oldName)
				{
					relation.DestName = newName;
				}
				if (relation.SourceId == objectId && relation.SourceName == oldName)
				{
					relation.SourceName = newName;
				}
			}
		}
		return true;
	}

	/// <summary>删除动态参数登记，并清掉以它为任意一端的来源关系。</summary>
	internal static bool Delete(uint objectId, string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		lock (SyncRoot)
		{
			if (!Params.TryGetValue(objectId, out HashSet<string> names) || !names.Remove(name))
			{
				return false;
			}
			Relations.RemoveAll(r =>
				(r.DestId == objectId && r.DestName == name)
				|| (r.SourceId == objectId && r.SourceName == name));
		}
		return true;
	}

	/// <summary>某对象已登记的全部动态参数名；没有返回空数组。</summary>
	internal static string[] GetAll(uint objectId)
	{
		lock (SyncRoot)
		{
			if (!Params.TryGetValue(objectId, out HashSet<string> names))
			{
				return new string[0];
			}
			string[] result = new string[names.Count];
			names.CopyTo(result);
			return result;
		}
	}

	/// <summary>登记来源关系；同一对目标/源重复登记视为成功。</summary>
	internal static bool AddRelation(uint destId, string destName, uint sourceId, string sourceName)
	{
		if (string.IsNullOrEmpty(destName) || string.IsNullOrEmpty(sourceName))
		{
			return false;
		}
		lock (SyncRoot)
		{
			foreach (Relation relation in Relations)
			{
				if (relation.DestId == destId && relation.DestName == destName
					&& relation.SourceId == sourceId && relation.SourceName == sourceName)
				{
					return true;
				}
			}
			Relations.Add(new Relation
			{
				DestId = destId,
				DestName = destName,
				SourceId = sourceId,
				SourceName = sourceName
			});
		}
		return true;
	}

	/// <summary>删除来源关系；不存在返回 false。</summary>
	internal static bool DeleteRelation(uint destId, string destName, uint sourceId, string sourceName)
	{
		lock (SyncRoot)
		{
			int removed = Relations.RemoveAll(r =>
				r.DestId == destId && r.DestName == destName
				&& r.SourceId == sourceId && r.SourceName == sourceName);
			return removed > 0;
		}
	}

	/// <summary>某目标参数的来源列表；没有返回空列表。</summary>
	internal static IList<Relation> GetRelations(uint objectId, string name)
	{
		List<Relation> result = new List<Relation>();
		lock (SyncRoot)
		{
			foreach (Relation relation in Relations)
			{
				if (relation.DestId == objectId && relation.DestName == name)
				{
					result.Add(relation);
				}
			}
		}
		return result;
	}

	/// <summary>
	/// 全量登记快照（方案落盘用）：目标对象 → 动态参数名 → 来源 (objectId, name) 列表。
	/// 只读拷贝，避免落盘期间被界面改动影响。
	/// </summary>
	internal static IDictionary<uint, IDictionary<string, IList<KeyValuePair<uint, string>>>> Snapshot()
	{
		Dictionary<uint, IDictionary<string, IList<KeyValuePair<uint, string>>>> result =
			new Dictionary<uint, IDictionary<string, IList<KeyValuePair<uint, string>>>>();
		lock (SyncRoot)
		{
			foreach (KeyValuePair<uint, HashSet<string>> pair in Params)
			{
				Dictionary<string, IList<KeyValuePair<uint, string>>> byName =
					new Dictionary<string, IList<KeyValuePair<uint, string>>>();
				foreach (string name in pair.Value)
				{
					byName[name] = new List<KeyValuePair<uint, string>>();
				}
				result[pair.Key] = byName;
			}
			foreach (Relation relation in Relations)
			{
				if (!result.TryGetValue(relation.DestId, out IDictionary<string, IList<KeyValuePair<uint, string>>> byName))
				{
					byName = new Dictionary<string, IList<KeyValuePair<uint, string>>>();
					result[relation.DestId] = byName;
				}
				if (!byName.TryGetValue(relation.DestName, out IList<KeyValuePair<uint, string>> sources))
				{
					sources = new List<KeyValuePair<uint, string>>();
					byName[relation.DestName] = sources;
				}
				sources.Add(new KeyValuePair<uint, string>(relation.SourceId, relation.SourceName));
			}
		}
		return result;
	}

	/// <summary>清空全部登记（方案切换时调用）。</summary>
	internal static void Clear()
	{
		lock (SyncRoot)
		{
			Params.Clear();
			Relations.Clear();
		}
	}
}
